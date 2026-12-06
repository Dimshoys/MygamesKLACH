using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// ===== Стартовое меню =====
public partial class IrtyshGame
{
    private bool menuOpen = true;
    private GameObject menuCanvas;
    private GameObject gameCanvas;
    private GameObject menuControlsPanel;

    private readonly List<RectTransform> menuSnowflakes = new List<RectTransform>();
    private readonly List<float> menuSnowSpeeds = new List<float>();
    private float menuSnowAreaWidth = 1920f;
    private float menuSnowAreaHeight = 1080f;

    private void BuildMenu()
    {
        var canvasGO = new GameObject("MenuCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasGO.transform.SetParent(null);
        menuCanvas = canvasGO;

        var canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 500;

        var scaler = canvasGO.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        // Фон-градиент
        var background = CreateImage(canvasGO.transform, "MenuBackground", Color.white);
        background.sprite = CreateGradientSprite(
            new Color(0.02f, 0.06f, 0.14f, 0.94f),
            new Color(0.01f, 0.03f, 0.08f, 0.98f));
        background.type = Image.Type.Simple;
        Stretch(background.rectTransform);

        // Декоративная полоса сверху
        var topLine = CreateImage(canvasGO.transform, "TopLine", new Color(0.9f, 0.73f, 0.32f, 0.7f));
        topLine.rectTransform.anchorMin = new Vector2(0f, 1f);
        topLine.rectTransform.anchorMax = new Vector2(1f, 1f);
        topLine.rectTransform.offsetMin = new Vector2(0f, -4f);
        topLine.rectTransform.offsetMax = Vector2.zero;

        // Заголовок
        var title = CreateText(canvasGO.transform, "MenuTitle", "ИРТЫШ", 128, Color.white);
        title.fontStyle = FontStyle.Bold;
        var titleOutline = title.gameObject.AddComponent<Outline>();
        titleOutline.effectColor = new Color(0.55f, 0.4f, 0.12f, 0.9f);
        titleOutline.effectDistance = new Vector2(3f, -3f);
        var titleShadow = title.gameObject.AddComponent<Shadow>();
        titleShadow.effectColor = new Color(0f, 0f, 0f, 0.65f);
        titleShadow.effectDistance = new Vector2(5f, -6f);
        var titleRect = title.rectTransform;
        titleRect.anchorMin = new Vector2(0.5f, 0.5f);
        titleRect.anchorMax = new Vector2(0.5f, 0.5f);
        titleRect.pivot = new Vector2(0.5f, 0.5f);
        titleRect.sizeDelta = new Vector2(1200f, 180f);
        titleRect.anchoredPosition = new Vector2(0f, 250f);

        var subtitle = CreateText(canvasGO.transform, "MenuSubtitle", "З И М Н Я Я   Р Ы Б А Л К А", 40,
            new Color(0.78f, 0.9f, 1f));
        subtitle.fontStyle = FontStyle.Bold;
        MakeTextReadable(subtitle, 1.5f);
        var subtitleRect = subtitle.rectTransform;
        subtitleRect.anchorMin = new Vector2(0.5f, 0.5f);
        subtitleRect.anchorMax = new Vector2(0.5f, 0.5f);
        subtitleRect.pivot = new Vector2(0.5f, 0.5f);
        subtitleRect.sizeDelta = new Vector2(1200f, 70f);
        subtitleRect.anchoredPosition = new Vector2(0f, 155f);

        var badge = CreateText(canvasGO.transform, "MenuBadge", "ОМСК  •  РЕКА ИРТЫШ", 26,
            new Color(0.68f, 0.78f, 0.9f));
        var badgeRect = badge.rectTransform;
        badgeRect.anchorMin = new Vector2(0.5f, 0.5f);
        badgeRect.anchorMax = new Vector2(0.5f, 0.5f);
        badgeRect.pivot = new Vector2(0.5f, 0.5f);
        badgeRect.sizeDelta = new Vector2(800f, 40f);
        badgeRect.anchoredPosition = new Vector2(0f, 105f);

        var line = CreateImage(canvasGO.transform, "MenuLine", new Color(0.9f, 0.73f, 0.32f, 0.65f));
        line.rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
        line.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        line.rectTransform.pivot = new Vector2(0.5f, 0.5f);
        line.rectTransform.sizeDelta = new Vector2(420f, 2f);
        line.rectTransform.anchoredPosition = new Vector2(0f, 65f);

        // Кнопки
        CreateMenuButton(canvasGO.transform, "PlayButton", "ИГРАТЬ", new Vector2(0f, -30f),
            new Vector2(360f, 70f), new Color(0.14f, 0.38f, 0.26f), StartGame);

        CreateMenuButton(canvasGO.transform, "HelpButton", "КАК ИГРАТЬ", new Vector2(0f, -120f),
            new Vector2(360f, 62f), new Color(0.13f, 0.25f, 0.42f), ToggleControls);

        CreateMenuButton(canvasGO.transform, "QuitButton", "ВЫХОД", new Vector2(0f, -202f),
            new Vector2(360f, 58f), new Color(0.15f, 0.16f, 0.2f), QuitGame);

        var footer = CreateText(canvasGO.transform, "MenuFooter", "Зимняя рыбалка на Иртыше", 20,
            new Color(0.64f, 0.74f, 0.86f));
        var footerRect = footer.rectTransform;
        footerRect.anchorMin = new Vector2(0.5f, 0f);
        footerRect.anchorMax = new Vector2(0.5f, 0f);
        footerRect.pivot = new Vector2(0.5f, 0f);
        footerRect.sizeDelta = new Vector2(700f, 30f);
        footerRect.anchoredPosition = new Vector2(0f, 28f);

        BuildMenuSnow(canvasGO.transform);
        BuildControlsOverlay(canvasGO.transform);

        gameCanvas = GameObject.Find("Canvas");
        if (gameCanvas != null) gameCanvas.SetActive(false);

        SetPlayerControl(false);
        menuOpen = true;
    }

    private void BuildControlsOverlay(Transform parent)
    {
        menuControlsPanel = new GameObject("ControlsOverlay", typeof(RectTransform), typeof(Image));
        menuControlsPanel.transform.SetParent(parent, false);

        var panelRect = (RectTransform)menuControlsPanel.transform;
        panelRect.anchorMin = new Vector2(0.5f, 0.5f);
        panelRect.anchorMax = new Vector2(0.5f, 0.5f);
        panelRect.pivot = new Vector2(0.5f, 0.5f);
        panelRect.sizeDelta = new Vector2(980f, 780f);
        panelRect.anchoredPosition = new Vector2(0f, 0f);

        var image = menuControlsPanel.GetComponent<Image>();
        image.sprite = GetRoundedSprite();
        image.type = Image.Type.Sliced;
        image.color = new Color(0.03f, 0.07f, 0.13f, 0.99f);

        var title = CreateText(menuControlsPanel.transform, "HelpTitle", "КАК ИГРАТЬ", 36,
            new Color(1f, 0.84f, 0.38f));
        title.fontStyle = FontStyle.Bold;
        title.alignment = TextAnchor.MiddleLeft;
        Place(title.rectTransform, new Vector2(40f, -24f), new Vector2(600f, 50f));
        MakeTextReadable(title, 2f);

        var accent = CreateImage(menuControlsPanel.transform, "HelpAccent",
            new Color(0.9f, 0.72f, 0.3f, 0.7f));
        Place(accent.rectTransform, new Vector2(40f, -82f), new Vector2(900f, 2f));

        string help =
            "ПЕРЕДВИЖЕНИЕ\n" +
            "• WASD — ходить по льду, Space — прыжок\n" +
            "• Зажми ПКМ — осмотреться по сторонам\n" +
            "• Колесо мыши — изменить высоту камеры\n\n" +
            "РЫБАЛКА\n" +
            "• Подойди к лунке и нажми ЛКМ — забросить снасть\n" +
            "• Подёргивай удочку ЛКМ и жди поклёвку\n" +
            "• При поклёвке часто жми ЛКМ — заполни шкалу\n" +
            "• F — пробурить новую лунку (до 6)\n\n" +
            "СНАСТИ И ЛАВКА\n" +
            "• I — инвентарь: мармышки, подсачек, бур\n" +
            "• 1–3 — сменить мармышку, 4 — подсачек\n" +
            "• E у лавки — продать рыбу и улучшить удочку\n" +
            "• M — карта Иртыша";

        var body = CreateText(menuControlsPanel.transform, "HelpBody", help, 24,
            new Color(0.9f, 0.95f, 1f));
        body.alignment = TextAnchor.UpperLeft;
        body.horizontalOverflow = HorizontalWrapMode.Wrap;
        body.verticalOverflow = VerticalWrapMode.Truncate;
        body.lineSpacing = 1.18f;
        MakeTextReadable(body, 1.5f);
        var bodyRect = body.rectTransform;
        bodyRect.anchorMin = Vector2.zero;
        bodyRect.anchorMax = Vector2.one;
        bodyRect.offsetMin = new Vector2(40f, 120f);
        bodyRect.offsetMax = new Vector2(-40f, -94f);

        CreateMenuButton(menuControlsPanel.transform, "HelpClose", "ПОНЯТНО", new Vector2(0f, -318f),
            new Vector2(340f, 60f), new Color(0.14f, 0.38f, 0.26f), ToggleControls);

        menuControlsPanel.SetActive(false);
    }

    private void BuildMenuSnow(Transform parent)
    {
        var snowRoot = new GameObject("MenuSnow", typeof(RectTransform));
        snowRoot.transform.SetParent(parent, false);
        var snowRect = (RectTransform)snowRoot.transform;
        Stretch(snowRect);

        for (int i = 0; i < 70; i++)
        {
            float x = Random.Range(-menuSnowAreaWidth * 0.5f, menuSnowAreaWidth * 0.5f);
            float y = Random.Range(-menuSnowAreaHeight * 0.5f, menuSnowAreaHeight * 0.5f);
            float size = Random.Range(3f, 9f);

            var flake = CreateText(snowRoot.transform, "Flake", "•", Mathf.RoundToInt(size * 5f),
                new Color(1f, 1f, 1f, Random.Range(0.25f, 0.75f)));
            flake.raycastTarget = false;
            var rect = flake.rectTransform;
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(20f, 20f);
            rect.anchoredPosition = new Vector2(x, y);

            menuSnowflakes.Add(rect);
            menuSnowSpeeds.Add(Random.Range(18f, 55f));
        }
    }

    private void UpdateMenu()
    {
        if (!menuOpen) return;

        for (int i = 0; i < menuSnowflakes.Count; i++)
        {
            var rect = menuSnowflakes[i];
            if (rect == null) continue;

            Vector2 p = rect.anchoredPosition;
            p.y -= menuSnowSpeeds[i] * Time.deltaTime;
            p.x += Mathf.Sin(Time.time * 0.7f + i) * 8f * Time.deltaTime;

            if (p.y < -menuSnowAreaHeight * 0.5f - 20f)
            {
                p.y = menuSnowAreaHeight * 0.5f + 20f;
                p.x = Random.Range(-menuSnowAreaWidth * 0.5f, menuSnowAreaWidth * 0.5f);
            }

            rect.anchoredPosition = p;
        }
    }

    private void StartGame()
    {
        menuOpen = false;
        if (menuCanvas != null) menuCanvas.SetActive(false);
        if (gameCanvas != null) gameCanvas.SetActive(true);
        SetPlayerControl(true);
        SetStatus("Подойди к лунке", new Color(0.8f, 0.9f, 1f));
        SetHint("ЛКМ у лунки — рыбачить");
    }

    private void ToggleControls()
    {
        if (menuControlsPanel == null) return;
        menuControlsPanel.SetActive(!menuControlsPanel.activeSelf);
    }

    private void QuitGame()
    {
        Application.Quit();
    }

    private void SetPlayerControl(bool enabled)
    {
        if (player == null) return;

        var movement = player.GetComponent<PlayerMovement>();
        if (movement != null) movement.enabled = enabled;

        var look = player.GetComponent<PlayerMouseLook>();
        if (look != null) look.enabled = enabled;
    }

    private void CreateMenuButton(Transform parent, string name, string label, Vector2 position,
        Vector2 size, Color color, UnityEngine.Events.UnityAction action)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);

        var rect = (RectTransform)go.transform;
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        var image = go.GetComponent<Image>();
        image.sprite = GetRoundedSprite();
        image.type = Image.Type.Sliced;
        image.color = color;

        var button = go.GetComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(action);

        var colors = button.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(1.15f, 1.15f, 1.15f, 1f);
        colors.pressedColor = new Color(0.85f, 0.85f, 0.85f, 1f);
        colors.selectedColor = Color.white;
        colors.fadeDuration = 0.08f;
        button.colors = colors;

        var text = CreateText(go.transform, "Label", label, 28, Color.white);
        text.fontStyle = FontStyle.Bold;
        MakeTextReadable(text, 2f);
        var textRect = text.rectTransform;
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;
    }

    private static Sprite gradientSpriteCache;

    private static Sprite CreateGradientSprite(Color top, Color bottom)
    {
        if (gradientSpriteCache != null) return gradientSpriteCache;

        const int width = 2;
        const int height = 256;
        var tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;

        var pixels = new Color[width * height];
        for (int y = 0; y < height; y++)
        {
            Color c = Color.Lerp(bottom, top, y / (height - 1f));
            for (int x = 0; x < width; x++) pixels[y * width + x] = c;
        }

        tex.SetPixels(pixels);
        tex.Apply(false, false);

        gradientSpriteCache = Sprite.Create(tex, new Rect(0f, 0f, width, height),
            new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
        return gradientSpriteCache;
    }
}
