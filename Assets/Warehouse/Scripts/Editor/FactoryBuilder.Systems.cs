// FactoryBuilder.Systems.cs
// Building services + security + signage:
//   * HVAC : ground plant room, rooftop AHUs + duct run on the hall roof
//   * CCTV : pole / wall / interior cameras with translucent coverage cones
//   * Labels : 3D text signage for every department / zone

using UnityEngine;

namespace Unity.Templates.IndustryFundamentals.EditorTools
{
    public partial class FactoryBuilderWindow
    {
        // =======================================================================
        //  HVAC
        // =======================================================================
        private void BuildHVAC(Transform root)
        {
            var h = Group(root, "12_HVAC");
            var plant = Mat("hvac_plant", new Color(0.55f, 0.57f, 0.6f), 0.6f, 0.4f);
            var duct = Mat("hvac_duct", new Color(0.75f, 0.76f, 0.78f), 0.7f, 0.5f);

            // Ground-level plant room attached to the west of the hall
            var room = Group(h, "Plant_Room");
            Box(room, "Walls", new Vector3(-5f, 2f, 30f), new Vector3(8f, 4f, 14f),
                Mat("plant_wall", new Color(0.7f, 0.7f, 0.72f)));
            Box(room, "Chiller", new Vector3(-5f, 1.2f, 26f), new Vector3(3f, 2.2f, 3f), plant);
            Box(room, "Boiler", new Vector3(-5f, 1.2f, 34f), new Vector3(2.5f, 2.4f, 2.5f), plant);

            // Rooftop air-handling units on the hall roof
            for (int i = 0; i < 3; i++)
            {
                float x = 18f + i * 22f;
                Box(h, "AHU", new Vector3(x, HallH + 1f, 45f), new Vector3(5f, 2f, 3f), plant, collider: false);
                Cyl(h, "Fan", new Vector3(x - 1.2f, HallH + 2.2f, 45f), 0.6f, 0.4f, duct, collider: false);
                Cyl(h, "Fan", new Vector3(x + 1.2f, HallH + 2.2f, 45f), 0.6f, 0.4f, duct, collider: false);
            }
            Box(h, "Duct_Run", new Vector3(40f, HallH + 0.9f, 50f), new Vector3(70f, 1.2f, 1.2f), duct, collider: false);
            Box(h, "Duct_Drop", new Vector3(18f, HallH - 1f, 50f), new Vector3(1.2f, 4f, 1.2f), duct, collider: false);

            // Small AHU + condensers on the office roof (serves the 3 storeys)
            Box(h, "Office_AHU", new Vector3(20f, StoreyH * 3f + 0.85f, 6f), new Vector3(3.5f, 1.5f, 2.2f), plant, collider: false);
            for (int i = 0; i < 2; i++)
                Box(h, "Condenser", new Vector3(28f + i * 2f, StoreyH * 3f + 0.6f, 6f), new Vector3(1.4f, 1.0f, 0.5f), duct, collider: false);
        }

        // =======================================================================
        //  CCTV
        // =======================================================================
        private void BuildCCTV(Transform root)
        {
            var c = Group(root, "13_CCTV");
            var cams = new (Vector3 pos, Vector3 dir)[]
            {
                (new Vector3(-12f, 6f, -50f), new Vector3(1f, -0.6f, 1f)),    // SW corner pole
                (new Vector3(92f, 6f, -50f),  new Vector3(-1f, -0.6f, 1f)),   // SE corner pole
                (new Vector3(92f, 6f, 94f),   new Vector3(-1f, -0.6f, -1f)),  // NE corner pole (waste yard)
                (new Vector3(-12f, 6f, 94f),  new Vector3(1f, -0.6f, -1f)),   // NW corner pole (tank)
                (new Vector3(40f, 4.5f, -1f), new Vector3(0f, -0.5f, -1f)),   // reception entrance (wall)
                (new Vector3(40f, 9f, 62f),   new Vector3(0f, -0.6f, 1f)),    // dock area (wall)
                (new Vector3(4f, 9f, 28f),    new Vector3(1f, -0.7f, 0f)),    // workcell line (interior)
                (new Vector3(67f, 10f, 47f),  new Vector3(0f, -0.8f, -0.4f)), // ASRS aisles (interior)
                (new Vector3(56f, DeckY + 3f, 23f), new Vector3(0.6f, -0.7f, 0.3f)), // mezzanine deck (interior)
                (new Vector3(78f, StoreyH + 3.2f, 2f), new Vector3(-1f, -0.6f, 0.5f)), // solar terrace
            };
            foreach (var cam in cams) BuildCamera(c, cam.pos, cam.dir);
        }

        private void BuildCamera(Transform parent, Vector3 pos, Vector3 dir)
        {
            var body = Mat("cctv_body", new Color(0.1f, 0.1f, 0.12f), 0.5f, 0.5f);
            var pole = Mat("cctv_pole", new Color(0.4f, 0.4f, 0.42f), 0.7f, 0.4f);
            var cone = Mat("cctv_cone", new Color(0.2f, 0.8f, 1f, 0.12f), 0f, 0.5f, transparent: true);

            var cam = Group(parent, "Camera");
            cam.transform.position = pos;

            if (pos.y > 5.5f && pos.z < -40f || (pos.y > 5.5f && (pos.x < -10f || pos.x > 90f)))
                Box(cam, "Pole", new Vector3(0, -pos.y / 2f, 0), new Vector3(0.18f, pos.y, 0.18f), pole, collider: false);

            Box(cam, "Bracket", Vector3.zero, new Vector3(0.5f, 0.12f, 0.12f), pole, collider: false);
            Box(cam, "Housing", new Vector3(0.35f, -0.05f, 0), new Vector3(0.5f, 0.25f, 0.25f), body, collider: false);

            var coneGO = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            coneGO.name = "Coverage";
            DestroyImmediate(coneGO.GetComponent<Collider>());
            coneGO.GetComponent<MeshRenderer>().sharedMaterial = cone;
            coneGO.transform.SetParent(cam.transform, false);
            float range = 12f;
            coneGO.transform.localScale = new Vector3(5f, range / 2f, 5f);
            coneGO.transform.localPosition = dir.normalized * (range / 2f) + new Vector3(0.35f, -0.05f, 0f);
            coneGO.transform.localRotation = Quaternion.FromToRotation(Vector3.up, dir.normalized);
        }

        // =======================================================================
        //  LABELS
        // =======================================================================
        private void BuildLabels(Transform root)
        {
            var l = Group(root, "14_Labels");
            var col = new Color(0.95f, 0.95f, 0.2f);

            // Ground floor
            Label(l, "RECEPTION", new Vector3(45f, 3.2f, 3f), col);
            Label(l, "PRODUCTION OFFICE", new Vector3(10f, 3.2f, 6f), col);
            Label(l, "TOILETS", new Vector3(64f, 3.0f, 6f), col);
            Label(l, "WORKCELLS / PRODUCTION LINE", new Vector3(15f, 4.2f, 24f), col);
            Label(l, "PALLET RACKING", new Vector3(14f, 5.8f, 46f), col);
            Label(l, "AGV CHARGING", new Vector3(64f, 2.6f, 13.4f), col);
            Label(l, "GOODS HOIST", new Vector3(48f, 2.2f, 27f), col);
            Label(l, "ASRS HIGH-BAY", new Vector3(67f, 10.4f, 47f), col);
            Label(l, "QUALITY CONTROL", new Vector3(8f, 2.4f, 32f), col);

            // 2nd floor
            Label(l, "LOGISTICS DECK — MANIPULATOR AGVs", new Vector3(56f, DeckY + 2.8f, 22f), col);
            Label(l, "CONTROL ROOM (BMS / CCTV / DASHBOARDS)", new Vector3(18f, StoreyH + 3.1f, 5.2f), col);
            Label(l, "IT DEPARTMENT", new Vector3(36f, StoreyH + 3.1f, 5.2f), col);
            Label(l, "PANTRY", new Vector3(51f, StoreyH + 3.0f, 4.8f), col);
            Label(l, "SOLAR TERRACE / SWITCHROOM", new Vector3(68f, StoreyH + 3.4f, 6f), col);

            // 3rd floor
            Label(l, "FINANCE DEPARTMENT", new Vector3(24f, StoreyH * 2f + 3.1f, 6f), col);
            Label(l, "MEETING ROOM", new Vector3(49f, StoreyH * 2f + 3.0f, 5.8f), col);

            // Site
            Label(l, "PRODUCTION HALL", new Vector3(40f, 12.2f, 37f), col);
            Label(l, "LOADING DOCKS", new Vector3(40f, 3f, 66f), col);
            Label(l, "SERVICE YARD", new Vector3(40f, 0.2f, 82f), col, lieFlat: true);
            Label(l, "WASTE YARD", new Vector3(86f, 2.4f, 86f), col);
            Label(l, "SUBSTATION", new Vector3(-2f, 3.0f, 70f), col);
            Label(l, "SPRINKLER TANK", new Vector3(2f, 6.8f, 88f), col);
            Label(l, "HVAC PLANT", new Vector3(-5f, 4.5f, 30f), col);
            Label(l, "STAFF PARKING", new Vector3(14f, 0.2f, -24f), col, lieFlat: true);
            Label(l, "VISITOR PARKING", new Vector3(64f, 0.2f, -18f), col, lieFlat: true);
            Label(l, "EV CHARGING", new Vector3(32f, 0.2f, -10f), col, lieFlat: true);
            Label(l, "GATEHOUSE", new Vector3(48f, 3.4f, -52f), col);
            Label(l, "MAIN ENTRANCE", new Vector3(40f, 0.2f, -40f), col, lieFlat: true);
        }
    }
}
