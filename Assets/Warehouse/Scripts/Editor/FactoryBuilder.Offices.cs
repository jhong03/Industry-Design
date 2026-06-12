// FactoryBuilder.Offices.cs
// Office wing fronting the site (Z 0..12):
//   * GROUND FLOOR  : reception + production office, toilets, stair core.
//   * 2ND FLOOR     : control/meeting room with a monitoring wall (BMS / CCTV /
//                     dashboards), IT department + server racks, pantry,
//                     toilets, door to the logistics deck and to the terrace.
//   * 3RD FLOOR     : Finance department, manager office, meeting room, toilets.
//   * TERRACE       : the single-storey east roof (X 56..80) carries the solar
//                     array + power boxes (switchgear / inverters).
// The 3-storey part spans X 0..56; X 56..80 is single-storey.

using UnityEngine;

namespace Unity.Templates.IndustryFundamentals.EditorTools
{
    public partial class FactoryBuilderWindow
    {
        private void BuildOfficeWing(Transform root)
        {
            var off = Group(root, "10_Offices");
            var slab = Mat("office_slab", new Color(0.7f, 0.7f, 0.72f), 0f, 0.2f);
            var wall = Mat("office_wall", new Color(0.86f, 0.86f, 0.84f));
            var part = Mat("partition", new Color(0.78f, 0.80f, 0.82f));
            var glass = Mat("glass", new Color(0.5f, 0.7f, 0.85f, 0.32f), 0.1f, 0.9f, transparent: true);
            var roof = Mat("office_roof", new Color(0.3f, 0.32f, 0.35f), 0.3f, 0.3f);
            var clad = Mat("hall_clad", new Color(0.72f, 0.74f, 0.77f), 0.5f, 0.35f);

            // Stairwell opening shared by the 2F and 3F slabs (west core)
            const float swX0 = 1f, swX1 = 8f, swZ0 = 1f, swZ1 = 6f;

            // ---- Slabs --------------------------------------------------------
            Box(off, "Ground_Slab", new Vector3(40f, -0.05f, 6f), new Vector3(80f, 0.1f, 12f), slab);
            SlabWithHole(off, "Second_Slab", OfficeMinX, OfficeMaxX, OfficeMinZ, OfficeMaxZ,
                StoreyH, 0.2f, swX0, swX1, swZ0, swZ1, slab);          // X 56..80 of this slab = terrace floor
            SlabWithHole(off, "Third_Slab", OfficeMinX, OfficeTallMaxX, OfficeMinZ, OfficeMaxZ,
                StoreyH * 2f, 0.2f, swX0, swX1, swZ0, swZ1, slab);
            Box(off, "Roof", new Vector3(OfficeTallMaxX / 2f, StoreyH * 3f, 6f), new Vector3(OfficeTallMaxX + 0.4f, 0.25f, 12.4f), roof);

            // ---- Exterior shell ----------------------------------------------
            // Ground floor (full width X 0..80)
            var gf = Group(off, "Shell_GF");
            WallWithDoor(gf, "Wall_N", new Vector3(0f, 0f, 12f), new Vector3(80f, 0f, 12f), StoreyH, 0.25f, wall, doorAt: 40f, doorWidth: 2.4f);
            WallSeg(gf, "Wall_W", new Vector3(0f, 0f, 0f), new Vector3(0f, 0f, 12f), StoreyH, 0.25f, wall);
            WallSeg(gf, "Wall_E", new Vector3(80f, 0f, 0f), new Vector3(80f, 0f, 12f), StoreyH, 0.25f, wall);
            WallSeg(gf, "Facade_Glass_L", new Vector3(0f, 0f, 0f), new Vector3(36f, 0f, 0f), StoreyH, 0.1f, glass);
            WallSeg(gf, "Facade_Glass_R", new Vector3(44f, 0f, 0f), new Vector3(80f, 0f, 0f), StoreyH, 0.1f, glass);
            // entrance canopy over the gap
            Box(gf, "Canopy", new Vector3(40f, 3.1f, -1.2f), new Vector3(10f, 0.15f, 2.6f), roof, collider: false);

            // 2nd floor (tall part X 0..56). Door at x=44 in the rear wall leads onto
            // the logistics deck; door in the x=56 gable leads onto the terrace.
            var f2 = Group(off, "Shell_2F");
            WallWithDoor(f2, "Wall_N", new Vector3(0f, StoreyH, 12f), new Vector3(56f, StoreyH, 12f), StoreyH, 0.25f, wall, doorAt: 44f, doorWidth: 2.0f);
            WallSeg(f2, "Wall_W", new Vector3(0f, StoreyH, 0f), new Vector3(0f, StoreyH, 12f), StoreyH, 0.25f, wall);
            WallWithDoor(f2, "Wall_E_Gable", new Vector3(56f, StoreyH, 0f), new Vector3(56f, StoreyH, 12f), StoreyH, 0.25f, wall, doorAt: 2.5f, doorWidth: 1.4f);
            WallSeg(f2, "Facade_Glass", new Vector3(0f, StoreyH, 0f), new Vector3(56f, StoreyH, 0f), StoreyH, 0.1f, glass);

            // 3rd floor (tall part X 0..56)
            var f3 = Group(off, "Shell_3F");
            WallSeg(f3, "Wall_N", new Vector3(0f, StoreyH * 2f, 12f), new Vector3(56f, StoreyH * 2f, 12f), StoreyH, 0.25f, wall);
            WallSeg(f3, "Wall_W", new Vector3(0f, StoreyH * 2f, 0f), new Vector3(0f, StoreyH * 2f, 12f), StoreyH, 0.25f, wall);
            WallSeg(f3, "Wall_E_Gable", new Vector3(56f, StoreyH * 2f, 0f), new Vector3(56f, StoreyH * 2f, 12f), StoreyH, 0.25f, wall);
            WallSeg(f3, "Facade_Glass", new Vector3(0f, StoreyH * 2f, 0f), new Vector3(56f, StoreyH * 2f, 0f), StoreyH, 0.1f, glass);

            // High-bay cladding above the terrace: the hall's south face for X 56..80
            // continues from terrace level up to the hall eaves (backs the terrace).
            WallPiece(off, "HighBay_Clad_S", new Vector3(56f, 0f, 12f), new Vector3(80f, 0f, 12f), StoreyH, HallH, 0.25f, clad);

            BuildStairCore(off, swX0, swX1, swZ0, swZ1);
            BuildGroundFloorLayout(off, part, glass);
            BuildSecondFloorLayout(off, part, glass);
            BuildThirdFloorLayout(off, part, glass);
        }

        // Dog-leg stair core GF -> 2F -> 3F inside the west stairwell opening.
        private void BuildStairCore(Transform off, float x0, float x1, float z0, float z1)
        {
            var s = Group(off, "Stair_Core");
            var stepMat = Mat("stair", new Color(0.55f, 0.55f, 0.58f), 0.2f, 0.3f);
            var slab = Mat("office_slab", new Color(0.7f, 0.7f, 0.72f), 0f, 0.2f);
            float rl2 = StoreyH + 0.1f, rl3 = StoreyH * 2f + 0.1f;

            // GF -> 2F : flight runs east at z = 2.2, then a landing leads north/east
            StairFlight(s, "Flight_GF_2F", new Vector3(1.3f, 0f, 2.2f), Vector3.right, 1.5f, rl2, 13, stepMat);
            Box(s, "Landing_2F", new Vector3(6.6f, StoreyH, 2.2f), new Vector3(3.4f, 0.2f, 1.6f), slab);

            // 2F -> 3F : flight runs east at z = 4.4
            StairFlight(s, "Flight_2F_3F", new Vector3(1.3f, rl2, 4.4f), Vector3.right, 1.5f, StoreyH, 13, stepMat);
            Box(s, "Landing_3F", new Vector3(6.6f, StoreyH * 2f, 4.4f), new Vector3(3.4f, 0.2f, 1.6f), slab);
            // small connector so you can walk from the 2F landing to the 2F->3F flight
            Box(s, "Landing_2F_Link", new Vector3(1.9f, StoreyH, 3.3f), new Vector3(1.6f, 0.2f, 3.8f), slab);

            // guardrails around the openings at 2F and 3F
            foreach (float y in new[] { rl2, rl3 })
            {
                Guardrail(s, "Rail_E_y" + y, new Vector3(x1, y, z0), new Vector3(x1, y, z1));
                Guardrail(s, "Rail_N_y" + y, new Vector3(x0, y, z1), new Vector3(x1, y, z1));
                Guardrail(s, "Rail_S_y" + y, new Vector3(x0, y, z0), new Vector3(x1, y, z0));
            }
        }

        // ---- GROUND FLOOR : reception + production office + toilets ------------
        private void BuildGroundFloorLayout(Transform off, Material part, Material glass)
        {
            var g = Group(off, "GF_Layout");
            var wood = Mat("desk_wood", new Color(0.45f, 0.32f, 0.2f), 0f, 0.4f);

            // Reception (entrance bay X 34..56): desk, sofas, planters
            Box(g, "Reception_Desk", new Vector3(47f, 0.55f, 4.5f), new Vector3(4.5f, 1.1f, 1.2f), wood);
            Furniture(g, "Sofa_A", new Vector3(52f, 0.3f, 1.8f), new Vector3(2.6f, 0.6f, 1f), Mat("sofa", new Color(0.2f, 0.3f, 0.45f), 0f, 0.3f));
            Furniture(g, "Sofa_B", new Vector3(34.5f, 0.3f, 1.8f), new Vector3(2.6f, 0.6f, 1f), Mat("sofa", new Color(0.2f, 0.3f, 0.45f), 0f, 0.3f));
            foreach (float px in new[] { 36f, 50.5f })
            {
                Cyl(g, "Planter", new Vector3(px, 0.3f, 4.8f), 0.35f, 0.6f, Mat("planter", new Color(0.35f, 0.35f, 0.37f), 0f, 0.3f), collider: false);
                Cyl(g, "Plant", new Vector3(px, 1.1f, 4.8f), 0.45f, 1.0f, Mat("plant", new Color(0.2f, 0.45f, 0.2f), 0f, 0.2f), collider: false);
            }

            // Production office (west, X 0..20): open plan behind a glazed partition
            WallWithDoor(g, "Part_West", new Vector3(20f, 0f, 0f), new Vector3(20f, 0f, 12f), 2.7f, 0.1f, part, doorAt: 3f);
            DeskCluster(g, "Production_Office", new Vector3(11f, 0f, 4f), 3, 3);
            // supervisor cabin in the corner
            WallSeg(g, "Cabin_S", new Vector3(0f, 0f, 8.5f), new Vector3(5f, 0f, 8.5f), 2.7f, 0.1f, glass);
            // (cabin opens east; desk inside)
            Box(g, "Cabin_Desk", new Vector3(2.5f, 0.74f, 10.5f), new Vector3(1.6f, 0.06f, 0.8f), wood, collider: false);

            // East service zone (X 56..80): toilets + cleaning store, door at the partition
            WallWithDoor(g, "Part_East", new Vector3(56f, 0f, 0f), new Vector3(56f, 0f, 12f), 2.7f, 0.1f, part, doorAt: 3f);
            CompactToilets(g, new Vector3(60f, 0f, 6.5f));
            Box(g, "Cleaning_Store", new Vector3(77.5f, 1.0f, 10f), new Vector3(3f, 2f, 3f),
                Mat("partition", new Color(0.78f, 0.80f, 0.82f)));
        }

        // ---- 2ND FLOOR : control room + IT + pantry + toilets -------------------
        private void BuildSecondFloorLayout(Transform off, Material part, Material glass)
        {
            var g = Group(off, "F2_Layout");
            float y = StoreyH + 0.1f;   // walking surface

            // === Control / meeting room (X 10..26, Z 5..12) with the monitor wall
            var ctrl = Group(g, "Control_Room");
            WallSeg(ctrl, "W_W", new Vector3(10f, y, 5f), new Vector3(10f, y, 12f), 2.7f, 0.1f, part);
            WallSeg(ctrl, "W_E", new Vector3(26f, y, 5f), new Vector3(26f, y, 12f), 2.7f, 0.1f, part);
            WallWithDoor(ctrl, "W_Front", new Vector3(10f, y, 5f), new Vector3(26f, y, 5f), 2.7f, 0.1f, glass, doorAt: 8f);

            // Video wall on the room's north wall: BMS / CCTV / dashboards
            Color bms = new Color(0.15f, 0.8f, 0.5f);     // green plant schematics
            Color cctv = new Color(0.45f, 0.55f, 0.65f);  // grey camera tiles
            Color dash = new Color(0.2f, 0.55f, 0.95f);   // blue KPI dashboards
            Color alarm = new Color(0.95f, 0.35f, 0.15f); // amber/red alerts
            // 3 x 2 main video wall
            for (int cx2 = 0; cx2 < 3; cx2++)
                for (int cy = 0; cy < 2; cy++)
                {
                    Color c = (cx2 == 0) ? bms : (cx2 == 1 ? cctv : dash);
                    Screen(ctrl, $"VideoWall_{cx2}_{cy}", new Vector3(14.6f + cx2 * 2.35f, y + 1.15f + cy * 1.35f, 11.8f),
                        2.25f, 1.25f, Vector3.back, c);
                }
            // side screens + TVs on the east and west walls
            Screen(ctrl, "TV_W_1", new Vector3(10.2f, y + 1.7f, 7.2f), 1.6f, 0.95f, Vector3.right, dash);
            Screen(ctrl, "TV_W_2", new Vector3(10.2f, y + 1.7f, 9.4f), 1.6f, 0.95f, Vector3.right, alarm);
            Screen(ctrl, "TV_E_1", new Vector3(25.8f, y + 1.7f, 7.2f), 1.6f, 0.95f, Vector3.left, cctv);
            Screen(ctrl, "TV_E_2", new Vector3(25.8f, y + 1.7f, 9.4f), 1.6f, 0.95f, Vector3.left, bms);

            // operator console rows facing the wall + central meeting table
            var deskM = Mat("console", new Color(0.2f, 0.22f, 0.25f), 0.2f, 0.4f);
            for (int r = 0; r < 2; r++)
            {
                Box(ctrl, "Console_Row", new Vector3(18f, y + 0.74f, 9.6f - r * 1.7f), new Vector3(7f, 0.08f, 0.8f), deskM, collider: false);
                for (int k = 0; k < 4; k++)
                {
                    Box(ctrl, "Op_Screen", new Vector3(15.4f + k * 1.7f, y + 1.05f, 9.85f - r * 1.7f), new Vector3(0.6f, 0.35f, 0.04f),
                        Mat("monitor", new Color(0.06f, 0.06f, 0.08f), 0.2f, 0.5f), collider: false);
                    Box(ctrl, "Op_Chair", new Vector3(15.4f + k * 1.7f, y + 0.45f, 9.1f - r * 1.7f), new Vector3(0.5f, 0.9f, 0.5f),
                        Mat("chair", new Color(0.12f, 0.12f, 0.14f), 0.1f, 0.3f), collider: false);
                }
            }
            Box(ctrl, "Meeting_Table", new Vector3(18f, y + 0.4f, 6.3f), new Vector3(4.5f, 0.08f, 1.4f),
                Mat("desk_wood", new Color(0.45f, 0.32f, 0.2f), 0f, 0.4f));

            // === IT department (X 28..44, Z 5..12): open plan + server rack row
            var it = Group(g, "IT_Department");
            WallWithDoor(it, "W_E", new Vector3(44f, y, 5f), new Vector3(44f, y, 12f), 2.7f, 0.1f, part, doorAt: 3.2f);
            WallSeg(it, "W_Front", new Vector3(28f, y, 5f), new Vector3(44f, y, 5f), 1.2f, 0.1f, part); // low screen wall
            DeskCluster(it, "IT_Desks", new Vector3(30f, y, 6.5f), 3, 2);
            var rackM = Mat("server_rack", new Color(0.08f, 0.08f, 0.1f), 0.3f, 0.5f);
            for (int i = 0; i < 4; i++)
            {
                Box(it, "Server_Rack", new Vector3(36.5f + i * 1.2f, y + 1.0f, 11.4f), new Vector3(0.8f, 2.0f, 1.0f), rackM);
                Box(it, "Rack_LEDs", new Vector3(36.5f + i * 1.2f, y + 1.2f, 10.85f), new Vector3(0.5f, 1.2f, 0.02f),
                    MatEmissive("rack_led", new Color(0.2f, 0.9f, 0.4f)), collider: false);
            }
            // CRAC unit (server cooling)
            Box(it, "CRAC_Unit", new Vector3(34.8f, y + 1.0f, 11.4f), new Vector3(1.0f, 2.0f, 1.0f),
                Mat("hvac_plant", new Color(0.55f, 0.57f, 0.6f), 0.6f, 0.4f));

            // === Pantry (X 46..56, Z 0..5)
            var pan = Group(g, "Pantry");
            WallWithDoor(pan, "W_N", new Vector3(46f, y, 5f), new Vector3(56f, y, 5f), 2.7f, 0.1f, part, doorAt: 2f);
            WallSeg(pan, "W_W", new Vector3(46f, y, 0f), new Vector3(46f, y, 5f), 2.7f, 0.1f, part);
            var counter = Mat("counter", new Color(0.85f, 0.85f, 0.82f), 0.1f, 0.5f);
            Box(pan, "Counter", new Vector3(54.8f, y + 0.45f, 2.5f), new Vector3(0.7f, 0.9f, 4f), counter);
            Box(pan, "Sink", new Vector3(54.8f, y + 0.92f, 1.6f), new Vector3(0.5f, 0.06f, 0.6f),
                Mat("porcelain", new Color(0.95f, 0.95f, 0.95f), 0.1f, 0.7f), collider: false);
            Box(pan, "Fridge", new Vector3(54.7f, y + 0.95f, 4.4f), new Vector3(0.8f, 1.9f, 0.8f),
                Mat("fridge", new Color(0.8f, 0.82f, 0.85f), 0.6f, 0.6f));
            Box(pan, "Coffee_Machine", new Vector3(54.8f, y + 1.1f, 2.9f), new Vector3(0.4f, 0.4f, 0.45f),
                Mat("agv_dark", new Color(0.12f, 0.12f, 0.14f), 0.3f, 0.4f), collider: false);
            for (int i = 0; i < 2; i++)
            {
                Cyl(pan, "Cafe_Table", new Vector3(48.5f + i * 3f, y + 0.55f, 2.4f), 0.55f, 1.1f, counter);
                foreach (float a in new[] { -0.9f, 0.9f })
                    Box(pan, "Stool", new Vector3(48.5f + i * 3f + a, y + 0.3f, 2.4f), new Vector3(0.4f, 0.6f, 0.4f),
                        Mat("chair", new Color(0.12f, 0.12f, 0.14f), 0.1f, 0.3f), collider: false);
            }

            // === Toilets (X 46..56, Z 7..12)
            CompactToilets(g, new Vector3(47f, y - 0.1f, 7.5f));
        }

        // ---- 3RD FLOOR : Finance + meeting room + toilets ------------------------
        private void BuildThirdFloorLayout(Transform off, Material part, Material glass)
        {
            var g = Group(off, "F3_Layout");
            float y = StoreyH * 2f + 0.1f;

            // Finance open plan (X 10..40)
            DeskCluster(g, "Finance_OpenPlan", new Vector3(13f, y, 6f), 4, 3);
            // filing / archive wall
            var cab = Mat("filing", new Color(0.55f, 0.58f, 0.62f), 0.3f, 0.4f);
            for (int i = 0; i < 6; i++)
                Box(g, "Filing_Cabinet", new Vector3(11f + i * 1.1f, y + 0.7f, 11.5f), new Vector3(0.9f, 1.4f, 0.6f), cab);

            // Finance manager office (X 0..8 beside the stair, Z 6..12)
            WallWithDoor(g, "Mgr_E", new Vector3(8.5f, y, 6.5f), new Vector3(8.5f, y, 12f), 2.7f, 0.1f, part, doorAt: 1.2f);
            WallSeg(g, "Mgr_S", new Vector3(0f, y, 6.5f), new Vector3(8.5f, y, 6.5f), 2.7f, 0.1f, part);
            Box(g, "Mgr_Desk", new Vector3(4f, y + 0.74f, 10f), new Vector3(2.0f, 0.06f, 0.9f),
                Mat("desk_wood", new Color(0.45f, 0.32f, 0.2f), 0f, 0.4f), collider: false);

            // Meeting room (X 42..56, Z 6..12), glazed front + wall TV
            var meet = Group(g, "Meeting_Room");
            WallSeg(meet, "W_W", new Vector3(42f, y, 6f), new Vector3(42f, y, 12f), 2.7f, 0.1f, part);
            WallWithDoor(meet, "W_Front", new Vector3(42f, y, 6f), new Vector3(56f, y, 6f), 2.7f, 0.1f, glass, doorAt: 3f);
            Box(meet, "Boardroom_Table", new Vector3(49f, y + 0.4f, 9f), new Vector3(5.5f, 0.1f, 1.8f),
                Mat("desk_wood", new Color(0.45f, 0.32f, 0.2f), 0f, 0.4f));
            for (int i = 0; i < 5; i++)
                foreach (float dz in new[] { -1.4f, 1.4f })
                    Box(meet, "Chair", new Vector3(46.8f + i * 1.1f, y + 0.45f, 9f + dz), new Vector3(0.5f, 0.9f, 0.5f),
                        Mat("chair", new Color(0.12f, 0.12f, 0.14f), 0.1f, 0.3f), collider: false);
            Screen(meet, "Meeting_TV", new Vector3(55.7f, y + 1.7f, 9f), 1.8f, 1.05f, Vector3.left, new Color(0.2f, 0.55f, 0.95f));

            // Toilets (X 44..56, Z 0..5)
            CompactToilets(g, new Vector3(45f, y - 0.1f, 0.6f));

            // Print / copy corner
            Box(g, "Copier", new Vector3(38f, y + 0.55f, 1.2f), new Vector3(0.9f, 1.1f, 0.7f), cab);
        }

        // Compact male + female toilet pair, each 4.5 x 4.5 m, doors on the south side.
        private void CompactToilets(Transform parent, Vector3 origin)
        {
            var t = Group(parent, "Toilets");
            float y = origin.y;
            var wall = Mat("toilet_wall", new Color(0.82f, 0.85f, 0.86f));
            var cubicle = Mat("cubicle", new Color(0.6f, 0.65f, 0.7f), 0.1f, 0.4f);
            var porcelain = Mat("porcelain", new Color(0.95f, 0.95f, 0.95f), 0.1f, 0.7f);

            string[] names = { "Male_WC", "Female_WC" };
            for (int r = 0; r < 2; r++)
            {
                float x0 = origin.x + r * 4.7f;
                var room = Group(t, names[r]);
                WallWithDoor(room, "W_S", new Vector3(x0, y, origin.z), new Vector3(x0 + 4.5f, y, origin.z), 2.7f, 0.1f, wall, doorAt: 1.1f, doorWidth: 0.9f);
                WallSeg(room, "W_N", new Vector3(x0, y, origin.z + 4.5f), new Vector3(x0 + 4.5f, y, origin.z + 4.5f), 2.7f, 0.1f, wall);
                WallSeg(room, "W_W", new Vector3(x0, y, origin.z), new Vector3(x0, y, origin.z + 4.5f), 2.7f, 0.1f, wall);
                WallSeg(room, "W_E", new Vector3(x0 + 4.5f, y, origin.z), new Vector3(x0 + 4.5f, y, origin.z + 4.5f), 2.7f, 0.1f, wall);

                for (int i = 0; i < 3; i++)
                {
                    Vector3 cub = new Vector3(x0 + 0.8f + i * 1.3f, y, origin.z + 3.7f);
                    Box(room, "Cubicle", new Vector3(cub.x, y + 1.0f, cub.z), new Vector3(1.1f, 2.0f, 1.5f), cubicle);
                    Box(room, "Pan", new Vector3(cub.x, y + 0.25f, cub.z - 0.2f), new Vector3(0.4f, 0.5f, 0.55f), porcelain, collider: false);
                }
                Box(room, "Basins", new Vector3(x0 + 2.25f, y + 0.85f, origin.z + 0.55f), new Vector3(2.8f, 0.12f, 0.5f), porcelain, collider: false);
                Box(room, "Mirror", new Vector3(x0 + 2.25f, y + 1.6f, origin.z + 0.12f), new Vector3(2.4f, 0.7f, 0.03f),
                    Mat("mirror", new Color(0.75f, 0.8f, 0.85f), 0.9f, 0.95f), collider: false);
            }
        }

        // ---- TERRACE : solar array + power boxes on the single-storey roof -------
        private void BuildSolarTerrace(Transform root)
        {
            var t = Group(root, "11_SolarTerrace");
            float y = StoreyH + 0.1f;            // terrace walking surface (top of 2F slab)
            var parapetM = Mat("office_wall", new Color(0.86f, 0.86f, 0.84f));

            // Parapets on the three open edges (the north edge is the high-bay wall)
            WallSeg(t, "Parapet_S", new Vector3(56f, y, 0f), new Vector3(80f, y, 0f), 1.1f, 0.2f, parapetM);
            WallSeg(t, "Parapet_E", new Vector3(80f, y, 0f), new Vector3(80f, y, 12f), 1.1f, 0.2f, parapetM);

            // Solar array: 3 rows x 4 tilted panels on A-frames, facing south
            var cellM = Mat("solar_cell", new Color(0.05f, 0.1f, 0.3f), 0.4f, 0.85f);
            var frameM = Mat("solar_frame", new Color(0.7f, 0.72f, 0.75f), 0.6f, 0.5f);
            for (int row = 0; row < 2; row++)
                for (int col = 0; col < 4; col++)
                {
                    var p = Group(t, $"PV_Panel_{row}_{col}");
                    Vector3 c = new Vector3(59.5f + col * 5.2f, y, 4.5f + row * 3f);
                    var panel = Box(p, "Panel", new Vector3(c.x, c.y + 0.85f, c.z), new Vector3(4.6f, 0.07f, 2.2f), cellM);
                    panel.transform.rotation = Quaternion.Euler(-25f, 0, 0);   // tilt towards the south (-Z)
                    Box(p, "Leg_N", new Vector3(c.x, c.y + 0.65f, c.z + 0.9f), new Vector3(0.08f, 1.3f, 0.08f), frameM, collider: false);
                    Box(p, "Leg_S", new Vector3(c.x, c.y + 0.2f, c.z - 0.9f), new Vector3(0.08f, 0.4f, 0.08f), frameM, collider: false);
                    Box(p, "Rail", new Vector3(c.x, c.y + 0.5f, c.z), new Vector3(4.4f, 0.06f, 0.06f), frameM, collider: false);
                }

            // Power boxes against the high-bay wall: switchgear cabinets, string
            // inverters, meter board, cable tray dropping into the building.
            var pwr = Group(t, "Power_Boxes");
            var cabM = Mat("switchgear", new Color(0.75f, 0.76f, 0.78f), 0.5f, 0.5f);
            var warn = Mat("warn_yellow", new Color(0.95f, 0.8f, 0.1f), 0.1f, 0.3f);
            for (int i = 0; i < 4; i++)
            {
                Box(pwr, "Switchgear_" + (i + 1), new Vector3(58.5f + i * 1.6f, y + 0.95f, 11.3f), new Vector3(1.3f, 1.9f, 0.8f), cabM);
                Box(pwr, "Status_Lamp", new Vector3(58.5f + i * 1.6f, y + 1.75f, 10.86f), new Vector3(0.12f, 0.12f, 0.03f),
                    MatEmissive("lamp_green", new Color(0.2f, 1f, 0.3f)), collider: false);
            }
            for (int i = 0; i < 2; i++)
                Box(pwr, "Inverter_" + (i + 1), new Vector3(66.5f + i * 1.4f, y + 1.2f, 11.55f), new Vector3(1.0f, 1.3f, 0.35f), cabM);
            Box(pwr, "Meter_Board", new Vector3(69.6f, y + 1.2f, 11.55f), new Vector3(0.8f, 1.0f, 0.3f), cabM);
            Box(pwr, "Cable_Tray", new Vector3(64f, y + 2.6f, 11.7f), new Vector3(16f, 0.12f, 0.4f), cabM, collider: false);
            Box(pwr, "Warning_Sign", new Vector3(62f, y + 1.5f, 10.9f), new Vector3(0.45f, 0.3f, 0.02f), warn, collider: false);

            // L-shaped walkway: from the 2F door (x=56, z≈2.5) east along the
            // parapet, then north past the array to the power boxes
            var pavem = Mat("paving", new Color(0.7f, 0.68f, 0.64f), 0f, 0.2f);
            Box(t, "Walkway_E", new Vector3(67.3f, y + 0.015f, 2.5f), new Vector3(22.5f, 0.03f, 1.2f), pavem, collider: false);
            Box(t, "Walkway_N", new Vector3(78.8f, y + 0.015f, 6.6f), new Vector3(1.2f, 0.03f, 9.4f), pavem, collider: false);
        }
    }
}
