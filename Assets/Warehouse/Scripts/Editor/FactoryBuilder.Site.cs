// FactoryBuilder.Site.cs
// External site: ground, roads, perimeter fence, gatehouse, parking banks
// (staff / visitor / accessible / EV), and outdoor equipment — waste yard with
// big trash bins, fire hydrants + hose cabinets, sprinkler tank + pump house,
// electrical substation, bike shelter.

using UnityEditor;
using UnityEngine;

namespace Unity.Templates.IndustryFundamentals.EditorTools
{
    public partial class FactoryBuilderWindow
    {
        // =======================================================================
        //  SITE : ground, fence, gatehouse, roads, parking
        // =======================================================================
        private void BuildSite(Transform root)
        {
            var site = Group(root, "00_Site");

            Box(site, "Ground", new Vector3(40f, -0.05f, 30f), new Vector3(160f, 0.1f, 150f),
                Mat("grass", new Color(0.30f, 0.38f, 0.22f)));

            // Concrete apron under and around the building
            Box(site, "Apron_Building", new Vector3(40f, 0.01f, 35f), new Vector3(96f, 0.05f, 76f),
                Mat("concrete", new Color(0.62f, 0.62f, 0.63f), 0f, 0.15f), collider: false);

            // Main entrance road from the south + a ring road around the west side
            Box(site, "Road_Entrance", new Vector3(40f, 0.02f, -30f), new Vector3(10f, 0.04f, 40f),
                Mat("asphalt", new Color(0.18f, 0.18f, 0.19f), 0f, 0.1f), collider: false);
            Box(site, "Road_West_Link", new Vector3(-9f, 0.02f, 20f), new Vector3(8f, 0.04f, 130f),
                Mat("asphalt", new Color(0.18f, 0.18f, 0.19f), 0f, 0.1f), collider: false);
            Box(site, "Road_South_Link", new Vector3(13f, 0.02f, -47f), new Vector3(52f, 0.04f, 8f),
                Mat("asphalt", new Color(0.18f, 0.18f, 0.19f), 0f, 0.1f), collider: false);
            DashedCentreLine(site, new Vector3(40f, 0.04f, -50f), new Vector3(40f, 0.04f, -8f));

            // Rear service yard (truck manoeuvring)
            Box(site, "Service_Yard", new Vector3(40f, 0.015f, 80f), new Vector3(90f, 0.04f, 28f),
                Mat("concrete_yard", new Color(0.55f, 0.55f, 0.56f), 0f, 0.1f), collider: false);

            // Pedestrian path from visitor parking to reception
            Box(site, "Path_Reception", new Vector3(46f, 0.025f, -4f), new Vector3(3f, 0.04f, 8f),
                Mat("paving", new Color(0.7f, 0.68f, 0.64f), 0f, 0.2f), collider: false);

            BuildPerimeterFence(site);
            BuildGatehouse(site);
            BuildParking(site);
        }

        private void BuildPerimeterFence(Transform site)
        {
            var fence = Group(site, "Perimeter_Fence");
            var post = Mat("fence_post", new Color(0.3f, 0.3f, 0.32f), 0.7f, 0.4f);
            var mesh = Mat("fence_mesh", new Color(0.5f, 0.5f, 0.55f, 0.35f), 0.6f, 0.5f, transparent: true);

            float x0 = -14f, x1 = 94f, z0 = -52f, z1 = 96f;
            FenceRun(fence, post, mesh, new Vector3(x0, 0, z0), new Vector3(36f, 0, z0)); // south-left
            FenceRun(fence, post, mesh, new Vector3(44f, 0, z0), new Vector3(x1, 0, z0)); // south-right
            FenceRun(fence, post, mesh, new Vector3(x1, 0, z0), new Vector3(x1, 0, z1)); // east
            FenceRun(fence, post, mesh, new Vector3(x1, 0, z1), new Vector3(x0, 0, z1)); // north
            FenceRun(fence, post, mesh, new Vector3(x0, 0, z1), new Vector3(x0, 0, z0)); // west
        }

        private void FenceRun(Transform parent, Material post, Material mesh, Vector3 a, Vector3 b)
        {
            const float h = 2.4f, spacing = 4f;
            Vector3 d = b - a;
            float len = d.magnitude;
            Vector3 dir = d / len;

            int n = Mathf.Max(1, Mathf.RoundToInt(len / spacing));
            for (int i = 0; i <= n; i++)
            {
                Vector3 p = a + dir * (len * i / n);
                Box(parent, "Post", new Vector3(p.x, h / 2f, p.z), new Vector3(0.12f, h, 0.12f), post, collider: false);
            }
            Vector3 mid = (a + b) * 0.5f;
            var panel = Box(parent, "MeshPanel", new Vector3(mid.x, h / 2f, mid.z),
                new Vector3(0.03f, h - 0.2f, len), mesh, collider: false);
            panel.transform.rotation = Quaternion.LookRotation(dir);
        }

        private void BuildGatehouse(Transform site)
        {
            var g = Group(site, "Gatehouse");
            var wall = Mat("gh_wall", new Color(0.8f, 0.8f, 0.78f));
            var roof = Mat("gh_roof", new Color(0.25f, 0.27f, 0.3f), 0.4f, 0.3f);
            var glass = Mat("glass", new Color(0.5f, 0.7f, 0.85f, 0.35f), 0.1f, 0.9f, transparent: true);

            Vector3 c = new Vector3(48f, 0, -52f);
            Box(g, "Hut", new Vector3(c.x, 1.4f, c.z), new Vector3(4f, 2.8f, 3.5f), wall);
            Box(g, "Hut_Roof", new Vector3(c.x, 2.95f, c.z), new Vector3(4.6f, 0.2f, 4.1f), roof, collider: false);
            Box(g, "Hut_Window", new Vector3(c.x - 2.05f, 1.6f, c.z), new Vector3(0.05f, 1.0f, 2.2f), glass, collider: false);

            Box(g, "Barrier_Pivot", new Vector3(44.5f, 0.6f, -52f), new Vector3(0.3f, 1.2f, 0.3f),
                Mat("barrier_post", new Color(0.9f, 0.85f, 0.1f), 0.3f, 0.4f), collider: false);
            Box(g, "Barrier_Arm", new Vector3(40.2f, 1.1f, -52f), new Vector3(8.5f, 0.12f, 0.12f),
                Mat("barrier_red", new Color(0.85f, 0.1f, 0.1f), 0.2f, 0.4f), collider: false);
        }

        private void BuildParking(Transform site)
        {
            var p = Group(site, "Parking");
            var line = Mat("paint_white", new Color(0.92f, 0.92f, 0.92f), 0f, 0.2f);
            var paintBlue = Mat("paint_blue", new Color(0.15f, 0.35f, 0.8f), 0f, 0.2f);
            var paintGreen = Mat("paint_green", new Color(0.1f, 0.55f, 0.3f), 0f, 0.2f);

            ParkingBank(p, "Staff_Parking_A", new Vector3(2f, 0f, -20f), 10, line);
            ParkingBank(p, "Staff_Parking_B", new Vector3(2f, 0f, -38f), 10, line);
            ParkingBank(p, "Visitor_Parking", new Vector3(54f, 0f, -26f), 8, line);

            // Accessible bays right by the reception path (wider, blue)
            for (int i = 0; i < 3; i++)
            {
                Vector3 o = new Vector3(54f + i * 3.6f, 0f, -8.5f);
                Box(p, "Accessible_Bay", new Vector3(o.x + 1.8f, 0.03f, o.z + 2.5f), new Vector3(3.6f, 0.04f, 5f),
                    paintBlue, collider: false);
                BayLines(p, o, 3.6f, 5f, line);
            }

            // EV bays with charger posts, west of the accessible bays
            var ev = Group(p, "EV_Charging");
            for (int i = 0; i < 4; i++)
            {
                Vector3 o = new Vector3(28f + i * 2.8f, 0f, -8.5f);
                Box(ev, "EV_Bay", new Vector3(o.x + 1.4f, 0.03f, o.z + 2.5f), new Vector3(2.8f, 0.04f, 5f),
                    paintGreen, collider: false);
                BayLines(ev, o, 2.8f, 5f, line);
                Box(ev, "Charger_Post", new Vector3(o.x + 1.4f, 0.7f, o.z + 5.4f), new Vector3(0.35f, 1.4f, 0.25f),
                    Mat("ev_charger", new Color(0.2f, 0.65f, 0.45f), 0.2f, 0.5f));
                Box(ev, "Charger_Screen", new Vector3(o.x + 1.4f, 1.15f, o.z + 5.27f), new Vector3(0.2f, 0.25f, 0.02f),
                    MatEmissive("ev_screen", new Color(0.3f, 0.9f, 0.6f)), collider: false);
            }
        }

        private void ParkingBank(Transform parent, string name, Vector3 origin, int baysPerRow, Material line)
        {
            var bank = Group(parent, name);
            const float bayW = 2.5f, bayD = 5f, aisle = 6f;
            for (int i = 0; i < baysPerRow; i++)
            {
                Vector3 a = origin + new Vector3(i * bayW, 0, 0);
                BayLines(bank, a, bayW, bayD, line);
                Vector3 b = origin + new Vector3(i * bayW, 0, bayD + aisle);
                BayLines(bank, b, bayW, bayD, line);
            }
        }

        private void BayLines(Transform parent, Vector3 origin, float w, float d, Material line)
        {
            Box(parent, "L", new Vector3(origin.x, 0.04f, origin.z + d / 2f), new Vector3(0.1f, 0.02f, d), line, collider: false);
            Box(parent, "R", new Vector3(origin.x + w, 0.04f, origin.z + d / 2f), new Vector3(0.1f, 0.02f, d), line, collider: false);
            Box(parent, "B", new Vector3(origin.x + w / 2f, 0.04f, origin.z), new Vector3(w, 0.02f, 0.1f), line, collider: false);
        }

        private void DashedCentreLine(Transform parent, Vector3 a, Vector3 b)
        {
            var line = Mat("paint_white", new Color(0.92f, 0.92f, 0.92f), 0f, 0.2f);
            Vector3 d = b - a; float len = d.magnitude; Vector3 dir = d / len;
            int n = Mathf.RoundToInt(len / 2f);
            for (int i = 0; i < n; i += 2)
            {
                Vector3 p = a + dir * (len * i / n);
                Box(parent, "Dash", new Vector3(p.x, 0.04f, p.z), new Vector3(0.15f, 0.02f, 1f), line, collider: false);
            }
        }

        // =======================================================================
        //  OUTDOOR EQUIPMENT : waste yard, fire safety, substation, bike shelter
        // =======================================================================
        private void BuildOutdoorEquipment(Transform root)
        {
            var o = Group(root, "09_OutdoorEquipment");
            BuildWasteYard(o);
            BuildFireSafety(o);
            BuildSubstation(o);
            BuildSprinklerTank(o);
            BuildBikeShelter(o);
        }

        // Big trash bins (skips + wheelie dumpsters) in a walled enclosure, NE service yard.
        private void BuildWasteYard(Transform parent)
        {
            var w = Group(parent, "Waste_Yard");
            var wall = Mat("waste_wall", new Color(0.6f, 0.6f, 0.58f), 0f, 0.2f);
            Vector3 c = new Vector3(86f, 0f, 86f);

            // 3-sided enclosure, open to the south for the collection truck
            WallSeg(w, "Enc_N", new Vector3(c.x - 7f, 0, c.z + 4f), new Vector3(c.x + 7f, 0, c.z + 4f), 1.8f, 0.2f, wall);
            WallSeg(w, "Enc_W", new Vector3(c.x - 7f, 0, c.z - 4f), new Vector3(c.x - 7f, 0, c.z + 4f), 1.8f, 0.2f, wall);
            WallSeg(w, "Enc_E", new Vector3(c.x + 7f, 0, c.z - 4f), new Vector3(c.x + 7f, 0, c.z + 4f), 1.8f, 0.2f, wall);

            // Two big open skips (general waste / scrap metal)
            var skipBlue = Mat("skip_blue", new Color(0.1f, 0.3f, 0.6f), 0.3f, 0.35f);
            var skipRust = Mat("skip_rust", new Color(0.5f, 0.28f, 0.15f), 0.3f, 0.3f);
            Skip(w, "Skip_GeneralWaste", new Vector3(c.x - 4f, 0, c.z + 1.5f), skipBlue);
            Skip(w, "Skip_ScrapMetal", new Vector3(c.x + 0.5f, 0, c.z + 1.5f), skipRust);

            // Wheelie dumpsters (recycling: paper / plastic / general)
            Color[] cols = { new Color(0.15f, 0.45f, 0.8f), new Color(0.85f, 0.7f, 0.1f), new Color(0.25f, 0.55f, 0.25f) };
            string[] names = { "Bin_Paper", "Bin_Plastic", "Bin_General" };
            for (int i = 0; i < 3; i++)
            {
                var bin = Group(w, names[i]);
                Vector3 p = new Vector3(c.x + 4f, 0, c.z - 1.5f + i * 1.6f);
                var body = Mat("bin_" + i, cols[i], 0.1f, 0.35f);
                Box(bin, "Body", new Vector3(p.x, 0.75f, p.z), new Vector3(1.4f, 1.3f, 1.2f), body);
                var lid = Box(bin, "Lid", new Vector3(p.x, 1.45f, p.z), new Vector3(1.45f, 0.12f, 1.25f), body, collider: false);
                lid.transform.rotation = Quaternion.Euler(0, 0, 4f);
                for (int k = 0; k < 4; k++)
                    Cyl(bin, "Wheel", new Vector3(p.x - 0.55f + (k % 2) * 1.1f, 0.1f, p.z - 0.45f + (k / 2) * 0.9f),
                        0.1f, 0.08f, Mat("bin_wheel", Color.black, 0.1f, 0.3f), collider: false);
            }
        }

        private void Skip(Transform parent, string name, Vector3 pos, Material mat)
        {
            var s = Group(parent, name);
            // tapered look: floor + 4 tilted sides
            Box(s, "Floor", new Vector3(pos.x, 0.25f, pos.z), new Vector3(3.4f, 0.15f, 1.9f), mat);
            var w1 = Box(s, "Side_W", new Vector3(pos.x - 1.75f, 0.95f, pos.z), new Vector3(0.1f, 1.5f, 2.0f), mat);
            w1.transform.rotation = Quaternion.Euler(0, 0, 12f);
            var w2 = Box(s, "Side_E", new Vector3(pos.x + 1.75f, 0.95f, pos.z), new Vector3(0.1f, 1.5f, 2.0f), mat);
            w2.transform.rotation = Quaternion.Euler(0, 0, -12f);
            Box(s, "Side_N", new Vector3(pos.x, 0.95f, pos.z + 0.95f), new Vector3(3.5f, 1.5f, 0.1f), mat);
            Box(s, "Side_S", new Vector3(pos.x, 0.95f, pos.z - 0.95f), new Vector3(3.5f, 1.5f, 0.1f), mat);
        }

        // Fire hydrants around the site + red hose/extinguisher cabinets on the hall walls.
        private void BuildFireSafety(Transform parent)
        {
            var f = Group(parent, "Fire_Safety");
            var red = Mat("fire_red", new Color(0.8f, 0.08f, 0.08f), 0.2f, 0.5f);
            var sign = MatEmissive("fire_sign", new Color(1f, 0.25f, 0.2f));

            // Hydrants along the road and the service yard
            Vector3[] hydrants = {
                new Vector3(33f, 0, -20f), new Vector3(47f, 0, -38f),
                new Vector3(-4f, 0, 44f),  new Vector3(86f, 0, 64f), new Vector3(10f, 0, 68f) };
            foreach (var p in hydrants)
            {
                var h = Group(f, "Hydrant");
                Cyl(h, "Body", new Vector3(p.x, 0.45f, p.z), 0.16f, 0.9f, red);
                Cyl(h, "Cap", new Vector3(p.x, 0.95f, p.z), 0.1f, 0.12f, red, collider: false);
                var n1 = Cyl(h, "Nozzle_L", new Vector3(p.x - 0.2f, 0.6f, p.z), 0.07f, 0.18f, red, collider: false);
                n1.transform.rotation = Quaternion.Euler(0, 0, 90f);
                var n2 = Cyl(h, "Nozzle_R", new Vector3(p.x + 0.2f, 0.6f, p.z), 0.07f, 0.18f, red, collider: false);
                n2.transform.rotation = Quaternion.Euler(0, 0, 90f);
            }

            // Wall-mounted fire-hose cabinets: outside on the hall, inside next to exits
            (Vector3 pos, float yaw)[] cabinets = {
                (new Vector3(0.35f, 1.3f, 30f), 90f),    // hall west wall, outside face is -X so put inside
                (new Vector3(79.65f, 1.3f, 40f), -90f),  // hall east wall (inside, by ASRS)
                (new Vector3(20f, 1.3f, 61.65f), 180f),  // beside dock shutter A (inside)
                (new Vector3(60f, 1.3f, 61.65f), 180f),  // beside dock shutter B (inside)
                (new Vector3(40f, 1.3f, 12.35f), 0f),    // hall side of the office wall door
            };
            foreach (var cb in cabinets)
            {
                var c = Group(f, "Hose_Cabinet");
                c.position = cb.pos;
                c.rotation = Quaternion.Euler(0, cb.yaw, 0);
                Box(c, "Cabinet", Vector3.zero, new Vector3(0.7f, 0.8f, 0.25f), red);
                Box(c, "Sign", new Vector3(0, 0.55f, 0), new Vector3(0.5f, 0.2f, 0.02f), sign, collider: false);
                Cyl(c, "Hose_Reel", new Vector3(0, 0, 0.14f), 0.25f, 0.1f, Mat("hose", new Color(0.7f, 0.12f, 0.1f), 0f, 0.3f), collider: false)
                    .transform.localRotation = Quaternion.Euler(90f, 0, 0);
                // extinguisher on the ground next to the cabinet
                Cyl(c, "Extinguisher", new Vector3(0.55f, -0.85f, 0.05f), 0.09f, 0.55f, red, collider: false);
            }
        }

        // Fenced electrical substation pad (transformer feeding the 2F switchroom).
        private void BuildSubstation(Transform parent)
        {
            var s = Group(parent, "Substation");
            Vector3 c = new Vector3(-2f, 0f, 70f);
            var grey = Mat("substation", new Color(0.45f, 0.48f, 0.5f), 0.6f, 0.4f);
            var warn = Mat("warn_yellow", new Color(0.95f, 0.8f, 0.1f), 0.1f, 0.3f);

            Box(s, "Pad", new Vector3(c.x, 0.08f, c.z), new Vector3(8f, 0.16f, 6f), Mat("concrete", new Color(0.62f, 0.62f, 0.63f), 0f, 0.15f));
            // transformer: tank + cooling fins + bushings
            Box(s, "Transformer", new Vector3(c.x - 1.2f, 1.1f, c.z), new Vector3(2.6f, 2.0f, 2.2f), grey);
            for (int i = 0; i < 5; i++)
                Box(s, "Fin", new Vector3(c.x - 1.2f, 1.0f, c.z - 1.25f - 0f) + new Vector3(-1.0f + i * 0.5f, 0, 0),
                    new Vector3(0.08f, 1.6f, 0.5f), grey, collider: false);
            for (int i = 0; i < 3; i++)
                Cyl(s, "Bushing", new Vector3(c.x - 2.0f + i * 0.8f, 2.45f, c.z), 0.08f, 0.7f,
                    Mat("ceramic", new Color(0.55f, 0.35f, 0.25f), 0f, 0.5f), collider: false);
            // ring main unit cabinet
            Box(s, "RMU_Cabinet", new Vector3(c.x + 2.2f, 0.9f, c.z + 1f), new Vector3(1.6f, 1.6f, 1.0f), grey);
            Box(s, "Warning_Sign", new Vector3(c.x + 2.2f, 1.2f, c.z + 0.47f), new Vector3(0.5f, 0.35f, 0.02f), warn, collider: false);

            // safety fence around the pad
            var post = Mat("fence_post", new Color(0.3f, 0.3f, 0.32f), 0.7f, 0.4f);
            var mesh = Mat("fence_mesh", new Color(0.5f, 0.5f, 0.55f, 0.35f), 0.6f, 0.5f, transparent: true);
            FenceRun(s, post, mesh, new Vector3(c.x - 4.5f, 0, c.z - 3.5f), new Vector3(c.x + 4.5f, 0, c.z - 3.5f));
            FenceRun(s, post, mesh, new Vector3(c.x + 4.5f, 0, c.z - 3.5f), new Vector3(c.x + 4.5f, 0, c.z + 3.5f));
            FenceRun(s, post, mesh, new Vector3(c.x + 4.5f, 0, c.z + 3.5f), new Vector3(c.x - 4.5f, 0, c.z + 3.5f));
            FenceRun(s, post, mesh, new Vector3(c.x - 4.5f, 0, c.z + 3.5f), new Vector3(c.x - 4.5f, 0, c.z - 1f)); // gate gap
        }

        // Fire-sprinkler water tank + pump house, NW corner.
        private void BuildSprinklerTank(Transform parent)
        {
            var t = Group(parent, "Sprinkler_Tank");
            Vector3 c = new Vector3(2f, 0f, 88f);
            Cyl(t, "Tank", new Vector3(c.x, 3.0f, c.z), 3.2f, 6.0f, Mat("tank_steel", new Color(0.75f, 0.78f, 0.8f), 0.6f, 0.45f));
            Cyl(t, "Tank_Roof", new Vector3(c.x, 6.1f, c.z), 3.3f, 0.2f, Mat("tank_roof", new Color(0.5f, 0.52f, 0.55f), 0.5f, 0.4f), collider: false);
            Box(t, "Pump_House", new Vector3(c.x + 5.5f, 1.25f, c.z), new Vector3(4f, 2.5f, 3.5f), Mat("gh_wall", new Color(0.8f, 0.8f, 0.78f)));
            Box(t, "Pump_House_Roof", new Vector3(c.x + 5.5f, 2.6f, c.z), new Vector3(4.4f, 0.2f, 3.9f), Mat("gh_roof", new Color(0.25f, 0.27f, 0.3f), 0.4f, 0.3f), collider: false);
            var pipe = Mat("fire_red", new Color(0.8f, 0.08f, 0.08f), 0.2f, 0.5f);
            var p = Cyl(t, "Main_Pipe", new Vector3(c.x + 3.4f, 0.5f, c.z), 0.15f, 2.2f, pipe, collider: false);
            p.transform.rotation = Quaternion.Euler(0, 0, 90f);
        }

        // Covered bicycle shelter near the staff parking.
        private void BuildBikeShelter(Transform parent)
        {
            var b = Group(parent, "Bike_Shelter");
            Vector3 c = new Vector3(-2f, 0f, -6f);
            var steel = Mat("steel", new Color(0.35f, 0.37f, 0.4f), 0.85f, 0.5f);
            var roofM = Mat("shelter_roof", new Color(0.4f, 0.55f, 0.65f, 0.5f), 0.2f, 0.6f, transparent: true);

            foreach (float dx in new[] { -3f, 0f, 3f })
            {
                Box(b, "Leg_F", new Vector3(c.x + dx, 1.1f, c.z - 1.2f), new Vector3(0.1f, 2.2f, 0.1f), steel, collider: false);
                Box(b, "Leg_B", new Vector3(c.x + dx, 1.25f, c.z + 1.2f), new Vector3(0.1f, 2.5f, 0.1f), steel, collider: false);
            }
            var roof = Box(b, "Roof", new Vector3(c.x, 2.35f, c.z), new Vector3(7f, 0.06f, 3.2f), roofM, collider: false);
            roof.transform.rotation = Quaternion.Euler(7f, 0, 0);
            for (int i = 0; i < 6; i++)
            {
                var hoop = Cyl(b, "Bike_Stand", new Vector3(c.x - 2.5f + i * 1.0f, 0.4f, c.z), 0.35f, 0.06f, steel, collider: false);
                hoop.transform.rotation = Quaternion.Euler(0, 0, 90f);
            }
        }
    }
}
