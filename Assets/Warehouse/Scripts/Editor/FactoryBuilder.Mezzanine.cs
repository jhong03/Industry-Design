// FactoryBuilder.Mezzanine.cs
// 2nd-floor logistics deck inside the production hall (X 34..78, Z 12..34):
//   * steel-framed mezzanine slab on columns, guardrails + kickplates
//   * access stair from the hall floor + door link to the office 2F corridor
//   * two ASRS output ports (outfeed conveyors from the lift towers)
//   * goods-hoist landing with safety gate
//   * 4 manipulator AGVs (mobile base + 6-axis arm proxy) that pick the totes
//   * tote buffer racks + deck charging pads

using UnityEngine;

namespace Unity.Templates.IndustryFundamentals.EditorTools
{
    public partial class FactoryBuilderWindow
    {
        private void BuildMezzanineDeck(Transform root)
        {
            var m = Group(root, "08_MezzanineDeck");
            var slab = Mat("deck_slab", new Color(0.55f, 0.57f, 0.6f), 0.3f, 0.3f);
            var steel = Mat("steel", new Color(0.35f, 0.37f, 0.4f), 0.85f, 0.5f);
            var warn = Mat("warn_yellow", new Color(0.95f, 0.8f, 0.1f), 0.1f, 0.3f);

            // --- Slab. Two pieces: a west strip with the stair opening, and the
            //     main field with the hoist opening. Walking surface = DeckY + 0.1.
            const float stairHoleZ0 = 15f, stairHoleZ1 = 22.4f, slabSplitX = 37.2f;
            Box(m, "Slab_W_S", new Vector3((DeckMinX + slabSplitX) / 2f, DeckY, (DeckMinZ + stairHoleZ0) / 2f),
                new Vector3(slabSplitX - DeckMinX, 0.2f, stairHoleZ0 - DeckMinZ), slab);
            Box(m, "Slab_W_N", new Vector3((DeckMinX + slabSplitX) / 2f, DeckY, (stairHoleZ1 + DeckMaxZ) / 2f),
                new Vector3(slabSplitX - DeckMinX, 0.2f, DeckMaxZ - stairHoleZ1), slab);
            SlabWithHole(m, "Slab_Main", slabSplitX, DeckMaxX, DeckMinZ, DeckMaxZ, DeckY, 0.2f,
                HoistMinX, HoistMaxX, HoistMinZ, HoistMaxZ, slab);

            // --- Support columns + edge beams
            for (float x = 38f; x <= 76f; x += 8f)
                for (float z = 16f; z <= 32f; z += 8f)
                {
                    bool inHoist = x > HoistMinX - 1f && x < HoistMaxX + 1f && z > HoistMinZ - 1f && z < HoistMaxZ + 1f;
                    if (!inHoist)
                        Box(m, "Column", new Vector3(x, DeckY / 2f, z), new Vector3(0.35f, DeckY, 0.35f), steel);
                }
            Box(m, "Edge_Beam_N", new Vector3((DeckMinX + DeckMaxX) / 2f, DeckY - 0.25f, DeckMaxZ), new Vector3(DeckMaxX - DeckMinX, 0.35f, 0.3f), steel, collider: false);
            Box(m, "Edge_Beam_W", new Vector3(DeckMinX, DeckY - 0.25f, (DeckMinZ + DeckMaxZ) / 2f), new Vector3(0.3f, 0.35f, DeckMaxZ - DeckMinZ), steel, collider: false);
            Box(m, "Edge_Beam_E", new Vector3(DeckMaxX, DeckY - 0.25f, (DeckMinZ + DeckMaxZ) / 2f), new Vector3(0.3f, 0.35f, DeckMaxZ - DeckMinZ), steel, collider: false);

            float rl = DeckY + 0.1f; // rail base = walking surface

            // --- Guardrails: north edge with gaps at the two ASRS ports
            Guardrail(m, "Rail_N_1", new Vector3(DeckMinX, rl, DeckMaxZ), new Vector3(59.5f, rl, DeckMaxZ));
            Guardrail(m, "Rail_N_2", new Vector3(62f, rl, DeckMaxZ), new Vector3(72f, rl, DeckMaxZ));
            Guardrail(m, "Rail_N_3", new Vector3(74.5f, rl, DeckMaxZ), new Vector3(DeckMaxX, rl, DeckMaxZ));
            // west edge with a gap at the stair
            Guardrail(m, "Rail_W_1", new Vector3(DeckMinX, rl, DeckMinZ), new Vector3(DeckMinX, rl, stairHoleZ0));
            Guardrail(m, "Rail_W_2", new Vector3(DeckMinX, rl, stairHoleZ1), new Vector3(DeckMinX, rl, DeckMaxZ));
            // east edge (gap between deck and hall east wall)
            Guardrail(m, "Rail_E", new Vector3(DeckMaxX, rl, DeckMinZ), new Vector3(DeckMaxX, rl, DeckMaxZ));
            // stair opening edges (east + south of the hole; the north side is the
            // stair's top landing, which bridges onto the deck)
            Guardrail(m, "Rail_Stair_E", new Vector3(slabSplitX, rl, stairHoleZ0), new Vector3(slabSplitX, rl, stairHoleZ1));
            Guardrail(m, "Rail_Stair_S", new Vector3(DeckMinX, rl, stairHoleZ0), new Vector3(slabSplitX, rl, stairHoleZ0));

            // --- Access stair from the hall floor (rises north inside the opening)
            StairFlight(m, "Deck_Stair", new Vector3(35.6f, 0f, 15.4f), Vector3.forward, 1.6f, DeckY + 0.1f, 22,
                Mat("stair", new Color(0.55f, 0.55f, 0.58f), 0.2f, 0.3f));
            Box(m, "Deck_Stair_Landing", new Vector3(35.6f, DeckY, 22.0f), new Vector3(2.6f, 0.2f, 1.7f), slab);

            // --- Hoist landing: guardrail around the shaft opening, gate on the west side
            Guardrail(m, "Rail_Hoist_S", new Vector3(HoistMinX, rl, HoistMinZ), new Vector3(HoistMaxX, rl, HoistMinZ));
            Guardrail(m, "Rail_Hoist_N", new Vector3(HoistMinX, rl, HoistMaxZ), new Vector3(HoistMaxX, rl, HoistMaxZ));
            Guardrail(m, "Rail_Hoist_E", new Vector3(HoistMaxX, rl, HoistMinZ), new Vector3(HoistMaxX, rl, HoistMaxZ));
            var gate = Box(m, "Hoist_Gate", new Vector3(HoistMinX - 0.1f, rl + 0.6f, HoistMinZ + 1.2f), new Vector3(0.06f, 1.1f, 2.2f), warn, collider: false);
            gate.transform.rotation = Quaternion.Euler(0, 25f, 0);
            Box(m, "Hoist_Chevrons", new Vector3(HoistMinX - 1.0f, rl + 0.015f, (HoistMinZ + HoistMaxZ) / 2f),
                new Vector3(1.6f, 0.02f, HoistMaxZ - HoistMinZ), warn, collider: false);

            // --- ASRS output ports: outfeed conveyor crossing the north edge from
            //     each lift tower onto the deck, with an accumulation table.
            var conveyor = Mat("conveyor", new Color(0.2f, 0.2f, 0.22f), 0.4f, 0.3f);
            var toteMat = Mat("asrs_tote", new Color(0.35f, 0.5f, 0.65f), 0.1f, 0.3f);
            foreach (float px in new[] { 60.75f, 73.25f })
            {
                var port = Group(m, "ASRS_Port_x" + px);
                Box(port, "Outfeed", new Vector3(px, rl + 0.45f, 33.2f), new Vector3(0.9f, 0.3f, 3.6f), conveyor);
                Box(port, "Pick_Table", new Vector3(px, rl + 0.45f, 30.4f), new Vector3(1.6f, 0.3f, 1.6f), conveyor);
                Box(port, "Tote_A", new Vector3(px, rl + 0.85f, 32.2f), new Vector3(0.6f, 0.4f, 0.6f), toteMat, collider: false);
                Box(port, "Tote_B", new Vector3(px, rl + 0.85f, 30.4f), new Vector3(0.6f, 0.4f, 0.6f), toteMat, collider: false);
                Label(port, "ASRS PORT", new Vector3(px, rl + 2.2f, 32f), new Color(0.9f, 0.9f, 0.3f), size: 0.1f);
            }

            // --- Tote buffer rack on the deck (totes wait here for the hoist)
            var rack = Group(m, "Tote_Buffer");
            var upright = Mat("rack_upright", new Color(0.2f, 0.35f, 0.7f), 0.6f, 0.4f);
            for (int i = 0; i < 3; i++)
            {
                float x = 53f + i * 3f;
                Box(rack, "Frame", new Vector3(x, rl + 1.1f, 30.5f), new Vector3(2.6f, 2.2f, 1.0f), upright);
                for (int lvl = 0; lvl < 2; lvl++)
                    for (int k = 0; k < 3; k++)
                        if (((i + lvl + k) % 2) == 0)
                            Box(rack, "Tote", new Vector3(x - 0.85f + k * 0.85f, rl + 0.5f + lvl * 1.0f, 30.5f),
                                new Vector3(0.6f, 0.4f, 0.6f), toteMat, collider: false);
            }

            // --- 4 manipulator AGVs: two serving the ports, one at the hoist,
            //     one parked on its charging pad.
            ManipulatorAgv(m, "Manip_AGV_1", new Vector3(60.75f, rl, 28.5f), 0f, carrying: false);
            ManipulatorAgv(m, "Manip_AGV_2", new Vector3(73.25f, rl, 28.5f), 0f, carrying: true);
            ManipulatorAgv(m, "Manip_AGV_3", new Vector3(51f, rl, 26f), -90f, carrying: true);
            ManipulatorAgv(m, "Manip_AGV_4", new Vector3(42f, rl, 15.5f), 180f, carrying: false);

            // charging pads near the office-wing door
            var padPaint = Mat("paint_agv", new Color(0.2f, 0.45f, 0.85f), 0f, 0.2f);
            for (int i = 0; i < 2; i++)
            {
                Box(m, "Charge_Pad", new Vector3(40f + i * 2.4f, rl + 0.015f, 15.5f), new Vector3(1.8f, 0.02f, 1.8f), padPaint, collider: false);
                Box(m, "Charge_Post", new Vector3(40f + i * 2.4f, rl + 0.5f, 13.4f), new Vector3(0.5f, 1.0f, 0.3f),
                    Mat("charger", new Color(0.2f, 0.25f, 0.3f), 0.4f, 0.4f));
            }

            // painted AGV lane on the deck linking ports -> buffer -> hoist
            Box(m, "Deck_Lane_EW", new Vector3(56f, rl + 0.012f, 28.5f), new Vector3(40f, 0.02f, 0.25f), padPaint, collider: false);
            Box(m, "Deck_Lane_Hoist", new Vector3(45f, rl + 0.012f, 28.5f), new Vector3(0.25f, 0.02f, 0.25f), padPaint, collider: false);
        }

        // A mobile robot: low chassis + slewing 6-axis arm proxy + onboard tote shelf.
        private void ManipulatorAgv(Transform parent, string name, Vector3 pos, float yaw, bool carrying)
        {
            var v = Group(parent, name);
            v.position = pos;
            v.rotation = Quaternion.Euler(0, yaw, 0);
            var body = Mat("magv_body", new Color(0.85f, 0.85f, 0.88f), 0.4f, 0.5f);
            var blue = Mat("magv_blue", new Color(0.15f, 0.4f, 0.75f), 0.3f, 0.5f);
            var dark = Mat("agv_dark", new Color(0.12f, 0.12f, 0.14f), 0.3f, 0.4f);
            var toteMat = Mat("asrs_tote", new Color(0.35f, 0.5f, 0.65f), 0.1f, 0.3f);
            var beacon = MatEmissive("agv_beacon_green", new Color(0.2f, 1f, 0.3f));

            Box(v, "Chassis", new Vector3(0, 0.25f, 0), new Vector3(1.1f, 0.5f, 1.6f), body);
            Box(v, "Skirt", new Vector3(0, 0.08f, 0), new Vector3(1.2f, 0.16f, 1.7f), dark, collider: false);
            // arm: turret + shoulder + elbow + wrist + gripper
            Cyl(v, "Turret", new Vector3(0, 0.62f, -0.35f), 0.28f, 0.25f, blue, collider: false);
            var shoulder = Box(v, "Shoulder", new Vector3(0, 1.1f, -0.35f), new Vector3(0.22f, 0.85f, 0.22f), blue, collider: false);
            shoulder.transform.localRotation = Quaternion.Euler(-20f, 0, 0);
            var elbow = Box(v, "Elbow", new Vector3(0, 1.55f, 0.05f), new Vector3(0.18f, 0.18f, 0.9f), blue, collider: false);
            elbow.transform.localRotation = Quaternion.Euler(15f, 0, 0);
            Box(v, "Wrist", new Vector3(0, 1.42f, 0.5f), new Vector3(0.14f, 0.3f, 0.14f), dark, collider: false);
            Box(v, "Gripper_L", new Vector3(-0.07f, 1.22f, 0.5f), new Vector3(0.04f, 0.18f, 0.1f), dark, collider: false);
            Box(v, "Gripper_R", new Vector3(0.07f, 1.22f, 0.5f), new Vector3(0.04f, 0.18f, 0.1f), dark, collider: false);
            // onboard tote shelf
            Box(v, "Shelf", new Vector3(0, 0.55f, 0.45f), new Vector3(0.9f, 0.06f, 0.7f), dark, collider: false);
            if (carrying)
                Box(v, "Tote", new Vector3(0, 0.8f, 0.45f), new Vector3(0.6f, 0.4f, 0.6f), toteMat, collider: false);
            Cyl(v, "Beacon", new Vector3(0.4f, 0.58f, -0.65f), 0.05f, 0.12f, beacon, collider: false);
            Box(v, "Lidar", new Vector3(0, 0.2f, 0.86f), new Vector3(0.3f, 0.12f, 0.08f), dark, collider: false);
        }
    }
}
