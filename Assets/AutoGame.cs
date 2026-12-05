using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif

// "Иртыш: Зимняя рыбалка" — весь интерфейс создаётся кодом.
public class AutoGame : MonoBehaviour
{
    private const int TargetFish = 5;
    private const float CycleSeconds = 1.5f; // полный цикл 0 -> 1 -> 0
    private const float MinHit = 0.45f;
    private const float MaxHit = 0.55f;

    private Slider slider;
    private Text titleText;
    private Text fishText;
    private Text statusText;
    private Button catchButton;
    private int fish;

    private void Start()
    {
        EnsureEventSystem();
        BuildUI();
    }

    private void Update()
    {
        if (slider == null || fish >= TargetFish) return;

        // Пинг-понг: полный проход туда-обратно за CycleSeconds
        slider.value = Mathf.PingPong(Time.time * (2f / CycleSeconds), 1f);
    }

    private void OnCatch()
    {
        if (fish >= TargetFish) return;

        float value = slider.value;

        if (value >= MinHit && value <= MaxHit)
        {
            fish++;
            statusText.text = "ЕСТЬ РЫБА!";
            statusText.color = new Color(0.45f, 1f, 0.6f);
            fishText.text = "Рыба: " + fish + "/" + TargetFish;

            if (fish >= TargetFish)
            {
                titleText.text = "ПОБЕДА!";
                titleText.color = new Color(1f, 0.85f, 0.3f);
                catchButton.interactable = false;
            }
        }
        else
        {
            statusText.text = "ПУСТО...";
            statusText.color = new Color(1f, 0.45f, 0.45f);
        }
    }

    private void BuildUI()
    {
        // Canvas
        var canvasGO = new GameObject("AutoGameCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        var scaler = canvasGO.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        // Фон
        var background = CreateImage(canvasGO.transform, "Background", new Color(0.03f, 0.08f, 0.18f));
        Stretch(background.rectTransform);
        background.raycastTarget = false;

        // Заголовок сверху
        titleText = CreateText(canvasGO.transform, "Title", "ЛЁД ИРТЫША", 72, new Color(0.82f, 0.95f, 1f));
        titleText.fontStyle = FontStyle.Bold;
        var titleRect = titleText.rectTransform;
        titleRect.anchorMin = new Vector2(0.5f, 1f);
        titleRect.anchorMax = new Vector2(0.5f, 1f);
        titleRect.pivot = new Vector2(0.5f, 1f);
        titleRect.sizeDelta = new Vector2(1100f, 120f);
        titleRect.anchoredPosition = new Vector2(0f, -40f);

        // Счётчик справа сверху
        fishText = CreateText(canvasGO.transform, "FishCount", "Рыба: 0/" + TargetFish, 40, Color.white);
        var fishRect = fishText.rectTransform;
        fishRect.anchorMin = new Vector2(1f, 1f);
        fishRect.anchorMax = new Vector2(1f, 1f);
        fishRect.pivot = new Vector2(1f, 1f);
        fishRect.sizeDelta = new Vector2(420f, 70f);
        fishRect.anchoredPosition = new Vector2(-50f, -50f);
        fishText.alignment = TextAnchor.MiddleRight;

        // Ползунок по центру
        var sliderGO = new GameObject("Slider", typeof(RectTransform));
        sliderGO.transform.SetParent(canvasGO.transform, false);

        var sliderRect = (RectTransform)sliderGO.transform;
        sliderRect.anchorMin = new Vector2(0.5f, 0.5f);
        sliderRect.anchorMax = new Vector2(0.5f, 0.5f);
        sliderRect.pivot = new Vector2(0.5f, 0.5f);
        sliderRect.sizeDelta = new Vector2(600f, 26f);
        sliderRect.anchoredPosition = new Vector2(0f, 40f);

        var sliderBg = CreateImage(sliderRect, "Background", new Color(0.10f, 0.16f, 0.28f));
        sliderBg.rectTransform.anchorMin = new Vector2(0f, 0.25f);
        sliderBg.rectTransform.anchorMax = new Vector2(1f, 0.75f);
        sliderBg.rectTransform.offsetMin = Vector2.zero;
        sliderBg.rectTransform.offsetMax = Vector2.zero;
        sliderBg.raycastTarget = false;

        var fillAreaGO = new GameObject("Fill Area", typeof(RectTransform));
        fillAreaGO.transform.SetParent(sliderRect, false);
        var fillArea = (RectTransform)fillAreaGO.transform;
        fillArea.anchorMin = new Vector2(0f, 0.25f);
        fillArea.anchorMax = new Vector2(1f, 0.75f);
        fillArea.offsetMin = new Vector2(8f, 0f);
        fillArea.offsetMax = new Vector2(-8f, 0f);

        var fill = CreateImage(fillArea, "Fill", new Color(0.35f, 0.8f, 1f));
        fill.rectTransform.anchorMin = Vector2.zero;
        fill.rectTransform.anchorMax = Vector2.one;
        fill.rectTransform.offsetMin = Vector2.zero;
        fill.rectTransform.offsetMax = Vector2.zero;
        fill.raycastTarget = false;

        // Полупрозрачная зона успеха
        var zone = CreateImage(fillArea, "TargetZone", new Color(1f, 1f, 1f, 0.18f));
        zone.rectTransform.anchorMin = new Vector2(MinHit, 0f);
        zone.rectTransform.anchorMax = new Vector2(MaxHit, 1f);
        zone.rectTransform.offsetMin = Vector2.zero;
        zone.rectTransform.offsetMax = Vector2.zero;
        zone.raycastTarget = false;

        var handleAreaGO = new GameObject("Handle Slide Area", typeof(RectTransform));
        handleAreaGO.transform.SetParent(sliderRect, false);
        var handleArea = (RectTransform)handleAreaGO.transform;
        handleArea.anchorMin = Vector2.zero;
        handleArea.anchorMax = Vector2.one;
        handleArea.offsetMin = new Vector2(16f, 0f);
        handleArea.offsetMax = new Vector2(-16f, 0f);

        var handle = CreateImage(handleArea, "Handle", Color.white);
        handle.rectTransform.anchorMin = new Vector2(0f, 0f);
        handle.rectTransform.anchorMax = new Vector2(0f, 1f);
        handle.rectTransform.sizeDelta = new Vector2(28f, 14f);
        handle.raycastTarget = false;

        slider = sliderGO.AddComponent<Slider>();
        slider.fillRect = fill.rectTransform;
        slider.handleRect = handle.rectTransform;
        slider.targetGraphic = handle;
        slider.direction = Slider.Direction.LeftToRight;
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.wholeNumbers = false;
        slider.value = 0.5f;
        slider.transition = Selectable.Transition.None;
        slider.interactable = false;
        slider.navigation = new Navigation { mode = Navigation.Mode.None };

        // Кнопка "ПОДСЕЧЬ!"
        var buttonImage = CreateImage(canvasGO.transform, "CatchButton", new Color(0.95f, 0.5f, 0.12f));
        var buttonRect = buttonImage.rectTransform;
        buttonRect.anchorMin = new Vector2(0.5f, 0.5f);
        buttonRect.anchorMax = new Vector2(0.5f, 0.5f);
        buttonRect.pivot = new Vector2(0.5f, 0.5f);
        buttonRect.sizeDelta = new Vector2(380f, 100f);
        buttonRect.anchoredPosition = new Vector2(0f, -110f);

        catchButton = buttonImage.gameObject.AddComponent<Button>();
        catchButton.targetGraphic = buttonImage;
        catchButton.transition = Selectable.Transition.ColorTint;
        catchButton.navigation = new Navigation { mode = Navigation.Mode.None };

        var colors = catchButton.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(1f, 0.9f, 0.75f);
        colors.pressedColor = new Color(0.8f, 0.7f, 0.6f);
        colors.selectedColor = Color.white;
        colors.disabledColor = new Color(0.45f, 0.45f, 0.45f, 0.6f);
        colors.fadeDuration = 0.08f;
        catchButton.colors = colors;
        catchButton.onClick.AddListener(OnCatch);

        var buttonLabel = CreateText(buttonRect, "Label", "ПОДСЕЧЬ!", 44, Color.white);
        buttonLabel.fontStyle = FontStyle.Bold;
        Stretch(buttonLabel.rectTransform);

        // Статус под кнопкой
        statusText = CreateText(canvasGO.transform, "Status", "", 44, Color.white);
        statusText.fontStyle = FontStyle.Bold;
        var statusRect = statusText.rectTransform;
        statusRect.anchorMin = new Vector2(0.5f, 0.5f);
        statusRect.anchorMax = new Vector2(0.5f, 0.5f);
        statusRect.pivot = new Vector2(0.5f, 0.5f);
        statusRect.sizeDelta = new Vector2(900f, 80f);
        statusRect.anchoredPosition = new Vector2(0f, -220f);
    }

    private static void EnsureEventSystem()
    {
        var eventSystem = Object.FindAnyObjectByType<EventSystem>();
        if (eventSystem == null)
        {
            var go = new GameObject("EventSystem", typeof(EventSystem));
            eventSystem = go.GetComponent<EventSystem>();
        }

#if ENABLE_INPUT_SYSTEM
        var oldModule = eventSystem.GetComponent<StandaloneInputModule>();
        if (oldModule != null)
        {
            oldModule.enabled = false;
            Object.Destroy(oldModule);
        }

        if (eventSystem.GetComponent<InputSystemUIInputModule>() == null)
        {
            eventSystem.gameObject.AddComponent<InputSystemUIInputModule>();
        }
#else
        if (eventSystem.GetComponent<BaseInputModule>() == null)
        {
            eventSystem.gameObject.AddComponent<StandaloneInputModule>();
        }
#endif
    }

    private static Image CreateImage(Transform parent, string name, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var image = go.AddComponent<Image>();
        image.color = color;
        return image;
    }

    private static Text CreateText(Transform parent, string name, string content, int fontSize, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var text = go.AddComponent<Text>();
        text.font = GetFont();
        text.text = content;
        text.fontSize = fontSize;
        text.color = color;
        text.alignment = TextAnchor.MiddleCenter;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        text.raycastTarget = false;
        return text;
    }

    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private static Font cachedFont;

    private static Font GetFont()
    {
        if (cachedFont != null) return cachedFont;

        try { cachedFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); } catch { }
        if (cachedFont == null)
        {
            try { cachedFont = Resources.GetBuiltinResource<Font>("Arial.ttf"); } catch { }
        }
        if (cachedFont == null)
        {
            cachedFont = Font.CreateDynamicFontFromOSFont("Arial", 24);
        }

        return cachedFont;
    }
}
