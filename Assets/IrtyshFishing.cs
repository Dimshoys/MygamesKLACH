using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// ===== Лунки и зимняя рыбалка: заброс -> дёрганье -> поклёвка -> вываживание =====
public partial class IrtyshGame
{
    private const float HoleRadius = 3.2f;
    private const float AttemptCooldown = 8f;
    private const int MaxHoles = 6;

    private readonly Vector3 holePosition = new Vector3(-58f, 0f, -20f);
    private readonly List<Vector3> holes = new List<Vector3>();

    private enum FishingState { Idle, Waiting, Fight, Landing }

    private FishingState fishingState = FishingState.Idle;
    private float attemptCooldown;
    private string cooldownReason = "";
    private Color cooldownColor = Color.white;

    private float fishingTimer;
    private float biteTime;
    private bool willBite;
    private int twitchCount;

    private float fightFill;
    private float fightTime;
    private float fightDecay;
    private float slackTime;

    private FishSpecies currentSpecies;
    private float currentWeight;

    private const float FightClick = 8f;
    private const float FightLimit = 12f;

    private GameObject fightWindow;
    private Image fightFillImage;
    private Text fightTitle;
    private bool fightWindowBuilt;

    private GameObject catchCard;
    private Text catchCardTitle;
    private Text catchCardSubtitle;
    private bool catchCardBuilt;
    private Coroutine catchRoutine;

    // ---- Виды рыб Иртыша ----
    private struct FishSpecies
    {
        public string Name;
        public Color Color;
        public float MinWeight;
        public float MaxWeight;
        public float SmallWeight;
        public float PredatorWeight;
        public float BigWeight;
        public int PricePerKg;
    }

    private static readonly FishSpecies[] FishTable =
    {
        Sp("ёрш",      0.05f, 0.35f, 2.40f, 0.30f, 0.20f, 60,  new Color(0.45f, 0.40f, 0.26f)),
        Sp("окунь",    0.10f, 0.90f, 2.80f, 0.80f, 0.50f, 90,  new Color(0.42f, 0.50f, 0.20f)),
        Sp("плотва",   0.10f, 0.60f, 2.60f, 0.20f, 0.40f, 70,  new Color(0.62f, 0.64f, 0.60f)),
        Sp("чебак",    0.08f, 0.45f, 2.00f, 0.30f, 0.30f, 60,  new Color(0.60f, 0.66f, 0.70f)),
        Sp("язь",      0.40f, 2.50f, 0.70f, 0.80f, 1.60f, 140, new Color(0.50f, 0.50f, 0.35f)),
        Sp("лещ",      0.50f, 3.00f, 0.50f, 0.60f, 2.00f, 150, new Color(0.55f, 0.50f, 0.36f)),
        Sp("судак",    0.70f, 4.00f, 0.25f, 2.60f, 1.40f, 260, new Color(0.45f, 0.55f, 0.38f)),
        Sp("щука",     1.00f, 6.00f, 0.15f, 3.00f, 2.00f, 280, new Color(0.32f, 0.42f, 0.24f)),
        Sp("налим",    1.00f, 5.00f, 0.10f, 1.80f, 1.60f, 240, new Color(0.36f, 0.32f, 0.24f)),
        Sp("стерлядь", 0.80f, 3.50f, 0.05f, 0.40f, 2.20f, 400, new Color(0.55f, 0.55f, 0.42f))
    };

    private static FishSpecies Sp(string name, float min, float max,
        float small, float pred, float big, int pricePerKg, Color color)
    {
        var s = new FishSpecies();
        s.Name = name;
        s.Color = color;
        s.MinWeight = min;
        s.MaxWeight = max;
        s.SmallWeight = small;
        s.PredatorWeight = pred;
        s.BigWeight = big;
        s.PricePerKg = pricePerKg;
        return s;
    }

    // ===== Лунки =====

    private void CreateIceHole()
    {
        if (holes.Count > 0) return;
        holes.Add(holePosition);
        CreateHoleVisual(holePosition);
    }

    private void CreateHoleVisual(Vector3 position)
    {
        var root = new GameObject("IceHole").transform;
        root.position = position;

        // Узкая ледяная кромка
        var rim = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        rim.name = "IceRim";
        rim.transform.SetParent(root, false);
        rim.transform.localPosition = new Vector3(0f, 0.03f, 0f);
        rim.transform.localScale = new Vector3(1.35f, 0.03f, 1.35f);
        rim.GetComponent<MeshRenderer>().sharedMaterial =
            CreateMaterial(new Color(0.8f, 0.9f, 0.97f), 0f, 0.55f);
        Object.Destroy(rim.GetComponent<Collider>());

        // Тёмная вода
        var water = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        water.name = "Water";
        water.transform.SetParent(root, false);
        water.transform.localPosition = new Vector3(0f, 0.055f, 0f);
        water.transform.localScale = new Vector3(0.95f, 0.015f, 0.95f);
        water.GetComponent<MeshRenderer>().sharedMaterial =
            CreateUnlitColor(new Color(0.015f, 0.06f, 0.11f));
        Object.Destroy(water.GetComponent<Collider>());

        // Плоские обломки льда, лежат вокруг
        var chunkMaterial = CreateMaterial(new Color(0.85f, 0.93f, 0.99f), 0f, 0.5f);
        for (int i = 0; i < 7; i++)
        {
            float angle = i / 7f * Mathf.PI * 2f + 0.3f;
            var chunk = GameObject.CreatePrimitive(PrimitiveType.Cube);
            chunk.name = "IceChunk";
            chunk.transform.SetParent(root, false);
            chunk.transform.localPosition = new Vector3(
                Mathf.Cos(angle) * 0.95f, 0.03f, Mathf.Sin(angle) * 0.95f);
            chunk.transform.localRotation = Quaternion.Euler(0f, angle * Mathf.Rad2Deg + 25f, 0f);
            chunk.transform.localScale = new Vector3(0.45f, 0.07f, 0.3f);
            chunk.GetComponent<MeshRenderer>().sharedMaterial = chunkMaterial;
            Object.Destroy(chunk.GetComponent<Collider>());
        }
    }

    private void TryDrillHole()
    {
        if (player == null) return;

        if (fishingState != FishingState.Idle)
        {
            ShowToast("Сначала закончи рыбалку", new Color(1f, 0.75f, 0.4f));
            return;
        }

        if (holes.Count >= MaxHoles)
        {
            ShowToast("Лунок уже достаточно: " + MaxHoles, new Color(1f, 0.75f, 0.4f));
            return;
        }

        Vector3 p = player.position + player.forward * 2.2f;
        p.y = 0f;

        if (Mathf.Abs(p.x) > 140f || Mathf.Abs(p.z) > 320f)
        {
            ShowToast("Здесь нельзя бурить", new Color(1f, 0.75f, 0.4f));
            return;
        }

        if (NearestHole(p, out float distance) && distance < 6f)
        {
            ShowToast("Рядом уже есть лунка", new Color(1f, 0.75f, 0.4f));
            return;
        }

        holes.Add(p);
        CreateHoleVisual(p);
        SpawnBurst(p + Vector3.up * 0.15f, new Color(0.85f, 0.94f, 1f), 22f);
        ShowToast("Лунка пробурена! (" + holes.Count + "/" + MaxHoles + ")", new Color(0.6f, 1f, 0.7f));
    }

    private bool NearestHole(Vector3 point, out float distance)
    {
        distance = float.MaxValue;
        if (holes.Count == 0) return false;

        Vector2 p = new Vector2(point.x, point.z);
        bool found = false;
        for (int i = 0; i < holes.Count; i++)
        {
            float d = Vector2.Distance(p, new Vector2(holes[i].x, holes[i].z));
            if (d < distance)
            {
                distance = d;
                found = true;
            }
        }
        return found;
    }

    private Vector3 NearestHolePoint()
    {
        if (holes.Count == 0) return holePosition;

        Vector3 playerPosition = player != null ? player.position : Vector3.zero;
        Vector3 best = holes[0];
        float bestDistance = float.MaxValue;

        for (int i = 0; i < holes.Count; i++)
        {
            Vector2 a = new Vector2(playerPosition.x, playerPosition.z);
            Vector2 b = new Vector2(holes[i].x, holes[i].z);
            float d = Vector2.Distance(a, b);
            if (d < bestDistance)
            {
                bestDistance = d;
                best = holes[i];
            }
        }
        return best;
    }

    private bool PlayerNearHole()
    {
        if (player == null) return false;
        return NearestHole(player.position, out float distance) && distance <= HoleRadius;
    }

    // ===== Основной цикл =====

    private void UpdateFishing()
    {
        if (statusText == null) return;

        if (slider != null && slider.gameObject.activeSelf) slider.gameObject.SetActive(false);

        bool pressed;
#if ENABLE_INPUT_SYSTEM
        var mouse = Mouse.current;
        pressed = mouse != null && mouse.leftButton.wasPressedThisFrame;
#else
        pressed = Input.GetMouseButtonDown(0);
#endif

        if (attemptCooldown > 0f)
            attemptCooldown = Mathf.Max(0f, attemptCooldown - Time.deltaTime);

        bool showFight = fishingState == FishingState.Fight;
        EnsureFightWindow();
        if (fightWindow != null && fightWindow.activeSelf != showFight)
            fightWindow.SetActive(showFight);

        if (gameWon) return;

        bool near = PlayerNearHole();

        bool pointerOverUi = UnityEngine.EventSystems.EventSystem.current != null
            && UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject();
        if (pointerOverUi) pressed = false;

        switch (fishingState)
        {
            case FishingState.Idle:
                if (attemptCooldown > 0f)
                {
                    SetStatus(cooldownReason + "  •  отдых " + Mathf.CeilToInt(attemptCooldown) + " с",
                        cooldownColor);
                    SetHint(near ? "Рыба успокаивается..." : "Подойди к лунке");
                }
                else if (!near)
                {
                    SetStatus("Подойди к лунке", new Color(0.8f, 0.9f, 1f));
                    SetHint("F — пробурить новую лунку");
                }
                else
                {
                    SetStatus("", Color.white);
                    SetHint("ЛКМ — забросить удочку");
                    if (pressed) StartWaiting();
                }
                break;

            case FishingState.Waiting:
                if (!near)
                {
                    EndAttempt("Отошёл от лунки", new Color(1f, 0.65f, 0.5f));
                    break;
                }

                fishingTimer += Time.deltaTime;

                if (pressed)
                {
                    twitchCount++;
                    JerkLight();
                }

                // Поклёвка случается в случайный момент: 4–30 секунд.
                if (fishingTimer >= biteTime)
                {
                    if (willBite && twitchCount >= 3)
                        StartFight();
                    else
                        EndAttempt("Не клюёт...", new Color(1f, 0.7f, 0.4f));
                    break;
                }

                SetStatus("Ждём поклёвки...", new Color(0.8f, 0.92f, 1f));
                SetHint("ЛКМ — подёргивай удочку");
                break;

            case FishingState.Fight:
                if (!near)
                {
                    EndAttempt("Отошёл от лунки — рыба ушла", new Color(1f, 0.65f, 0.5f));
                    break;
                }

                fightTime += Time.deltaTime;
                fightFill -= fightDecay * Time.deltaTime;

                if (pressed)
                {
                    fightFill += FightClick;
                    JerkLight();
                }

                if (fightFill <= 0f)
                {
                    fightFill = 0f;
                    slackTime += Time.deltaTime;
                    if (slackTime >= 0.8f)
                    {
                        EndAttempt("Леска ослабла — рыба ушла", new Color(1f, 0.55f, 0.45f));
                        break;
                    }
                }
                else
                {
                    slackTime = 0f;
                }

                fightFill = Mathf.Clamp(fightFill, 0f, 100f);
                UpdateFightWindow();

                if (fightFill >= 100f)
                {
                    if (currentWeight > 1.2f && !hasNet && Random.value < 0.5f)
                    {
                        EndAttempt("Без подсачка рыба ушла!", new Color(1f, 0.55f, 0.45f));
                        break;
                    }
                    if (catchRoutine != null) StopCoroutine(catchRoutine);
                    catchRoutine = StartCoroutine(CatchPresentation(currentSpecies, currentWeight));
                    break;
                }

                if (fightTime >= FightLimit)
                {
                    EndAttempt("Сорвалась...", new Color(1f, 0.6f, 0.5f));
                    break;
                }

                SetHint("Чаще жми ЛКМ — заполни шкалу!");
                break;

            case FishingState.Landing:
                break;
        }
    }

    private void StartWaiting()
    {
        fishingState = FishingState.Waiting;
        fishingTimer = 0f;
        twitchCount = 0;

        // Случайный момент поклёвки — от 4 до 30 секунд.
        biteTime = Random.Range(5f, 30f);
        float biteChance = 0.78f + (rodLevel - 1) * 0.04f;
        if (selectedJig == 0) biteChance += 0.05f;
        else if (selectedJig == 2) biteChance -= 0.05f;
        willBite = Random.value < Mathf.Clamp01(biteChance);

        JerkLight();
        SetStatus("Забросил...", new Color(0.8f, 0.9f, 1f));
    }

    private void StartFight()
    {
        fishingState = FishingState.Fight;
        currentSpecies = PickSpecies();

        float t = Random.value;
        if (rodLevel > 1) t = Mathf.Pow(t, 1f / (1f + 0.12f * (rodLevel - 1)));
        currentWeight = Mathf.Round(Mathf.Lerp(currentSpecies.MinWeight, currentSpecies.MaxWeight, t) * 10f) / 10f;

        fightDecay = 28f + Mathf.Clamp01(currentWeight / 4f) * 10f;
        fightFill = 30f;
        fightTime = 0f;
        slackTime = 0f;

        SetStatus("ПОКЛЁВКА!", new Color(1f, 0.85f, 0.2f));
        SetHint("Жми ЛКМ быстрее!");

        if (rodRect != null)
        {
            if (rodRoutine != null) StopCoroutine(rodRoutine);
            rodRoutine = StartCoroutine(JerkRod(true));
        }
    }

    private FishSpecies PickSpecies()
    {
        float total = 0f;
        for (int i = 0; i < FishTable.Length; i++)
            total += SpeciesWeight(FishTable[i]);

        float roll = Random.value * total;
        for (int i = 0; i < FishTable.Length; i++)
        {
            roll -= SpeciesWeight(FishTable[i]);
            if (roll <= 0f) return FishTable[i];
        }
        return FishTable[1];
    }

    private float SpeciesWeight(FishSpecies species)
    {
        float baseWeight;
        if (selectedJig == 0) baseWeight = species.SmallWeight;
        else if (selectedJig == 1) baseWeight = species.PredatorWeight;
        else baseWeight = species.BigWeight;

        // Чем лучше удочка, тем выше шанс на крупную и редкую рыбу.
        float rarity = Mathf.InverseLerp(0.4f, 6f, species.MaxWeight);
        float rodBonus = 1f + (rodLevel - 1) * (0.05f + rarity * 0.3f);
        return baseWeight * rodBonus;
    }

    private void JerkLight()
    {
        if (rodRect == null) return;
        if (rodRoutine != null) StopCoroutine(rodRoutine);
        rodRoutine = StartCoroutine(JerkRod(false));
    }

    private void EndAttempt(string reason, Color color)
    {
        fishingState = FishingState.Idle;
        fishingTimer = 0f;
        twitchCount = 0;
        fightFill = 0f;
        fightTime = 0f;
        slackTime = 0f;
        attemptCooldown = AttemptCooldown;
        cooldownReason = reason;
        cooldownColor = color;
        SetHint("");
        if (fightWindow != null) fightWindow.SetActive(false);
    }

    // ===== Анимация вываживания (как в «Русской рыбалке») =====

    private IEnumerator CatchPresentation(FishSpecies species, float weight)
    {
        fishingState = FishingState.Landing;
        if (fightWindow != null) fightWindow.SetActive(false);

        int price = Mathf.RoundToInt(species.PricePerKg * weight) + 10;

        Vector3 hole = NearestHolePoint();
        SpawnBurst(hole + Vector3.up * 0.1f, new Color(0.7f, 0.9f, 1f), 30f);

        GameObject model = BuildFishModel(species, weight);
        model.transform.position = hole + Vector3.up * 0.2f;
        model.transform.rotation = Quaternion.Euler(0f, 90f, 30f);

        Camera cam = Camera.main;
        float time = 0f;

        // Рыба вылетает из лунки и летит к камере
        while (time < 1.1f)
        {
            time += Time.deltaTime;
            float k = Mathf.Clamp01(time / 1.1f);

            Vector3 target = cam.transform.position
                + cam.transform.forward * 1.45f
                + cam.transform.right * 0.28f
                - cam.transform.up * 0.05f;

            model.transform.position = Vector3.Lerp(hole + Vector3.up * 0.2f, target, k)
                + Vector3.up * Mathf.Sin(k * Mathf.PI) * 0.8f;
            model.transform.rotation = Quaternion.Euler(0f, 90f, Mathf.Sin(time * 26f) * 20f);
            yield return null;
        }

        ShowCatchCard(species, weight, price);

        // Держим рыбу перед камерой, она бьётся
        float hold = 2.4f;
        while (hold > 0f)
        {
            hold -= Time.deltaTime;
            Vector3 target = cam.transform.position
                + cam.transform.forward * 1.45f
                + cam.transform.right * 0.28f
                - cam.transform.up * 0.05f;

            model.transform.position = Vector3.Lerp(model.transform.position, target, 1f - Mathf.Exp(-10f * Time.deltaTime));
            model.transform.rotation = Quaternion.Euler(0f, 90f, Mathf.Sin(Time.time * 9f) * 14f);
            yield return null;
        }

        HideCatchCard();
        Object.Destroy(model);

        basket.Add(new CaughtFish { Name = species.Name, Weight = weight, Price = price });

        fish++;
        if (fishText != null) fishText.text = "Рыба: " + fish + "/" + TargetFish;

        EndAttempt("Пойман " + species.Name + " — " + weight.ToString("0.0") + " кг (+" + price + " руб.)",
            new Color(0.45f, 1f, 0.6f));

        if (fish >= TargetFish)
        {
            gameWon = true;
            SetStatus("Победа! Улов собран.", new Color(1f, 0.85f, 0.3f));
            SetHint("");
        }

        catchRoutine = null;
    }

    private GameObject BuildFishModel(FishSpecies species, float weight)
    {
        var root = new GameObject("CatchFish");
        float length = Mathf.Clamp(0.55f + weight * 0.32f, 0.6f, 2.1f);

        Material bodyMaterial = CreateMaterial(species.Color, 0.15f, 0.55f);
        Material bellyMaterial = CreateMaterial(Color.Lerp(species.Color, Color.white, 0.55f), 0.1f, 0.5f);
        Material finMaterial = CreateMaterial(Color.Lerp(species.Color, Color.black, 0.3f), 0.05f, 0.4f);
        Material eyeMaterial = CreateMaterial(new Color(0.05f, 0.05f, 0.05f), 0.2f, 0.7f);

        CreateFishPart(root.transform, PrimitiveType.Sphere, "Body",
            Vector3.zero, new Vector3(length * 0.62f, length * 0.26f, length * 0.18f), bodyMaterial);
        CreateFishPart(root.transform, PrimitiveType.Sphere, "Belly",
            new Vector3(0f, -length * 0.06f, 0f),
            new Vector3(length * 0.55f, length * 0.17f, length * 0.15f), bellyMaterial);

        var tail = CreateFishPart(root.transform, PrimitiveType.Cube, "Tail",
            new Vector3(-length * 0.4f, 0f, 0f),
            new Vector3(length * 0.26f, length * 0.3f, 0.02f), finMaterial);
        tail.transform.localRotation = Quaternion.Euler(0f, 0f, 18f);

        CreateFishPart(root.transform, PrimitiveType.Cube, "TopFin",
            new Vector3(-length * 0.04f, length * 0.16f, 0f),
            new Vector3(length * 0.24f, length * 0.12f, 0.02f), finMaterial);

        CreateFishPart(root.transform, PrimitiveType.Cube, "SideFinL",
            new Vector3(length * 0.04f, -length * 0.02f, length * 0.1f),
            new Vector3(length * 0.14f, length * 0.06f, 0.02f), finMaterial);
        CreateFishPart(root.transform, PrimitiveType.Cube, "SideFinR",
            new Vector3(length * 0.04f, -length * 0.02f, -length * 0.1f),
            new Vector3(length * 0.14f, length * 0.06f, 0.02f), finMaterial);

        CreateFishPart(root.transform, PrimitiveType.Sphere, "EyeL",
            new Vector3(length * 0.24f, length * 0.05f, length * 0.095f),
            Vector3.one * (length * 0.045f), eyeMaterial);
        CreateFishPart(root.transform, PrimitiveType.Sphere, "EyeR",
            new Vector3(length * 0.24f, length * 0.05f, -length * 0.095f),
            Vector3.one * (length * 0.045f), eyeMaterial);

        return root;
    }

    private static GameObject CreateFishPart(Transform parent, PrimitiveType type, string name,
        Vector3 localPosition, Vector3 localScale, Material material)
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

    private void SpawnBurst(Vector3 position, Color color, float speed)
    {
        var go = new GameObject("Splash");
        go.transform.position = position;

        var ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = ps.main;
        main.duration = 0.5f;
        main.loop = false;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.4f, 0.9f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(speed * 0.4f, speed);
        main.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.22f);
        main.startColor = color;
        main.maxParticles = 120;
        main.gravityModifier = 1.4f;

        var emission = ps.emission;
        emission.rateOverTime = 0f;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 36) });

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 28f;
        shape.radius = 0.25f;

        var renderer = go.GetComponent<ParticleSystemRenderer>();
        Shader shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        if (shader == null) shader = Shader.Find("Particles/Standard Unlit");
        if (shader != null)
        {
            var material = new Material(shader);
            if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", Color.white);
            renderer.sharedMaterial = material;
        }

        ps.Play();
        Object.Destroy(go, 2f);
    }

    // ===== Окно вываживания =====

    private void UpdateFightWindow()
    {
        if (fightFillImage != null)
        {
            var rect = fightFillImage.rectTransform;
            rect.anchorMin = new Vector2(0f, 0f);
            rect.anchorMax = new Vector2(Mathf.Clamp01(fightFill / 100f), 1f);
            rect.offsetMin = new Vector2(2f, 2f);
            rect.offsetMax = new Vector2(-2f, -2f);
        }
        if (fightTitle != null)
        {
            fightTitle.text = "ПОДСЕКАЙ!";
        }
    }

    private void EnsureFightWindow()
    {
        if (fightWindowBuilt) return;

        var canvasGO = GameObject.Find("Canvas");
        if (canvasGO == null) return;

        fightWindow = new GameObject("FightWindow", typeof(RectTransform), typeof(Image));
        fightWindow.transform.SetParent(canvasGO.transform, false);

        var rect = (RectTransform)fightWindow.transform;
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(760f, 240f);
        rect.anchoredPosition = new Vector2(0f, 60f);

        var bg = fightWindow.GetComponent<Image>();
        bg.color = new Color(0.04f, 0.09f, 0.16f, 0.95f);
        bg.raycastTarget = false;

        fightTitle = CreateText(fightWindow.transform, "FightTitle", "ПОДСЕКАЙ!", 38, new Color(1f, 0.85f, 0.3f));
        fightTitle.fontStyle = FontStyle.Bold;
        fightTitle.alignment = TextAnchor.MiddleCenter;
        MakeTextReadable(fightTitle, 2f);
        var titleRect = fightTitle.rectTransform;
        titleRect.anchorMin = new Vector2(0f, 1f);
        titleRect.anchorMax = new Vector2(1f, 1f);
        titleRect.pivot = new Vector2(0.5f, 1f);
        titleRect.sizeDelta = new Vector2(0f, 60f);
        titleRect.anchoredPosition = new Vector2(0f, -16f);

        var barBg = new GameObject("BarBg", typeof(RectTransform), typeof(Image));
        barBg.transform.SetParent(fightWindow.transform, false);
        var barRect = (RectTransform)barBg.transform;
        barRect.anchorMin = new Vector2(0f, 0.5f);
        barRect.anchorMax = new Vector2(1f, 0.5f);
        barRect.pivot = new Vector2(0.5f, 0.5f);
        barRect.sizeDelta = new Vector2(-90f, 50f);
        barRect.anchoredPosition = new Vector2(0f, -26f);

        var barBgImage = barBg.GetComponent<Image>();
        barBgImage.color = new Color(0.1f, 0.16f, 0.28f, 1f);
        barBgImage.raycastTarget = false;

        var fillGO = new GameObject("Fill", typeof(RectTransform), typeof(Image));
        fillGO.transform.SetParent(barBg.transform, false);
        fightFillImage = fillGO.GetComponent<Image>();
        fightFillImage.color = new Color(0.35f, 0.9f, 0.55f, 1f);
        fightFillImage.raycastTarget = false;

        var hint = CreateText(fightWindow.transform, "FightHint",
            "Часто жми ЛКМ, пока шкала не заполнится", 22, new Color(0.82f, 0.9f, 1f));
        hint.alignment = TextAnchor.MiddleCenter;
        MakeTextReadable(hint, 1.5f);
        var hintRect = hint.rectTransform;
        hintRect.anchorMin = new Vector2(0f, 0.5f);
        hintRect.anchorMax = new Vector2(1f, 0.5f);
        hintRect.pivot = new Vector2(0.5f, 0.5f);
        hintRect.sizeDelta = new Vector2(-60f, 40f);
        hintRect.anchoredPosition = new Vector2(0f, -82f);

        UpdateFightWindow();
        fightWindow.SetActive(false);
        fightWindowBuilt = true;
    }

    // ===== Карточка улова =====

    private void EnsureCatchCard()
    {
        if (catchCardBuilt) return;

        var canvasGO = GameObject.Find("Canvas");
        if (canvasGO == null) return;

        catchCard = new GameObject("CatchCard", typeof(RectTransform), typeof(Image));
        catchCard.transform.SetParent(canvasGO.transform, false);

        var rect = (RectTransform)catchCard.transform;
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(760f, 220f);
        rect.anchoredPosition = new Vector2(0f, 230f);

        var image = catchCard.GetComponent<Image>();
        image.color = new Color(0.03f, 0.1f, 0.18f, 0.92f);
        image.raycastTarget = false;

        catchCardTitle = CreateText(catchCard.transform, "CatchTitle", "ПОЙМАНА РЫБА", 38,
            new Color(1f, 0.85f, 0.3f));
        catchCardTitle.fontStyle = FontStyle.Bold;
        MakeTextReadable(catchCardTitle, 2f);
        var titleRect = catchCardTitle.rectTransform;
        titleRect.anchorMin = new Vector2(0f, 1f);
        titleRect.anchorMax = new Vector2(1f, 1f);
        titleRect.pivot = new Vector2(0.5f, 1f);
        titleRect.sizeDelta = new Vector2(0f, 70f);
        titleRect.anchoredPosition = new Vector2(0f, -18f);

        catchCardSubtitle = CreateText(catchCard.transform, "CatchSubtitle", "", 34, Color.white);
        catchCardSubtitle.fontStyle = FontStyle.Bold;
        MakeTextReadable(catchCardSubtitle, 1.8f);
        var subtitleRect = catchCardSubtitle.rectTransform;
        subtitleRect.anchorMin = new Vector2(0f, 0f);
        subtitleRect.anchorMax = new Vector2(1f, 1f);
        subtitleRect.offsetMin = new Vector2(20f, 26f);
        subtitleRect.offsetMax = new Vector2(-20f, -76f);

        catchCard.SetActive(false);
        catchCardBuilt = true;
    }

    private void ShowCatchCard(FishSpecies species, float weight, int price)
    {
        EnsureCatchCard();
        if (catchCard == null) return;

        if (catchCardTitle != null) catchCardTitle.text = "ПОЙМАНА РЫБА";
        if (catchCardSubtitle != null)
            catchCardSubtitle.text = species.Name + "  —  " + weight.ToString("0.0") + " кг  •  +" + price + " руб.";

        catchCard.SetActive(true);
    }

    private void HideCatchCard()
    {
        if (catchCard != null) catchCard.SetActive(false);
    }

    private void SetStatus(string text, Color color)
    {
        if (statusText == null) return;
        statusText.text = text;
        statusText.color = color;
    }

    private void SetHint(string text)
    {
        if (hintText == null) return;
        hintText.text = text;
    }
}
