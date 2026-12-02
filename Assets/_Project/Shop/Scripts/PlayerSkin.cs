using UnityEngine;
using DrawRush.Core;

namespace DrawRush.Shop
{
    /// <summary>
    /// Paints the player the colour of whatever skin is equipped — the character body and the draw
    /// trail together, so a bought skin reads at a glance. Applied through MaterialPropertyBlock so
    /// the shared materials are never instanced (the body material is used by one renderer, but the
    /// principle keeps enemies and future shared users safe).
    ///
    /// Lives on the persistent player, so it survives every level switch and just re-applies when
    /// the equipped skin changes.
    /// </summary>
    [DefaultExecutionOrder(30)]
    public sealed class PlayerSkin : MonoBehaviour
    {
        [SerializeField] private CosmeticLibrary library;
        [Tooltip("The hero's renderer (the pencil). Auto-found in children if empty.")]
        [SerializeField] private Renderer body;
        [Tooltip("Draw trail. Auto-found in children if empty.")]
        [SerializeField] private TrailRenderer trail;
        [Tooltip("The hero's eyes quad. Hidden for skins with their own body, whose eyes are painted " +
                 "on. Auto-found next to the hero model if empty.")]
        [SerializeField] private GameObject eyes;

        private MaterialPropertyBlock _block;
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int ColorId = Shader.PropertyToID("_Color");
        private static readonly int BaseMapId = Shader.PropertyToID("_BaseMap");

        // Skins with their own body swap the skeleton under the hero model and point the same
        // renderer at the new mesh, so everything holding the renderer (blink, hit flash) and the
        // model's Animator (limb swing, death flail) keeps working untouched.
        private const string ArmatureName = "Armature";
        private SkinnedMeshRenderer _smr;
        private Transform _model, _defaultArmature;
        private Animator _animator;
        private Mesh _defaultMesh;
        private Transform[] _defaultBones;
        private Transform _defaultRoot;
        private Bounds _defaultBounds;
        private Vector3 _defaultModelScale;
        private GameObject _bodySource, _bodyArmature;

        private void Awake()
        {
            if (body == null)
            {
                var smr = GetComponentInChildren<SkinnedMeshRenderer>(true);
                body = smr;
            }
            if (trail == null) trail = GetComponentInChildren<TrailRenderer>(true);

            _smr = body as SkinnedMeshRenderer;
            if (_smr != null && _smr.transform.parent != null)
            {
                _model = _smr.transform.parent;
                _defaultArmature = _model.Find(ArmatureName);
                _animator = _model.GetComponent<Animator>();
                _defaultMesh = _smr.sharedMesh;
                _defaultBones = _smr.bones;
                _defaultRoot = _smr.rootBone;
                _defaultBounds = _smr.localBounds;
                _defaultModelScale = _model.localScale;
                if (eyes == null && _model.parent != null)
                {
                    var e = _model.parent.Find("Eyes");
                    if (e != null) eyes = e.gameObject;
                }
            }
        }

        private void OnEnable()
        {
            PlayerProgress.CosmeticChanged += OnCosmeticChanged;
            Apply();
        }

        private void OnDisable()
        {
            PlayerProgress.CosmeticChanged -= OnCosmeticChanged;
        }

        private void OnCosmeticChanged(string _) => Apply();

        private void Apply()
        {
            if (library == null) return;
            string id = PlayerProgress.EquippedCosmetic;
            if (string.IsNullOrEmpty(id)) id = library.DefaultId;
            var item = library.Find(id);
            if (item == null) return;
            Color c = item.color;

            SetBody(item.heroModel, item.heroMesh, item.heroScale);

            if (body != null)
            {
                _block ??= new MaterialPropertyBlock();
                body.GetPropertyBlock(_block);
                if (item.pencilTexture != null) _block.SetTexture(BaseMapId, item.pencilTexture);
                else _block.SetColor(BaseColorId, c);
                body.SetPropertyBlock(_block);
            }
            if (trail != null)
            {
                // The trail's own start/end colour is what actually tints a URP Unlit line; the
                // material stays shared.
                trail.startColor = c;
                trail.endColor = new Color(c.r, c.g, c.b, 0f);   // fade to transparent along its length
            }
        }

        /// <summary>Puts the hero in <paramref name="source"/>'s body (null = the default pencil).
        /// The source needs an "Armature" child and the hero's bone names, so the limb clips bind.</summary>
        private void SetBody(GameObject source, Mesh mesh, float scale)
        {
            if (_smr == null || _model == null || _defaultArmature == null) return;
            SkinnedMeshRenderer srcSmr = null;
            Transform srcArm = null;
            if (source != null)
            {
                srcSmr = source.GetComponentInChildren<SkinnedMeshRenderer>(true);
                srcArm = source.transform.Find(ArmatureName);
                if (srcSmr == null || srcArm == null) source = null;   // not a usable body: keep the pencil
            }
            _model.localScale = _defaultModelScale * (source != null ? Mathf.Max(0.05f, scale) : 1f);
            if (source == _bodySource) return;

            if (_bodyArmature != null)
            {
                // Destroy waits for the frame's end; move it out of the path now so the Rebind
                // below can't bind the limb clips to the skeleton that is going away.
                _bodyArmature.name = ArmatureName + "Old";
                _bodyArmature.SetActive(false);
                _bodyArmature.transform.SetParent(null, false);
                Destroy(_bodyArmature);
            }
            _bodyArmature = null;
            _bodySource = source;

            if (source == null)
            {
                _defaultArmature.name = ArmatureName;
                _defaultArmature.gameObject.SetActive(true);
                _smr.sharedMesh = _defaultMesh;
                _smr.bones = _defaultBones;
                _smr.rootBone = _defaultRoot;
                _smr.localBounds = _defaultBounds;
                if (eyes != null) eyes.SetActive(true);
            }
            else
            {
                // Rename the old skeleton first: the Animator binds by path, and two "Armature"
                // children would let it pick the hidden one.
                _defaultArmature.name = ArmatureName + "Default";
                _defaultArmature.gameObject.SetActive(false);
                _bodyArmature = Instantiate(srcArm.gameObject, _model, false);
                _bodyArmature.name = ArmatureName;

                var byName = new System.Collections.Generic.Dictionary<string, Transform>();
                foreach (var t in _bodyArmature.GetComponentsInChildren<Transform>(true)) byName[t.name] = t;
                var srcBones = srcSmr.bones;
                var bones = new Transform[srcBones.Length];
                for (int i = 0; i < srcBones.Length; i++)
                    if (srcBones[i] != null) byName.TryGetValue(srcBones[i].name, out bones[i]);
                _smr.sharedMesh = mesh != null ? mesh : srcSmr.sharedMesh;
                _smr.bones = bones;
                _smr.rootBone = srcSmr.rootBone != null && byName.TryGetValue(srcSmr.rootBone.name, out var root)
                    ? root : _bodyArmature.transform;
                _smr.localBounds = srcSmr.localBounds;
                if (eyes != null) eyes.SetActive(false);   // these bodies carry their own eyes
            }
            if (_animator != null) _animator.Rebind();
        }
    }
}
