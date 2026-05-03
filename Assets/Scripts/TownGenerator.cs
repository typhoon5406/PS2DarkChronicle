using UnityEngine;

namespace PS2DC
{
    /// <summary>
    /// ダーククロニクル風の最初の街を手続き的に構築する。
    /// 中央広場・噴水・ヨーロッパ風の家屋・街灯・川・木々・外壁。
    /// すべてUnityプリミティブとマテリアルファクトリーで作るためアセット不要。
    /// </summary>
    public class TownGenerator : MonoBehaviour
    {
        [Header("Layout")]
        public int seed = 7;
        public float groundSize = 80f;

        // パレット（ダクロらしい温かい色合い）
        private static readonly Color C_Grass    = new Color(0.36f, 0.50f, 0.28f);
        private static readonly Color C_Path     = new Color(0.62f, 0.55f, 0.42f);
        private static readonly Color C_Stone    = new Color(0.70f, 0.68f, 0.62f);
        private static readonly Color C_StoneDk  = new Color(0.50f, 0.48f, 0.42f);
        private static readonly Color C_Water    = new Color(0.30f, 0.55f, 0.62f);
        private static readonly Color C_Wood     = new Color(0.45f, 0.30f, 0.18f);
        private static readonly Color C_WoodLt   = new Color(0.72f, 0.55f, 0.36f);
        private static readonly Color C_Wall1    = new Color(0.92f, 0.85f, 0.68f);
        private static readonly Color C_Wall2    = new Color(0.88f, 0.78f, 0.60f);
        private static readonly Color C_Wall3    = new Color(0.82f, 0.72f, 0.58f);
        private static readonly Color C_RoofRed  = new Color(0.72f, 0.28f, 0.22f);
        private static readonly Color C_RoofBlu  = new Color(0.30f, 0.42f, 0.62f);
        private static readonly Color C_RoofGrn  = new Color(0.36f, 0.55f, 0.32f);
        private static readonly Color C_RoofOrg  = new Color(0.85f, 0.50f, 0.22f);
        private static readonly Color C_Leaves   = new Color(0.38f, 0.55f, 0.25f);
        private static readonly Color C_Trunk    = new Color(0.32f, 0.20f, 0.12f);
        private static readonly Color C_LampGlow = new Color(1.00f, 0.80f, 0.45f);
        private static readonly Color C_Window   = new Color(0.20f, 0.28f, 0.38f);

        private System.Random _rng;
        private Transform _root;

        private void Start()
        {
            _rng = new System.Random(seed);
            _root = transform;

            BuildGround();
            BuildPlazaAndPaths();
            BuildFountain(Vector3.zero);
            BuildRiver();
            BuildHouses();
            BuildStreetLamps();
            BuildTrees();
            BuildOuterWall();
            BuildSkyDome();
        }

        // ---- 地形 ----
        private void BuildGround()
        {
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            ground.transform.SetParent(_root, false);
            ground.transform.localScale = new Vector3(groundSize / 10f, 1, groundSize / 10f);
            ground.GetComponent<MeshRenderer>().sharedMaterial = MaterialFactory.GetPS2Toon(C_Grass, 0f);
        }

        private void BuildPlazaAndPaths()
        {
            // 中央の石畳広場
            var plaza = GameObject.CreatePrimitive(PrimitiveType.Cube);
            plaza.name = "Plaza";
            plaza.transform.SetParent(_root, false);
            plaza.transform.localPosition = new Vector3(0, 0.02f, 0);
            plaza.transform.localScale = new Vector3(18f, 0.04f, 18f);
            plaza.GetComponent<MeshRenderer>().sharedMaterial = MaterialFactory.GetPS2Toon(C_Stone, 0.10f);

            // 十字路（4方向に伸びる道）
            BuildPath(new Vector3( 0, 0.02f,  22f), new Vector3(4f, 0.04f, 28f));
            BuildPath(new Vector3( 0, 0.02f, -22f), new Vector3(4f, 0.04f, 28f));
            BuildPath(new Vector3( 22f, 0.02f, 0), new Vector3(28f, 0.04f, 4f));
            BuildPath(new Vector3(-22f, 0.02f, 0), new Vector3(28f, 0.04f, 4f));
        }

        private void BuildPath(Vector3 pos, Vector3 scale)
        {
            var p = GameObject.CreatePrimitive(PrimitiveType.Cube);
            p.name = "Path";
            p.transform.SetParent(_root, false);
            p.transform.localPosition = pos;
            p.transform.localScale = scale;
            p.GetComponent<MeshRenderer>().sharedMaterial = MaterialFactory.GetPS2Toon(C_Path, 0.05f);
        }

        // ---- 噴水 ----
        private void BuildFountain(Vector3 center)
        {
            var fountain = new GameObject("Fountain");
            fountain.transform.SetParent(_root, false);
            fountain.transform.localPosition = center;

            // 外周の縁
            var basinOuter = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            basinOuter.name = "BasinOuter";
            basinOuter.transform.SetParent(fountain.transform, false);
            basinOuter.transform.localPosition = new Vector3(0, 0.30f, 0);
            basinOuter.transform.localScale = new Vector3(4.6f, 0.30f, 4.6f);
            basinOuter.GetComponent<MeshRenderer>().sharedMaterial = MaterialFactory.GetPS2Toon(C_Stone, 0.08f);

            // 内側の縁（少し低くする＝水盤）
            var basinInner = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            basinInner.name = "BasinInner";
            basinInner.transform.SetParent(fountain.transform, false);
            basinInner.transform.localPosition = new Vector3(0, 0.42f, 0);
            basinInner.transform.localScale = new Vector3(3.6f, 0.20f, 3.6f);
            basinInner.GetComponent<MeshRenderer>().sharedMaterial = MaterialFactory.GetPS2Toon(C_StoneDk, 0.05f);

            // 水面
            var water = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            water.name = "Water";
            water.transform.SetParent(fountain.transform, false);
            water.transform.localPosition = new Vector3(0, 0.55f, 0);
            water.transform.localScale = new Vector3(3.55f, 0.04f, 3.55f);
            water.GetComponent<MeshRenderer>().sharedMaterial = MaterialFactory.GetPS2Toon(C_Water, 0.20f);
            water.AddComponent<WaterShimmer>();

            // 中央の柱
            var pillar = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pillar.name = "Pillar";
            pillar.transform.SetParent(fountain.transform, false);
            pillar.transform.localPosition = new Vector3(0, 1.20f, 0);
            pillar.transform.localScale = new Vector3(0.45f, 1.20f, 0.45f);
            pillar.GetComponent<MeshRenderer>().sharedMaterial = MaterialFactory.GetPS2Toon(C_Stone, 0.08f);

            // 上の小さな鉢
            var top = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            top.name = "PillarTop";
            top.transform.SetParent(fountain.transform, false);
            top.transform.localPosition = new Vector3(0, 2.45f, 0);
            top.transform.localScale = new Vector3(1.0f, 0.18f, 1.0f);
            top.GetComponent<MeshRenderer>().sharedMaterial = MaterialFactory.GetPS2Toon(C_StoneDk, 0.06f);
        }

        // ---- 川 ----
        private void BuildRiver()
        {
            // 街の北側を東西に流れる細い川
            var river = GameObject.CreatePrimitive(PrimitiveType.Cube);
            river.name = "River";
            river.transform.SetParent(_root, false);
            river.transform.localPosition = new Vector3(0, 0.01f, 32f);
            river.transform.localScale = new Vector3(70f, 0.04f, 4f);
            river.GetComponent<MeshRenderer>().sharedMaterial = MaterialFactory.GetPS2Toon(C_Water, 0.15f);
            river.AddComponent<WaterShimmer>();

            // 石橋
            var bridge = GameObject.CreatePrimitive(PrimitiveType.Cube);
            bridge.name = "Bridge";
            bridge.transform.SetParent(_root, false);
            bridge.transform.localPosition = new Vector3(0, 0.20f, 32f);
            bridge.transform.localScale = new Vector3(5f, 0.40f, 5.5f);
            bridge.GetComponent<MeshRenderer>().sharedMaterial = MaterialFactory.GetPS2Toon(C_Stone, 0.06f);

            // 橋の手すり
            for (int i = -1; i <= 1; i += 2)
            {
                var rail = GameObject.CreatePrimitive(PrimitiveType.Cube);
                rail.name = "BridgeRail";
                rail.transform.SetParent(_root, false);
                rail.transform.localPosition = new Vector3(2.4f * i, 0.6f, 32f);
                rail.transform.localScale = new Vector3(0.2f, 0.5f, 5.5f);
                rail.GetComponent<MeshRenderer>().sharedMaterial = MaterialFactory.GetPS2Toon(C_StoneDk, 0.06f);
            }
        }

        // ---- 家屋 ----
        private void BuildHouses()
        {
            // 広場の四方に家を配置
            Color[] walls = { C_Wall1, C_Wall2, C_Wall3 };
            Color[] roofs = { C_RoofRed, C_RoofBlu, C_RoofGrn, C_RoofOrg };

            // 通り沿いの位置（左右対称ではなく少し揺らぎを与える）
            Vector3[] positions = new Vector3[]
            {
                new( 14, 0,  10), new( 14, 0,  -8), new( 14, 0, -22),
                new(-14, 0,  10), new(-14, 0,  -8), new(-14, 0, -22),
                new( 10, 0, -28), new(-10, 0, -28), new( 0, 0, -32),
                new( 22, 0,  18), new(-22, 0,  18),
                new( 26, 0,   2), new(-26, 0,   2),
                new( 26, 0, -16), new(-26, 0, -16),
            };

            int idx = 0;
            foreach (var p in positions)
            {
                var wall = walls[idx % walls.Length];
                var roof = roofs[(idx * 3 + 1) % roofs.Length];
                float w = 4.0f + (float)_rng.NextDouble() * 1.5f;
                float h = 3.0f + (float)_rng.NextDouble() * 1.0f;
                float d = 4.0f + (float)_rng.NextDouble() * 1.5f;
                float yaw = Mathf.Sign(p.x) * -90f;
                if (Mathf.Abs(p.z) > Mathf.Abs(p.x)) yaw = p.z > 0 ? 180f : 0f;
                BuildHouse(p, new Vector3(w, h, d), yaw, wall, roof);
                idx++;
            }

            // 広場の北端に教会風の大きな建物
            BuildChurch(new Vector3(0, 0, 18), new Vector3(8f, 5f, 6f));
        }

        private void BuildHouse(Vector3 pos, Vector3 size, float yawDeg, Color wallColor, Color roofColor)
        {
            var house = new GameObject("House");
            house.transform.SetParent(_root, false);
            house.transform.localPosition = pos;
            house.transform.localRotation = Quaternion.Euler(0, yawDeg, 0);

            // 1階の壁（漆喰風の明るい色）
            var body = GameObject.CreatePrimitive(PrimitiveType.Cube);
            body.name = "Body";
            body.transform.SetParent(house.transform, false);
            body.transform.localPosition = new Vector3(0, size.y * 0.5f, 0);
            body.transform.localScale = size;
            body.GetComponent<MeshRenderer>().sharedMaterial = MaterialFactory.GetPS2Toon(wallColor, 0.35f);

            // 木の梁（ハーフティンバー風 — 4面に縦の梁）
            float beamThick = 0.12f;
            for (int side = 0; side < 4; side++)
            {
                Vector3 axis = side switch
                {
                    0 => new Vector3(0, 0, size.z * 0.5f + 0.005f),
                    1 => new Vector3(0, 0, -size.z * 0.5f - 0.005f),
                    2 => new Vector3(size.x * 0.5f + 0.005f, 0, 0),
                    _ => new Vector3(-size.x * 0.5f - 0.005f, 0, 0),
                };
                bool xFace = side >= 2;
                float along = xFace ? size.z : size.x;
                int beams = Mathf.Max(2, (int)(along / 1.5f));
                for (int b = 0; b < beams; b++)
                {
                    var beam = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    beam.name = "Beam";
                    DestroyCollider(beam);
                    beam.transform.SetParent(house.transform, false);
                    float t = (b + 0.5f) / beams - 0.5f;
                    Vector3 offset = axis;
                    if (xFace) offset.z = t * along;
                    else       offset.x = t * along;
                    offset.y = size.y * 0.5f;
                    beam.transform.localPosition = offset;
                    beam.transform.localScale = xFace
                        ? new Vector3(beamThick, size.y, beamThick)
                        : new Vector3(beamThick, size.y, beamThick);
                    beam.GetComponent<MeshRenderer>().sharedMaterial = MaterialFactory.GetPS2Toon(C_Wood, 0.20f);
                }
            }

            // ドア（正面 = -Z 側に配置）
            var door = GameObject.CreatePrimitive(PrimitiveType.Cube);
            door.name = "Door";
            DestroyCollider(door);
            door.transform.SetParent(house.transform, false);
            door.transform.localPosition = new Vector3(0, 0.85f, -size.z * 0.5f - 0.02f);
            door.transform.localScale = new Vector3(0.85f, 1.7f, 0.05f);
            door.GetComponent<MeshRenderer>().sharedMaterial = MaterialFactory.GetPS2Toon(C_Wood, 0.25f);

            // 窓（左右）
            for (int i = -1; i <= 1; i += 2)
            {
                var win = GameObject.CreatePrimitive(PrimitiveType.Cube);
                win.name = "Window";
                DestroyCollider(win);
                win.transform.SetParent(house.transform, false);
                win.transform.localPosition = new Vector3(i * size.x * 0.28f, size.y * 0.62f, -size.z * 0.5f - 0.02f);
                win.transform.localScale = new Vector3(0.7f, 0.7f, 0.05f);
                win.GetComponent<MeshRenderer>().sharedMaterial = MaterialFactory.GetPS2Toon(C_Window, 0.20f);
            }

            // 屋根（傾斜のある三角形 — Cubeを2枚交差させて作る）
            BuildRoof(house.transform, size, roofColor);
        }

        private void BuildRoof(Transform parent, Vector3 bodySize, Color roofColor)
        {
            var roof = new GameObject("Roof");
            roof.transform.SetParent(parent, false);
            roof.transform.localPosition = new Vector3(0, bodySize.y, 0);

            float overhang = 0.4f;
            float roofHeight = bodySize.x * 0.45f;
            float slabLen = Mathf.Sqrt(roofHeight * roofHeight + (bodySize.x * 0.5f) * (bodySize.x * 0.5f)) * 2f;
            float angle = Mathf.Atan2(roofHeight, bodySize.x * 0.5f) * Mathf.Rad2Deg;

            for (int side = 0; side < 2; side++)
            {
                var slab = GameObject.CreatePrimitive(PrimitiveType.Cube);
                slab.name = "RoofSlab";
                slab.transform.SetParent(roof.transform, false);
                float dir = side == 0 ? 1 : -1;
                slab.transform.localRotation = Quaternion.Euler(0, 0, dir * (90 - angle));
                slab.transform.localPosition = new Vector3(dir * bodySize.x * 0.25f, roofHeight * 0.5f, 0);
                slab.transform.localScale = new Vector3(0.10f, slabLen * 0.5f, bodySize.z + overhang * 2f);
                slab.GetComponent<MeshRenderer>().sharedMaterial = MaterialFactory.GetPS2Toon(roofColor, 0.20f);
            }

            // 棟木（屋根頂上の横木）
            var ridge = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ridge.name = "Ridge";
            DestroyCollider(ridge);
            ridge.transform.SetParent(roof.transform, false);
            ridge.transform.localPosition = new Vector3(0, roofHeight + 0.05f, 0);
            ridge.transform.localScale = new Vector3(0.18f, 0.10f, bodySize.z + overhang * 2f);
            ridge.GetComponent<MeshRenderer>().sharedMaterial = MaterialFactory.GetPS2Toon(C_Wood, 0.15f);

            // 煙突
            if (_rng.NextDouble() > 0.5f)
            {
                var chim = GameObject.CreatePrimitive(PrimitiveType.Cube);
                chim.name = "Chimney";
                DestroyCollider(chim);
                chim.transform.SetParent(roof.transform, false);
                chim.transform.localPosition = new Vector3(bodySize.x * 0.15f, roofHeight + 0.6f, bodySize.z * 0.2f);
                chim.transform.localScale = new Vector3(0.5f, 1.2f, 0.5f);
                chim.GetComponent<MeshRenderer>().sharedMaterial = MaterialFactory.GetPS2Toon(C_StoneDk, 0.15f);
            }
        }

        private void BuildChurch(Vector3 pos, Vector3 size)
        {
            var church = new GameObject("Church");
            church.transform.SetParent(_root, false);
            church.transform.localPosition = pos;

            var body = GameObject.CreatePrimitive(PrimitiveType.Cube);
            body.name = "Body";
            body.transform.SetParent(church.transform, false);
            body.transform.localPosition = new Vector3(0, size.y * 0.5f, 0);
            body.transform.localScale = size;
            body.GetComponent<MeshRenderer>().sharedMaterial = MaterialFactory.GetPS2Toon(C_Stone, 0.30f);

            // 鐘塔
            var tower = GameObject.CreatePrimitive(PrimitiveType.Cube);
            tower.name = "Tower";
            tower.transform.SetParent(church.transform, false);
            tower.transform.localPosition = new Vector3(size.x * 0.35f, size.y + 1.5f, 0);
            tower.transform.localScale = new Vector3(2.2f, 5f, 2.2f);
            tower.GetComponent<MeshRenderer>().sharedMaterial = MaterialFactory.GetPS2Toon(C_Stone, 0.25f);

            // 鐘塔の屋根（円錐 — Cylinderを上だけ細く）
            var spire = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            spire.name = "Spire";
            spire.transform.SetParent(church.transform, false);
            spire.transform.localPosition = new Vector3(size.x * 0.35f, size.y + 5.4f, 0);
            spire.transform.localScale = new Vector3(2.0f, 1.8f, 2.0f);
            spire.GetComponent<MeshRenderer>().sharedMaterial = MaterialFactory.GetPS2Toon(C_RoofBlu, 0.10f);

            // 屋根（メイン）
            BuildRoof(church.transform, size, C_RoofRed);

            // 大きな扉
            var door = GameObject.CreatePrimitive(PrimitiveType.Cube);
            door.name = "Door";
            DestroyCollider(door);
            door.transform.SetParent(church.transform, false);
            door.transform.localPosition = new Vector3(0, 1.4f, -size.z * 0.5f - 0.02f);
            door.transform.localScale = new Vector3(1.6f, 2.8f, 0.05f);
            door.GetComponent<MeshRenderer>().sharedMaterial = MaterialFactory.GetPS2Toon(C_Wood, 0.20f);

            // ステンドグラス（窓）
            for (int i = -1; i <= 1; i += 2)
            {
                var win = GameObject.CreatePrimitive(PrimitiveType.Cube);
                win.name = "StainedGlass";
                DestroyCollider(win);
                win.transform.SetParent(church.transform, false);
                win.transform.localPosition = new Vector3(i * size.x * 0.28f, size.y * 0.62f, -size.z * 0.5f - 0.02f);
                win.transform.localScale = new Vector3(0.9f, 1.6f, 0.05f);
                win.GetComponent<MeshRenderer>().sharedMaterial = MaterialFactory.GetPS2Toon(new Color(0.55f, 0.30f, 0.45f), 0.25f);
            }
        }

        // ---- 街灯 ----
        private void BuildStreetLamps()
        {
            Vector3[] positions = new Vector3[]
            {
                new( 6, 0,  6), new(-6, 0,  6), new( 6, 0, -6), new(-6, 0, -6),
                new( 14, 0,  0), new(-14, 0,  0), new( 0, 0,  14), new( 0, 0, -14),
                new( 24, 0,  10), new(-24, 0, 10), new( 24, 0,-10), new(-24, 0,-10),
            };
            foreach (var p in positions) BuildLamp(p);
        }

        private void BuildLamp(Vector3 pos)
        {
            var lamp = new GameObject("StreetLamp");
            lamp.transform.SetParent(_root, false);
            lamp.transform.localPosition = pos;

            var pole = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pole.name = "Pole";
            DestroyCollider(pole);
            pole.transform.SetParent(lamp.transform, false);
            pole.transform.localPosition = new Vector3(0, 1.5f, 0);
            pole.transform.localScale = new Vector3(0.10f, 1.5f, 0.10f);
            pole.GetComponent<MeshRenderer>().sharedMaterial = MaterialFactory.GetPS2Toon(new Color(0.18f, 0.16f, 0.14f), 0.10f);

            var head = GameObject.CreatePrimitive(PrimitiveType.Cube);
            head.name = "LampHead";
            DestroyCollider(head);
            head.transform.SetParent(lamp.transform, false);
            head.transform.localPosition = new Vector3(0, 3.05f, 0);
            head.transform.localScale = new Vector3(0.45f, 0.45f, 0.45f);
            head.GetComponent<MeshRenderer>().sharedMaterial = MaterialFactory.GetPS2Toon(new Color(0.20f, 0.18f, 0.16f), 0.10f);

            var bulb = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            bulb.name = "Bulb";
            DestroyCollider(bulb);
            bulb.transform.SetParent(lamp.transform, false);
            bulb.transform.localPosition = new Vector3(0, 3.05f, 0);
            bulb.transform.localScale = new Vector3(0.25f, 0.25f, 0.25f);
            var bulbMat = MaterialFactory.GetPS2Toon(C_LampGlow, 0.05f);
            bulb.GetComponent<MeshRenderer>().sharedMaterial = bulbMat;

            // 点光源
            var pl = new GameObject("Point");
            pl.transform.SetParent(lamp.transform, false);
            pl.transform.localPosition = new Vector3(0, 3.05f, 0);
            var l = pl.AddComponent<Light>();
            l.type = LightType.Point;
            l.color = C_LampGlow;
            l.intensity = 1.6f;
            l.range = 8f;
            l.shadows = LightShadows.None;
        }

        // ---- 樹木 ----
        private void BuildTrees()
        {
            int count = 26;
            for (int i = 0; i < count; i++)
            {
                float r = 28f + (float)_rng.NextDouble() * 10f;
                float a = (float)_rng.NextDouble() * Mathf.PI * 2f;
                Vector3 p = new Vector3(Mathf.Cos(a) * r, 0, Mathf.Sin(a) * r);
                if (Mathf.Abs(p.z - 32f) < 5f) continue; // 川を避ける
                BuildTree(p);
            }
            // 広場周りに数本
            for (int i = 0; i < 4; i++)
            {
                float a = (i / 4f) * Mathf.PI * 2f + 0.3f;
                BuildTree(new Vector3(Mathf.Cos(a) * 9f, 0, Mathf.Sin(a) * 9f));
            }
        }

        private void BuildTree(Vector3 pos)
        {
            var tree = new GameObject("Tree");
            tree.transform.SetParent(_root, false);
            tree.transform.localPosition = pos;
            float scale = 0.85f + (float)_rng.NextDouble() * 0.5f;

            var trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            trunk.name = "Trunk";
            DestroyCollider(trunk);
            trunk.transform.SetParent(tree.transform, false);
            trunk.transform.localPosition = new Vector3(0, 1.2f * scale, 0);
            trunk.transform.localScale = new Vector3(0.30f, 1.2f * scale, 0.30f);
            trunk.GetComponent<MeshRenderer>().sharedMaterial = MaterialFactory.GetPS2Toon(C_Trunk, 0.20f);

            // 葉（複数のキューブ/球を重ねてローポリ感を出す）
            for (int i = 0; i < 3; i++)
            {
                var leaf = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                leaf.name = "Leaves";
                DestroyCollider(leaf);
                leaf.transform.SetParent(tree.transform, false);
                Vector3 off = new Vector3(
                    ((float)_rng.NextDouble() - 0.5f) * 0.7f,
                    2.4f * scale + i * 0.4f,
                    ((float)_rng.NextDouble() - 0.5f) * 0.7f);
                leaf.transform.localPosition = off;
                float s = (1.6f - i * 0.25f) * scale;
                leaf.transform.localScale = new Vector3(s, s, s);
                Color c = C_Leaves * (1f - i * 0.07f);
                c.a = 1f;
                leaf.GetComponent<MeshRenderer>().sharedMaterial = MaterialFactory.GetPS2Toon(c, 0.30f);
            }
        }

        // ---- 外壁 ----
        private void BuildOuterWall()
        {
            float half = groundSize * 0.5f - 1f;
            float wallH = 3.5f;
            float thick = 1.2f;

            // 4面の壁（東西南北 — 入口は省略してぐるっと囲む）
            BuildWallSegment(new Vector3( 0, wallH * 0.5f,  half), new Vector3(groundSize, wallH, thick));
            BuildWallSegment(new Vector3( 0, wallH * 0.5f, -half), new Vector3(groundSize, wallH, thick));
            BuildWallSegment(new Vector3( half, wallH * 0.5f, 0), new Vector3(thick, wallH, groundSize));
            BuildWallSegment(new Vector3(-half, wallH * 0.5f, 0), new Vector3(thick, wallH, groundSize));

            // 角の塔
            for (int i = 0; i < 4; i++)
            {
                float sx = (i & 1) == 0 ? 1 : -1;
                float sz = (i & 2) == 0 ? 1 : -1;
                BuildTower(new Vector3(sx * half, 0, sz * half));
            }
        }

        private void BuildWallSegment(Vector3 pos, Vector3 size)
        {
            var w = GameObject.CreatePrimitive(PrimitiveType.Cube);
            w.name = "Wall";
            w.transform.SetParent(_root, false);
            w.transform.localPosition = pos;
            w.transform.localScale = size;
            w.GetComponent<MeshRenderer>().sharedMaterial = MaterialFactory.GetPS2Toon(C_Stone, 0.20f);
        }

        private void BuildTower(Vector3 pos)
        {
            var tower = new GameObject("CornerTower");
            tower.transform.SetParent(_root, false);
            tower.transform.localPosition = pos;

            var body = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            body.name = "Body";
            body.transform.SetParent(tower.transform, false);
            body.transform.localPosition = new Vector3(0, 3.5f, 0);
            body.transform.localScale = new Vector3(3f, 3.5f, 3f);
            body.GetComponent<MeshRenderer>().sharedMaterial = MaterialFactory.GetPS2Toon(C_Stone, 0.18f);

            var top = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            top.name = "Top";
            top.transform.SetParent(tower.transform, false);
            top.transform.localPosition = new Vector3(0, 7.5f, 0);
            top.transform.localScale = new Vector3(3.4f, 0.4f, 3.4f);
            top.GetComponent<MeshRenderer>().sharedMaterial = MaterialFactory.GetPS2Toon(C_StoneDk, 0.08f);

            var roof = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            roof.name = "TowerRoof";
            roof.transform.SetParent(tower.transform, false);
            roof.transform.localPosition = new Vector3(0, 9.0f, 0);
            roof.transform.localScale = new Vector3(2.0f, 1.4f, 2.0f);
            roof.GetComponent<MeshRenderer>().sharedMaterial = MaterialFactory.GetPS2Toon(C_RoofRed, 0.10f);
        }

        // ---- スカイドーム（ベージュ寄りの空） ----
        private void BuildSkyDome()
        {
            var dome = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            dome.name = "SkyDome";
            DestroyCollider(dome);
            dome.transform.SetParent(_root, false);
            dome.transform.localPosition = new Vector3(0, 0, 0);
            dome.transform.localScale = new Vector3(180f, 180f, 180f);

            // 内側を見せるためにメッシュを反転
            var mf = dome.GetComponent<MeshFilter>();
            var mesh = Object.Instantiate(mf.sharedMesh);
            var tris = mesh.triangles;
            for (int i = 0; i < tris.Length; i += 3)
            {
                (tris[i], tris[i + 1]) = (tris[i + 1], tris[i]);
            }
            mesh.triangles = tris;
            var normals = mesh.normals;
            for (int i = 0; i < normals.Length; i++) normals[i] = -normals[i];
            mesh.normals = normals;
            mf.sharedMesh = mesh;

            var skyMat = new Material(Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Unlit/Color"));
            if (skyMat.HasProperty("_BaseColor")) skyMat.SetColor("_BaseColor", new Color(0.85f, 0.78f, 0.66f));
            if (skyMat.HasProperty("_Color")) skyMat.SetColor("_Color", new Color(0.85f, 0.78f, 0.66f));
            dome.GetComponent<MeshRenderer>().sharedMaterial = skyMat;
        }

        private static void DestroyCollider(GameObject go)
        {
            var c = go.GetComponent<Collider>();
            if (c != null) Object.Destroy(c);
        }
    }

    /// <summary>水面のゆらぎを与える簡易効果。</summary>
    public class WaterShimmer : MonoBehaviour
    {
        private Vector3 _basePos;
        private float _phase;

        private void Start() { _basePos = transform.position; _phase = Random.value * 10f; }

        private void Update()
        {
            _phase += Time.deltaTime * 1.5f;
            var p = _basePos;
            p.y += Mathf.Sin(_phase) * 0.015f;
            transform.position = p;
        }
    }
}
