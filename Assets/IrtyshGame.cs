using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif

// "Иртыш: Зимняя рыбалка" — один скрипт создаёт всю сцену и UI.
public partial class IrtyshGame : MonoBehaviour
{
    private const int TargetFish = 15;
    private const float MinHit = 0.35f;
    private const float MaxHit = 0.8f;
    private const float SliderSpeed = 0.4f;

    // Стартовый лагерь у лунки.
    private static readonly Vector3 SpawnPosition = new Vector3(-62f, 1f, 2f);
    private const float SpawnYaw = 170f;

    private Transform player;
    private bool isJumping;
    private bool gameWon;

    private Slider slider;
    private Text titleText;
    private Text fishText;
    private Text statusText;
    private Text hintText;
    private RectTransform rodRect;
    private Vector2 rodBasePos;
    private float rodBaseAngle;
    private Coroutine rodRoutine;
    private int fish;

    private void Start()
    {
        QualitySettings.anisotropicFiltering = AnisotropicFiltering.ForceEnable;
        CreateLight();
        CreateIceFloor();
        CreateIceHole();
        CreateShopKiosk();
        CreateEmbankments();
        CreateOmskArchitecture();
        CreateRiverPort();
        CreateOmMouth();
        CreateKhotsenko();
        CreateSnowfall();
        CreateTents();
        CreateSpawnCamp();
        CreateBridge();
        CreateOmskBackdrop();
        CreateClouds();
        CreatePlayer();
        CreateCamera();
        EnsureEventSystem();
        BuildUI();
        CreateFishingRig();
        BuildMenu();

        // Убираем пост-обработку (bloom и т.п.) — меньше бликов
        var globalVolume = GameObject.Find("Global Volume");
        if (globalVolume != null) globalVolume.SetActive(false);
    }

    private void Update()
    {
        UpdateMenu();
        if (menuOpen) return;

        UpdateShop();
        if (shopOpen) return;

        if (!inventoryVisible) UpdateFishing();
        UpdateInventory();
        UpdateMap();
    }

    private void OnCatch()
    {
        if (gameWon) return;

        if (titleText != null)
        {
            titleText.gameObject.SetActive(true);
        }

        bool success = slider.value >= MinHit && slider.value <= MaxHit;

        // Анимация удочки при подсечке
        if (rodRect != null)
        {
            if (rodRoutine != null) StopCoroutine(rodRoutine);
            rodRoutine = StartCoroutine(JerkRod(success));
        }

        if (success)
        {
            fish++;
            statusText.text = "ЕСТЬ РЫБА!";
            statusText.color = new Color(0.45f, 1f, 0.6f);
            fishText.text = "Рыба: " + fish + "/" + TargetFish;

            if (!isJumping) StartCoroutine(Jump());

            if (fish >= TargetFish)
            {
                gameWon = true;
                titleText.text = "ПОБЕДА!";
                titleText.color = new Color(1f, 0.85f, 0.3f);
                if (hintText != null) hintText.text = "";
            }
        }
        else
        {
            statusText.text = "ПУСТО...";
            statusText.color = new Color(1f, 0.45f, 0.45f);
        }
    }

    // Удочка дёргается: затухающие колебания вокруг рукоятки.
    private IEnumerator JerkRod(bool strong)
    {
        float duration = 0.4f;
        float amplitude = strong ? 16f : 10f;
        float time = 0f;

        while (time < duration)
        {
            time += Time.deltaTime;
            float fade = 1f - time / duration;

            float angle = rodBaseAngle + Mathf.Sin(time * 55f) * amplitude * fade;
            float lift = Mathf.Abs(Mathf.Sin(time * 38f)) * 20f * fade;

            rodRect.localRotation = Quaternion.Euler(0f, 0f, angle);
            rodRect.anchoredPosition = rodBasePos + new Vector2(0f, lift);

            yield return null;
        }

        rodRect.localRotation = Quaternion.Euler(0f, 0f, rodBaseAngle);
        rodRect.anchoredPosition = rodBasePos;
        rodRoutine = null;
    }

    private IEnumerator Jump()
    {
        isJumping = true;

        player.position += Vector3.up * 0.2f;
        yield return new WaitForSeconds(0.1f);
        player.position -= Vector3.up * 0.2f;

        isJumping = false;
    }

    private void CreateLight()
    {
        var light = Object.FindAnyObjectByType<Light>();
        if (light == null)
        {
            var lightGO = new GameObject("Directional Light", typeof(Light));
            light = lightGO.GetComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(1f, 0.97f, 0.9f);
            light.intensity = 1.2f;
            lightGO.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
        }

        // Без теней лёд не "переливается" при движении
        light.shadows = LightShadows.None;
        RenderSettings.ambientLight = new Color(0.35f, 0.4f, 0.5f);

        // Туман скрывает дальний край льда и убирает мерцание вдали
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogColor = new Color(0.02f, 0.05f, 0.12f);
        RenderSettings.fogStartDistance = 150f;
        RenderSettings.fogEndDistance = 900f;
    }

    private void CreateIceFloor()
    {
        // Переиспользуем лёд, если он уже есть в сцене (иначе два льда дают мерцание)
        var ice = GameObject.Find("IceFloor");
        if (ice == null)
        {
            ice = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ice.name = "IceFloor";
        }

        ice.transform.position = Vector3.zero;
        ice.transform.rotation = Quaternion.identity;
        ice.transform.localScale = new Vector3(200f, 1f, 200f); // большой Иртыш

        var iceMaterial = CreateIceMaterial();

        // Если в сцене остались старые копии льда — красим их тем же матовым материалом
        foreach (var r in Object.FindObjectsByType<MeshRenderer>())
        {
            if (!r.gameObject.name.StartsWith("IceFloor")) continue;
            r.sharedMaterial = iceMaterial;
            if (r.gameObject != ice) r.gameObject.SetActive(false);
        }

        var renderer = ice.GetComponent<MeshRenderer>();
        renderer.sharedMaterial = iceMaterial;
    }

    public static Material CreateIceMaterial()
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        if (shader == null) shader = Shader.Find("Universal Render Pipeline/Unlit");
        if (shader == null) return CreateMaterial(new Color(0.9f, 0.95f, 1f), 0f, 0f);

        var material = new Material(shader);
        Color color = new Color(0.86f, 0.93f, 1f);
        if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
        if (material.HasProperty("_Color")) material.SetColor("_Color", color);
        if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", 0.05f);
        if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", 0.65f);
        if (material.HasProperty("_Glossiness")) material.SetFloat("_Glossiness", 0.65f);

        Texture2D texture = GenerateIceTexture();
        if (texture != null)
        {
            if (material.HasProperty("_BaseMap"))
            {
                material.SetTexture("_BaseMap", texture);
                material.SetTextureScale("_BaseMap", new Vector2(30f, 30f));
            }
            if (material.HasProperty("_MainTex"))
            {
                material.SetTexture("_MainTex", texture);
                material.SetTextureScale("_MainTex", new Vector2(30f, 30f));
            }
        }

        return material;
    }

    // Процедурная текстура льда: неоднородный тон, зерно и трещины
    private static Texture2D GenerateIceTexture()
    {
        const int size = 512;
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, true);
        tex.wrapMode = TextureWrapMode.Repeat;
        tex.filterMode = FilterMode.Trilinear;
        tex.anisoLevel = 9;
        tex.mipMapBias = 0.5f;

        var rnd = new System.Random(4242);
        var noise = new float[size, size];

        for (int i = 0; i < 46; i++)
        {
            float cx = (float)rnd.NextDouble() * size;
            float cy = (float)rnd.NextDouble() * size;
            float radius = 36f + (float)rnd.NextDouble() * 110f;
            float amp = (float)rnd.NextDouble() * 0.45f - 0.22f;

            int minX = Mathf.Max(0, Mathf.FloorToInt(cx - radius));
            int maxX = Mathf.Min(size - 1, Mathf.CeilToInt(cx + radius));
            int minY = Mathf.Max(0, Mathf.FloorToInt(cy - radius));
            int maxY = Mathf.Min(size - 1, Mathf.CeilToInt(cy + radius));

            for (int y = minY; y <= maxY; y++)
            {
                for (int x = minX; x <= maxX; x++)
                {
                    float dx = Mathf.Abs(x - cx);
                    float dy = Mathf.Abs(y - cy);
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    if (d < radius) noise[x, y] += amp * (1f - d / radius);
                }
            }
        }

        Color deep = new Color(0.6f, 0.76f, 0.9f);
        Color light = new Color(0.88f, 0.95f, 1f);
        var pixels = new Color[size * size];

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float grain = (float)(rnd.NextDouble() - 0.5) * 0.035f;
                float t = Mathf.Clamp01(0.55f + noise[x, y] + grain);
                pixels[y * size + x] = Color.Lerp(deep, light, t);
            }
        }

        // Трещины
        for (int c = 0; c < 16; c++)
        {
            float x = (float)rnd.NextDouble() * size;
            float y = (float)rnd.NextDouble() * size;
            float angle = (float)rnd.NextDouble() * Mathf.PI * 2f;
            int steps = 90 + rnd.Next(160);

            for (int s = 0; s < steps; s++)
            {
                angle += ((float)rnd.NextDouble() - 0.5f) * 0.45f;
                x += Mathf.Cos(angle) * 1.6f;
                y += Mathf.Sin(angle) * 1.6f;

                int px = (int)x & (size - 1);
                int py = (int)y & (size - 1);
                int index = py * size + px;
                pixels[index] = Color.Lerp(pixels[index], new Color(0.5f, 0.67f, 0.82f), 0.5f);

                int hx = (px + 1) & (size - 1);
                int hi = py * size + hx;
                pixels[hi] = Color.Lerp(pixels[hi], new Color(0.97f, 0.99f, 1f), 0.35f);
            }
        }

        tex.SetPixels(pixels);
        tex.Apply(true, false);
        return tex;
    }

    private void CreatePlayer()
    {
        // Если Player уже создан в редакторе — используем его
        var existing = GameObject.Find("Player");
        if (existing != null)
        {
            player = existing.transform;
            player.position = SpawnPosition;
            player.rotation = Quaternion.Euler(0f, SpawnYaw, 0f);
            var existingRenderer = existing.GetComponent<MeshRenderer>();
            if (existingRenderer != null)
            {
                existingRenderer.sharedMaterial = CreateMaterial(new Color(0.9f, 0.15f, 0.1f), 0f, 0.35f);
            }
            var existingMovement = existing.GetComponent<PlayerMovement>();
            if (existingMovement == null)
            {
                existingMovement = existing.AddComponent<PlayerMovement>();
            }
            existingMovement.limit = PlayerMovement.DefaultLimit;
            existingMovement.limitZ = PlayerMovement.DefaultLimitZ;
            var existingCollider = existing.GetComponent<Collider>();
            if (existingCollider != null)
            {
                existingCollider.enabled = false;
                Object.Destroy(existingCollider);
            }
            return;
        }

        // Цилиндр-игрок (высота 2, стоит на льду)
        var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        go.name = "Player";
        go.transform.position = SpawnPosition;
        go.transform.rotation = Quaternion.Euler(0f, SpawnYaw, 0f);

        var renderer = go.GetComponent<MeshRenderer>();
        renderer.sharedMaterial = CreateMaterial(new Color(0.9f, 0.15f, 0.1f), 0f, 0.35f);

        var movement = go.AddComponent<PlayerMovement>();
        movement.limit = PlayerMovement.DefaultLimit;
        movement.limitZ = PlayerMovement.DefaultLimitZ;
        var ownCollider = go.GetComponent<Collider>();
        if (ownCollider != null) Object.Destroy(ownCollider);
        player = go.transform;
    }

    private void CreateCamera()
    {
        Camera cam = Camera.main;

        if (cam == null)
        {
            var camGO = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            camGO.tag = "MainCamera";
            cam = camGO.GetComponent<Camera>();
        }

        // Камера закреплена на игроке (вид от первого лица)
        cam.transform.SetParent(player, false);
        cam.transform.localPosition = new Vector3(0f, 0.6f, 0.6f);
        cam.transform.localRotation = Quaternion.identity;
        cam.nearClipPlane = 0.05f;
        cam.farClipPlane = 900f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.02f, 0.05f, 0.12f);

        var look = player.GetComponent<PlayerMouseLook>();
        if (look == null)
        {
            look = player.gameObject.AddComponent<PlayerMouseLook>();
        }
        look.cameraTransform = cam.transform;
    }

    private void BuildUI()
    {
        var canvasGO = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        var scaler = canvasGO.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        // Заголовок
        titleText = CreateText(canvasGO.transform, "Title", "ЛЁД ИРТЫША", 40, Color.white);
        titleText.fontStyle = FontStyle.Bold;
        MakeTextReadable(titleText, 2.5f);
        var titleRect = titleText.rectTransform;
        titleRect.anchorMin = new Vector2(0.5f, 1f);
        titleRect.anchorMax = new Vector2(0.5f, 1f);
        titleRect.pivot = new Vector2(0.5f, 1f);
        titleRect.sizeDelta = new Vector2(1000f, 80f);
        titleRect.anchoredPosition = new Vector2(0f, -40f);
        titleText.gameObject.SetActive(false);

        // Счётчик
        fishText = CreateText(canvasGO.transform, "FishCount", "Рыба: 0/" + TargetFish, 32, new Color(1f, 0.9f, 0.2f));
        fishText.fontStyle = FontStyle.Bold;
        MakeTextReadable(fishText, 2f);
        var fishRect = fishText.rectTransform;
        fishRect.anchorMin = new Vector2(1f, 1f);
        fishRect.anchorMax = new Vector2(1f, 1f);
        fishRect.pivot = new Vector2(1f, 1f);
        fishRect.sizeDelta = new Vector2(360f, 60f);
        fishRect.anchoredPosition = new Vector2(-40f, -40f);
        fishText.alignment = TextAnchor.MiddleRight;

        // Ползунок (600x20), центр экрана
        var sliderGO = new GameObject("Slider", typeof(RectTransform));
        sliderGO.transform.SetParent(canvasGO.transform, false);

        var sliderRect = (RectTransform)sliderGO.transform;
        sliderRect.anchorMin = new Vector2(0.5f, 0.5f);
        sliderRect.anchorMax = new Vector2(0.5f, 0.5f);
        sliderRect.pivot = new Vector2(0.5f, 0.5f);
        sliderRect.sizeDelta = new Vector2(600f, 20f);
        sliderRect.anchoredPosition = new Vector2(0f, 20f);

        var sliderBg = CreateImage(sliderRect, "Background", new Color(0.1f, 0.16f, 0.28f));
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

        // Зона успеха 0.45–0.55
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
        handleArea.offsetMin = new Vector2(14f, 0f);
        handleArea.offsetMax = new Vector2(-14f, 0f);

        var handle = CreateImage(handleArea, "Handle", Color.white);
        handle.rectTransform.anchorMin = new Vector2(0f, 0f);
        handle.rectTransform.anchorMax = new Vector2(0f, 1f);
        handle.rectTransform.sizeDelta = new Vector2(26f, 14f);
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
        sliderGO.SetActive(false);

        // Подсказка вместо кнопки
        hintText = CreateText(canvasGO.transform, "Hint", "Нажми ЛКМ, чтобы подсечь", 34, new Color(1f, 0.9f, 0.6f));
        hintText.fontStyle = FontStyle.Bold;
        hintText.fontSize = 40;
        var hintOutline = hintText.gameObject.AddComponent<Outline>();
        hintOutline.effectColor = new Color(0f, 0f, 0f, 0.9f);
        hintOutline.effectDistance = new Vector2(2.5f, -2.5f);
        var hintRect = hintText.rectTransform;
        hintRect.anchorMin = new Vector2(0.5f, 0.5f);
        hintRect.anchorMax = new Vector2(0.5f, 0.5f);
        hintRect.pivot = new Vector2(0.5f, 0.5f);
        hintRect.sizeDelta = new Vector2(1200f, 70f);
        hintRect.anchoredPosition = new Vector2(0f, -90f);

        // Статус
        statusText = CreateText(canvasGO.transform, "Status", "", 34, Color.white);
        statusText.fontStyle = FontStyle.Bold;
        statusText.fontSize = 40;
        var statusOutline = statusText.gameObject.AddComponent<Outline>();
        statusOutline.effectColor = new Color(0f, 0f, 0f, 0.9f);
        statusOutline.effectDistance = new Vector2(2.5f, -2.5f);
        var statusRect = statusText.rectTransform;
        statusRect.anchorMin = new Vector2(0.5f, 0.5f);
        statusRect.anchorMax = new Vector2(0.5f, 0.5f);
        statusRect.pivot = new Vector2(0.5f, 0.5f);
        statusRect.sizeDelta = new Vector2(900f, 70f);
        statusRect.anchoredPosition = new Vector2(0f, -190f);

        // Подсказка по управлению
        var controls = CreateText(canvasGO.transform, "Controls", "", 23, new Color(0.86f, 0.91f, 0.98f, 0.96f));
        controls.alignment = TextAnchor.MiddleLeft;
        controls.text = "WASD — ходить   |   Space — прыжок   |   ПКМ — смотреть   |   I — инвентарь   |   F — бур   |   E — лавка   |   M — карта   |   ЛКМ — рыбачить";
        MakeTextReadable(controls, 1.5f);
        var controlsRect = controls.rectTransform;
        controlsRect.anchorMin = new Vector2(0f, 0f);
        controlsRect.anchorMax = new Vector2(0f, 0f);
        controlsRect.pivot = new Vector2(0f, 0f);
        controlsRect.sizeDelta = new Vector2(1500f, 40f);
        controlsRect.anchoredPosition = new Vector2(30f, 20f);

        CreateRod(canvasGO.transform);
    }

    // Зимняя удочка на экране (от первого лица)
    private void CreateRod(Transform canvas)
    {
        var texture = Resources.Load<Texture2D>("rod");
        if (texture == null) return;

        var sprite = Sprite.Create(
            texture,
            new Rect(0f, 0f, texture.width, texture.height),
            new Vector2(1f, 0f),
            100f);

        var go = new GameObject("FishingRod", typeof(RectTransform));
        go.transform.SetParent(canvas, false);

        var image = go.AddComponent<Image>();
        image.sprite = sprite;
        image.preserveAspect = true;
        image.raycastTarget = false;

        rodRect = image.rectTransform;
        rodRect.anchorMin = new Vector2(1f, 0f);
        rodRect.anchorMax = new Vector2(1f, 0f);
        rodRect.pivot = new Vector2(1f, 0f);
        rodRect.sizeDelta = new Vector2(420f, 420f);
        rodRect.anchoredPosition = new Vector2(-30f, -40f);
        rodRect.localRotation = Quaternion.Euler(0f, 0f, -8f);

        rodBasePos = rodRect.anchoredPosition;
        rodBaseAngle = -8f;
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

    private static Material CreateMaterial(Color color, float metallic, float smoothness)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        if (shader == null) shader = Shader.Find("Unlit/Color");

        var material = new Material(shader);

        if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
        if (material.HasProperty("_Color")) material.SetColor("_Color", color);
        if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", metallic);
        if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", smoothness);
        if (material.HasProperty("_Glossiness")) material.SetFloat("_Glossiness", smoothness);

        return material;
    }

    private static Image CreateImage(Transform parent, string name, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var image = go.AddComponent<Image>();
        image.color = color;
        return image;
    }

    // Тёмная обводка — чтобы текст читался на любом фоне.
    private static void MakeTextReadable(Text text, float distance = 1.8f)
    {
        if (text == null) return;
        if (text.GetComponent<Outline>() != null) return;
        var outline = text.gameObject.AddComponent<Outline>();
        outline.effectColor = new Color(0f, 0f, 0f, 0.85f);
        outline.effectDistance = new Vector2(distance, -distance);
        outline.useGraphicAlpha = true;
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
