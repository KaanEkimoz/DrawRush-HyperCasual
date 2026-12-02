#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace DrawRush.Shop.EditorTools
{
    /// <summary>
    /// Makes a Meshy-rigged skin body rigid like the default pencil: only the arms and legs bend.
    /// An auto rig spreads limb weights into the body (the pen tip follows the thighs, the shoulders
    /// pull the barrel), so a vertex claimed by an upper limb bone stays on the limb only while it
    /// lies inside that limb's tube (measured from the bone chain in the bind pose) AND is painted
    /// in the navy cloth every skin's sleeves and trousers share; everything else goes to the hips.
    /// The colour test is what separates a pen tip that sits between the legs from the legs. Copies of one position (UV seams) always get the same weights, or the run
    /// opens a crack along the seam (the default pencil's old see-through slit).
    /// Writes &lt;model&gt;_rigid.asset next to the FBX.
    /// </summary>
    public static class SkinBodyBaker
    {
        private const string Root = "Assets/_Project/Art/Doodle3D/skinsshape";
        private const float MinRadius = 0.03f;   // no limb is thinner; below this the reading is noise

        [MenuItem("DrawRush/Skins/Bake rigid skin bodies")]
        private static void BakeAll()
        {
            foreach (var guid in AssetDatabase.FindAssets("t:Model _rigged", new[] { Root }))
                Debug.Log(Bake(AssetDatabase.GUIDToAssetPath(guid)));
        }

        /// <summary>Bakes one FBX; <paramref name="tube"/> is the limb radius multiple that still
        /// counts as limb. Returns a one-line report.</summary>
        public static string Bake(string fbxPath, float tube = 2f)
        {
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(fbxPath);
            var smr = model != null ? model.GetComponentInChildren<SkinnedMeshRenderer>(true) : null;
            if (smr == null) return fbxPath + ": no skinned mesh";
            var src = smr.sharedMesh;
            var bones = smr.bones;
            var bind = src.bindposes;

            var index = new Dictionary<string, int>();
            for (int i = 0; i < bones.Length; i++) if (bones[i] != null) index[bones[i].name] = i;
            if (!index.TryGetValue("Hips", out int hips)) return fbxPath + ": no Hips bone";

            // Joint positions in mesh space, from the bind poses.
            Vector3 P(string name) => index.TryGetValue(name, out int i) ? (Vector3)bind[i].inverse.GetColumn(3) : Vector3.zero;

            var chains = new List<Chain>();
            foreach (string side in new[] { "Left", "Right" })
            {
                chains.Add(new Chain(index,
                    new[] { side + "UpLeg", side + "Leg" },                  // claims that are tested
                    new[] { side + "Foot", side + "ToeBase" },               // always limb (the shoes)
                    new[] { P(side + "UpLeg"), P(side + "Leg"), P(side + "Foot") },
                    side + "Leg", P(side + "Leg"), P(side + "Foot")));
                chains.Add(new Chain(index,
                    new[] { side + "Shoulder", side + "Arm" },
                    new[] { side + "ForeArm", side + "Hand" },
                    new[] { P(side + "Shoulder"), P(side + "Arm"), P(side + "ForeArm"), P(side + "Hand") },
                    side + "ForeArm", P(side + "ForeArm"), P(side + "Hand")));
            }

            var verts = src.vertices;
            var weights = src.boneWeights;
            var uvs = src.uv;
            string texPath = fbxPath.Replace("_rigged.fbx", "_albedo.png");
            if (!File.Exists(texPath)) return fbxPath + ": no albedo at " + texPath;
            var tex = new Texture2D(2, 2);
            tex.LoadImage(File.ReadAllBytes(texPath));

            // Limb radius: median distance of the lower-limb vertices to their own segment.
            foreach (var c in chains)
            {
                var d = new List<float>();
                for (int v = 0; v < verts.Length; v++)
                    if (weights[v].boneIndex0 == c.RadiusBone)
                        d.Add(SegmentDistance(verts[v], c.RadiusA, c.RadiusB));
                d.Sort();
                c.Radius = d.Count > 0 ? d[d.Count / 2] : 0.03f;
            }
            // Left and right limbs are the same size; the thinner reading is the cleaner one
            // (a thick reading means the rig smeared that side's weights into the body).
            for (int i = 0; i < 2; i++)
            {
                float r = Mathf.Max(MinRadius, Mathf.Min(chains[i].Radius, chains[i + 2].Radius));
                chains[i].Radius = chains[i + 2].Radius = r;
            }

            // One decision per position, so seam copies share weights.
            var posId = new int[verts.Length];
            var firstOf = new List<int>();
            var byPos = new Dictionary<Vector3Int, int>();
            for (int v = 0; v < verts.Length; v++)
            {
                var key = Vector3Int.RoundToInt(verts[v] * 10000f);
                if (!byPos.TryGetValue(key, out int id)) { id = firstOf.Count; byPos[key] = id; firstOf.Add(v); }
                posId[v] = id;
            }

            // 0 body, 1 limb, 2 undecided: inside a limb's tube but not cloth-coloured (a pale
            // crease or highlight on the trousers, or a pen tip between the legs).
            var state = new byte[firstOf.Count];
            for (int p = 0; p < firstOf.Count; p++)
            {
                int v = firstOf[p];
                var w = weights[v];
                Chain owner = null;
                foreach (var c in chains) if (c.Owns(w.boneIndex0)) { owner = c; break; }
                if (owner == null) state[p] = 0;
                else if (!owner.Tested(w.boneIndex0)) state[p] = 1;
                else if (owner.Distance(verts[v]) > owner.Radius * tube) state[p] = 0;
                else state[p] = IsCloth(tex.GetPixelBilinear(uvs[v].x, uvs[v].y)) ? (byte)1 : (byte)2;
            }

            // An undecided point surrounded by limb joins the limb, so a pale fleck on a trouser
            // leg doesn't pin a stretched triangle to the body.
            var neighbours = new List<int>[firstOf.Count];
            var tris = src.triangles;
            for (int t = 0; t < tris.Length; t += 3)
                for (int e = 0; e < 3; e++)
                {
                    int a = posId[tris[t + e]], b = posId[tris[t + (e + 1) % 3]];
                    (neighbours[a] ??= new List<int>()).Add(b);
                    (neighbours[b] ??= new List<int>()).Add(a);
                }
            for (int pass = 0; pass < 4; pass++)
            {
                bool changed = false;
                for (int p = 0; p < state.Length; p++)
                {
                    if (state[p] != 2 || neighbours[p] == null) continue;
                    int limbN = 0;
                    foreach (int n in neighbours[p]) if (state[n] == 1) limbN++;
                    if (limbN * 3 > neighbours[p].Count * 2) { state[p] = 1; changed = true; }   // two thirds
                }
                if (!changed) break;
            }

            int toBody = 0, kept = 0;
            var outW = new BoneWeight[weights.Length];
            for (int v = 0; v < verts.Length; v++)
            {
                bool limb = state[posId[v]] == 1;
                outW[v] = limb ? weights[firstOf[posId[v]]] : Single(hips);
                if (firstOf[posId[v]] == v) { if (limb) kept++; else toBody++; }
            }

            Object.DestroyImmediate(tex);
            var mesh = Object.Instantiate(src);
            mesh.name = Path.GetFileNameWithoutExtension(fbxPath).Replace("_rigged", "") + "_rigid";
            mesh.boneWeights = outW;
            string outPath = (Path.GetDirectoryName(fbxPath) + "/" + mesh.name + ".asset").Replace('\\', '/');
            var old = AssetDatabase.LoadAssetAtPath<Mesh>(outPath);
            if (old != null) { EditorUtility.CopySerialized(mesh, old); Object.DestroyImmediate(mesh); }
            else AssetDatabase.CreateAsset(mesh, outPath);
            AssetDatabase.SaveAssets();
            var radii = string.Join(" ", chains.ConvertAll(c => c.RadiusBoneName + "=" + c.Radius.ToString("F3")));
            return $"{outPath}: {toBody} positions to the body, {kept} kept on limbs ({radii})";
        }

        // The navy of the sleeves and trousers (about #122242): dark, clearly blue.
        private static bool IsCloth(Color c) => c.b - c.r > 0.08f && c.b > c.g && c.r < 0.25f && c.g < 0.32f && c.b < 0.6f;

        private static BoneWeight Single(int bone) => new BoneWeight { boneIndex0 = bone, weight0 = 1f };

        private static float SegmentDistance(Vector3 p, Vector3 a, Vector3 b)
        {
            Vector3 ab = b - a;
            float t = ab.sqrMagnitude > 1e-8f ? Mathf.Clamp01(Vector3.Dot(p - a, ab) / ab.sqrMagnitude) : 0f;
            return Vector3.Distance(p, a + ab * t);
        }

        private sealed class Chain
        {
            private readonly HashSet<int> _tested = new(), _always = new();
            private readonly Vector3[] _joints;
            public readonly int RadiusBone;
            public readonly string RadiusBoneName;
            public readonly Vector3 RadiusA, RadiusB;
            public float Radius;

            public Chain(Dictionary<string, int> index, string[] tested, string[] always, Vector3[] joints,
                         string radiusBone, Vector3 ra, Vector3 rb)
            {
                foreach (var n in tested) if (index.TryGetValue(n, out int i)) _tested.Add(i);
                foreach (var n in always) if (index.TryGetValue(n, out int i)) _always.Add(i);
                _joints = joints;
                RadiusBoneName = radiusBone;
                RadiusBone = index.TryGetValue(radiusBone, out int r) ? r : -1;
                RadiusA = ra;
                RadiusB = rb;
            }

            public bool Owns(int bone) => _tested.Contains(bone) || _always.Contains(bone);
            public bool Tested(int bone) => _tested.Contains(bone);

            public float Distance(Vector3 p)
            {
                float best = float.MaxValue;
                for (int i = 0; i + 1 < _joints.Length; i++)
                    best = Mathf.Min(best, SegmentDistance(p, _joints[i], _joints[i + 1]));
                return best;
            }
        }
    }
}
#endif
