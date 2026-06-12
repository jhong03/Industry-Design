// FactoryBuilder.cs  (core: window, orchestration, shared helpers)
// -----------------------------------------------------------------------------
// Parametric Editor tool that procedurally constructs a realistic 3-storey
// industrial facility + external site in the current scene:
//
//   GROUND FLOOR : ASRS high-bay (racks + stacker cranes), goods hoist,
//                  conventional pallet racking, AGV forklift fleet + chargers,
//                  robot workcells, ground-floor office (reception + production
//                  office), toilets.
//   2ND FLOOR    : logistics mezzanine deck — 4 manipulator AGVs receiving
//                  totes from the ASRS output ports + the goods hoist landing;
//                  office wing — control/meeting room with a monitoring wall
//                  (BMS / CCTV / dashboards), IT department, pantry, toilets;
//                  outdoor equipment terrace with SOLAR PANELS + POWER BOXES.
//   3RD FLOOR    : Finance department offices, meeting room, toilets.
//   OUTDOORS     : roads, parking (staff/visitor/accessible/EV), gatehouse,
//                  perimeter fence, loading docks, waste yard with big trash
//                  bins, fire hydrants + hose cabinets, sprinkler tank + pump
//                  house, electrical substation, bike shelter, HVAC, CCTV.
//
// Everything is created under one root ("FACTORY_GENERATED") so the whole site
// can be regenerated or cleared with one click.
//   Menu: Industry Design ▸ Factory Builder
//
// The class is split across partial files:
//   FactoryBuilder.cs            — window, orchestration, helpers (this file)
//   FactoryBuilder.Site.cs       — external site + outdoor equipment
//   FactoryBuilder.Hall.cs       — production hall shell, GF systems
//   FactoryBuilder.Mezzanine.cs  — 2nd-floor logistics deck + AGVs
//   FactoryBuilder.Offices.cs    — 3-storey office wing + solar terrace
//   FactoryBuilder.Systems.cs    — HVAC, CCTV, signage labels
// -----------------------------------------------------------------------------

using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Unity.Templates.IndustryFundamentals.EditorTools
{
    public partial class FactoryBuilderWindow : EditorWindow
    {
        // ---- Configuration (exposed in the window) -----------------------------
        private bool _site = true;
        private bool _offices = true;
        private bool _hall = true;
        private bool _asrs = true;
        private bool _hoist = true;
        private bool _racks = true;
        private bool _agv = true;
        private bool _workcells = true;
        private bool _mezzanine = true;
        private bool _terrace = true;
        private bool _docks = true;
        private bool _outdoorKit = true;
        private bool _hvac = true;
        private bool _cctv = true;
        private bool _labels = true;
        private bool _useKitProps = true;
        private bool _clearFirst = true;

        private const string RootName = "FACTORY_GENERATED";
        private const string GenFolder = "Assets/Warehouse/Materials/Generated";

        // ---- Master coordinate plan (metres) ------------------------------------
        // X = east(+), Z = north(+, into the site), Y = up. Building fronts south.
        //
        //  Z 70 ─────────────── service yard / trailers ───────────────
        //  Z 62 ┌──────────────── loading dock apron ─────────────────┐
        //       │  PRODUCTION HALL  (eaves 11 m)                      │
        //       │  workcells / racks (W)      ASRS high-bay (E)       │
        //  Z 34 │  ── 2F logistics deck edge (X 34..78, Z 12..34) ──  │
        //       │  AGV park + hoist under deck                        │
        //  Z 12 ├──────────────── OFFICE WING ────────────────────────┤
        //       │  3 storeys X 0..56   |  1 storey X 56..80           │
        //  Z  0 └──────────(solar terrace on the low roof)────────────┘
        //           ... parking / entrance road to the south ...
        private const float OfficeMinX = 0f, OfficeMaxX = 80f;
        private const float OfficeMinZ = 0f, OfficeMaxZ = 12f;
        private const float OfficeTallMaxX = 56f;   // 3-storey part ends here; X 56..80 is single-storey
        private const float StoreyH = 3.6f;          // floor-to-floor

        private const float HallMinX = 0f, HallMaxX = 80f;
        private const float HallMinZ = 12f, HallMaxZ = 62f;
        private const float HallH = 11f;

        // 2F logistics mezzanine deck inside the hall
        private const float DeckMinX = 34f, DeckMaxX = 78f;
        private const float DeckMinZ = 12f, DeckMaxZ = 34f;
        private const float DeckY = StoreyH;         // walking surface = office 2F level

        // Goods hoist shaft (GF -> deck)
        private const float HoistMinX = 46f, HoistMaxX = 50f;
        private const float HoistMinZ = 28f, HoistMaxZ = 32f;

        private const float DockMinZ = 62f, DockMaxZ = 70f;

        private readonly Dictionary<string, Material> _mats = new();
        private Font _font;

        [MenuItem("Industry Design/Factory Builder")]
        public static void Open()
        {
            var w = GetWindow<FactoryBuilderWindow>("Factory Builder");
            w.minSize = new Vector2(330, 560);
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("Industrial Facility Builder", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "Builds a realistic 3-storey smart factory + site under one root object. " +
                "GF: ASRS / hoist / racks / AGV forklifts / workcells. " +
                "2F: manipulator AGV deck, control room, IT, pantry, solar terrace. " +
                "3F: Finance + meeting room.", MessageType.Info);

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Building", EditorStyles.boldLabel);
            _offices = EditorGUILayout.ToggleLeft("Office wing (3 storeys: GF office, 2F IT/control, 3F Finance)", _offices);
            _hall = EditorGUILayout.ToggleLeft("Production hall shell", _hall);
            _terrace = EditorGUILayout.ToggleLeft("2F solar-panel terrace + power boxes", _terrace);
            _mezzanine = EditorGUILayout.ToggleLeft("2F logistics deck + 4 manipulator AGVs", _mezzanine);

            EditorGUILayout.LabelField("Ground-floor systems", EditorStyles.boldLabel);
            _asrs = EditorGUILayout.ToggleLeft("ASRS high-bay + stacker cranes + lift towers", _asrs);
            _hoist = EditorGUILayout.ToggleLeft("Goods hoist (GF → 2F)", _hoist);
            _racks = EditorGUILayout.ToggleLeft("Conventional pallet racking", _racks);
            _agv = EditorGUILayout.ToggleLeft("AGV forklifts + charging wall + guide paths", _agv);
            _workcells = EditorGUILayout.ToggleLeft("Robot workcells", _workcells);

            EditorGUILayout.LabelField("Site / services", EditorStyles.boldLabel);
            _site = EditorGUILayout.ToggleLeft("Site (roads, fence, gatehouse, parking)", _site);
            _outdoorKit = EditorGUILayout.ToggleLeft("Outdoor equipment (trash bins, fire, substation, bikes)", _outdoorKit);
            _docks = EditorGUILayout.ToggleLeft("Loading docks + trailers", _docks);
            _hvac = EditorGUILayout.ToggleLeft("HVAC (plant room + rooftop units)", _hvac);
            _cctv = EditorGUILayout.ToggleLeft("CCTV cameras + coverage cones", _cctv);
            _labels = EditorGUILayout.ToggleLeft("Department / zone labels", _labels);

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Options", EditorStyles.boldLabel);
            _useKitProps = EditorGUILayout.ToggleLeft("Use kit prefabs (shelves, pallets, trailers, robots)", _useKitProps);
            _clearFirst = EditorGUILayout.ToggleLeft("Clear previous build first", _clearFirst);

            EditorGUILayout.Space();
            using (new EditorGUILayout.HorizontalScope())
            {
                GUI.backgroundColor = new Color(0.6f, 0.9f, 0.6f);
                if (GUILayout.Button("Build Factory", GUILayout.Height(34))) Build();
                GUI.backgroundColor = new Color(0.95f, 0.6f, 0.6f);
                if (GUILayout.Button("Clear", GUILayout.Height(34), GUILayout.Width(90))) ClearExisting();
                GUI.backgroundColor = Color.white;
            }
        }

        // =======================================================================
        //  BUILD ORCHESTRATION
        // =======================================================================
        private void Build()
        {
            _mats.Clear();
            EnsureFolder(GenFolder);
            _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            if (_clearFirst) ClearExisting();

            var root = new GameObject(RootName);
            Undo.RegisterCreatedObjectUndo(root, "Build Factory");

            if (_site) BuildSite(root.transform);
            if (_offices) BuildOfficeWing(root.transform);
            if (_terrace) BuildSolarTerrace(root.transform);
            if (_hall) BuildProductionHall(root.transform);
            if (_asrs) BuildASRS(root.transform);
            if (_hoist) BuildHoist(root.transform);
            if (_racks) BuildPalletRacking(root.transform);
            if (_agv) BuildAGVForklifts(root.transform);
            if (_workcells) BuildWorkcells(root.transform);
            if (_mezzanine) BuildMezzanineDeck(root.transform);
            if (_docks) BuildDocks(root.transform);
            if (_outdoorKit) BuildOutdoorEquipment(root.transform);
            if (_hvac) BuildHVAC(root.transform);
            if (_cctv) BuildCCTV(root.transform);
            if (_labels) BuildLabels(root.transform);

            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            Selection.activeGameObject = root;
            SceneView.FrameLastActiveSceneView();
            Debug.Log("[FactoryBuilder] Build complete. Root: " + RootName);
        }

        private static void ClearExisting()
        {
            var existing = GameObject.Find(RootName);
            while (existing != null)
            {
                DestroyImmediate(existing);
                existing = GameObject.Find(RootName);
            }
        }

        // =======================================================================
        //  PRIMITIVE / MATERIAL HELPERS (shared by all partial files)
        // =======================================================================
        private Transform Group(Transform parent, string name)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            return go.transform;
        }

        private GameObject Box(Transform parent, string name, Vector3 center, Vector3 size, Material mat, bool collider = true)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = center;
            go.transform.localScale = size;
            if (mat) go.GetComponent<MeshRenderer>().sharedMaterial = mat;
            if (!collider) DestroyImmediate(go.GetComponent<Collider>());
            return go;
        }

        private GameObject Cyl(Transform parent, string name, Vector3 center, float radius, float height, Material mat, bool collider = true)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = center;
            go.transform.localScale = new Vector3(radius * 2f, height / 2f, radius * 2f);
            if (mat) go.GetComponent<MeshRenderer>().sharedMaterial = mat;
            if (!collider) DestroyImmediate(go.GetComponent<Collider>());
            return go;
        }

        // A solid wall between two XZ points, standing on the floor at height a.y.
        private GameObject WallSeg(Transform parent, string name, Vector3 a, Vector3 b, float height, float thickness, Material mat, bool collider = true)
        {
            Vector3 d = new Vector3(b.x - a.x, 0, b.z - a.z);
            float len = d.magnitude;
            if (len < 0.001f) len = thickness;
            Vector3 dir = d.sqrMagnitude > 0 ? d.normalized : Vector3.forward;
            Vector3 mid = (a + b) * 0.5f;
            var go = Box(parent, name, new Vector3(mid.x, a.y + height / 2f, mid.z),
                new Vector3(thickness, height, len), mat, collider);
            go.transform.localRotation = Quaternion.LookRotation(dir);
            return go;
        }

        // A vertical wall slice spanning [a..b] horizontally and [yBottom..yTop] vertically.
        private GameObject WallPiece(Transform parent, string name, Vector3 a, Vector3 b, float yBottom, float yTop, float thickness, Material mat, bool collider = true)
        {
            Vector3 d = new Vector3(b.x - a.x, 0, b.z - a.z);
            float len = d.magnitude;
            if (len < 0.001f || yTop - yBottom < 0.001f) return null;
            Vector3 mid = (a + b) * 0.5f;
            var go = Box(parent, name, new Vector3(mid.x, (yBottom + yTop) / 2f, mid.z),
                new Vector3(thickness, yTop - yBottom, len), mat, collider);
            go.transform.localRotation = Quaternion.LookRotation(d.normalized);
            return go;
        }

        // A wall from a to b with a doorway: side panels + a header (lintel) above the opening.
        private void WallWithDoor(Transform parent, string name, Vector3 a, Vector3 b, float height, float thickness, Material mat,
            float doorAt, float doorWidth = 1.6f, float doorHeight = 2.4f)
        {
            Vector3 d = new Vector3(b.x - a.x, 0, b.z - a.z);
            float len = d.magnitude;
            Vector3 dir = d / len;
            float yb = a.y;
            float ds = Mathf.Clamp(doorAt - doorWidth / 2f, 0f, len);
            float de = Mathf.Clamp(doorAt + doorWidth / 2f, 0f, len);
            Vector3 ps = a + dir * ds;
            Vector3 pe = a + dir * de;
            if (ds > 0.01f) WallPiece(parent, name + "_L", a, ps, yb, yb + height, thickness, mat);
            if (de < len - 0.01f) WallPiece(parent, name + "_R", pe, b, yb, yb + height, thickness, mat);
            WallPiece(parent, name + "_Header", ps, pe, yb + doorHeight, yb + height, thickness, mat);
        }

        // A floor slab with a rectangular opening (stairwell / hoist), built from 4 strips.
        private void SlabWithHole(Transform parent, string name, float xMin, float xMax, float zMin, float zMax,
            float y, float thickness, float holeXMin, float holeXMax, float holeZMin, float holeZMax, Material mat)
        {
            if (holeZMin > zMin) Box(parent, name + "_S", new Vector3((xMin + xMax) / 2f, y, (zMin + holeZMin) / 2f), new Vector3(xMax - xMin, thickness, holeZMin - zMin), mat);
            if (zMax > holeZMax) Box(parent, name + "_N", new Vector3((xMin + xMax) / 2f, y, (holeZMax + zMax) / 2f), new Vector3(xMax - xMin, thickness, zMax - holeZMax), mat);
            if (holeXMin > xMin) Box(parent, name + "_W", new Vector3((xMin + holeXMin) / 2f, y, (holeZMin + holeZMax) / 2f), new Vector3(holeXMin - xMin, thickness, holeZMax - holeZMin), mat);
            if (xMax > holeXMax) Box(parent, name + "_E", new Vector3((holeXMax + xMax) / 2f, y, (holeZMin + holeZMax) / 2f), new Vector3(xMax - holeXMax, thickness, holeZMax - holeZMin), mat);
        }

        // A straight stair flight from `origin` (bottom step front, on the floor)
        // rising `totalRise`, running along `dir` (unit XZ). Returns the top position.
        private Vector3 StairFlight(Transform parent, string name, Vector3 origin, Vector3 dir, float width, float totalRise, int steps, Material mat)
        {
            var s = Group(parent, name);
            float run = 0.28f, rise = totalRise / steps;
            dir = new Vector3(dir.x, 0, dir.z).normalized;
            for (int i = 0; i < steps; i++)
            {
                Vector3 p = origin + dir * (run * (i + 0.5f));
                var step = Box(s, "Step", new Vector3(p.x, origin.y + rise * (i + 0.5f), p.z),
                    new Vector3(width, rise, run), mat);
                step.transform.rotation = Quaternion.LookRotation(dir);
                // re-apply scale in the rotated frame (Box sets localScale before rotation)
                step.transform.localScale = new Vector3(width, rise, run);
            }
            // simple handrails
            var rail = Mat("handrail", new Color(0.85f, 0.75f, 0.1f), 0.4f, 0.4f);
            Vector3 side = Vector3.Cross(Vector3.up, dir);
            foreach (float sgn in new[] { -1f, 1f })
            {
                Vector3 ra = origin + side * (sgn * width / 2f) + Vector3.up * 1.0f;
                Vector3 rb = ra + dir * (run * steps) + Vector3.up * totalRise;
                var r = Box(s, "Rail", (ra + rb) / 2f, new Vector3(0.06f, 0.06f, (rb - ra).magnitude), rail, collider: false);
                r.transform.rotation = Quaternion.LookRotation((rb - ra).normalized);
            }
            return origin + dir * (run * steps) + Vector3.up * totalRise;
        }

        // Guardrail (posts + 2 horizontal rails + kickplate) between two XZ points at floor level a.y.
        private void Guardrail(Transform parent, string name, Vector3 a, Vector3 b)
        {
            var g = Group(parent, name);
            var rail = Mat("guardrail", new Color(0.95f, 0.75f, 0.05f), 0.3f, 0.4f);
            Vector3 d = new Vector3(b.x - a.x, 0, b.z - a.z);
            float len = d.magnitude;
            if (len < 0.05f) return;
            Vector3 dir = d / len;
            int n = Mathf.Max(1, Mathf.RoundToInt(len / 1.5f));
            for (int i = 0; i <= n; i++)
            {
                Vector3 p = a + dir * (len * i / n);
                Box(g, "Post", new Vector3(p.x, a.y + 0.55f, p.z), new Vector3(0.06f, 1.1f, 0.06f), rail, collider: false);
            }
            Vector3 mid = (a + b) / 2f;
            foreach (float h in new[] { 0.6f, 1.1f })
            {
                var r = Box(g, "Rail", new Vector3(mid.x, a.y + h, mid.z), new Vector3(0.05f, 0.05f, len), rail, collider: h > 1f);
                r.transform.rotation = Quaternion.LookRotation(dir);
            }
            var kick = Box(g, "Kickplate", new Vector3(mid.x, a.y + 0.07f, mid.z), new Vector3(0.04f, 0.14f, len), rail, collider: false);
            kick.transform.rotation = Quaternion.LookRotation(dir);
        }

        // A wall-mounted flat screen: dark bezel + bright "content" face.
        // `facing` is the outward normal of the screen face (XZ).
        private void Screen(Transform parent, string name, Vector3 center, float w, float h, Vector3 facing, Color content)
        {
            var g = Group(parent, name);
            g.position = center;
            g.rotation = Quaternion.LookRotation(new Vector3(facing.x, 0, facing.z).normalized);
            var bezel = Mat("screen_bezel", new Color(0.05f, 0.05f, 0.06f), 0.2f, 0.6f);
            Box(g, "Bezel", new Vector3(0, 0, -0.025f), new Vector3(w, h, 0.05f), bezel, collider: false);
            Box(g, "Face", new Vector3(0, 0, 0.006f), new Vector3(w - 0.06f, h - 0.06f, 0.012f),
                MatEmissive("screen_" + ColorUtility.ToHtmlStringRGB(content), content), collider: false);
        }

        private void DeskCluster(Transform parent, string name, Vector3 origin, int cols, int rows)
        {
            var g = Group(parent, name);
            var desk = Mat("desk", new Color(0.55f, 0.4f, 0.28f), 0f, 0.4f);
            var chair = Mat("chair", new Color(0.12f, 0.12f, 0.14f), 0.1f, 0.3f);
            var monitor = Mat("monitor", new Color(0.06f, 0.06f, 0.08f), 0.2f, 0.5f);
            for (int r = 0; r < rows; r++)
                for (int cc = 0; cc < cols; cc++)
                {
                    Vector3 p = origin + new Vector3(cc * 2.4f, 0, r * 1.8f);
                    Box(g, "Desk", new Vector3(p.x, origin.y + 0.74f, p.z), new Vector3(1.4f, 0.06f, 0.8f), desk, collider: false);
                    Box(g, "Monitor", new Vector3(p.x, origin.y + 1.0f, p.z - 0.2f), new Vector3(0.55f, 0.35f, 0.04f), monitor, collider: false);
                    Box(g, "Chair", new Vector3(p.x, origin.y + 0.45f, p.z + 0.6f), new Vector3(0.5f, 0.9f, 0.5f), chair, collider: false);
                }
        }

        private void Furniture(Transform parent, string name, Vector3 center, Vector3 size, Material mat)
            => Box(parent, name, center, size, mat, collider: false);

        private void Label(Transform parent, string text, Vector3 pos, Color color, bool lieFlat = false, float size = 0.18f)
        {
            var go = new GameObject("Label_" + text);
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            var tm = go.AddComponent<TextMesh>();
            tm.text = text;
            tm.font = _font;
            tm.fontSize = 48;
            tm.characterSize = size;
            tm.anchor = TextAnchor.MiddleCenter;
            tm.alignment = TextAlignment.Center;
            tm.color = color;
            var mr = go.GetComponent<MeshRenderer>();
            if (_font != null) mr.sharedMaterial = _font.material;
            go.transform.rotation = lieFlat ? Quaternion.Euler(90f, 0f, 0f) : Quaternion.identity;
        }

        private bool TryPlaceProp(string path, Transform parent, Vector3 pos, float yaw = 0f)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null) return false;
            var inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            inst.transform.position = pos;
            inst.transform.rotation = Quaternion.Euler(0, yaw, 0);
            return true;
        }

        // ---- materials ---------------------------------------------------------
        private Material Mat(string key, Color color, float metallic = 0f, float smoothness = 0.3f, bool transparent = false)
        {
            if (_mats.TryGetValue(key, out var cached)) return cached;

            string path = $"{GenFolder}/{key}.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null)
            {
                var shader = Shader.Find("Universal Render Pipeline/Lit");
                if (shader == null) shader = Shader.Find("Standard");
                m = new Material(shader);
                AssetDatabase.CreateAsset(m, path);
            }
            m.SetColor("_BaseColor", color);
            if (m.HasProperty("_Color")) m.SetColor("_Color", color);
            if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", metallic);
            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", smoothness);
            m.DisableKeyword("_EMISSION");
            if (transparent) SetTransparent(m); else SetOpaque(m);
            _mats[key] = m;
            return m;
        }

        // Bright self-lit material for screen faces / indicator lights.
        private Material MatEmissive(string key, Color color)
        {
            var m = Mat(key, color, 0f, 0.6f);
            m.EnableKeyword("_EMISSION");
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            if (m.HasProperty("_EmissionColor")) m.SetColor("_EmissionColor", color * 1.6f);
            return m;
        }

        private static void SetTransparent(Material m)
        {
            m.SetOverrideTag("RenderType", "Transparent");
            if (m.HasProperty("_Surface")) m.SetFloat("_Surface", 1f);
            if (m.HasProperty("_Blend")) m.SetFloat("_Blend", 0f);
            m.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
            m.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
            m.SetInt("_ZWrite", 0);
            m.DisableKeyword("_SURFACE_TYPE_OPAQUE");
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.EnableKeyword("_ALPHAPREMULTIPLY_ON");
            m.renderQueue = (int)RenderQueue.Transparent;
        }

        private static void SetOpaque(Material m)
        {
            if (m.HasProperty("_Surface")) m.SetFloat("_Surface", 0f);
            m.SetInt("_SrcBlend", (int)BlendMode.One);
            m.SetInt("_DstBlend", (int)BlendMode.Zero);
            m.SetInt("_ZWrite", 1);
            m.EnableKeyword("_SURFACE_TYPE_OPAQUE");
            m.DisableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.renderQueue = (int)RenderQueue.Geometry;
        }

        private static void EnsureFolder(string folder)
        {
            if (AssetDatabase.IsValidFolder(folder)) return;
            string parent = Path.GetDirectoryName(folder).Replace("\\", "/");
            string leaf = Path.GetFileName(folder);
            if (!AssetDatabase.IsValidFolder(parent)) EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, leaf);
        }
    }
}
