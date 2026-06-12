// FactoryBuilder.Hall.cs
// Production hall shell + ground-floor systems:
//   * ASRS high-bay  : tall double-deep racks, stacker cranes on floor rails,
//                      two vertical lift towers that feed the 2F deck ports.
//   * Goods hoist    : caged shaft GF -> 2F deck with platform + gates.
//   * Pallet racking : conventional wide-aisle racks served by AGV forklifts.
//   * AGV forklifts  : fleet + charging wall + painted guide loops.
//   * Workcells      : fenced robot cells with conveyors + control panels.
//   * Loading docks  : levellers, bumpers, parked trailers.

using UnityEditor;
using UnityEngine;

namespace Unity.Templates.IndustryFundamentals.EditorTools
{
    public partial class FactoryBuilderWindow
    {
        // =======================================================================
        //  HALL SHELL
        // =======================================================================
        private void BuildProductionHall(Transform root)
        {
            var hall = Group(root, "01_ProductionHall");
            var floor = Mat("hall_floor", new Color(0.5f, 0.52f, 0.55f), 0.1f, 0.25f);
            var clad = Mat("hall_clad", new Color(0.72f, 0.74f, 0.77f), 0.5f, 0.35f);
            var steel = Mat("steel", new Color(0.35f, 0.37f, 0.4f), 0.85f, 0.5f);
            var roof = Mat("hall_roof", new Color(0.3f, 0.31f, 0.33f), 0.5f, 0.3f);
            var shutter = Mat("shutter", new Color(0.55f, 0.4f, 0.2f), 0.6f, 0.4f);

            float w = HallMaxX - HallMinX, dep = HallMaxZ - HallMinZ;
            float cx = (HallMinX + HallMaxX) / 2f, cz = (HallMinZ + HallMaxZ) / 2f;

            Box(hall, "Floor", new Vector3(cx, -0.05f, cz), new Vector3(w, 0.1f, dep), floor);
            Box(hall, "Roof", new Vector3(cx, HallH, cz), new Vector3(w + 0.6f, 0.3f, dep + 0.6f), roof, collider: false);

            // Floor markings: pedestrian walkway (green) along the main spine,
            // AGV traffic lanes are painted by BuildAGVForklifts.
            var green = Mat("paint_walkway", new Color(0.15f, 0.5f, 0.25f), 0f, 0.2f);
            Box(hall, "Walkway_Spine", new Vector3(32.5f, 0.075f, cz), new Vector3(1.6f, 0.02f, dep - 4f), green, collider: false);
            Box(hall, "Walkway_South", new Vector3(cx, 0.075f, 14f), new Vector3(w - 8f, 0.02f, 1.6f), green, collider: false);

            // Cladding walls
            WallSeg(hall, "Clad_W", new Vector3(HallMinX, 0, HallMinZ), new Vector3(HallMinX, 0, HallMaxZ), HallH, 0.2f, clad);
            WallSeg(hall, "Clad_E", new Vector3(HallMaxX, 0, HallMinZ), new Vector3(HallMaxX, 0, HallMaxZ), HallH, 0.2f, clad);
            // North wall with two roller-shutter openings (x 20..28 and 52..60)
            WallSeg(hall, "Clad_N_L", new Vector3(HallMinX, 0, HallMaxZ), new Vector3(20f, 0, HallMaxZ), HallH, 0.2f, clad);
            WallSeg(hall, "Clad_N_M", new Vector3(28f, 0, HallMaxZ), new Vector3(52f, 0, HallMaxZ), HallH, 0.2f, clad);
            WallSeg(hall, "Clad_N_R", new Vector3(60f, 0, HallMaxZ), new Vector3(HallMaxX, 0, HallMaxZ), HallH, 0.2f, clad);
            // headers over the shutters
            WallPiece(hall, "Clad_N_HdrA", new Vector3(20f, 0, HallMaxZ), new Vector3(28f, 0, HallMaxZ), 5f, HallH, 0.2f, clad);
            WallPiece(hall, "Clad_N_HdrB", new Vector3(52f, 0, HallMaxZ), new Vector3(60f, 0, HallMaxZ), 5f, HallH, 0.2f, clad);

            // Steel portal frames every 8 m
            for (float x = HallMinX + 4f; x <= HallMaxX - 4f; x += 8f)
            {
                Box(hall, "Column", new Vector3(x, HallH / 2f, HallMinZ + 0.5f), new Vector3(0.4f, HallH, 0.4f), steel, collider: false);
                Box(hall, "Column", new Vector3(x, HallH / 2f, HallMaxZ - 0.5f), new Vector3(0.4f, HallH, 0.4f), steel, collider: false);
                Box(hall, "Rafter", new Vector3(x, HallH - 0.3f, cz), new Vector3(0.3f, 0.4f, dep - 2f), steel, collider: false);
            }

            // Roller shutter doors (half-open look)
            Box(hall, "Shutter_A", new Vector3(24f, 4.1f, HallMaxZ), new Vector3(7.6f, 1.8f, 0.15f), shutter, collider: false);
            Box(hall, "Shutter_B", new Vector3(56f, 4.1f, HallMaxZ), new Vector3(7.6f, 1.8f, 0.15f), shutter, collider: false);

            // High-level windows on the west wall (daylight band)
            var glass = Mat("glass", new Color(0.5f, 0.7f, 0.85f, 0.32f), 0.1f, 0.9f, transparent: true);
            Box(hall, "Clerestory_W", new Vector3(HallMinX + 0.12f, 8.5f, cz), new Vector3(0.05f, 1.6f, dep - 6f), glass, collider: false);

            MaybePlaceRobots(hall);
        }

        // =======================================================================
        //  ASRS HIGH-BAY  (east end of the hall, X 56..78, Z 36..58)
        //  4 rack lines + 2 crane aisles; lift towers at the deck edge (Z 34)
        //  carry totes up to the 2F output ports.
        // =======================================================================
        private void BuildASRS(Transform root)
        {
            var a = Group(root, "04_ASRS");
            float rackH = 9.5f;
            var upright = Mat("asrs_upright", new Color(0.16f, 0.3f, 0.55f), 0.5f, 0.4f);
            var beam = Mat("asrs_beam", new Color(0.9f, 0.5f, 0.1f), 0.5f, 0.4f);
            var tote = Mat("asrs_tote", new Color(0.35f, 0.5f, 0.65f), 0.1f, 0.3f);
            var crane = Mat("asrs_crane", new Color(0.85f, 0.75f, 0.1f), 0.4f, 0.5f);
            var railM = Mat("asrs_rail", new Color(0.25f, 0.25f, 0.28f), 0.8f, 0.5f);

            // Rack lines at x = 58, 63.5, 70.5, 76 — two aisles at x ≈ 60.75 and 73.25
            float[] rackX = { 58f, 63.5f, 70.5f, 76f };
            float z0 = 36f, z1 = 58f;
            foreach (float x in rackX)
            {
                var line = Group(a, "Rack_Line_x" + x);
                for (float z = z0; z < z1; z += 2.8f)
                    AsrsBay(line, new Vector3(x, 0, z), 2.6f, rackH, upright, beam, tote);
            }

            // Stacker cranes: floor rail + top guide + mast + lifting carriage with forks
            foreach (float ax in new[] { 60.75f, 73.25f })
            {
                var cr = Group(a, "Stacker_Crane_x" + ax);
                var rail = Box(cr, "Floor_Rail", new Vector3(ax, 0.07f, (z0 + z1) / 2f), new Vector3(0.25f, 0.14f, z1 - z0 + 2f), railM, collider: false);
                Box(cr, "Top_Guide", new Vector3(ax, rackH + 0.3f, (z0 + z1) / 2f), new Vector3(0.3f, 0.2f, z1 - z0 + 2f), railM, collider: false);

                float mz = (ax < 65f) ? 44f : 50f;  // park the two cranes at different bays
                Box(cr, "Mast", new Vector3(ax, rackH / 2f + 0.2f, mz), new Vector3(0.5f, rackH, 0.5f), crane);
                Box(cr, "Base_Carriage", new Vector3(ax, 0.45f, mz), new Vector3(1.4f, 0.6f, 2.4f), crane);
                float carrY = (ax < 65f) ? 3.4f : 6.2f;
                Box(cr, "Lift_Carriage", new Vector3(ax, carrY, mz), new Vector3(1.2f, 0.9f, 1.6f), crane, collider: false);
                Box(cr, "Forks", new Vector3(ax + 0.85f, carrY - 0.3f, mz), new Vector3(0.9f, 0.08f, 0.8f), railM, collider: false);
                Box(cr, "Tote_OnForks", new Vector3(ax + 0.85f, carrY - 0.05f, mz), new Vector3(0.6f, 0.4f, 0.6f), tote, collider: false);
            }

            // Two vertical lift towers at the deck edge: they receive from the cranes
            // at GF and present totes at the 2F ports (built by the mezzanine pass).
            foreach (float tx in new[] { 60.75f, 73.25f })
            {
                var tw = Group(a, "Lift_Tower_x" + tx);
                var frame = Mat("lift_frame", new Color(0.3f, 0.32f, 0.36f), 0.6f, 0.4f);
                Vector3 c = new Vector3(tx, 0, 35f);
                // 4 corner posts up to just above deck level + cross bracing
                foreach (var d in new[] { new Vector3(-0.8f, 0, -0.8f), new Vector3(0.8f, 0, -0.8f), new Vector3(-0.8f, 0, 0.8f), new Vector3(0.8f, 0, 0.8f) })
                    Box(tw, "Post", c + d + new Vector3(0, (DeckY + 1.6f) / 2f, 0), new Vector3(0.15f, DeckY + 1.6f, 0.15f), frame, collider: false);
                Box(tw, "Cage", c + new Vector3(0, (DeckY + 1.2f) / 2f, 0), new Vector3(1.5f, DeckY + 1.2f, 1.5f),
                    Mat("lift_mesh", new Color(0.5f, 0.55f, 0.6f, 0.25f), 0.4f, 0.4f, transparent: true), collider: false);
                // platform mid-travel with a tote on it
                Box(tw, "Platform", c + new Vector3(0, 2.0f, 0), new Vector3(1.3f, 0.12f, 1.3f), crane, collider: false);
                Box(tw, "Tote", c + new Vector3(0, 2.3f, 0), new Vector3(0.6f, 0.4f, 0.6f), tote, collider: false);
                // GF infeed conveyor from the crane aisle into the tower
                Box(tw, "Infeed_Conveyor", new Vector3(tx, 0.55f, 37.2f), new Vector3(0.9f, 0.25f, 3f),
                    Mat("conveyor", new Color(0.2f, 0.2f, 0.22f), 0.4f, 0.3f));
            }

            // End-of-aisle safety fencing facing the AGV area (south side)
            var fence = Mat("safety_fence", new Color(0.95f, 0.85f, 0.0f, 0.4f), 0.3f, 0.4f, transparent: true);
            WallSeg(a, "ASRS_Fence_S_L", new Vector3(56f, 0, 36f), new Vector3(59.5f, 0, 36f), 2.2f, 0.05f, fence);
            WallSeg(a, "ASRS_Fence_S_M", new Vector3(62f, 0, 36f), new Vector3(72f, 0, 36f), 2.2f, 0.05f, fence);
            WallSeg(a, "ASRS_Fence_S_R", new Vector3(74.5f, 0, 36f), new Vector3(78f, 0, 36f), 2.2f, 0.05f, fence);
            WallSeg(a, "ASRS_Fence_W", new Vector3(56f, 0, 36f), new Vector3(56f, 0, 58f), 2.2f, 0.05f, fence);
        }

        // One double-sided ASRS bay: 4 uprights + beam levels + totes in the slots.
        private void AsrsBay(Transform parent, Vector3 o, float w, float h, Material upright, Material beam, Material tote)
        {
            const float d = 1.2f;
            Box(parent, "Up", new Vector3(o.x - d / 2f, h / 2f, o.z), new Vector3(0.12f, h, 0.12f), upright, collider: false);
            Box(parent, "Up", new Vector3(o.x + d / 2f, h / 2f, o.z), new Vector3(0.12f, h, 0.12f), upright, collider: false);
            Box(parent, "Up", new Vector3(o.x - d / 2f, h / 2f, o.z + w), new Vector3(0.12f, h, 0.12f), upright, collider: false);
            Box(parent, "Up", new Vector3(o.x + d / 2f, h / 2f, o.z + w), new Vector3(0.12f, h, 0.12f), upright, collider: false);
            for (int lvl = 1; lvl <= 6; lvl++)
            {
                float y = lvl * 1.45f;
                Box(parent, "Beam", new Vector3(o.x - d / 2f, y, o.z + w / 2f), new Vector3(0.08f, 0.12f, w), beam, collider: false);
                Box(parent, "Beam", new Vector3(o.x + d / 2f, y, o.z + w / 2f), new Vector3(0.08f, 0.12f, w), beam, collider: false);
                // pseudo-random occupancy so the bays don't look cloned
                if (((lvl * 7 + Mathf.RoundToInt(o.z * 3f)) % 3) != 0)
                    Box(parent, "Tote", new Vector3(o.x, y + 0.25f, o.z + w / 2f), new Vector3(0.9f, 0.5f, w * 0.6f), tote, collider: false);
            }
        }

        // =======================================================================
        //  GOODS HOIST : caged shaft from GF up to the 2F deck
        // =======================================================================
        private void BuildHoist(Transform root)
        {
            var h = Group(root, "05_Hoist");
            float cx = (HoistMinX + HoistMaxX) / 2f, cz = (HoistMinZ + HoistMaxZ) / 2f;
            float w = HoistMaxX - HoistMinX, d = HoistMaxZ - HoistMinZ;
            var frame = Mat("hoist_frame", new Color(0.2f, 0.45f, 0.3f), 0.5f, 0.4f);
            var mesh = Mat("hoist_mesh", new Color(0.45f, 0.6f, 0.5f, 0.3f), 0.3f, 0.4f, transparent: true);
            var platMat = Mat("hoist_platform", new Color(0.4f, 0.42f, 0.45f), 0.4f, 0.35f);
            var warn = Mat("warn_yellow", new Color(0.95f, 0.8f, 0.1f), 0.1f, 0.3f);

            float topY = DeckY + 2.6f; // mast continues above deck for the gate frame

            // Corner posts
            foreach (var c in new[] { new Vector3(HoistMinX, 0, HoistMinZ), new Vector3(HoistMaxX, 0, HoistMinZ),
                                      new Vector3(HoistMinX, 0, HoistMaxZ), new Vector3(HoistMaxX, 0, HoistMaxZ) })
                Box(h, "Post", new Vector3(c.x, topY / 2f, c.z), new Vector3(0.2f, topY, 0.2f), frame, collider: false);

            // Mesh sides: solid N / E / W, gated openings on the south at GF and on
            // the deck level facing north (deck side).
            Box(h, "Side_N", new Vector3(cx, topY / 2f, HoistMaxZ), new Vector3(w, topY, 0.05f), mesh, collider: true);
            Box(h, "Side_W", new Vector3(HoistMinX, topY / 2f, cz), new Vector3(0.05f, topY, d), mesh, collider: true);
            Box(h, "Side_E", new Vector3(HoistMaxX, topY / 2f, cz), new Vector3(0.05f, topY, d), mesh, collider: true);
            // south face: open at GF (gate), meshed above
            Box(h, "Side_S_Upper", new Vector3(cx, (2.4f + topY) / 2f, HoistMinZ), new Vector3(w, topY - 2.4f, 0.05f), mesh, collider: false);

            // GF gate (half-height, swung open look) + warning chevrons
            var gate = Box(h, "GF_Gate", new Vector3(HoistMinX + 0.5f, 0.9f, HoistMinZ - 0.5f), new Vector3(0.06f, 1.8f, 1.2f), warn, collider: false);
            gate.transform.rotation = Quaternion.Euler(0, -60f, 0);
            Box(h, "Floor_Chevrons", new Vector3(cx, 0.075f, HoistMinZ - 1.0f), new Vector3(w, 0.02f, 1.6f), warn, collider: false);

            // Platform parked at GF with a pallet on it
            Box(h, "Platform", new Vector3(cx, 0.15f, cz), new Vector3(w - 0.5f, 0.2f, d - 0.5f), platMat);
            if (!_useKitProps || !TryPlaceProp("Assets/Warehouse/Prefabs/Warehouse/pallet_boxes_prefab.prefab", h, new Vector3(cx, 0.25f, cz)))
                Box(h, "Pallet_Load", new Vector3(cx, 0.75f, cz), new Vector3(1.2f, 1.0f, 1.2f),
                    Mat("asrs_tote", new Color(0.35f, 0.5f, 0.65f), 0.1f, 0.3f), collider: false);

            // Drive motor on top + control pedestal at GF
            Box(h, "Drive_Motor", new Vector3(cx, topY + 0.3f, HoistMaxZ - 0.3f), new Vector3(1.2f, 0.6f, 0.8f), frame, collider: false);
            Box(h, "Call_Station", new Vector3(HoistMaxX + 0.6f, 1.1f, HoistMinZ), new Vector3(0.3f, 1.3f, 0.3f),
                Mat("control_panel", new Color(0.15f, 0.5f, 0.3f), 0.3f, 0.4f));
        }

        // =======================================================================
        //  CONVENTIONAL PALLET RACKING (west half, Z 36..56) for the AGV forklifts
        // =======================================================================
        private void BuildPalletRacking(Transform root)
        {
            var wh = Group(root, "03_PalletRacking");

            GameObject shelfPrefab = _useKitProps
                ? AssetDatabase.LoadAssetAtPath<GameObject>(
                    "Assets/Warehouse/Prefabs/Warehouse/shelfLarge_GRP_01_prefab.prefab")
                : null;

            // 3 double rows with 3.4 m AGV aisles between (x = 6, 14, 22)
            for (int row = 0; row < 3; row++)
            {
                float x = 6f + row * 8f;
                var aisle = Group(wh, "Rack_Row_" + (row + 1));
                for (int bay = 0; bay < 4; bay++)
                {
                    float z = 37f + bay * 5.2f;
                    if (shelfPrefab != null)
                    {
                        var inst = (GameObject)PrefabUtility.InstantiatePrefab(shelfPrefab, aisle);
                        inst.transform.position = new Vector3(x, 0f, z);
                    }
                    else
                    {
                        ProceduralRack(aisle, new Vector3(x, 0, z));
                    }
                }
            }

            // Floor-marked pallet drop spots ("rack storage spots") along the staging lane
            var spotPaint = Mat("paint_yellow", new Color(0.9f, 0.8f, 0.1f), 0f, 0.2f);
            for (int i = 0; i < 6; i++)
            {
                float x = 6f + i * 4.2f;
                var spot = Group(wh, "Pallet_Spot_" + (i + 1));
                BayLines(spot, new Vector3(x - 0.8f, 0.03f, 30.2f), 1.6f, 1.6f, spotPaint);
                if (i % 2 == 0 && _useKitProps)
                    TryPlaceProp("Assets/Warehouse/Prefabs/Warehouse/pallet_boxes_prefab.prefab", spot, new Vector3(x, 0, 31f));
            }

            // Loose props in the staging area
            if (_useKitProps)
            {
                TryPlaceProp("Assets/Warehouse/Prefabs/Warehouse/pallet_box_pack_prefab.prefab", wh, new Vector3(30f, 0, 40f));
                TryPlaceProp("Assets/Warehouse/Prefabs/Warehouse/barrel_prefab.prefab", wh, new Vector3(30f, 0, 46f));
                TryPlaceProp("Assets/Warehouse/Prefabs/Warehouse/plastic_container_prefab.prefab", wh, new Vector3(30f, 0, 52f));
            }
        }

        private void ProceduralRack(Transform parent, Vector3 origin)
        {
            var upright = Mat("rack_upright", new Color(0.2f, 0.35f, 0.7f), 0.6f, 0.4f);
            var beam = Mat("rack_beam", new Color(0.9f, 0.5f, 0.1f), 0.5f, 0.4f);
            const float h = 5f, w = 2.6f, d = 1.1f;
            Box(parent, "Up", new Vector3(origin.x, h / 2f, origin.z), new Vector3(0.12f, h, 0.12f), upright, collider: false);
            Box(parent, "Up", new Vector3(origin.x + w, h / 2f, origin.z), new Vector3(0.12f, h, 0.12f), upright, collider: false);
            Box(parent, "Up", new Vector3(origin.x, h / 2f, origin.z + d), new Vector3(0.12f, h, 0.12f), upright, collider: false);
            Box(parent, "Up", new Vector3(origin.x + w, h / 2f, origin.z + d), new Vector3(0.12f, h, 0.12f), upright, collider: false);
            for (int lvl = 1; lvl <= 3; lvl++)
            {
                float y = lvl * 1.5f;
                Box(parent, "Beam", new Vector3(origin.x + w / 2f, y, origin.z), new Vector3(w, 0.1f, 0.1f), beam, collider: false);
                Box(parent, "Beam", new Vector3(origin.x + w / 2f, y, origin.z + d), new Vector3(w, 0.1f, 0.1f), beam, collider: false);
            }
        }

        // =======================================================================
        //  AGV FORKLIFTS : fleet + charging wall + painted guide loop
        // =======================================================================
        private void BuildAGVForklifts(Transform root)
        {
            var g = Group(root, "06_AGV_Forklifts");

            // Painted guide loop: racks (west) -> ASRS pick stations (east) -> staging
            var lane = Mat("paint_agv", new Color(0.2f, 0.45f, 0.85f), 0f, 0.2f);
            Box(g, "Lane_EW", new Vector3(40f, 0.06f, 33f), new Vector3(70f, 0.02f, 0.3f), lane, collider: false);
            Box(g, "Lane_EW2", new Vector3(40f, 0.06f, 17f), new Vector3(70f, 0.02f, 0.3f), lane, collider: false);
            Box(g, "Lane_NS_W", new Vector3(5f, 0.06f, 25f), new Vector3(0.3f, 0.02f, 16f), lane, collider: false);
            Box(g, "Lane_NS_E", new Vector3(75f, 0.06f, 25f), new Vector3(0.3f, 0.02f, 16f), lane, collider: false);
            Box(g, "Lane_NS_Mid", new Vector3(40f, 0.06f, 25f), new Vector3(0.3f, 0.02f, 16f), lane, collider: false);

            // Charging wall under the deck on the south hall wall (kit prefab if present)
            var chg = Group(g, "Charging_Bay");
            if (!_useKitProps || !TryPlaceProp("Assets/Warehouse/Prefabs/Warehouse/wall_chargers_GRP_prefab.prefab", chg, new Vector3(66f, 0, 12.6f)))
            {
                for (int i = 0; i < 3; i++)
                    Box(chg, "Charger", new Vector3(62f + i * 2.2f, 0.8f, 12.6f), new Vector3(0.8f, 1.6f, 0.45f),
                        Mat("charger", new Color(0.2f, 0.25f, 0.3f), 0.4f, 0.4f));
            }
            for (int i = 0; i < 3; i++)
                BayLines(chg, new Vector3(61.2f + i * 2.2f, 0.03f, 13.2f), 1.6f, 2.2f,
                    Mat("paint_yellow", new Color(0.9f, 0.8f, 0.1f), 0f, 0.2f));

            // The fleet: 2 docked + 2 out on the loop
            AgvForklift(g, "AGV_Forklift_1", new Vector3(62f, 0, 14.6f), 180f, charging: true);
            AgvForklift(g, "AGV_Forklift_2", new Vector3(64.2f, 0, 14.6f), 180f, charging: true);
            AgvForklift(g, "AGV_Forklift_3", new Vector3(20f, 0, 33f), 90f, charging: false);
            AgvForklift(g, "AGV_Forklift_4", new Vector3(58f, 0, 17f), -90f, charging: false);
        }

        // A compact autonomous pallet truck: body, mast, forks, sensor + status beacon.
        private void AgvForklift(Transform parent, string name, Vector3 pos, float yaw, bool charging)
        {
            var v = Group(parent, name);
            v.position = pos;
            v.rotation = Quaternion.Euler(0, yaw, 0);
            var body = Mat("agv_body", new Color(0.9f, 0.45f, 0.05f), 0.3f, 0.5f);
            var dark = Mat("agv_dark", new Color(0.12f, 0.12f, 0.14f), 0.3f, 0.4f);
            var beacon = MatEmissive(charging ? "agv_beacon_amber" : "agv_beacon_green",
                charging ? new Color(1f, 0.6f, 0.1f) : new Color(0.2f, 1f, 0.3f));

            Box(v, "Chassis", new Vector3(0, 0.35f, -0.3f), new Vector3(0.95f, 0.6f, 1.5f), body);
            Box(v, "Mast", new Vector3(0, 1.5f, 0.55f), new Vector3(0.8f, 2.4f, 0.18f), dark);
            Box(v, "Fork_L", new Vector3(-0.25f, 0.12f, 1.15f), new Vector3(0.16f, 0.06f, 1.1f), dark, collider: false);
            Box(v, "Fork_R", new Vector3(0.25f, 0.12f, 1.15f), new Vector3(0.16f, 0.06f, 1.1f), dark, collider: false);
            Box(v, "Lidar", new Vector3(0, 0.75f, -1.0f), new Vector3(0.25f, 0.18f, 0.2f), dark, collider: false);
            Cyl(v, "Beacon", new Vector3(0, 2.8f, 0.55f), 0.07f, 0.16f, beacon, collider: false);
            foreach (float sx in new[] { -0.42f, 0.42f })
                Cyl(v, "Wheel", new Vector3(sx, 0.18f, -0.7f), 0.18f, 0.12f, dark, collider: false)
                    .transform.localRotation = Quaternion.Euler(0, 0, 90f);
        }

        // =======================================================================
        //  ROBOT WORKCELLS (west, Z 16..26)
        // =======================================================================
        private void BuildWorkcells(Transform root)
        {
            var cells = Group(root, "02_Workcells");
            var steel = Mat("steel", new Color(0.35f, 0.37f, 0.4f), 0.85f, 0.5f);
            var deck = Mat("cell_deck", new Color(0.4f, 0.42f, 0.45f), 0.3f, 0.3f);
            var armBase = Mat("robot_arm", new Color(0.9f, 0.55f, 0.05f), 0.4f, 0.5f);
            var conveyor = Mat("conveyor", new Color(0.2f, 0.2f, 0.22f), 0.4f, 0.3f);
            var fence = Mat("safety_fence", new Color(0.95f, 0.85f, 0.0f, 0.4f), 0.3f, 0.4f, transparent: true);
            var panel = Mat("control_panel", new Color(0.15f, 0.5f, 0.3f), 0.3f, 0.4f);

            // Four cells along the west production line, linked by one conveyor spine
            Box(cells, "Conveyor_Spine", new Vector3(15f, 0.6f, 21f), new Vector3(26f, 0.3f, 1.2f), conveyor);

            for (int i = 0; i < 4; i++)
            {
                float cx = 6f + i * 7f;
                float cz = 24f;
                var cell = Group(cells, "Workcell_" + (i + 1));

                Box(cell, "Deck", new Vector3(cx, 0.15f, cz), new Vector3(5f, 0.2f, 5f), deck);

                Cyl(cell, "Arm_Base", new Vector3(cx, 0.5f, cz), 0.5f, 0.8f, armBase);
                Box(cell, "Arm_Lower", new Vector3(cx, 1.6f, cz), new Vector3(0.4f, 1.6f, 0.4f), armBase, collider: false);
                Box(cell, "Arm_Upper", new Vector3(cx + 0.7f, 2.4f, cz), new Vector3(1.6f, 0.35f, 0.35f), armBase, collider: false);
                Box(cell, "Arm_Head", new Vector3(cx + 1.5f, 2.2f, cz), new Vector3(0.3f, 0.5f, 0.3f), steel, collider: false);

                Box(cell, "Feed_Conveyor", new Vector3(cx, 0.6f, cz - 2.6f), new Vector3(1.2f, 0.3f, 2.6f), conveyor);
                Box(cell, "Control_Panel", new Vector3(cx - 2.0f, 0.9f, cz + 2.0f), new Vector3(0.8f, 1.4f, 0.4f), panel);

                WallSeg(cell, "Fence_W", new Vector3(cx - 2.6f, 0, cz - 2.6f), new Vector3(cx - 2.6f, 0, cz + 2.6f), 2.0f, 0.05f, fence);
                WallSeg(cell, "Fence_E", new Vector3(cx + 2.6f, 0, cz - 2.6f), new Vector3(cx + 2.6f, 0, cz + 2.6f), 2.0f, 0.05f, fence);
                WallSeg(cell, "Fence_N", new Vector3(cx - 2.6f, 0, cz + 2.6f), new Vector3(cx + 2.6f, 0, cz + 2.6f), 2.0f, 0.05f, fence);
            }

            // QC bench at the end of the line
            var qc = Group(cells, "QC_Bay");
            Box(qc, "Bench", new Vector3(8f, 0.9f, 30f), new Vector3(8f, 0.1f, 1.4f),
                Mat("qc_bench", new Color(0.8f, 0.82f, 0.85f), 0.2f, 0.4f));
            for (int i = 0; i < 3; i++)
                Box(qc, "Stool", new Vector3(5.5f + i * 2.5f, 0.5f, 31.2f), new Vector3(0.5f, 1.0f, 0.5f), steel, collider: false);
        }

        // =======================================================================
        //  LOADING DOCKS
        // =======================================================================
        private void BuildDocks(Transform root)
        {
            var d = Group(root, "07_Docks");
            var dockMat = Mat("dock", new Color(0.45f, 0.45f, 0.47f), 0.2f, 0.3f);
            var bumper = Mat("dock_bumper", new Color(0.1f, 0.1f, 0.1f), 0.2f, 0.3f);

            Box(d, "Dock_Apron", new Vector3(40f, 0.6f, 64f), new Vector3(80f, 1.2f, 4f), dockMat);

            foreach (float x in new[] { 24f, 56f })
            {
                Box(d, "Leveller", new Vector3(x, 1.2f, 63.5f), new Vector3(3f, 0.1f, 2f), dockMat, collider: false);
                Box(d, "Bumper_L", new Vector3(x - 1.8f, 0.6f, 62.2f), new Vector3(0.3f, 0.4f, 0.4f), bumper, collider: false);
                Box(d, "Bumper_R", new Vector3(x + 1.8f, 0.6f, 62.2f), new Vector3(0.3f, 0.4f, 0.4f), bumper, collider: false);
            }

            if (_useKitProps && !TryPlaceProp("Assets/Warehouse/Prefabs/Warehouse/truck_trailer_prefab.prefab", d, new Vector3(24f, 0, 74f)))
                Box(d, "Trailer", new Vector3(24f, 2f, 76f), new Vector3(2.6f, 4f, 12f), Mat("trailer", new Color(0.85f, 0.85f, 0.88f), 0.3f, 0.4f));
            if (_useKitProps && !TryPlaceProp("Assets/Warehouse/Prefabs/Warehouse/truck_trailer_prefab.prefab", d, new Vector3(56f, 0, 74f)))
                Box(d, "Trailer", new Vector3(56f, 2f, 76f), new Vector3(2.6f, 4f, 12f), Mat("trailer", new Color(0.85f, 0.85f, 0.88f), 0.3f, 0.4f));
        }

        private void MaybePlaceRobots(Transform hall)
        {
            if (!_useKitProps) return;
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Warehouse/Prefabs/Moto.prefab");
            if (prefab == null) return;
            var g = Group(hall, "Robots");
            for (int i = 0; i < 3; i++)
            {
                var inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab, g);
                inst.transform.position = new Vector3(36f, 0f, 20f + i * 14f);
            }
        }
    }
}
