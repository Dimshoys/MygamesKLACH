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
        Material metal = CreateMaterial(new Color(0.18f, 0.2f, 0.24f), 0.5f, 0.35f);
        Material bark = CreateMaterial(new Color(0.2f, 0.14f, 0.1f), 0f, 0.05f);
        Material treeDark = CreateMaterial(new Color(0.08f, 0.2f, 0.16f), 0f, 0.05f);
        Material lamp = CreateUnlitColor(new Color(1f, 0.93f, 0.72f));

        for (int side = -1; side <= 1; side += 2)
        {
            float bankX = 185f * side;
            float edgeX = 150f * side;

            CreateBox(root, "Bank", new Vector3(bankX, 3.5f, 0f), new Vector3(70f, 7f, 700f), concrete);
            CreateBox(root, "BankSnow", new Vector3(bankX, 7.2f, 0f), new Vector3(70f, 0.4f, 700f), snow);
            CreateBox(root, "BankWall", new Vector3(edgeX, 3.5f, 0f), new Vector3(4f, 7f, 700f), wall);

            float railX = edgeX - side * 2.5f;
            CreateBox(root, "Parapet", new Vector3(railX, 8f, 0f), new Vector3(0.6f, 0.9f, 700f), wall);
            CreateBox(root, "Rail", new Vector3(railX, 8.95f, 0f), new Vector3(0.12f, 0.12f, 700f), metal);
            for (float z = -340f; z <= 340f; z += 20f)
            {
                CreateBox(root, "RailPost", new Vector3(railX, 8.5f, z), new Vector3(0.14f, 1f, 0.14f), metal);
            }

            for (float z = -320f; z <= 320f; z += 34f)
            {
                float treeX = bankX + side * 22f;
                float s = 0.8f + Mathf.Abs(Mathf.Sin(z * 0.11f)) * 0.35f;
                CreateTree(root, new Vector3(treeX, 7.4f, z), s, bark, treeDark, snow);
            }

            for (float z = -300f; z <= 300f; z += 60f)
            {
                CreateLamp(root, new Vector3(railX - side * 4f, 7.4f, z), 5f, 0.9f, metal, lamp);
            }

            CreateStairs(root, side, 40f, wall, snow);
        }
    }

    private static void CreateStairs(Transform parent, int side, float z, Material wall, Material snow)
    {
        for (int i = 0; i < 8; i++)
        {
            float x = side * (150f - i * 2f);
            float y = 6.8f - i * 0.85f;
            CreateBox(parent, "Step", new Vector3(x, y, z), new Vector3(2.2f, 0.85f, 10f), i % 2 == 0 ? snow : wall);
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
        // Одна длинная фотография справа — вид в сторону Речного вокзала
        Texture2D texture = Resources.Load<Texture2D>("Omsk/panorama_right");
        if (texture == null) return;

        texture.wrapMode = TextureWrapMode.Clamp;
        texture.filterMode = FilterMode.Trilinear;
        texture.anisoLevel = 4;

        var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
        quad.name = "OmskPanorama_Right";
        quad.transform.position = new Vector3(232f, 65f, 0f);
        quad.transform.rotation = Quaternion.LookRotation(Vector3.left, Vector3.up);
        quad.transform.localScale = new Vector3(650f, 130f, 1f);

        quad.GetComponent<MeshRenderer>().sharedMaterial = CreatePhotoMaterial(texture);
        Object.Destroy(quad.GetComponent<Collider>());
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
