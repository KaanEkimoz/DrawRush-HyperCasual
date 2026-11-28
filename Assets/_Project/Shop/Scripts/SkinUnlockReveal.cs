using System.Collections.Generic;
using DrawRush.Core;
using DrawRush.Localization;
using DrawRush.UI;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DrawRush.Shop
{
    /// <summary>
    /// The moment a skin is bought (Kaan, 2026-11-29: "nicer unlock moment"): the screen dims,
    /// rays in the rarity colour turn behind the skin, it pops in with a flash and a burst of
    /// confetti, and "NEW SKIN!" with its name and rarity drops in. A tap closes it. Built in code
    /// on the root canvas the first time it is needed, runs on unscaled time (the shop pauses).
    /// </summary>
    public sealed class SkinUnlockReveal : MonoBehaviour, IPointerClickHandler
    {
        private const float FadeOut = 0.2f;
        private float _closeAfter = 0.7f;
        private bool _silhouetteFirst;
        private Color _figureColor = Color.white;
        private RectTransform _useBtn;

        private CanvasGroup _group;
        private RectTransform _rays, _figure, _title, _name;
        private Image _raysImg, _glow, _figureImg, _flash, _ribbon;
        private TMP_Text _titleText, _nameText, _ribbonText;
        private Sprite _fallback;
        private readonly List<Bit> _confetti = new();
        private float _t = -1f, _closingAt = -1f;
        private static Sprite _raySprite;

        private sealed class Bit
        {
            public RectTransform Rt;
            public Vector2 Vel;
            public float Spin;
        }

        public static SkinUnlockReveal Create(Transform canvas, TMP_FontAsset font, Sprite fallback)
        {
            var root = NewRect("SkinUnlockReveal", canvas, typeof(Image), typeof(CanvasGroup), typeof(Canvas), typeof(GraphicRaycaster));
            Stretch(root);
            // Its own layer above every other panel (the shop's Close button sat on top before).
            var layer = root.GetComponent<Canvas>();
            layer.overrideSorting = true; layer.sortingOrder = 500;
            var dim = root.GetComponent<Image>();
            dim.color = new Color(0.04f, 0.05f, 0.12f, 0.95f);   // also catches the taps
            var r = root.gameObject.AddComponent<SkinUnlockReveal>();
            r._group = root.GetComponent<CanvasGroup>();
            r._fallback = fallback;

            r._rays = NewRect("Rays", root, typeof(Image));
            r._rays.sizeDelta = new Vector2(1500f, 1500f);
            r._rays.anchoredPosition = new Vector2(0f, 80f);
            r._raysImg = r._rays.GetComponent<Image>();
            r._raysImg.sprite = RaySprite(); r._raysImg.raycastTarget = false;

            var glow = NewRect("Glow", root, typeof(Image));
            glow.sizeDelta = new Vector2(760f, 760f);
            glow.anchoredPosition = new Vector2(0f, 80f);
            r._glow = glow.GetComponent<Image>();
            r._glow.sprite = GlowSprite();
            r._glow.raycastTarget = false;

            r._figure = NewRect("Figure", root, typeof(Image));
            r._figure.sizeDelta = new Vector2(560f, 560f);
            r._figure.anchoredPosition = new Vector2(0f, 80f);
            r._figureImg = r._figure.GetComponent<Image>();
            r._figureImg.preserveAspect = true; r._figureImg.raycastTarget = false;

            r._title = NewRect("Title", root);
            r._title.sizeDelta = new Vector2(1000f, 160f);
            r._title.anchoredPosition = new Vector2(0f, 520f);
            r._titleText = Label(r._title, font, 120f, new Color(1f, 0.85f, 0.2f));
            r._titleText.text = Loc.T("NEW SKIN!");

            r._name = NewRect("Name", root);
            r._name.sizeDelta = new Vector2(1000f, 110f);
            r._name.anchoredPosition = new Vector2(0f, -330f);
            r._nameText = Label(r._name, font, 86f, Color.white);

            var rib = NewRect("Rarity", root, typeof(Image));
            rib.sizeDelta = new Vector2(330f, 70f);
            rib.anchoredPosition = new Vector2(0f, -430f);
            r._ribbon = rib.GetComponent<Image>();
            RoundedSprite.Apply(r._ribbon, Color.white, 3f);
            r._ribbon.raycastTarget = false;
            r._ribbonText = Label(rib, font, 42f, Color.white);
            r._ribbonText.characterSpacing = 6f;

            // USE: the skin is already worn; this just closes, but says what it does.
            r._useBtn = NewRect("Use", root, typeof(Image), typeof(Button));
            r._useBtn.sizeDelta = new Vector2(440f, 130f);
            r._useBtn.anchoredPosition = new Vector2(0f, -580f);
            RoundedSprite.Apply(r._useBtn.GetComponent<Image>(), new Color(0.25f, 0.8f, 0.4f, 1f), 1.4f);
            r._useBtn.gameObject.AddComponent<ButtonJuice>();
            r._useBtn.GetComponent<Button>().onClick.AddListener(r.Close);
            var useText = Label(r._useBtn, font, 60f, Color.white);
            useText.text = Loc.T("USE");


            var flash = NewRect("Flash", root, typeof(Image));
            Stretch(flash);
            r._flash = flash.GetComponent<Image>();
            r._flash.color = new Color(1f, 1f, 1f, 0f); r._flash.raycastTarget = false;

            for (int i = 0; i < 56; i++)
            {
                var b = NewRect("Bit", root, typeof(Image));
                b.sizeDelta = new Vector2(Random.Range(16f, 28f), Random.Range(26f, 44f));
                var img = b.GetComponent<Image>(); img.raycastTarget = false;
                img.color = Color.HSVToRGB(Random.value, 0.65f, 1f);
                b.gameObject.SetActive(false);
                r._confetti.Add(new Bit { Rt = b });
            }
            root.gameObject.SetActive(false);
            return r;
        }

        public void Play(CosmeticItem item)
        {
            Color rc = SkinTiers.ColorOf(item.rarity);
            _figureImg.sprite = item.preview != null ? item.preview : _fallback;
            _figureColor = item.preview != null ? Color.white : item.color;
            _figureImg.color = _figureColor;
            // Bigger the rarer: a common skin is a quick pop, a legendary one a show.
            _silhouetteFirst = item.rarity >= SkinRarity.Epic;
            _closeAfter = item.rarity == SkinRarity.Common ? 0.5f : 0.7f;
            float rays = item.rarity switch { SkinRarity.Legendary => 0.8f, SkinRarity.Epic => 0.65f, SkinRarity.Rare => 0.5f, _ => 0.3f };
            _raysImg.color = new Color(rc.r, rc.g, rc.b, rays);
            _titleText.color = item.rarity == SkinRarity.Legendary ? new Color(1f, 0.72f, 0.12f) : new Color(1f, 0.85f, 0.2f);
            _titleText.text = Loc.T(item.rarity == SkinRarity.Legendary ? "LEGENDARY!" : "NEW SKIN!");
            _glow.color = new Color(rc.r, rc.g, rc.b, 0.75f);
            _nameText.text = Loc.T(item.displayName);
            _ribbon.color = rc;
            _ribbonText.text = Loc.T(SkinTiers.NameOf(item.rarity)).ToUpperInvariant();
            _ribbonText.color = item.rarity == SkinRarity.Legendary ? new Color(0.3f, 0.15f, 0f) : Color.white;
            int count = item.rarity switch { SkinRarity.Legendary => 56, SkinRarity.Epic => 44, SkinRarity.Rare => 30, _ => 0 };
            for (int i = 0; i < _confetti.Count; i++)
            {
                Bit b = _confetti[i];
                bool on = i < count;
                b.Rt.gameObject.SetActive(on);
                if (!on) continue;
                float a = Random.Range(0f, Mathf.PI * 2f), sp = Random.Range(700f, 1700f);
                b.Vel = new Vector2(Mathf.Cos(a) * sp, Mathf.Sin(a) * sp * 0.8f + 650f);
                b.Spin = Random.Range(-720f, 720f);
                b.Rt.anchoredPosition = new Vector2(0f, 80f);
                b.Rt.localRotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));
                b.Rt.localScale = Vector3.zero;   // hidden until the burst
            }
            transform.SetAsLastSibling();
            gameObject.SetActive(true);
            _group.alpha = 0f;
            _t = 0f; _closingAt = -1f;
            Tick(0f);
        }

        public void OnPointerClick(PointerEventData eventData) => Close();

        // Taps are ignored for the first moment so a double-tap on Buy doesn't skip the show.
        private void Close()
        {
            if (_t >= _closeAfter && _closingAt < 0f) _closingAt = _t;
        }

        private void Update()
        {
            if (_t < 0f) return;
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
            _t += dt;
            Tick(dt);
        }

        private void Tick(float dt)
        {
            float t = _t;
            float fadeIn = Mathf.Clamp01(t / 0.18f);
            float fadeOut = _closingAt >= 0f ? 1f - Mathf.Clamp01((t - _closingAt) / FadeOut) : 1f;
            _group.alpha = fadeIn * fadeOut;
            if (_closingAt >= 0f && t - _closingAt >= FadeOut)
            {
                _t = -1f;
                gameObject.SetActive(false);
                return;
            }

            // Rays: grow in, then turn slowly.
            float rayIn = EaseOutBack(Mathf.Clamp01((t - 0.1f) / 0.45f));
            _rays.localScale = Vector3.one * Mathf.Max(0f, rayIn);
            _rays.localRotation = Quaternion.Euler(0f, 0f, -t * 22f);
            _glow.rectTransform.localScale = Vector3.one * (rayIn * (1f + 0.06f * Mathf.Sin(t * 4f)));

            // The skin pops in with a wobble, then floats.
            float pop = EaseOutElastic(Mathf.Clamp01((t - 0.12f) / 0.7f));
            _figure.localScale = Vector3.one * pop;
            _figure.localRotation = Quaternion.Euler(0f, 0f, (1f - Mathf.Clamp01((t - 0.12f) / 0.5f)) * -18f);
            _figure.anchoredPosition = new Vector2(0f, 80f + 14f * Mathf.Sin(t * 2.2f) * Mathf.Clamp01(t - 0.8f));
            // Epic and legendary arrive as a silhouette, then light up.
            float lit = _silhouetteFirst ? Mathf.Clamp01((t - 0.35f) / 0.4f) : 1f;
            _figureImg.color = Color.Lerp(new Color(0.05f, 0.05f, 0.1f, 1f), _figureColor, lit);

            // Flash on the pop.
            float flashAt = _silhouetteFirst ? 0.6f : 0.14f;   // rare ones flash when they light up
            float f = t < flashAt ? 0f : 1f - Mathf.Clamp01((t - flashAt) / 0.3f);
            _flash.color = new Color(1f, 1f, 1f, 0.75f * f);
            if (dt > 0f && t - dt < 0.14f && t >= 0.14f) Haptics.Medium();

            // Text drops in after the pop.
            float title = EaseOutBack(Mathf.Clamp01((t - 0.3f) / 0.35f));
            _title.localScale = Vector3.one * title;
            float name = Mathf.Clamp01((t - 0.45f) / 0.25f);
            _nameText.alpha = name;
            _name.anchoredPosition = new Vector2(0f, -330f - 40f * (1f - name));
            _ribbon.rectTransform.localScale = Vector3.one * EaseOutBack(Mathf.Clamp01((t - 0.55f) / 0.3f));
            _useBtn.localScale = Vector3.one * EaseOutBack(Mathf.Clamp01((t - _closeAfter + 0.15f) / 0.3f));

            // Confetti from the centre, falling and fading.
            foreach (Bit b in _confetti)
            {
                if (!b.Rt.gameObject.activeSelf) continue;
                if (t < 0.14f) continue;
                b.Rt.localScale = Vector3.one;
                b.Vel += new Vector2(0f, -1900f) * dt;
                b.Vel *= 1f - 1.2f * dt;
                b.Rt.anchoredPosition += b.Vel * dt;
                b.Rt.localRotation *= Quaternion.Euler(0f, 0f, b.Spin * dt);
                var img = b.Rt.GetComponent<Image>();
                Color c = img.color; c.a = 1f - Mathf.Clamp01((t - 1.6f) / 0.8f); img.color = c;
            }
        }

        private static float EaseOutBack(float x)
        {
            const float c1 = 1.70158f, c3 = c1 + 1f;
            return 1f + c3 * Mathf.Pow(x - 1f, 3f) + c1 * Mathf.Pow(x - 1f, 2f);
        }

        private static float EaseOutElastic(float x)
        {
            if (x <= 0f) return 0f;
            if (x >= 1f) return 1f;
            return Mathf.Pow(2f, -10f * x) * Mathf.Sin((x * 10f - 0.75f) * (2f * Mathf.PI / 3f)) + 1f;
        }

        private static Sprite _glowSprite;

        // A round soft glow, made once in code.
        private static Sprite GlowSprite()
        {
            if (_glowSprite != null) return _glowSprite;
            const int n = 128;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color32[n * n];
            for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float dx = (x + 0.5f) / n * 2f - 1f, dy = (y + 0.5f) / n * 2f - 1f;
                float a = Mathf.Clamp01(1f - Mathf.Sqrt(dx * dx + dy * dy));
                px[y * n + x] = new Color32(255, 255, 255, (byte)(255f * a * a));
            }
            tex.SetPixels32(px);
            tex.Apply();
            _glowSprite = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f));
            return _glowSprite;
        }

        // Soft rays from the centre, made once in code.
        private static Sprite RaySprite()
        {
            if (_raySprite != null) return _raySprite;
            const int n = 256, rays = 14;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color32[n * n];
            for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float dx = (x + 0.5f) / n * 2f - 1f, dy = (y + 0.5f) / n * 2f - 1f;
                float r = Mathf.Sqrt(dx * dx + dy * dy);
                float a = Mathf.Atan2(dy, dx);
                float ray = Mathf.Pow(Mathf.Max(0f, Mathf.Cos(a * rays)), 6f);
                float fall = Mathf.Clamp01(1f - r) * Mathf.Clamp01(r * 4f);
                byte v = (byte)(255f * Mathf.Clamp01(ray * fall * 1.3f));
                px[y * n + x] = new Color32(255, 255, 255, v);
            }
            tex.SetPixels32(px);
            tex.Apply();
            _raySprite = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f));
            return _raySprite;
        }

        private static RectTransform NewRect(string name, Transform parent, params System.Type[] comps)
        {
            var types = new System.Type[comps.Length + 1];
            types[0] = typeof(RectTransform);
            comps.CopyTo(types, 1);
            var go = new GameObject(name, types);
            go.transform.SetParent(parent, false);
            return (RectTransform)go.transform;
        }

        private static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
        }

        private static TMP_Text Label(RectTransform parent, TMP_FontAsset font, float size, Color color)
        {
            var rt = NewRect("Text", parent, typeof(TextMeshProUGUI));
            Stretch(rt);
            var t = rt.GetComponent<TextMeshProUGUI>();
            if (font != null) t.font = font;
            t.fontSize = size; t.color = color; t.alignment = TextAlignmentOptions.Center;
            t.fontStyle = FontStyles.Bold; t.raycastTarget = false;
            t.textWrappingMode = TextWrappingModes.NoWrap;
            return t;
        }
    }
}
