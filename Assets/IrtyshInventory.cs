using UnityEngine;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// ===== Красивый инвентарь: мармышки, подсачек, бур =====
public partial class IrtyshGame
{
    private static readonly string[] JigNames = { "Мотыль", "Балансир", "Чёртик" };
    private static readonly string[] JigNotes =
    {
        "мелкая рыба, частые поклёвки",
        "хищник: судак, щука, налим",
        "крупная рыба: лещ, язь, стерлядь"
    };

    private static readonly Color[] JigColors =
    {
        new Color(0.9f, 0.55f, 0.25f),
        new Color(0.35f, 0.75f, 0.95f),
        new Color(0.75f, 0.45f, 0.95f)
    };

    private GameObject inventoryPanel;
    private Text gearText;
    private bool inventoryVisible;
    private bool inventoryBuilt;
    private int selectedJig;
    private bool hasNet = true;

    private Image[] jigCardImages;
    private Image[] jigCardBorders;
    private Text[] jigCardNames;
    private Text inventoryMoneyText;
    private Text netStatusText;
    private Text drillStatusText;

    private string toastMessage = "";
    private Color toastColor = Color.white;
    private float toastTimer;

    private void UpdateInventory()
    {
        EnsureInventoryUI();

        bool toggle = false;
        int jig = -1;
        bool toggleNet = false;
        bool drill = false;

#if ENABLE_INPUT_SYSTEM
        var kb = Keyboard.current;
        if (kb != null)
        {
            toggle = kb.iKey.wasPressedThisFrame;
            if (kb.digit1Key.wasPressedThisFrame) jig = 0;
            if (kb.digit2Key.wasPressedThisFrame) jig = 1;
            if (kb.digit3Key.wasPressedThisFrame) jig = 2;
            toggleNet = kb.digit4Key.wasPressedThisFrame;
            drill = kb.fKey.wasPressedThisFrame;
        }
#else
        toggle = Input.GetKeyDown(KeyCode.I);
        if (Input.GetKeyDown(KeyCode.Alpha1)) jig = 0;
        if (Input.GetKeyDown(KeyCode.Alpha2)) jig = 1;
        if (Input.GetKeyDown(KeyCode.Alpha3)) jig = 2;
        toggleNet = Input.GetKeyDown(KeyCode.Alpha4);
        drill = Input.GetKeyDown(KeyCode.F);
#endif

        if (toggle && inventoryPanel != null)
        {
            inventoryVisible = !inventoryVisible;
            inventoryPanel.SetActive(inventoryVisible);
            if (inventoryVisible) RefreshInventory();
        }

        if (jig >= 0 && jig != selectedJig)
        {
            selectedJig = jig;
            if (fishingState == FishingState.Idle)
                ShowToast("Снасть: " + JigNames[jig] + " — " + JigNotes[jig], new Color(0.75f, 0.9f, 1f));
            if (inventoryVisible) RefreshInventory();
        }

        if (toggleNet)
        {
            hasNet = !hasNet;
            if (fishingState == FishingState.Idle)
                ShowToast(hasNet ? "Подсачек взят" : "Подсачек убран", new Color(0.75f, 0.9f, 1f));
            if (inventoryVisible) RefreshInventory();
        }

        if (drill) TryDrillHole();

        if (toastTimer > 0f)
        {
            toastTimer -= Time.deltaTime;
            if (fishingState == FishingState.Idle)
            {
                SetStatus(toastMessage, toastColor);
                SetHint("");
            }
        }

        RefreshGear();
    }

    private void EnsureInventoryUI()
    {
        if (inventoryBuilt) return;

        var canvasGO = GameObject.Find("Canvas");
        if (canvasGO == null) return;

        // Подсказка по снасти внизу справа
        gearText = CreateText(canvasGO.transform, "Gear", "", 22,
            new Color(0.84f, 0.9f, 0.98f, 0.97f));
        gearText.alignment = TextAnchor.MiddleRight;
        var gearOutline = gearText.gameObject.AddComponent<Outline>();
        gearOutline.effectColor = new Color(0f, 0f, 0f, 0.85f);
        gearOutline.effectDistance = new Vector2(2f, -2f);
        var gearRect = gearText.rectTransform;
        gearRect.anchorMin = new Vector2(1f, 0f);
        gearRect.anchorMax = new Vector2(1f, 0f);
        gearRect.pivot = new Vector2(1f, 0f);
        gearRect.sizeDelta = new Vector2(1200f, 32f);
        gearRect.anchoredPosition = new Vector2(-30f, 68f);

        // ===== Панель инвентаря =====
        var panel = new GameObject("InventoryPanel", typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(canvasGO.transform, false);
        inventoryPanel = panel;

        var panelRect = (RectTransform)panel.transform;
        panelRect.anchorMin = new Vector2(1f, 0.5f);
        panelRect.anchorMax = new Vector2(1f, 0.5f);
        panelRect.pivot = new Vector2(1f, 0.5f);
        panelRect.sizeDelta = new Vector2(780f, 520f);
        panelRect.anchoredPosition = new Vector2(-30f, 20f);

        var panelImage = panel.GetComponent<Image>();
        panelImage.sprite = GetRoundedSprite();
        panelImage.type = Image.Type.Sliced;
        panelImage.color = new Color(0.035f, 0.075f, 0.13f, 0.95f);
        panelImage.raycastTarget = false;

        // Золотая окантовка панели
        Color borderColor = new Color(0.9f, 0.72f, 0.3f, 0.5f);

        var borderTop = CreateImage(panel.transform, "BorderTop", borderColor);
        borderTop.rectTransform.anchorMin = new Vector2(0f, 1f);
        borderTop.rectTransform.anchorMax = new Vector2(1f, 1f);
        borderTop.rectTransform.offsetMin = new Vector2(24f, -2f);
        borderTop.rectTransform.offsetMax = new Vector2(-24f, 0f);

        var borderBottom = CreateImage(panel.transform, "BorderBottom", borderColor);
        borderBottom.rectTransform.anchorMin = new Vector2(0f, 0f);
        borderBottom.rectTransform.anchorMax = new Vector2(1f, 0f);
        borderBottom.rectTransform.offsetMin = new Vector2(24f, 0f);
        borderBottom.rectTransform.offsetMax = new Vector2(-24f, 2f);

        var borderLeft = CreateImage(panel.transform, "BorderLeft", borderColor);
        borderLeft.rectTransform.anchorMin = new Vector2(0f, 0f);
        borderLeft.rectTransform.anchorMax = new Vector2(0f, 1f);
        borderLeft.rectTransform.offsetMin = new Vector2(0f, 24f);
        borderLeft.rectTransform.offsetMax = new Vector2(2f, -24f);

        var borderRight = CreateImage(panel.transform, "BorderRight", borderColor);
        borderRight.rectTransform.anchorMin = new Vector2(1f, 0f);
        borderRight.rectTransform.anchorMax = new Vector2(1f, 1f);
        borderRight.rectTransform.offsetMin = new Vector2(-2f, 24f);
        borderRight.rectTransform.offsetMax = new Vector2(0f, -24f);

        var title = CreateText(panel.transform, "Title", "ИНВЕНТАРЬ", 36,
            new Color(1f, 0.84f, 0.38f));
        title.fontStyle = FontStyle.Bold;
        title.alignment = TextAnchor.MiddleLeft;
        Place(title.rectTransform, new Vector2(28f, -18f), new Vector2(420f, 48f));

        inventoryMoneyText = CreateText(panel.transform, "Money", "0 руб.", 30,
            new Color(1f, 0.9f, 0.55f));
        inventoryMoneyText.fontStyle = FontStyle.Bold;
        inventoryMoneyText.alignment = TextAnchor.MiddleRight;
        var moneyRect = inventoryMoneyText.rectTransform;
        moneyRect.anchorMin = new Vector2(1f, 1f);
        moneyRect.anchorMax = new Vector2(1f, 1f);
        moneyRect.pivot = new Vector2(1f, 1f);
        moneyRect.sizeDelta = new Vector2(300f, 48f);
        moneyRect.anchoredPosition = new Vector2(-28f, -18f);

        var accent = CreateImage(panel.transform, "Accent", new Color(0.9f, 0.72f, 0.3f, 0.7f));
        Place(accent.rectTransform, new Vector2(28f, -76f), new Vector2(724f, 2f));

        var jigSection = CreateText(panel.transform, "JigSection", "МАРМЫШКИ", 21,
            new Color(0.7f, 0.8f, 0.92f));
        jigSection.fontStyle = FontStyle.Bold;
        jigSection.alignment = TextAnchor.MiddleLeft;
        Place(jigSection.rectTransform, new Vector2(28f, -90f), new Vector2(400f, 28f));

        jigCardImages = new Image[3];
        jigCardBorders = new Image[3];
        jigCardNames = new Text[3];

        float[] cardX = { 24f, 274f, 524f };
        for (int i = 0; i < 3; i++)
        {
            var border = CreateRoundedImage(panel.transform, "JigBorder" + i,
                new Vector2(cardX[i] - 2f, -118f - 2f), new Vector2(230f, 174f),
                new Color(0.9f, 0.72f, 0.3f, 0f));
            jigCardBorders[i] = border;

            var card = CreateRoundedImage(panel.transform, "JigCard" + i,
                new Vector2(cardX[i], -118f), new Vector2(226f, 170f),
                new Color(0.06f, 0.11f, 0.18f, 0.98f));
            jigCardImages[i] = card;

            // Номер-клавиша
            var keyBg = CreateRoundedImage(panel.transform, "KeyBg" + i,
                new Vector2(cardX[i] + 14f, -132f), new Vector2(34f, 34f),
                new Color(0.02f, 0.05f, 0.1f, 0.95f));
            var keyText = CreateText(keyBg.transform, "Key", (i + 1).ToString(), 20,
                new Color(0.85f, 0.9f, 1f));
            keyText.fontStyle = FontStyle.Bold;
            Stretch(keyText.rectTransform);

            // Иконка мармышки
            var icon = CreateCircleImage(panel.transform, "JigIcon" + i,
                new Vector2(cardX[i] + 20f, -178f), new Vector2(54f, 54f), JigColors[i]);
            var shine = CreateCircleImage(panel.transform, "JigShine" + i,
                new Vector2(cardX[i] + 34f, -192f), new Vector2(20f, 20f),
                new Color(1f, 1f, 1f, 0.35f));
            shine.raycastTarget = false;
            icon.raycastTarget = false;

            var nameText = CreateText(panel.transform, "JigName" + i, JigNames[i], 24, Color.white);
            nameText.fontStyle = FontStyle.Bold;
            nameText.alignment = TextAnchor.MiddleLeft;
            Place(nameText.rectTransform, new Vector2(cardX[i] + 88f, -166f), new Vector2(126f, 34f));
            jigCardNames[i] = nameText;

            var note = CreateText(panel.transform, "JigNote" + i, JigNotes[i], 18,
                new Color(0.78f, 0.86f, 0.95f));
            note.alignment = TextAnchor.UpperLeft;
            note.horizontalOverflow = HorizontalWrapMode.Wrap;
            note.verticalOverflow = VerticalWrapMode.Truncate;
            Place(note.rectTransform, new Vector2(cardX[i] + 18f, -212f), new Vector2(192f, 64f));
        }

        var gearSection = CreateText(panel.transform, "GearSection", "СНАРЯЖЕНИЕ", 21,
            new Color(0.7f, 0.8f, 0.92f));
        gearSection.fontStyle = FontStyle.Bold;
        gearSection.alignment = TextAnchor.MiddleLeft;
        Place(gearSection.rectTransform, new Vector2(28f, -306f), new Vector2(400f, 28f));

        // Подсачек
        CreateRoundedImage(panel.transform, "NetCard",
            new Vector2(24f, -338f), new Vector2(360f, 104f), new Color(0.06f, 0.11f, 0.18f, 0.98f));
        var netName = CreateText(panel.transform, "NetName", "ПОДСАЧЕК", 24, Color.white);
        netName.fontStyle = FontStyle.Bold;
        netName.alignment = TextAnchor.MiddleLeft;
        Place(netName.rectTransform, new Vector2(40f, -350f), new Vector2(240f, 30f));
        netStatusText = CreateText(panel.transform, "NetStatus", "", 19, new Color(0.8f, 0.88f, 0.97f));
        netStatusText.alignment = TextAnchor.UpperLeft;
        netStatusText.horizontalOverflow = HorizontalWrapMode.Wrap;
        Place(netStatusText.rectTransform, new Vector2(40f, -384f), new Vector2(280f, 48f));
        var netKey = CreateText(panel.transform, "NetKey", "[4]", 20, new Color(1f, 0.84f, 0.38f));
        netKey.fontStyle = FontStyle.Bold;
        netKey.alignment = TextAnchor.MiddleRight;
        Place(netKey.rectTransform, new Vector2(300f, -350f), new Vector2(64f, 30f));

        // Бур
        CreateRoundedImage(panel.transform, "DrillCard",
            new Vector2(396f, -338f), new Vector2(360f, 104f), new Color(0.06f, 0.11f, 0.18f, 0.98f));
        var drillName = CreateText(panel.transform, "DrillName", "БУР", 24, Color.white);
        drillName.fontStyle = FontStyle.Bold;
        drillName.alignment = TextAnchor.MiddleLeft;
        Place(drillName.rectTransform, new Vector2(412f, -350f), new Vector2(240f, 30f));
        drillStatusText = CreateText(panel.transform, "DrillStatus", "", 19, new Color(0.8f, 0.88f, 0.97f));
        drillStatusText.alignment = TextAnchor.UpperLeft;
        drillStatusText.horizontalOverflow = HorizontalWrapMode.Wrap;
        Place(drillStatusText.rectTransform, new Vector2(412f, -384f), new Vector2(280f, 48f));
        var drillKey = CreateText(panel.transform, "DrillKey", "[F]", 20, new Color(1f, 0.84f, 0.38f));
        drillKey.fontStyle = FontStyle.Bold;
        drillKey.alignment = TextAnchor.MiddleRight;
        Place(drillKey.rectTransform, new Vector2(672f, -350f), new Vector2(64f, 30f));

        var footer = CreateText(panel.transform, "Footer",
            "1–3 — мармышка     4 — подсачек     F — бур     I — закрыть", 19,
            new Color(0.7f, 0.8f, 0.92f));
        footer.alignment = TextAnchor.MiddleCenter;
        var footerRect = footer.rectTransform;
        footerRect.anchorMin = new Vector2(0f, 0f);
        footerRect.anchorMax = new Vector2(1f, 0f);
        footerRect.pivot = new Vector2(0.5f, 0f);
        footerRect.sizeDelta = new Vector2(-40f, 30f);
        footerRect.anchoredPosition = new Vector2(0f, 14f);

        panel.SetActive(false);
        inventoryBuilt = true;
        RefreshInventory();
    }

    private void RefreshInventory()
    {
        if (!inventoryBuilt) return;

        for (int i = 0; i < 3; i++)
        {
            bool selected = i == selectedJig;
            if (jigCardBorders[i] != null)
                jigCardBorders[i].color = selected
                    ? new Color(0.95f, 0.76f, 0.32f, 0.95f)
                    : new Color(0.9f, 0.72f, 0.3f, 0f);
            if (jigCardImages[i] != null)
                jigCardImages[i].color = selected
                    ? new Color(0.15f, 0.23f, 0.31f, 1f)
                    : new Color(0.06f, 0.11f, 0.18f, 0.98f);
            if (jigCardNames[i] != null)
                jigCardNames[i].color = selected ? new Color(1f, 0.86f, 0.45f) : Color.white;
        }

        if (inventoryMoneyText != null) inventoryMoneyText.text = money + " руб.";

        if (netStatusText != null)
            netStatusText.text = hasNet
                ? "Взят — нужен для рыбы тяжелее 1.2 кг"
                : "Убран — крупная рыба может сойти";

        if (drillStatusText != null)
            drillStatusText.text = "Пробурить новую лунку\n" + holes.Count + "/" + MaxHoles;
    }

    private void ShowToast(string text, Color color)
    {
        toastMessage = text;
        toastColor = color;
        toastTimer = 2.5f;
    }

    private void RefreshGear()
    {
        if (gearText == null) return;

        string s = money + " руб."
            + "   •   Удочка: ур. " + rodLevel
            + "   •   Снасть: " + JigNames[selectedJig]
            + "   •   Лунок: " + holes.Count + "/" + MaxHoles;

        if (attemptCooldown > 0f)
            s += "   •   Отдых: " + Mathf.CeilToInt(attemptCooldown) + " с";

        gearText.text = s;
    }

    // ===== Общие UI-хелперы =====

    private static Sprite roundedSpriteCache;

    private static Sprite GetRoundedSprite()
    {
        if (roundedSpriteCache != null) return roundedSpriteCache;

        const int size = 64;
        const int radius = 16;
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;

        var pixels = new Color32[size * size];
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = Mathf.Max(radius - x, 0f, x - (size - 1 - radius));
                float dy = Mathf.Max(radius - y, 0f, y - (size - 1 - radius));
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                float a = Mathf.Clamp01(radius - d + 0.5f);
                pixels[y * size + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(a * 255f));
            }
        }

        tex.SetPixels32(pixels);
        tex.Apply(false, false);

        roundedSpriteCache = Sprite.Create(tex, new Rect(0f, 0f, size, size),
            new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect,
            new Vector4(radius, radius, radius, radius));
        return roundedSpriteCache;
    }

    private static Image CreateRoundedImage(Transform parent, string name, Vector2 position,
        Vector2 size, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);

        var rect = (RectTransform)go.transform;
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        var image = go.GetComponent<Image>();
        image.sprite = GetRoundedSprite();
        image.type = Image.Type.Sliced;
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    private static RectTransform CreateRoundedPanel(Transform parent, string name, Vector2 position,
        Vector2 size, Color color)
    {
        var image = CreateRoundedImage(parent, name, position, size, color);
        var rect = image.rectTransform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.offsetMin = new Vector2(-2f, -2f);
        rect.offsetMax = new Vector2(2f, 2f);
        return rect;
    }

    private static Sprite circleSpriteCache;

    private static Sprite GetCircleSprite()
    {
        if (circleSpriteCache != null) return circleSpriteCache;

        const int size = 64;
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;

        var pixels = new Color32[size * size];
        float center = (size - 1) * 0.5f;
        float radius = size * 0.5f - 1f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = x - center;
                float dy = y - center;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                float a = Mathf.Clamp01(radius - d + 0.5f);
                pixels[y * size + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(a * 255f));
            }
        }

        tex.SetPixels32(pixels);
        tex.Apply(false, false);
        circleSpriteCache = Sprite.Create(tex, new Rect(0f, 0f, size, size),
            new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
        return circleSpriteCache;
    }

    private static Image CreateCircleImage(Transform parent, string name, Vector2 position,
        Vector2 size, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);

        var rect = (RectTransform)go.transform;
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        var image = go.GetComponent<Image>();
        image.sprite = GetCircleSprite();
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    private static void Place(RectTransform rect, Vector2 position, Vector2 size)
    {
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }
}
