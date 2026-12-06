using UnityEngine;

// Омск: набережная, Ленинградский мост и фотографии города на фоне.
public partial class IrtyshGame
{
    private void CreateEmbankments()
    {
        var root = new GameObject("Embankment").transform;
        Material snow = CreateMaterial(new Color(0.93f, 0.96f, 1f), 0f, 0.05f);
        Material wall = CreateMaterial(new Color(0.82f, 0.86f, 0.9f), 0f, 0.08f);
        Material concrete = CreateMaterial(new Color(0.4f, 0.43f, 0.48f), 0f, 0.1f);
        Material rock = CreateMaterial(new Color(0.28f, 0.3f, 0.33f), 0f, 0.08f);
        Material metal = CreateMaterial(new Color(0.18f, 0.2f, 0.24f), 0.5f, 0.35f);
        Material bark = CreateMaterial(new Color(0.2f, 0.14f, 0.1f), 0f, 0.05f);
        Material treeDark = CreateMaterial(new Color(0.08f, 0.2f, 0.16f), 0f, 0.05f);
        Material lamp = CreateUnlitColor(new Color(1f, 0.93f, 0.72f));

        for (int side = -1; side <= 1; side += 2)
        {
            bool naturalRight = side > 0;
            float bankX = 185f * side;
            float edgeX = 150f * side;

            // Левый берег — городская набережная. Правый — природный снежный обрыв.
            CreateSolidBox(root, "Bank", new Vector3(bankX, 3.5f, 0f), new Vector3(70f, 7f, 700f),
                naturalRight ? rock : concrete);
            CreateSolidBox(root, "BankSnow", new Vector3(bankX, 7.2f, 0f), new Vector3(70f, 0.4f, 700f), snow);

            if (!naturalRight)
            {
                CreateBox(root, "BankWall", new Vector3(edgeX, 3.5f, 0f), new Vector3(4f, 7f, 700f), wall);

                float railX = edgeX - side * 2.5f;
                CreateBox(root, "Parapet", new Vector3(railX, 8f, 0f), new Vector3(0.6f, 0.9f, 700f), wall);
                CreateBox(root, "Rail", new Vector3(railX, 8.95f, 0f), new Vector3(0.12f, 0.12f, 700f), metal);
                for (float z = -340f; z <= 340f; z += 20f)
                {
                    CreateBox(root, "RailPost", new Vector3(railX, 8.5f, z), new Vector3(0.14f, 1f, 0.14f), metal);
                }
            }
            else
            {
                // Вместо бетонной набережной — снег, камни и ледяная кромка.
                CreateNaturalRightShore(root, rock, snow);
            }

            for (float z = -320f; z <= 320f; z += 34f)
            {
                float treeX = bankX + side * 22f;
                float s = 0.8f + Mathf.Abs(Mathf.Sin(z * 0.11f)) * 0.35f;
                CreateTree(root, new Vector3(treeX, 7.4f, z), s, bark, treeDark, snow);
            }

            if (!naturalRight)
            {
                float railX = edgeX - side * 2.5f;
                for (float z = -300f; z <= 300f; z += 60f)
                {
                    CreateLamp(root, new Vector3(railX - side * 4f, 7.4f, z), 5f, 0.9f, metal, lamp);
                }

                CreateStairs(root, side, 40f, wall, snow);
            }
        }
    }

    private static void CreateNaturalRightShore(Transform parent, Material rock, Material snow)
    {
        Material iceEdge = CreateUnlitColor(new Color(0.72f, 0.84f, 0.93f));

        CreateBox(parent, "ShoreIce", new Vector3(151f, 0.05f, 0f),
            new Vector3(7f, 0.1f, 700f), iceEdge);

        var rnd = new System.Random(321);
        for (float z = -345f; z <= 345f; z += 16f)
        {
            float x = 148f + (float)rnd.NextDouble() * 5f;
            float s = 1.1f + (float)rnd.NextDouble() * 2.6f;
            float zz = z + (float)rnd.NextDouble() * 7f - 3.5f;

            CreatePrimitive(parent, PrimitiveType.Sphere, "ShoreRock",
                new Vector3(x, 0.35f + s * 0.25f, zz),
                new Vector3(s * 1.7f, s * 0.9f, s * 1.2f), rock);

            if (rnd.NextDouble() < 0.75)
            {
                CreatePrimitive(parent, PrimitiveType.Sphere, "ShoreSnowCap",
                    new Vector3(x, 0.35f + s * 0.62f, zz),
                    new Vector3(s * 1.55f, s * 0.32f, s * 1.05f), snow);
            }
        }

        for (float z = -340f; z <= 340f; z += 26f)
        {
            CreatePrimitive(parent, PrimitiveType.Sphere, "ShoreDrift",
                new Vector3(153f, 0.6f, z + 5f),
                new Vector3(9f, 1.3f, 8f), snow);
        }
    }

    private static void CreateStairs(Transform parent, int side, float z, Material wall, Material snow)
    {
        for (int i = 0; i < 8; i++)
        {
            float x = side * (150f - i * 2f);
            float y = 6.8f - i * 0.85f;
            CreateSolidBox(parent, "Step", new Vector3(x, y, z), new Vector3(2.2f, 0.85f, 10f), i % 2 == 0 ? snow : wall);
        }
    }

    private void CreateBridge()
    {
        var root = new GameObject("LeningradskyBridge").transform;
        Material concrete = CreateMaterial(new Color(0.52f, 0.54f, 0.58f), 0f, 0.1f);
        Material dark = CreateMaterial(new Color(0.34f, 0.36f, 0.4f), 0f, 0.1f);
        Material asphalt = CreateMaterial(new Color(0.16f, 0.17f, 0.2f), 0f, 0.05f);
        Material metal = CreateMaterial(new Color(0.2f, 0.22f, 0.26f), 0.6f, 0.35f);
        Material lamp = CreateUnlitColor(new Color(1f, 0.93f, 0.72f));

        const float z = 80f;
        CreateBox(root, "Deck", new Vector3(0f, 9.1f, z), new Vector3(370f, 1.4f, 17f), concrete);
        CreateBox(root, "Road", new Vector3(0f, 9.85f, z), new Vector3(368f, 0.15f, 13f), asphalt);
        for (int i = -1; i <= 1; i++)
        {
            CreateBox(root, "Beam", new Vector3(0f, 8.3f, z + i * 5f), new Vector3(368f, 0.7f, 0.8f), dark);
        }

        for (int side = -1; side <= 1; side += 2)
        {
            float zz = z + side * 8.2f;
            CreateBox(root, "Barrier", new Vector3(0f, 10.1f, zz), new Vector3(370f, 0.9f, 0.5f), concrete);
            CreateBox(root, "Rail", new Vector3(0f, 11f, zz), new Vector3(370f, 0.12f, 0.12f), metal);
            for (float x = -180f; x <= 180f; x += 9f)
            {
                CreateBox(root, "Post", new Vector3(x, 10.65f, zz), new Vector3(0.14f, 1.2f, 0.14f), metal);
            }
            for (float x = -170f; x <= 170f; x += 34f)
            {
                CreateLamp(root, new Vector3(x, 9.9f, zz), 5.2f, 0.8f, metal, lamp);
            }
        }

        for (int i = -2; i <= 2; i++)
        {
            float x = i * 60f;

            var pier = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pier.name = "PierBase";
            pier.transform.SetParent(root, false);
            pier.transform.position = new Vector3(x, 1.2f, z);
            pier.transform.localScale = new Vector3(7f, 1.2f, 7f);
            pier.GetComponent<MeshRenderer>().sharedMaterial = concrete;
            Object.Destroy(pier.GetComponent<Collider>());

            CreateBox(root, "Pier", new Vector3(x, 5f, z), new Vector3(4.2f, 7.6f, 9.5f), concrete);
            CreateBox(root, "PierCap", new Vector3(x, 8.5f, z), new Vector3(5.6f, 0.6f, 11f), dark);
        }

        for (int side = -1; side <= 1; side += 2)
        {
            CreateBox(root, "Abutment", new Vector3(side * 180f, 4f, z), new Vector3(28f, 8f, 20f), concrete);
        }
    }

    private void CreateOmskBackdrop()
    {
        Texture2D texture = Resources.Load<Texture2D>("Omsk/panorama_right");
        if (texture == null) return;

        texture.wrapMode = TextureWrapMode.Clamp;
        texture.filterMode = FilterMode.Trilinear;
        texture.anisoLevel = 4;

        var material = CreatePhotoMaterial(texture);

        // Панорамы Омска — в начале и в конце Иртыша (по торцам реки)
        for (int end = -1; end <= 1; end += 2)
        {
            var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            quad.name = end < 0 ? "OmskPanorama_Start" : "OmskPanorama_End";
            quad.transform.position = new Vector3(0f, 140f, end * 480f);
            quad.transform.rotation = end < 0
                ? Quaternion.LookRotation(Vector3.back, Vector3.up)
                : Quaternion.LookRotation(Vector3.forward, Vector3.up);
            quad.transform.localScale = new Vector3(1600f, 320f, 1f);

            quad.GetComponent<MeshRenderer>().sharedMaterial = material;
            Object.Destroy(quad.GetComponent<Collider>());
        }
    }

    private void CreateSnowfall()
    {
        var go = new GameObject("Snowfall");
        go.transform.position = new Vector3(0f, 55f, 0f);

        var ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = ps.main;
        main.duration = 10f;
        main.loop = true;
        main.startLifetime = 16f;
        main.startSpeed = 1.8f;
        main.startSize = new ParticleSystem.MinMaxCurve(0.12f, 0.3f);
        main.startColor = new Color(1f, 1f, 1f, 0.9f);
        main.maxParticles = 5000;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.gravityModifier = 0.35f;

        var emission = ps.emission;
        emission.rateOverTime = 260f;

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(520f, 1f, 520f);

        var velocity = ps.velocityOverLifetime;
        velocity.enabled = true;
        velocity.space = ParticleSystemSimulationSpace.World;
        velocity.x = new ParticleSystem.MinMaxCurve(-0.6f, -0.2f);
        velocity.y = new ParticleSystem.MinMaxCurve(-2.5f, -1.2f);

        var psRenderer = go.GetComponent<ParticleSystemRenderer>();
        var shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        if (shader == null) shader = Shader.Find("Particles/Standard Unlit");
        if (shader != null)
        {
            var material = new Material(shader);
            if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", Color.white);
            psRenderer.sharedMaterial = material;
        }

        ps.Play();
    }

    private void CreateTents()
    {
        var root = new GameObject("IceTents").transform;
        Material tent = CreateMaterial(new Color(0.12f, 0.3f, 0.22f), 0f, 0.1f);
        Material tentDark = CreateMaterial(new Color(0.07f, 0.19f, 0.14f), 0f, 0.08f);
        Material snow = CreateMaterial(new Color(0.93f, 0.96f, 1f), 0f, 0.05f);
        Material warm = CreateUnlitColor(new Color(1f, 0.78f, 0.45f));
        Material metal = CreateMaterial(new Color(0.2f, 0.22f, 0.26f), 0.55f, 0.4f);
        Material dark = CreateMaterial(new Color(0.05f, 0.06f, 0.08f), 0f, 0.2f);
        Material coat = CreateMaterial(new Color(0.09f, 0.13f, 0.2f), 0f, 0.1f);
        Material fur = CreateMaterial(new Color(0.85f, 0.88f, 0.92f), 0f, 0.05f);
        Material skin = CreateMaterial(new Color(0.78f, 0.6f, 0.48f), 0f, 0.12f);
        Material bucket = CreateMaterial(new Color(0.25f, 0.28f, 0.33f), 0.3f, 0.35f);

        // Палатки разнесены далеко друг от друга и от лунки игрока —
        // лагерь читается как силуэты вдалеке.
        Vector3[] spots =
        {
            new Vector3(-72f, 0f, -86f),
            new Vector3(86f, 0f, -148f),
            new Vector3(-132f, 0f, -196f)
        };

        for (int i = 0; i < spots.Length; i++)
        {
            Vector3 spot = spots[i];
            float yaw = i == 0 ? 14f : (i == 1 ? -18f : 9f);

            var tentRoot = new GameObject("Tent_" + i).transform;
            tentRoot.SetParent(root, false);
            tentRoot.position = spot;
            tentRoot.rotation = Quaternion.Euler(0f, yaw, 0f);

            // Корпус и снежная шапка
            CreatePart(tentRoot, PrimitiveType.Cube, "Tent", new Vector3(0f, 1.1f, 0f), new Vector3(3.4f, 2.2f, 4.4f), tent);
            CreatePart(tentRoot, PrimitiveType.Cube, "TentBack", new Vector3(0f, 1.1f, -2f), new Vector3(3.6f, 2.3f, 0.4f), tentDark);
            CreatePart(tentRoot, PrimitiveType.Cube, "TentSnow", new Vector3(0f, 2.3f, 0f), new Vector3(3.7f, 0.28f, 4.7f), snow);
            CreatePart(tentRoot, PrimitiveType.Cube, "TentDoor", new Vector3(0f, 0.9f, 2.24f), new Vector3(1.15f, 1.75f, 0.08f), warm);

            // Дымоход
            CreatePart(tentRoot, PrimitiveType.Cylinder, "Chimney",
                new Vector3(-1f, 3.15f, -1.1f), new Vector3(0.16f, 0.95f, 0.16f), metal);
            CreatePart(tentRoot, PrimitiveType.Cylinder, "ChimneyCap",
                new Vector3(-1f, 4.12f, -1.1f), new Vector3(0.24f, 0.08f, 0.24f), dark);

            CreateChimneySmoke(tentRoot, new Vector3(-1f, 4.3f, -1.1f));

            // Рыбак сидит рядом с палаткой у своей лунки.
            CreateSittingFisherman(tentRoot, new Vector3(2.9f, 0f, 1.4f), i * 37f + 8f,
                coat, fur, skin, dark, bucket);
        }
    }

    // Палатка стартового лагеря рядом с лункой.
    private void CreateSpawnCamp()
    {
        var root = new GameObject("SpawnCamp").transform;
        root.position = new Vector3(-74f, 0f, -2f);
        root.rotation = Quaternion.Euler(0f, 90f, 0f);

        Material tent = CreateMaterial(new Color(0.12f, 0.3f, 0.22f), 0f, 0.1f);
        Material tentDark = CreateMaterial(new Color(0.07f, 0.19f, 0.14f), 0f, 0.08f);
        Material snow = CreateMaterial(new Color(0.93f, 0.96f, 1f), 0f, 0.05f);
        Material warm = CreateUnlitColor(new Color(1f, 0.78f, 0.45f));
        Material metal = CreateMaterial(new Color(0.2f, 0.22f, 0.26f), 0.55f, 0.4f);
        Material dark = CreateMaterial(new Color(0.05f, 0.06f, 0.08f), 0f, 0.2f);
        Material wood = CreateMaterial(new Color(0.36f, 0.24f, 0.14f), 0f, 0.12f);

        CreatePart(root, PrimitiveType.Cube, "TentBody",
            new Vector3(0f, 1.1f, 0f), new Vector3(3.6f, 2.2f, 4.6f), tent);
        CreatePart(root, PrimitiveType.Cube, "TentBack",
            new Vector3(0f, 1.1f, -2.1f), new Vector3(3.8f, 2.3f, 0.4f), tentDark);
        CreatePart(root, PrimitiveType.Cube, "TentSnow",
            new Vector3(0f, 2.3f, 0f), new Vector3(3.9f, 0.28f, 4.9f), snow);
        CreatePart(root, PrimitiveType.Cube, "TentDoor",
            new Vector3(0f, 0.9f, 2.34f), new Vector3(1.2f, 1.75f, 0.08f), warm);

        CreatePart(root, PrimitiveType.Cylinder, "Chimney",
            new Vector3(-1.1f, 3.15f, -1.2f), new Vector3(0.16f, 0.95f, 0.16f), metal);
        CreatePart(root, PrimitiveType.Cylinder, "ChimneyCap",
            new Vector3(-1.1f, 4.12f, -1.2f), new Vector3(0.24f, 0.08f, 0.24f), dark);
        CreateChimneySmoke(root, new Vector3(-1.1f, 4.3f, -1.2f));

        // Скамейка и ведро у входа
        CreatePart(root, PrimitiveType.Cube, "Bench",
            new Vector3(2.2f, 0.28f, 3.1f), new Vector3(1.5f, 0.16f, 0.5f), wood);
        CreatePart(root, PrimitiveType.Cube, "BenchLegA",
            new Vector3(1.6f, 0.14f, 3.1f), new Vector3(0.14f, 0.28f, 0.4f), dark);
        CreatePart(root, PrimitiveType.Cube, "BenchLegB",
            new Vector3(2.8f, 0.14f, 3.1f), new Vector3(0.14f, 0.28f, 0.4f), dark);
        CreatePart(root, PrimitiveType.Cylinder, "Bucket",
            new Vector3(-2.2f, 0.28f, 3.2f), new Vector3(0.4f, 0.28f, 0.4f), dark);

        var lightGo = new GameObject("CampLight");
        lightGo.transform.SetParent(root, false);
        lightGo.transform.localPosition = new Vector3(0f, 2.2f, 2.8f);
        var light = lightGo.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = new Color(1f, 0.78f, 0.5f);
        light.range = 14f;
        light.intensity = 1.3f;
    }

    private void CreateSittingFisherman(Transform parent, Vector3 localPosition, float localYaw,
        Material coat, Material fur, Material skin, Material dark, Material bucket)
    {
        var root = new GameObject("DistantFisherman").transform;
        root.SetParent(parent, false);
        root.localPosition = localPosition;
        root.localRotation = Quaternion.Euler(0f, localYaw, 0f);

        // Ящик, на котором сидит рыбак
        CreatePart(root, PrimitiveType.Cube, "Stool",
            new Vector3(0f, 0.23f, 0f), new Vector3(0.68f, 0.46f, 0.62f), dark);

        // Ноги
        CreatePart(root, PrimitiveType.Cube, "ThighL",
            new Vector3(-0.17f, 0.6f, 0.28f), new Vector3(0.2f, 0.2f, 0.6f), coat);
        CreatePart(root, PrimitiveType.Cube, "ThighR",
            new Vector3(0.17f, 0.6f, 0.28f), new Vector3(0.2f, 0.2f, 0.6f), coat);
        CreatePart(root, PrimitiveType.Cube, "ShinL",
            new Vector3(-0.17f, 0.28f, 0.55f), new Vector3(0.18f, 0.44f, 0.18f), dark);
        CreatePart(root, PrimitiveType.Cube, "ShinR",
            new Vector3(0.17f, 0.28f, 0.55f), new Vector3(0.18f, 0.44f, 0.18f), dark);

        // Корпус в тулупе
        CreatePart(root, PrimitiveType.Cube, "Coat",
            new Vector3(0f, 0.98f, -0.02f), new Vector3(0.64f, 0.72f, 0.44f), coat);
        CreatePart(root, PrimitiveType.Cube, "Fur",
            new Vector3(0f, 0.64f, 0f), new Vector3(0.68f, 0.1f, 0.48f), fur);

        // Руки вытянуты вперёд к удочке
        var armL = CreatePart(root, PrimitiveType.Cylinder, "ArmL",
            new Vector3(-0.34f, 1.02f, 0.18f), new Vector3(0.15f, 0.26f, 0.15f), coat);
        armL.transform.localRotation = Quaternion.Euler(58f, 0f, 8f);
        var armR = CreatePart(root, PrimitiveType.Cylinder, "ArmR",
            new Vector3(0.34f, 1.02f, 0.18f), new Vector3(0.15f, 0.26f, 0.15f), coat);
        armR.transform.localRotation = Quaternion.Euler(58f, 0f, -8f);
        CreatePart(root, PrimitiveType.Sphere, "HandL",
            new Vector3(-0.3f, 0.82f, 0.52f), Vector3.one * 0.15f, skin);
        CreatePart(root, PrimitiveType.Sphere, "HandR",
            new Vector3(0.3f, 0.82f, 0.52f), Vector3.one * 0.15f, skin);

        // Голова и шапка
        CreatePart(root, PrimitiveType.Sphere, "Head",
            new Vector3(0f, 1.46f, 0.02f), new Vector3(0.34f, 0.38f, 0.34f), skin);
        CreatePart(root, PrimitiveType.Cylinder, "Hat",
            new Vector3(0f, 1.66f, 0f), new Vector3(0.4f, 0.15f, 0.4f), fur);
        CreatePart(root, PrimitiveType.Sphere, "HatPom",
            new Vector3(0f, 1.82f, 0f), Vector3.one * 0.11f, fur);

        // Удочка к лунке
        var rod = CreatePart(root, PrimitiveType.Cylinder, "Rod",
            new Vector3(0.12f, 0.62f, 1.12f), new Vector3(0.022f, 0.72f, 0.022f), dark);
        rod.transform.localRotation = Quaternion.Euler(64f, 0f, -6f);

        // Лунка и ведро
        CreatePart(root, PrimitiveType.Cylinder, "Hole",
            new Vector3(0.16f, 0.02f, 1.9f), new Vector3(0.72f, 0.02f, 0.72f), dark);
        CreatePart(root, PrimitiveType.Cylinder, "Bucket",
            new Vector3(-0.62f, 0.24f, 0.75f), new Vector3(0.36f, 0.24f, 0.36f), bucket);
    }

    private void CreateChimneySmoke(Transform parent, Vector3 localPosition)
    {
        var go = new GameObject("ChimneySmoke");
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPosition;
        go.transform.localRotation = Quaternion.Euler(-90f, 0f, 0f);

        var ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = ps.main;
        main.duration = 6f;
        main.loop = true;
        main.startLifetime = new ParticleSystem.MinMaxCurve(4.5f, 7f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.2f, 0.4f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.55f, 1.25f);
        main.startColor = new Color(0.74f, 0.77f, 0.82f, 0.4f);
        main.maxParticles = 90;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.gravityModifier = -0.012f;
        main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);

        var emission = ps.emission;
        emission.rateOverTime = 9f;

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 9f;
        shape.radius = 0.08f;

        var velocity = ps.velocityOverLifetime;
        velocity.enabled = true;
        velocity.space = ParticleSystemSimulationSpace.World;
        velocity.x = new ParticleSystem.MinMaxCurve(0.15f, 0.55f);
        velocity.y = new ParticleSystem.MinMaxCurve(0.5f, 1.05f);
        velocity.z = new ParticleSystem.MinMaxCurve(-0.08f, 0.12f);

        var sizeOverLifetime = ps.sizeOverLifetime;
        sizeOverLifetime.enabled = true;
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f,
            new AnimationCurve(new Keyframe(0f, 0.35f), new Keyframe(0.4f, 1f), new Keyframe(1f, 1.8f)));

        var colorOverLifetime = ps.colorOverLifetime;
        colorOverLifetime.enabled = true;
        var gradient = new Gradient();
        gradient.SetKeys(
            new[]
            {
                new GradientColorKey(new Color(0.86f, 0.88f, 0.91f), 0f),
                new GradientColorKey(new Color(0.62f, 0.65f, 0.7f), 1f)
            },
            new[]
            {
                new GradientAlphaKey(0f, 0f),
                new GradientAlphaKey(0.55f, 0.18f),
                new GradientAlphaKey(0.22f, 0.72f),
                new GradientAlphaKey(0f, 1f)
            });
        colorOverLifetime.color = new ParticleSystem.MinMaxGradient(gradient);

        var psRenderer = go.GetComponent<ParticleSystemRenderer>();
        psRenderer.renderMode = ParticleSystemRenderMode.Billboard;
        psRenderer.alignment = ParticleSystemRenderSpace.World;

        Shader shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        if (shader == null) shader = Shader.Find("Particles/Standard Unlit");
        if (shader != null)
        {
            var material = new Material(shader);
            var texture = GetSmokeTexture();
            if (material.HasProperty("_BaseMap")) material.SetTexture("_BaseMap", texture);
            if (material.HasProperty("_MainTex")) material.SetTexture("_MainTex", texture);
            if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", Color.white);
            if (material.HasProperty("_Color")) material.SetColor("_Color", Color.white);
            if (material.HasProperty("_Surface")) material.SetFloat("_Surface", 1f);
            if (material.HasProperty("_Blend")) material.SetFloat("_Blend", 0f);
            material.renderQueue = 3000;
            psRenderer.sharedMaterial = material;
        }

        ps.Play();
    }

    private static Texture2D smokeTexture;

    private static Texture2D GetSmokeTexture()
    {
        if (smokeTexture != null) return smokeTexture;

        const int size = 64;
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        texture.wrapMode = TextureWrapMode.Clamp;
        texture.filterMode = FilterMode.Bilinear;

        var pixels = new Color32[size * size];
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = (x + 0.5f) / size * 2f - 1f;
                float dy = (y + 0.5f) / size * 2f - 1f;
                float d = Mathf.Clamp01(1f - Mathf.Sqrt(dx * dx + dy * dy));
                float alpha = d * d * (3f - 2f * d);
                pixels[y * size + x] = new Color32(255, 255, 255, (byte)(alpha * 255f));
            }
        }

        texture.SetPixels32(pixels);
        texture.Apply(false, false);
        smokeTexture = texture;
        return texture;
    }

    private void CreateClouds()
    {
        var root = new GameObject("Clouds").transform;
        Material cloudMaterial = CreateMaterial(new Color(0.9f, 0.94f, 1f), 0f, 0f);

        for (int c = 0; c < 12; c++)
        {
            float angle = c * 2.399f;
            float radius = 150f + (c % 5) * 65f;
            float x = Mathf.Sin(angle) * radius;
            float z = Mathf.Cos(angle) * radius;
            float y = 95f + (c % 4) * 22f;

            var cluster = new GameObject("Cloud");
            cluster.transform.SetParent(root, false);
            cluster.transform.position = new Vector3(x, y, z);

            for (int p = 0; p < 6; p++)
            {
                var sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                sphere.name = "Puff";
                sphere.transform.SetParent(cluster.transform, false);

                float px = (p - 2.5f) * 9f + Mathf.Sin(p * 2.1f + c) * 6f;
                float py = Mathf.Sin(p * 1.7f + c * 0.7f) * 4f;
                float pz = Mathf.Cos(p * 1.3f + c) * 7f;
                sphere.transform.localPosition = new Vector3(px, py, pz);
                sphere.transform.localScale = new Vector3(
                    10f + (p % 3) * 4f,
                    5f + (p % 2) * 2f,
                    8f + (p % 3) * 3f);

                sphere.GetComponent<MeshRenderer>().sharedMaterial = cloudMaterial;
                Object.Destroy(sphere.GetComponent<Collider>());
            }
        }
    }

    // ===== Архитектура Омска за набережной =====

    private void CreateOmskArchitecture()
    {
        var root = new GameObject("OmskArchitecture").transform;

        Material stone = CreateMaterial(new Color(0.74f, 0.71f, 0.66f), 0f, 0.08f);
        Material brick = CreateMaterial(new Color(0.6f, 0.42f, 0.34f), 0f, 0.08f);
        Material panel = CreateMaterial(new Color(0.8f, 0.8f, 0.78f), 0f, 0.08f);
        Material roof = CreateMaterial(new Color(0.28f, 0.3f, 0.34f), 0f, 0.1f);
        Material snow = CreateMaterial(new Color(0.93f, 0.96f, 1f), 0f, 0.05f);
        Material window = CreateUnlitColor(new Color(1f, 0.86f, 0.55f));
        Material gold = CreateUnlitColor(new Color(0.9f, 0.72f, 0.28f));
        Material dome = CreateMaterial(new Color(0.25f, 0.45f, 0.4f), 0.6f, 0.6f);

        Material[] facades = { stone, brick, panel };
        var rnd = new System.Random(11);

        // Левый берег — городская застройка. Правый берег — лесопарк с деревьями.
        for (int i = 0; i < 7; i++)
        {
            float z = -300f + i * 95f + (float)(rnd.NextDouble() * 20.0 - 10.0);
            float width = 32f + (float)rnd.NextDouble() * 20f;
            float depth = 24f + (float)rnd.NextDouble() * 14f;
            float height = 26f + (float)rnd.NextDouble() * 34f;
            float x = -(205f + (float)rnd.NextDouble() * 40f);
            Material facade = facades[rnd.Next(facades.Length)];

            // Оставляем место под речной порт на левом берегу
            if (z > -360f && z < -150f) continue;

            CreateBuilding(root, new Vector3(x, 7.4f, z), new Vector3(width, height, depth), -1, facade, roof, snow, window, rnd);
        }

        CreateCathedral(root, new Vector3(-250f, 7.4f, 320f), stone, stone, gold, dome, window);
        CreateRightBankForest(root);
    }

    // Правый берег: густой заснеженный лес вместо зданий.
    private static void CreateRightBankForest(Transform parent)
    {
        Material bark = CreateMaterial(new Color(0.2f, 0.14f, 0.1f), 0f, 0.05f);
        Material needles = CreateMaterial(new Color(0.07f, 0.19f, 0.15f), 0f, 0.05f);
        Material needlesLight = CreateMaterial(new Color(0.11f, 0.26f, 0.19f), 0f, 0.05f);
        Material snow = CreateMaterial(new Color(0.93f, 0.96f, 1f), 0f, 0.05f);
        var rnd = new System.Random(77);

        // Три ряда: у самой кромки, в глубине и высокий задний ряд.
        for (int row = 0; row < 3; row++)
        {
            float baseX = 166f + row * 24f;
            for (float z = -340f; z <= 340f; z += 19f)
            {
                float jitterZ = z + (float)(rnd.NextDouble() * 9.0 - 4.5);
                float jitterX = baseX + (float)(rnd.NextDouble() * 12.0 - 6.0);

                bool tall = rnd.NextDouble() < (row == 2 ? 0.55 : 0.3);
                if (tall)
                {
                    float ts = 1.35f + (float)rnd.NextDouble() * 1.25f;
                    CreateTallSpruce(parent, new Vector3(jitterX, 7.4f, jitterZ), ts,
                        bark, row % 2 == 0 ? needles : needlesLight, snow);
                }
                else
                {
                    float s = 0.9f + (float)rnd.NextDouble() * 1.0f;
                    CreateTree(parent, new Vector3(jitterX, 7.4f, jitterZ), s, bark,
                        row % 2 == 0 ? needles : needlesLight, snow);
                }

                if (rnd.NextDouble() < 0.28)
                {
                    CreatePrimitive(parent, PrimitiveType.Sphere, "SnowMound",
                        new Vector3(jitterX + 8f, 7.55f, jitterZ + 5f),
                        new Vector3(6.5f, 1.0f, 6.5f), snow);
                }
            }
        }

        CreateIrtyshIsland(parent, bark, needles, needlesLight, snow);
    }

    // Высокая зимняя ель: несколько ярусов с снежными шапками.
    private static void CreateTallSpruce(Transform parent, Vector3 position, float scale,
        Material bark, Material needles, Material snow)
    {
        var tree = new GameObject("TallSpruce");
        tree.transform.SetParent(parent, false);
        tree.transform.position = position;
        tree.transform.localScale = Vector3.one * scale;

        var trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        trunk.name = "Trunk";
        trunk.transform.SetParent(tree.transform, false);
        trunk.transform.localPosition = new Vector3(0f, 1.2f, 0f);
        trunk.transform.localScale = new Vector3(0.32f, 1.2f, 0.32f);
        trunk.GetComponent<MeshRenderer>().sharedMaterial = bark;
        Object.Destroy(trunk.GetComponent<Collider>());

        CreateCone(tree.transform, "Tier1", new Vector3(0f, 0.9f, 0f), 1.75f, 3.4f, needles);
        CreateCone(tree.transform, "Tier2", new Vector3(0f, 2.7f, 0f), 1.35f, 3.0f, needles);
        CreateCone(tree.transform, "Tier3", new Vector3(0f, 4.3f, 0f), 0.95f, 2.6f, needles);

        CreateCone(tree.transform, "Snow1", new Vector3(0f, 3.4f, 0f), 1.0f, 1.1f, snow);
        CreateCone(tree.transform, "Snow2", new Vector3(0f, 4.9f, 0f), 0.8f, 1.0f, snow);
        CreateCone(tree.transform, "SnowTip", new Vector3(0f, 6.0f, 0f), 0.6f, 1.0f, snow);
    }

    // Небольшой заснеженный остров с протокой у правого берега.
    private static void CreateIrtyshIsland(Transform parent, Material bark,
        Material needles, Material needlesLight, Material snow)
    {
        var center = new Vector3(118f, 0f, -30f);

        var root = new GameObject("IrtyshIsland").transform;
        root.SetParent(parent, false);
        root.position = center;

        Material rock = CreateMaterial(new Color(0.22f, 0.24f, 0.27f), 0f, 0.08f);
        Material iceShelf = CreateMaterial(new Color(0.55f, 0.72f, 0.84f), 0.05f, 0.5f);
        Material water = CreateUnlitColor(new Color(0.045f, 0.12f, 0.2f));
        Material foam = CreateUnlitColor(new Color(0.82f, 0.9f, 0.97f));

        // Протока между островом и берегом — небольшой промежуток.
        CreatePart(root, PrimitiveType.Cube, "Channel",
            new Vector3(28f, 0.06f, 0f), new Vector3(10f, 0.04f, 112f), water);
        CreatePart(root, PrimitiveType.Cube, "ChannelFoamNear",
            new Vector3(23.2f, 0.09f, 0f), new Vector3(0.6f, 0.02f, 112f), foam);
        CreatePart(root, PrimitiveType.Cube, "ChannelFoamFar",
            new Vector3(32.8f, 0.09f, 0f), new Vector3(0.6f, 0.02f, 112f), foam);

        // Закуток — маленькая заводь за островом у берега.
        CreatePart(root, PrimitiveType.Cube, "Backwater",
            new Vector3(22f, 0.06f, 46f), new Vector3(32f, 0.04f, 46f), water);
        CreatePart(root, PrimitiveType.Cube, "BackwaterFoam",
            new Vector3(7f, 0.09f, 46f), new Vector3(0.8f, 0.02f, 46f), foam);
        CreatePart(root, PrimitiveType.Cube, "BackwaterFoamFar",
            new Vector3(37f, 0.09f, 46f), new Vector3(0.8f, 0.02f, 46f), foam);

        for (int i = 0; i < 4; i++)
        {
            var coveFloe = CreatePart(root, PrimitiveType.Cylinder, "CoveFloe" + i,
                new Vector3(16f + i * 6f, 0.12f, 32f + i * 9f),
                new Vector3(4f + (i % 2) * 2f, 0.07f, 3f + (i % 3) * 1.3f), snow);
            coveFloe.transform.localRotation = Quaternion.Euler(0f, i * 41f, 0f);
        }

        // Льдины в протоке
        for (int i = 0; i < 5; i++)
        {
            var floe = CreatePart(root, PrimitiveType.Cylinder, "IceFloe" + i,
                new Vector3(25.5f + (i % 2) * 3f, 0.12f, -46f + i * 23f),
                new Vector3(4.5f + (i % 3) * 1.4f, 0.07f, 3.4f + (i % 2) * 1.4f), snow);
            floe.transform.localRotation = Quaternion.Euler(0f, i * 33f, 0f);
        }

        // Основание острова: ледяная отмель, камни и снег.
        CreatePart(root, PrimitiveType.Cylinder, "IslandIce",
            new Vector3(0f, 0.28f, 0f), new Vector3(50f, 0.28f, 68f), iceShelf);
        CreatePart(root, PrimitiveType.Cylinder, "IslandRock",
            new Vector3(0f, 0.62f, 0f), new Vector3(44f, 0.4f, 60f), rock);
        CreatePart(root, PrimitiveType.Cylinder, "IslandSnow",
            new Vector3(0f, 1.1f, 0f), new Vector3(42f, 0.45f, 57f), snow);

        // Сугробы на острове
        var rnd = new System.Random(91);
        for (int i = 0; i < 5; i++)
        {
            float mx = (float)(rnd.NextDouble() * 28.0 - 14.0);
            float mz = (float)(rnd.NextDouble() * 42.0 - 21.0);
            CreatePart(root, PrimitiveType.Sphere, "IslandMound" + i,
                new Vector3(mx, 1.45f, mz),
                new Vector3(8.5f + (float)rnd.NextDouble() * 3f, 1.3f,
                    7.5f + (float)rnd.NextDouble() * 3f), snow);
        }

        // Высокие ели на острове
        Vector3[] treeSpots =
        {
            new Vector3(-8f, 0f, -16f),
            new Vector3(4f, 0f, -10f),
            new Vector3(-2f, 0f, -2f),
            new Vector3(9f, 0f, 4f),
            new Vector3(-10f, 0f, 6f),
            new Vector3(1f, 0f, 12f),
            new Vector3(13f, 0f, -6f),
            new Vector3(-4f, 0f, 18f),
            new Vector3(6f, 0f, -20f)
        };

        for (int i = 0; i < treeSpots.Length; i++)
        {
            Vector3 world = center + treeSpots[i];
            world.y = 1.45f;
            float scale = 1.1f + (i % 4) * 0.35f;
            CreateTallSpruce(root, world, scale, bark,
                i % 2 == 0 ? needles : needlesLight, snow);
        }
    }

    private static void CreateBuilding(Transform parent, Vector3 basePos, Vector3 size, int side,
        Material facade, Material roof, Material snow, Material window, System.Random rnd)
    {
        CreateBox(parent, "Building", basePos + Vector3.up * (size.y * 0.5f), size, facade);
        CreateBox(parent, "BuildingRoof", basePos + Vector3.up * (size.y + 0.6f), new Vector3(size.x + 1.4f, 1.2f, size.z + 1.4f), roof);
        CreateBox(parent, "BuildingRoofSnow", basePos + Vector3.up * (size.y + 1.35f), new Vector3(size.x + 0.6f, 0.3f, size.z + 0.6f), snow);

        int rows = Mathf.Max(2, Mathf.FloorToInt(size.y / 7f));
        int cols = Mathf.Max(3, Mathf.FloorToInt(size.z / 8f));
        float faceX = basePos.x - side * (size.x * 0.5f + 0.05f);

        for (int r = 0; r < rows; r++)
        {
            float y = basePos.y + 5f + r * (size.y - 7f) / Mathf.Max(1, rows - 1);
            for (int c = 0; c < cols; c++)
            {
                if (rnd.NextDouble() < 0.18) continue;

                float z = basePos.z - size.z * 0.5f + 5f + c * (size.z - 10f) / Mathf.Max(1, cols - 1);
                CreateBox(parent, "Window", new Vector3(faceX, y, z), new Vector3(0.25f, 2.6f, 2.6f), window);
            }
        }
    }

    private static void CreateCathedral(Transform parent, Vector3 basePos, Material stone, Material trim,
        Material gold, Material dome, Material window)
    {
        CreateBox(parent, "Cathedral", basePos + Vector3.up * 15f, new Vector3(30f, 30f, 30f), stone);
        CreateBox(parent, "CathedralTrim", basePos + Vector3.up * 30.4f, new Vector3(31.5f, 1.2f, 31.5f), trim);

        CreatePrimitive(parent, PrimitiveType.Cylinder, "Drum", basePos + Vector3.up * 36f, new Vector3(16f, 5f, 16f), stone);
        CreatePrimitive(parent, PrimitiveType.Sphere, "Dome", basePos + Vector3.up * 44f, new Vector3(17f, 17f, 17f), gold);

        CreatePrimitive(parent, PrimitiveType.Cylinder, "BellTower", basePos + new Vector3(0f, 33f, 22f), new Vector3(9f, 19f, 9f), stone);
        CreatePrimitive(parent, PrimitiveType.Sphere, "BellDome", basePos + new Vector3(0f, 56.5f, 22f), new Vector3(10.5f, 10.5f, 10.5f), dome);

        for (int i = -1; i <= 1; i += 2)
        {
            CreateBox(parent, "Arch", basePos + new Vector3(0f, 5f, i * 15.2f), new Vector3(0.3f, 8f, 4f), window);
        }
    }

    // ===== Речной порт, устье Оми и фигура В.П. Хоценко =====

    private void CreateRiverPort()
    {
        var root = new GameObject("RiverPort").transform;

        Material concrete = CreateMaterial(new Color(0.42f, 0.45f, 0.5f), 0f, 0.1f);
        Material metal = CreateMaterial(new Color(0.45f, 0.48f, 0.52f), 0.6f, 0.4f);
        Material rust = CreateMaterial(new Color(0.55f, 0.3f, 0.2f), 0.3f, 0.25f);
        Material warehouse = CreateMaterial(new Color(0.62f, 0.55f, 0.45f), 0f, 0.1f);
        Material roof = CreateMaterial(new Color(0.3f, 0.32f, 0.36f), 0f, 0.15f);
        Material snow = CreateMaterial(new Color(0.93f, 0.96f, 1f), 0f, 0.05f);
        Material glass = CreateUnlitColor(new Color(0.95f, 0.85f, 0.6f));

        // Причал у берега
        CreateSolidBox(root, "Pier", new Vector3(-142f, 1.1f, -250f), new Vector3(92f, 2.2f, 130f), concrete);

        // Склады
        for (int i = 0; i < 3; i++)
        {
            float z = -195f - i * 55f;
            float h = 14f + (i % 2) * 5f;
            CreateBox(root, "Warehouse", new Vector3(-245f, 7.4f + h * 0.5f, z), new Vector3(62f, h, 44f), warehouse);
            CreateBox(root, "WarehouseRoof", new Vector3(-245f, 7.4f + h + 0.8f, z), new Vector3(66f, 1.6f, 48f), roof);
            CreateBox(root, "WarehouseSnow", new Vector3(-245f, 7.4f + h + 1.7f, z), new Vector3(64f, 0.3f, 46f), snow);
        }

        // Портовые краны
        for (int i = 0; i < 3; i++)
        {
            float z = -205f - i * 55f;
            CreateSolidBox(root, "CraneBase", new Vector3(-220f, 8.4f, z), new Vector3(12f, 2f, 12f), concrete);
            CreatePrimitive(root, PrimitiveType.Cylinder, "CraneMast", new Vector3(-220f, 32f, z), new Vector3(4.4f, 23f, 4.4f), metal);
            CreateBox(root, "CraneJib", new Vector3(-206f, 56f, z), new Vector3(50f, 2f, 2.6f), metal);
            CreateBox(root, "CraneCabin", new Vector3(-216f, 52f, z), new Vector3(6f, 5f, 5f), glass);
            CreateBox(root, "CraneCable", new Vector3(-188f, 43f, z), new Vector3(0.4f, 24f, 0.4f), rust);
            CreateBox(root, "CraneHook", new Vector3(-188f, 30f, z), new Vector3(3.2f, 2f, 3.2f), rust);
        }

        // Контейнеры
        Color[] colors =
        {
            new Color(0.2f, 0.5f, 0.75f),
            new Color(0.75f, 0.3f, 0.2f),
            new Color(0.3f, 0.6f, 0.3f)
        };
        for (int i = 0; i < 9; i++)
        {
            var color = CreateMaterial(colors[i % colors.Length], 0.2f, 0.3f);
            float x = -172f + (i % 3) * 14f;
            float y = 8.6f + (i / 3 % 2) * 6.2f;
            float z = -320f - (i % 2) * 12f;
            CreateBox(root, "Container", new Vector3(x, y, z), new Vector3(12f, 5.8f, 6f), color);
        }
    }

    private void CreateOmMouth()
    {
        var root = new GameObject("OmRiver").transform;

        Material water = CreateUnlitColor(new Color(0.1f, 0.22f, 0.3f));
        Material snow = CreateMaterial(new Color(0.93f, 0.96f, 1f), 0f, 0.05f);
        Material iceEdge = CreateMaterial(new Color(0.75f, 0.87f, 0.96f), 0f, 0.4f);

        // Река Омь впадает в Иртыш у порта
        CreateBox(root, "OmWater", new Vector3(-150f, 0.07f, -120f), new Vector3(230f, 0.14f, 44f), water);
        CreateBox(root, "OmBankNear", new Vector3(-150f, 0.16f, -143f), new Vector3(230f, 0.3f, 8f), snow);
        CreateBox(root, "OmBankFar", new Vector3(-150f, 0.16f, -97f), new Vector3(230f, 0.3f, 8f), snow);
        CreateBox(root, "OmEdge", new Vector3(-36f, 0.09f, -120f), new Vector3(8f, 0.16f, 46f), iceEdge);
    }

    private void CreateKhotsenko()
    {
        var root = new GameObject("VitalyKhotsenko").transform;
        root.position = new Vector3(-162f, 7.4f, 22f);
        root.rotation = Quaternion.Euler(0f, -90f, 0f);

        Material suit = CreateMaterial(new Color(0.12f, 0.15f, 0.24f), 0f, 0.25f);
        Material shirt = CreateMaterial(new Color(0.95f, 0.95f, 0.95f), 0f, 0.1f);
        Material tie = CreateMaterial(new Color(0.55f, 0.08f, 0.12f), 0f, 0.15f);
        Material skin = CreateMaterial(new Color(0.86f, 0.68f, 0.56f), 0f, 0.1f);
        Material hair = CreateMaterial(new Color(0.25f, 0.22f, 0.2f), 0f, 0.1f);
        Material shoes = CreateMaterial(new Color(0.06f, 0.06f, 0.07f), 0f, 0.35f);

        CreatePart(root, PrimitiveType.Cube, "ShoeL", new Vector3(-0.16f, 0.06f, 0.05f), new Vector3(0.24f, 0.12f, 0.42f), shoes);
        CreatePart(root, PrimitiveType.Cube, "ShoeR", new Vector3(0.16f, 0.06f, 0.05f), new Vector3(0.24f, 0.12f, 0.42f), shoes);
        CreatePart(root, PrimitiveType.Cylinder, "LegL", new Vector3(-0.16f, 0.52f, 0f), new Vector3(0.24f, 0.44f, 0.24f), suit);
        CreatePart(root, PrimitiveType.Cylinder, "LegR", new Vector3(0.16f, 0.52f, 0f), new Vector3(0.24f, 0.44f, 0.24f), suit);
        CreatePart(root, PrimitiveType.Cube, "Torso", new Vector3(0f, 1.32f, 0f), new Vector3(0.62f, 0.66f, 0.34f), suit);
        CreatePart(root, PrimitiveType.Cube, "Shirt", new Vector3(0f, 1.38f, -0.16f), new Vector3(0.24f, 0.48f, 0.06f), shirt);
        CreatePart(root, PrimitiveType.Cube, "Tie", new Vector3(0f, 1.33f, -0.2f), new Vector3(0.08f, 0.4f, 0.03f), tie);
        CreatePart(root, PrimitiveType.Cylinder, "ArmL", new Vector3(-0.4f, 1.25f, 0f), new Vector3(0.18f, 0.36f, 0.18f), suit);
        CreatePart(root, PrimitiveType.Cylinder, "ArmR", new Vector3(0.4f, 1.25f, 0f), new Vector3(0.18f, 0.36f, 0.18f), suit);
        CreatePart(root, PrimitiveType.Sphere, "HandL", new Vector3(-0.4f, 0.88f, 0f), new Vector3(0.2f, 0.2f, 0.2f), skin);
        CreatePart(root, PrimitiveType.Sphere, "HandR", new Vector3(0.4f, 0.88f, 0f), new Vector3(0.2f, 0.2f, 0.2f), skin);
        CreatePart(root, PrimitiveType.Cylinder, "Neck", new Vector3(0f, 1.7f, 0f), new Vector3(0.16f, 0.07f, 0.16f), skin);
        CreatePart(root, PrimitiveType.Sphere, "Head", new Vector3(0f, 1.9f, 0f), new Vector3(0.36f, 0.4f, 0.36f), skin);
        CreatePart(root, PrimitiveType.Sphere, "Hair", new Vector3(0f, 1.98f, 0.02f), new Vector3(0.37f, 0.22f, 0.37f), hair);
    }

    private static GameObject CreatePart(Transform parent, PrimitiveType type, string name, Vector3 localPosition, Vector3 localScale, Material material)
    {
        var go = GameObject.CreatePrimitive(type);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPosition;
        go.transform.localScale = localScale;
        go.GetComponent<MeshRenderer>().sharedMaterial = material;
        Object.Destroy(go.GetComponent<Collider>());
        return go;
    }

    private static GameObject CreatePrimitive(Transform parent, PrimitiveType type, string name,
        Vector3 position, Vector3 scale, Material material)
    {
        var go = GameObject.CreatePrimitive(type);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.position = position;
        go.transform.localScale = scale;
        go.GetComponent<MeshRenderer>().sharedMaterial = material;
        Object.Destroy(go.GetComponent<Collider>());
        return go;
    }

    private static GameObject CreateSolidBox(Transform parent, string name, Vector3 position, Vector3 scale, Material material)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.position = position;
        go.transform.localScale = scale;
        go.GetComponent<MeshRenderer>().sharedMaterial = material;
        return go; // коллайдер нужен, чтобы игрок стоял на поверхности
    }

    private static GameObject CreateBox(Transform parent, string name, Vector3 position, Vector3 scale, Material material)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.position = position;
        go.transform.localScale = scale;
        go.GetComponent<MeshRenderer>().sharedMaterial = material;
        Object.Destroy(go.GetComponent<Collider>());
        return go;
    }

    private static void CreateTree(Transform parent, Vector3 position, float scale, Material bark, Material needles, Material snow)
    {
        var tree = new GameObject("Tree");
        tree.transform.SetParent(parent, false);
        tree.transform.position = position;
        tree.transform.localScale = Vector3.one * scale;

        var trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        trunk.name = "Trunk";
        trunk.transform.SetParent(tree.transform, false);
        trunk.transform.localPosition = new Vector3(0f, 1f, 0f);
        trunk.transform.localScale = new Vector3(0.28f, 1f, 0.28f);
        trunk.GetComponent<MeshRenderer>().sharedMaterial = bark;
        Object.Destroy(trunk.GetComponent<Collider>());

        CreateCone(tree.transform, "Crown", new Vector3(0f, 1.4f, 0f), 1.5f, 3.2f, needles);
        CreateCone(tree.transform, "Snow", new Vector3(0f, 2.5f, 0f), 1f, 2.2f, snow);
    }

    private static void CreateCone(Transform parent, string name, Vector3 localPosition, float radius, float height, Material material)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPosition;

        const int segments = 12;
        var vertices = new Vector3[segments + 1];
        var triangles = new int[segments * 3];
        vertices[0] = new Vector3(0f, height, 0f);
        for (int i = 0; i < segments; i++)
        {
            float a = i * Mathf.PI * 2f / segments;
            vertices[i + 1] = new Vector3(Mathf.Cos(a) * radius, 0f, Mathf.Sin(a) * radius);
        }
        for (int i = 0; i < segments; i++)
        {
            triangles[i * 3] = 0;
            triangles[i * 3 + 1] = 1 + (i + 1) % segments;
            triangles[i * 3 + 2] = 1 + i;
        }

        var mesh = new Mesh();
        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();

        go.AddComponent<MeshFilter>().mesh = mesh;
        go.AddComponent<MeshRenderer>().sharedMaterial = material;
    }

    private static void CreateLamp(Transform parent, Vector3 basePosition, float height, float bulb, Material poleMaterial, Material bulbMaterial)
    {
        var pole = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        pole.name = "LampPost";
        pole.transform.SetParent(parent, false);
        pole.transform.position = basePosition + Vector3.up * (height * 0.5f);
        pole.transform.localScale = new Vector3(0.16f, height * 0.5f, 0.16f);
        pole.GetComponent<MeshRenderer>().sharedMaterial = poleMaterial;
        Object.Destroy(pole.GetComponent<Collider>());

        var ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        ball.name = "LampBulb";
        ball.transform.SetParent(parent, false);
        ball.transform.position = basePosition + Vector3.up * height;
        ball.transform.localScale = Vector3.one * bulb;
        ball.GetComponent<MeshRenderer>().sharedMaterial = bulbMaterial;
        Object.Destroy(ball.GetComponent<Collider>());
    }

    private static Material CreateUnlitColor(Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
        if (shader == null) shader = Shader.Find("Unlit/Color");

        var material = new Material(shader);
        if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
        if (material.HasProperty("_Color")) material.SetColor("_Color", color);
        return material;
    }

    private static Material CreatePhotoMaterial(Texture2D texture)
    {
        Material material = CreateUnlitColor(new Color(0.78f, 0.84f, 0.95f));
        if (material.HasProperty("_BaseMap")) material.SetTexture("_BaseMap", texture);
        if (material.HasProperty("_MainTex")) material.SetTexture("_MainTex", texture);
        if (material.HasProperty("_Cull")) material.SetFloat("_Cull", 0f);
        return material;
    }
}
