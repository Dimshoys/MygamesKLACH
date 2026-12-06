using UnityEngine;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// ===== Мини-карта Иртыша =====
public partial class IrtyshGame
{
    private const float MapHalfWidth = 77f;
    private const float MapHalfHeight = 150f;
    private const float MapWorldX = 170f;
    private const float MapWorldZ = 330f;

    private GameObject mapPanel;
    private RectTransform mapArea;
    private RectTransform mapPlayerMarker;
    private RectTransform mapShopMarker;
    private bool mapBuilt;
    private bool mapVisible = true;
    private int mapHoleCount = -1;

    private readonly System.Collections.Generic.List<RectTransform> mapHoleMarkers =
        new System.Collections.Generic.List<RectTransform>();

    private void UpdateMap()
    {
        EnsureMapUI();
        if (!mapBuilt) return;

        bool toggle = false;
#if ENABLE_INPUT_SYSTEM
        var kb = Keyboard.current;
        if (kb != null) toggle = kb.mKey.wasPressedThisFrame;
#else
        toggle = Input.GetKeyDown(KeyCode.M);
#endif

        if (toggle)
        {
            mapVisible = !mapVisible;
            mapPanel.SetActive(mapVisible);
        }

        if (!mapVisible) return;

        if (player != null && mapPlayerMarker != null)
        {
            mapPlayerMarker.anchoredPosition = WorldToMap(player.position);
            mapPlayerMarker.localRotation = Quaternion.Euler(0f, 0f, -player.eulerAngles.y);
        }

        if (mapShopMarker != null)
            mapShopMarker.anchoredPosition = WorldToMap(shopPosition);

        if (holes.Count != mapHoleCount) RebuildHoleMarkers();
    }

    private Vector2 WorldToMap(Vector3 world)
    {
        float x = Mathf.Clamp(world.x / MapWorldX, -1f, 1f) * MapHalfWidth;
        float y = Mathf.Clamp(world.z / MapWorldZ, -1f, 1f) * MapHalfHeight;
        return new Vector2(x, y);
    }

    private void EnsureMapUI()
    {
        if (mapBuilt) return;

        var canvasGO = GameObject.Find("Canvas");
        if (canvasGO == null) return;

        mapPanel = new GameObject("MapPanel", typeof(RectTransform), typeof(Image));
        mapPanel.transform.SetParent(canvasGO.transform, false);

        var panelRect = (RectTransform)mapPanel.transform;
        panelRect.anchorMin = new Vector2(0f, 1f);
        panelRect.anchorMax = new Vector2(0f, 1f);
        panelRect.pivot = new Vector2(0f, 1f);
        panelRect.sizeDelta = new Vector2(200f, 450f);
        panelRect.anchoredPosition = new Vector2(24f, -24f);

        var panelImage = mapPanel.GetComponent<Image>();
        panelImage.sprite = GetRoundedSprite();
        panelImage.type = Image.Type.Sliced;
        panelImage.color = new Color(0.03f, 0.07f, 0.13f, 0.9f);
        panelImage.raycastTarget = false;

        // Золотая окантовка
        Color borderColor = new Color(0.9f, 0.72f, 0.3f, 0.45f);
        var top = CreateImage(mapPanel.transform, "MapBorderTop", borderColor);
        top.rectTransform.anchorMin = new Vector2(0f, 1f);
        top.rectTransform.anchorMax = new Vector2(1f, 1f);
        top.rectTransform.offsetMin = new Vector2(16f, -2f);
        top.rectTransform.offsetMax = new Vector2(-16f, 0f);

        var bottom = CreateImage(mapPanel.transform, "MapBorderBottom", borderColor);
        bottom.rectTransform.anchorMin = new Vector2(0f, 0f);
        bottom.rectTransform.anchorMax = new Vector2(1f, 0f);
        bottom.rectTransform.offsetMin = new Vector2(16f, 0f);
        bottom.rectTransform.offsetMax = new Vector2(-16f, 2f);

        var title = CreateText(mapPanel.transform, "MapTitle", "КАРТА", 26,
            new Color(1f, 0.86f, 0.42f));
        title.fontStyle = FontStyle.Bold;
        title.alignment = TextAnchor.MiddleLeft;
        Place(title.rectTransform, new Vector2(16f, -10f), new Vector2(120f, 32f));
        MakeTextReadable(title, 1.5f);

        var hint = CreateText(mapPanel.transform, "MapHint", "[M]", 17,
            new Color(0.72f, 0.82f, 0.94f));
        hint.alignment = TextAnchor.MiddleRight;
        var hintRect = hint.rectTransform;
        hintRect.anchorMin = new Vector2(1f, 1f);
        hintRect.anchorMax = new Vector2(1f, 1f);
        hintRect.pivot = new Vector2(1f, 1f);
        hintRect.sizeDelta = new Vector2(60f, 30f);
        hintRect.anchoredPosition = new Vector2(-16f, -10f);

        // Поле карты
        var area = CreateRoundedImage(mapPanel.transform, "MapArea",
            new Vector2(23f, -46f), new Vector2(154f, 300f),
            new Color(0.55f, 0.72f, 0.82f, 0.45f));
        mapArea = area.rectTransform;

        // Берега
        AddMapEdge("BankLeft", true);
        AddMapEdge("BankRight", false);

        // Мост через Иртыш (z = 80)
        var bridge = CreateImage(mapArea, "Bridge", new Color(0.22f, 0.25f, 0.3f, 0.85f));
        var bridgeRect = bridge.rectTransform;
        bridgeRect.anchorMin = new Vector2(0.5f, 0.5f);
        bridgeRect.anchorMax = new Vector2(0.5f, 0.5f);
        bridgeRect.sizeDelta = new Vector2(154f, 5f);
        bridgeRect.anchoredPosition = new Vector2(0f, WorldToMap(new Vector3(0f, 0f, 80f)).y);

        // Речной порт (левый берег)
        var port = CreateRoundedImage(mapArea, "Port",
            new Vector2(6f, -0f), new Vector2(26f, 46f),
            new Color(0.32f, 0.35f, 0.4f, 0.9f));
        var portRect = port.rectTransform;
        portRect.anchorMin = new Vector2(0f, 0.5f);
        portRect.anchorMax = new Vector2(0f, 0.5f);
        portRect.pivot = new Vector2(0f, 0.5f);
        portRect.anchoredPosition = new Vector2(8f, WorldToMap(new Vector3(0f, 0f, -250f)).y);

        // Пирс у лавки на левом берегу
        var shopPier = CreateImage(mapArea, "ShopPier", new Color(0.58f, 0.42f, 0.25f, 0.95f));
        var shopPierRect = shopPier.rectTransform;
        shopPierRect.anchorMin = new Vector2(0.5f, 0.5f);
        shopPierRect.anchorMax = new Vector2(0.5f, 0.5f);
        shopPierRect.pivot = new Vector2(0.5f, 0.5f);
        shopPierRect.sizeDelta = new Vector2(18f, 4f);
        shopPierRect.anchoredPosition = WorldToMap(new Vector3(-131f, 0f, -26f));

        // Маркер магазина
        mapShopMarker = CreateCircleMarker(mapArea, "ShopMarker", 13f,
            new Color(1f, 0.8f, 0.3f, 1f), new Color(0.25f, 0.16f, 0.03f, 1f));
        mapShopMarker.anchoredPosition = WorldToMap(shopPosition);

        // Остров у правого берега
        var islandMarker = new GameObject("IslandMarker", typeof(RectTransform), typeof(Image));
        islandMarker.transform.SetParent(mapArea, false);
        var islandRect = (RectTransform)islandMarker.transform;
        islandRect.anchorMin = new Vector2(0.5f, 0.5f);
        islandRect.anchorMax = new Vector2(0.5f, 0.5f);
        islandRect.pivot = new Vector2(0.5f, 0.5f);
        islandRect.sizeDelta = new Vector2(17f, 26f);
        islandRect.anchoredPosition = WorldToMap(new Vector3(118f, 0f, -30f));

        var islandImage = islandMarker.GetComponent<Image>();
        islandImage.sprite = GetRoundedSprite();
        islandImage.type = Image.Type.Sliced;
        islandImage.color = new Color(0.32f, 0.56f, 0.42f, 1f);
        islandImage.raycastTarget = false;

        // Маркер игрока
        var playerMarker = new GameObject("PlayerMarker", typeof(RectTransform));
        playerMarker.transform.SetParent(mapArea, false);
        mapPlayerMarker = (RectTransform)playerMarker.transform;
        mapPlayerMarker.anchorMin = new Vector2(0.5f, 0.5f);
        mapPlayerMarker.anchorMax = new Vector2(0.5f, 0.5f);
        mapPlayerMarker.pivot = new Vector2(0.5f, 0.5f);
        mapPlayerMarker.sizeDelta = new Vector2(18f, 18f);

        var halo = CreateCircleImage(playerMarker.transform, "Halo",
            new Vector2(0f, 0f), new Vector2(17f, 17f), new Color(1f, 1f, 1f, 0.85f));
        CenterMarker(halo.rectTransform);

        var arrow = new GameObject("Arrow", typeof(RectTransform), typeof(Image));
        arrow.transform.SetParent(playerMarker.transform, false);
        var arrowRect = (RectTransform)arrow.transform;
        CenterMarker(arrowRect);
        arrowRect.sizeDelta = new Vector2(13f, 13f);
        var arrowImage = arrow.GetComponent<Image>();
        arrowImage.sprite = GetTriangleSprite();
        arrowImage.color = new Color(0.9f, 0.16f, 0.12f, 1f);
        arrowImage.raycastTarget = false;

        // Легенда
        var legend = CreateText(mapPanel.transform, "MapLegend",
            "Красная стрелка — вы\nЖёлтая точка — лавка\nБелые кружки — лунки\nЗелёное пятно — остров", 15,
            new Color(0.76f, 0.84f, 0.94f));
        legend.alignment = TextAnchor.MiddleCenter;
        legend.lineSpacing = 1.05f;
        MakeTextReadable(legend, 1.2f);
        var legendRect = legend.rectTransform;
        legendRect.anchorMin = new Vector2(0f, 0f);
        legendRect.anchorMax = new Vector2(1f, 0f);
        legendRect.pivot = new Vector2(0.5f, 0f);
        legendRect.sizeDelta = new Vector2(-20f, 80f);
        legendRect.anchoredPosition = new Vector2(0f, 8f);

        RebuildHoleMarkers();
        mapBuilt = true;
    }

    private void AddMapEdge(string name, bool left)
    {
        var edge = CreateImage(mapArea, name, new Color(0.24f, 0.26f, 0.3f, 0.7f));
        var rect = edge.rectTransform;
        float anchorX = left ? 0f : 1f;

        rect.anchorMin = new Vector2(anchorX, 0f);
        rect.anchorMax = new Vector2(anchorX, 1f);
        rect.pivot = new Vector2(anchorX, 0.5f);
        rect.sizeDelta = new Vector2(6f, -16f);
        rect.anchoredPosition = new Vector2(left ? 7f : -7f, 0f);
    }

    private RectTransform CreateCircleMarker(Transform parent, string name, float size,
        Color color, Color centerColor)
    {
        var container = new GameObject(name, typeof(RectTransform));
        container.transform.SetParent(parent, false);
        var rect = (RectTransform)container.transform;
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(size, size);

        var ring = CreateCircleImage(container.transform, "Ring", Vector2.zero,
            new Vector2(size, size), color);
        CenterMarker(ring.rectTransform);

        var center = CreateCircleImage(container.transform, "Center", Vector2.zero,
            new Vector2(size * 0.55f, size * 0.55f), centerColor);
        CenterMarker(center.rectTransform);

        return rect;
    }

    private static void CenterMarker(RectTransform rect)
    {
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = Vector2.zero;
    }

    private void RebuildHoleMarkers()
    {
        for (int i = 0; i < mapHoleMarkers.Count; i++)
        {
            if (mapHoleMarkers[i] != null) Object.Destroy(mapHoleMarkers[i].gameObject);
        }
        mapHoleMarkers.Clear();

        for (int i = 0; i < holes.Count; i++)
        {
            var marker = CreateCircleMarker(mapArea, "HoleMarker", 11f,
                new Color(1f, 1f, 1f, 0.95f), new Color(0.06f, 0.16f, 0.26f, 1f));
            marker.anchoredPosition = WorldToMap(holes[i]);
            mapHoleMarkers.Add(marker);
        }

        if (mapShopMarker != null) mapShopMarker.SetAsLastSibling();
        if (mapPlayerMarker != null) mapPlayerMarker.SetAsLastSibling();

        mapHoleCount = holes.Count;
    }

    private static Sprite mapTriangleSprite;

    private static Sprite GetTriangleSprite()
    {
        if (mapTriangleSprite != null) return mapTriangleSprite;

        const int size = 64;
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;

        var pixels = new Color32[size * size];
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float u = (x + 0.5f) / size;
                float v = (y + 0.5f) / size;
                float halfWidth = 0.42f * (0.94f - v) / 0.86f;
                bool inside = v >= 0.08f && v <= 0.94f && Mathf.Abs(u - 0.5f) <= halfWidth;
                pixels[y * size + x] = new Color32(255, 255, 255, inside ? (byte)255 : (byte)0);
            }
        }

        tex.SetPixels32(pixels);
        tex.Apply(false, false);
        mapTriangleSprite = Sprite.Create(tex, new Rect(0f, 0f, size, size),
            new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
        return mapTriangleSprite;
    }
}
