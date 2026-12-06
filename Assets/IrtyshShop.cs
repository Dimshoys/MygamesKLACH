using UnityEngine;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// ===== Рыбацкая лавка: продажа улова и улучшение удочки =====
public partial class IrtyshGame
{
    private struct CaughtFish
    {
        public string Name;
        public float Weight;
        public int Price;
    }

    private readonly System.Collections.Generic.List<CaughtFish> basket =
        new System.Collections.Generic.List<CaughtFish>();

    private int money;
    private int rodLevel = 1;
    private const int MaxRodLevel = 5;
    private static readonly int[] RodUpgradeCosts = { 0, 150, 400, 900, 1800, 0 };

    private readonly Vector3 shopPosition = new Vector3(-112f, 0f, -26f);
    private const float ShopRadius = 5f;

    private bool shopOpen;
    private bool shopBuilt;
    private GameObject shopPanel;
    private GameObject shopPrompt;
    private Text shopMoneyText;
    private Text shopBasketText;
    private Text shopRodText;
    private Text shopSellLabel;
    private Text shopUpgradeLabel;
    private Text shopToastText;
    private float shopToastTimer;
    private Transform sellerHead;

    private int BasketValue()
    {
        int sum = 0;
        for (int i = 0; i < basket.Count; i++) sum += basket[i].Price;
        return sum;
    }

    private void CreateShopKiosk()
    {
        var root = new GameObject("FishingShop").transform;
        root.position = shopPosition;
        root.rotation = Quaternion.Euler(0f, 90f, 0f);

        Material wood = CreateMaterial(new Color(0.33f, 0.22f, 0.14f), 0f, 0.1f);
        Material woodDark = CreateMaterial(new Color(0.2f, 0.13f, 0.08f), 0f, 0.08f);
        Material snow = CreateMaterial(new Color(0.93f, 0.96f, 1f), 0f, 0.05f);
        Material warm = CreateUnlitColor(new Color(1f, 0.8f, 0.48f));
        Material gold = CreateMaterial(new Color(0.85f, 0.65f, 0.25f), 0.5f, 0.45f);
        Material ice = CreateMaterial(new Color(0.8f, 0.9f, 0.98f), 0f, 0.4f);

        // Площадка и сруб
        CreatePart(root, PrimitiveType.Cube, "ShopBase", new Vector3(0f, 0.12f, 0f), new Vector3(7.2f, 0.24f, 6.2f), woodDark);
        CreatePart(root, PrimitiveType.Cube, "ShopFloor", new Vector3(0f, 0.25f, 0f), new Vector3(6.4f, 0.1f, 5.4f), ice);

        CreatePart(root, PrimitiveType.Cube, "ShopBack", new Vector3(0f, 1.6f, -2.3f), new Vector3(6f, 3.2f, 0.3f), wood);
        CreatePart(root, PrimitiveType.Cube, "ShopLeft", new Vector3(-2.85f, 1.6f, 0f), new Vector3(0.3f, 3.2f, 4.6f), wood);
        CreatePart(root, PrimitiveType.Cube, "ShopRight", new Vector3(2.85f, 1.6f, 0f), new Vector3(0.3f, 3.2f, 4.6f), wood);
        CreatePart(root, PrimitiveType.Cube, "ShopRoof", new Vector3(0f, 3.4f, 0f), new Vector3(6.8f, 0.35f, 5.4f), woodDark);
        CreatePart(root, PrimitiveType.Cube, "ShopSnow", new Vector3(0f, 3.65f, 0f), new Vector3(7f, 0.28f, 5.6f), snow);

        // Прилавок и тёплый свет внутри
        CreatePart(root, PrimitiveType.Cube, "Counter", new Vector3(0f, 0.95f, 2.05f), new Vector3(5.4f, 0.22f, 1.1f), woodDark);
        CreatePart(root, PrimitiveType.Cube, "ShopGlow", new Vector3(0f, 2.5f, -2.12f), new Vector3(4.6f, 1f, 0.08f), warm);
        CreatePart(root, PrimitiveType.Cube, "WindowFrameL", new Vector3(-2.35f, 2.1f, 2.22f), new Vector3(0.16f, 1.5f, 0.18f), woodDark);
        CreatePart(root, PrimitiveType.Cube, "WindowFrameR", new Vector3(2.35f, 2.1f, 2.22f), new Vector3(0.16f, 1.5f, 0.18f), woodDark);
        CreatePart(root, PrimitiveType.Cube, "WindowFrameM", new Vector3(0f, 2.1f, 2.22f), new Vector3(0.14f, 1.5f, 0.18f), woodDark);

        // Вывеска
        CreatePart(root, PrimitiveType.Cube, "SignFrame", new Vector3(0f, 3.15f, 2.45f), new Vector3(4.45f, 0.95f, 0.14f), gold);
        CreatePart(root, PrimitiveType.Cube, "Sign", new Vector3(0f, 3.15f, 2.47f), new Vector3(4.2f, 0.75f, 0.17f), woodDark);
        CreatePart(root, PrimitiveType.Cube, "SignSnow", new Vector3(0f, 3.55f, 2.45f), new Vector3(4.3f, 0.1f, 0.22f), snow);
        CreateShopSignCanvas(root);

        // Фонарь
        CreatePart(root, PrimitiveType.Cube, "LanternPost", new Vector3(-3.1f, 1.4f, 1.9f), new Vector3(0.14f, 2.8f, 0.14f), woodDark);
        CreatePart(root, PrimitiveType.Cube, "Lantern", new Vector3(-3.1f, 2.9f, 1.9f), new Vector3(0.5f, 0.55f, 0.5f), warm);
        CreatePart(root, PrimitiveType.Cube, "LanternCap", new Vector3(-3.1f, 3.22f, 1.9f), new Vector3(0.72f, 0.12f, 0.72f), gold);

        // Ящики рядом
        CreatePart(root, PrimitiveType.Cube, "CrateA", new Vector3(3.7f, 0.45f, 2.1f), new Vector3(1.1f, 0.9f, 1.1f), wood);
        CreatePart(root, PrimitiveType.Cube, "CrateB", new Vector3(4.2f, 0.35f, 1.2f), new Vector3(0.8f, 0.7f, 0.8f), woodDark);
        CreatePart(root, PrimitiveType.Cube, "CrateSnow", new Vector3(3.7f, 0.95f, 2.1f), new Vector3(1.15f, 0.1f, 1.15f), snow);

        CreateShopSeller(root);
        CreateShopPier();
    }

    // Небольшой деревянный пирс у лавки — от левого берега к магазину.
    private void CreateShopPier()
    {
        var root = new GameObject("ShopPier").transform;

        Material plank = CreateMaterial(new Color(0.42f, 0.29f, 0.17f), 0f, 0.12f);
        Material plankDark = CreateMaterial(new Color(0.24f, 0.16f, 0.1f), 0f, 0.08f);
        Material snow = CreateMaterial(new Color(0.93f, 0.96f, 1f), 0f, 0.05f);
        Material warm = CreateUnlitColor(new Color(1f, 0.8f, 0.48f));
        Material water = CreateUnlitColor(new Color(0.05f, 0.13f, 0.2f));
        Material hull = CreateMaterial(new Color(0.32f, 0.2f, 0.12f), 0f, 0.12f);

        float z = shopPosition.z;
        float bankX = -150f;
        float endX = shopPosition.x - 2f;
        float centerX = (bankX + endX) * 0.5f;
        float length = endX - bankX;

        // Тёмная вода под пирсом
        CreateBox(root, "PierWater", new Vector3(centerX, 0.05f, z),
            new Vector3(length + 10f, 0.03f, 17f), water);

        // Настил
        for (float x = bankX; x <= endX; x += 3.6f)
        {
            CreateBox(root, "Plank", new Vector3(x, 0.32f, z),
                new Vector3(3.4f, 0.16f, 12f), plank);
        }

        // Продольные лаги
        CreateBox(root, "StringerA", new Vector3(centerX, 0.16f, z - 5.4f),
            new Vector3(length, 0.3f, 0.5f), plankDark);
        CreateBox(root, "StringerB", new Vector3(centerX, 0.16f, z + 5.4f),
            new Vector3(length, 0.3f, 0.5f), plankDark);

        // Сваи
        for (float x = bankX + 3f; x <= endX; x += 9f)
        {
            for (int side = -1; side <= 1; side += 2)
            {
                float pz = z + side * 5.4f;
                CreateBox(root, "Post", new Vector3(x, 0.85f, pz),
                    new Vector3(0.34f, 1.7f, 0.34f), plankDark);
                CreateBox(root, "PostSnow", new Vector3(x, 1.74f, pz),
                    new Vector3(0.5f, 0.12f, 0.5f), snow);
            }
        }

        // Фонарь в конце пирса
        CreateBox(root, "PierLanternPost", new Vector3(endX - 1f, 1.5f, z + 5.2f),
            new Vector3(0.16f, 3f, 0.16f), plankDark);
        CreateBox(root, "PierLantern", new Vector3(endX - 1f, 3.05f, z + 5.2f),
            new Vector3(0.55f, 0.6f, 0.55f), warm);
        CreateBox(root, "PierLanternCap", new Vector3(endX - 1f, 3.4f, z + 5.2f),
            new Vector3(0.78f, 0.12f, 0.78f), plankDark);

        // Лодка у пирса
        var boat = new GameObject("MooredBoat").transform;
        boat.position = new Vector3(centerX + 5f, 0.28f, z + 9f);
        boat.rotation = Quaternion.Euler(0f, 12f, 0f);

        // Снежный спуск с набережной на пирс
        var ramp = CreateBox(root, "PierRamp", new Vector3(-149f, 3.7f, z),
            new Vector3(15f, 0.6f, 9f), snow);
        ramp.transform.rotation = Quaternion.Euler(0f, 0f, 30f);

        CreatePart(boat, PrimitiveType.Cube, "Hull",
            Vector3.zero, new Vector3(4.6f, 0.55f, 1.6f), hull);
        CreatePart(boat, PrimitiveType.Cube, "HullInner",
            new Vector3(0f, 0.18f, 0f), new Vector3(3.8f, 0.2f, 1.1f), plankDark);
        CreatePart(boat, PrimitiveType.Cube, "Seat",
            new Vector3(0.3f, 0.25f, 0f), new Vector3(0.5f, 0.12f, 1.3f), plank);
        CreatePart(boat, PrimitiveType.Cube, "Bow",
            new Vector3(2.25f, 0.1f, 0f), new Vector3(0.6f, 0.45f, 1.2f), hull);
    }

    private void CreateShopSignCanvas(Transform root)
    {
        var signGO = new GameObject("ShopSign", typeof(RectTransform), typeof(Canvas));
        signGO.transform.SetParent(root, false);

        var rect = (RectTransform)signGO.transform;
        rect.localPosition = new Vector3(0f, 3.13f, 2.58f);
        rect.localRotation = Quaternion.Euler(0f, 180f, 0f);
        rect.localScale = new Vector3(0.011f, 0.011f, 0.011f);
        rect.sizeDelta = new Vector2(380f, 80f);

        var canvas = signGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.sortingOrder = 5;

        var text = CreateText(signGO.transform, "SignText", "ЛАВКА", 60,
            new Color(1f, 0.86f, 0.42f));
        text.fontStyle = FontStyle.Bold;
        text.alignment = TextAnchor.MiddleCenter;
        var outline = text.gameObject.AddComponent<Outline>();
        outline.effectColor = new Color(0f, 0f, 0f, 0.9f);
        outline.effectDistance = new Vector2(2f, -2f);
        Stretch(text.rectTransform);
    }

    private void CreateShopSeller(Transform root)
    {
        Material skin = CreateMaterial(new Color(0.83f, 0.65f, 0.53f), 0f, 0.12f);
        Material coat = CreateMaterial(new Color(0.12f, 0.18f, 0.3f), 0f, 0.1f);
        Material fur = CreateMaterial(new Color(0.9f, 0.92f, 0.95f), 0f, 0.05f);
        Material hat = CreateMaterial(new Color(0.07f, 0.09f, 0.13f), 0f, 0.1f);
        Material scarf = CreateMaterial(new Color(0.6f, 0.12f, 0.12f), 0f, 0.1f);
        Material pants = CreateMaterial(new Color(0.1f, 0.1f, 0.14f), 0f, 0.1f);
        Material boots = CreateMaterial(new Color(0.035f, 0.035f, 0.045f), 0f, 0.3f);
        Material eyes = CreateMaterial(new Color(0.03f, 0.03f, 0.03f), 0f, 0.6f);

        var seller = new GameObject("ShopSeller").transform;
        seller.SetParent(root, false);
        seller.localPosition = new Vector3(0f, 0.3f, 0.95f);

        // Обувь и ноги
        CreatePart(seller, PrimitiveType.Cube, "SellerBootL",
            new Vector3(-0.14f, 0.07f, 0.03f), new Vector3(0.19f, 0.14f, 0.36f), boots);
        CreatePart(seller, PrimitiveType.Cube, "SellerBootR",
            new Vector3(0.14f, 0.07f, 0.03f), new Vector3(0.19f, 0.14f, 0.36f), boots);
        CreatePart(seller, PrimitiveType.Cylinder, "SellerLegL",
            new Vector3(-0.14f, 0.37f, 0f), new Vector3(0.17f, 0.3f, 0.17f), pants);
        CreatePart(seller, PrimitiveType.Cylinder, "SellerLegR",
            new Vector3(0.14f, 0.37f, 0f), new Vector3(0.17f, 0.3f, 0.17f), pants);

        // Тулуп
        CreatePart(seller, PrimitiveType.Cube, "SellerCoat",
            new Vector3(0f, 1f, 0f), new Vector3(0.66f, 0.82f, 0.4f), coat);
        CreatePart(seller, PrimitiveType.Cube, "SellerFur",
            new Vector3(0f, 0.61f, 0f), new Vector3(0.7f, 0.08f, 0.44f), fur);
        CreatePart(seller, PrimitiveType.Cube, "SellerBelt",
            new Vector3(0f, 0.78f, 0.01f), new Vector3(0.68f, 0.07f, 0.42f), hat);

        // Руки
        var armL = CreatePart(seller, PrimitiveType.Cylinder, "SellerArmL",
            new Vector3(-0.4f, 1.05f, 0f), new Vector3(0.15f, 0.34f, 0.15f), coat);
        armL.transform.localRotation = Quaternion.Euler(0f, 0f, 8f);
        var armR = CreatePart(seller, PrimitiveType.Cylinder, "SellerArmR",
            new Vector3(0.4f, 1.05f, 0f), new Vector3(0.15f, 0.34f, 0.15f), coat);
        armR.transform.localRotation = Quaternion.Euler(0f, 0f, -8f);
        CreatePart(seller, PrimitiveType.Sphere, "SellerHandL",
            new Vector3(-0.43f, 0.73f, 0.1f), new Vector3(0.15f, 0.15f, 0.15f), skin);
        CreatePart(seller, PrimitiveType.Sphere, "SellerHandR",
            new Vector3(0.43f, 0.73f, 0.1f), new Vector3(0.15f, 0.15f, 0.15f), skin);

        // Шарф
        CreatePart(seller, PrimitiveType.Cylinder, "SellerScarf",
            new Vector3(0f, 1.42f, 0f), new Vector3(0.24f, 0.06f, 0.24f), scarf);

        // Голова с шапкой и бородой
        var headRoot = new GameObject("SellerHead").transform;
        headRoot.SetParent(seller, false);
        headRoot.localPosition = new Vector3(0f, 1.66f, 0.02f);

        CreatePart(headRoot, PrimitiveType.Sphere, "Head",
            Vector3.zero, new Vector3(0.36f, 0.4f, 0.36f), skin);
        CreatePart(headRoot, PrimitiveType.Sphere, "Nose",
            new Vector3(0f, 0.01f, 0.18f), new Vector3(0.07f, 0.07f, 0.09f), skin);
        CreatePart(headRoot, PrimitiveType.Sphere, "EyeL",
            new Vector3(-0.09f, 0.08f, 0.155f), Vector3.one * 0.045f, eyes);
        CreatePart(headRoot, PrimitiveType.Sphere, "EyeR",
            new Vector3(0.09f, 0.08f, 0.155f), Vector3.one * 0.045f, eyes);
        CreatePart(headRoot, PrimitiveType.Sphere, "Beard",
            new Vector3(0f, -0.13f, 0.12f), new Vector3(0.3f, 0.19f, 0.2f), fur);
        CreatePart(headRoot, PrimitiveType.Cylinder, "Hat",
            new Vector3(0f, 0.23f, 0f), new Vector3(0.38f, 0.13f, 0.38f), hat);
        CreatePart(headRoot, PrimitiveType.Cylinder, "HatBrim",
            new Vector3(0f, 0.14f, 0f), new Vector3(0.44f, 0.03f, 0.44f), fur);
        CreatePart(headRoot, PrimitiveType.Sphere, "HatPom",
            new Vector3(0f, 0.38f, 0f), Vector3.one * 0.11f, fur);

        sellerHead = headRoot;
    }

    private void UpdateShop()
    {
        if (sellerHead != null)
        {
            sellerHead.localRotation = Quaternion.Euler(
                Mathf.Sin(Time.time * 0.8f) * 3f,
                Mathf.Sin(Time.time * 0.55f) * 14f,
                0f);
        }

        EnsureShopUI();
        if (shopBuilt)
        {
            float distance = player != null
                ? Vector2.Distance(new Vector2(player.position.x, player.position.z),
                    new Vector2(shopPosition.x, shopPosition.z))
                : float.MaxValue;

            bool near = distance <= ShopRadius;

            if (shopPrompt != null && shopPrompt.activeSelf != (near && !shopOpen))
                shopPrompt.SetActive(near && !shopOpen);

            if (shopToastTimer > 0f)
            {
                shopToastTimer -= Time.deltaTime;
                if (shopToastText != null) shopToastText.text = shopToastTimer > 0f ? shopToastText.text : "";
            }

            bool interact = false;
            bool close = false;
#if ENABLE_INPUT_SYSTEM
            var kb = Keyboard.current;
            if (kb != null)
            {
                interact = kb.eKey.wasPressedThisFrame;
                close = kb.escapeKey.wasPressedThisFrame;
            }
#else
            interact = Input.GetKeyDown(KeyCode.E);
            close = Input.GetKeyDown(KeyCode.Escape);
#endif

            if (shopOpen && close)
            {
                CloseShop();
            }
            else if (interact)
            {
                if (shopOpen) CloseShop();
                else if (near) TryOpenShop();
                else ShowToast("Подойди к лавке", new Color(1f, 0.8f, 0.5f));
            }
        }

        if (shopOpen) RefreshShop();
    }

    private void TryOpenShop()
    {
        if (fishingState != FishingState.Idle)
        {
            ShowToast("Сначала закончи рыбалку", new Color(1f, 0.78f, 0.45f));
            return;
        }

        shopOpen = true;
        if (inventoryVisible && inventoryPanel != null)
        {
            inventoryVisible = false;
            inventoryPanel.SetActive(false);
        }
        if (shopPanel != null) shopPanel.SetActive(true);
        if (shopPrompt != null) shopPrompt.SetActive(false);
        SetPlayerControl(false);
        RefreshShop();
    }

    private void CloseShop()
    {
        shopOpen = false;
        if (shopPanel != null) shopPanel.SetActive(false);
        SetPlayerControl(true);
    }

    private void ShowShopToast(string text)
    {
        if (shopToastText == null) return;
        shopToastText.text = text;
        shopToastTimer = 2.5f;
    }

    private void SellCatch()
    {
        if (basket.Count == 0)
        {
            ShowShopToast("Улов пуст — сначала поймай рыбу");
            return;
        }

        int total = BasketValue();
        int count = basket.Count;
        money += total;
        basket.Clear();

        ShowShopToast("Продан улов: " + count + " рыб  +" + total + " руб.");
        RefreshShop();
        RefreshGear();
        if (inventoryBuilt) RefreshInventory();
    }

    private void UpgradeRod()
    {
        if (rodLevel >= MaxRodLevel)
        {
            ShowShopToast("Удочка уже максимального уровня");
            return;
        }

        int cost = RodUpgradeCosts[rodLevel];
        if (money < cost)
        {
            ShowShopToast("Не хватает " + (cost - money) + " руб.");
            return;
        }

        money -= cost;
        rodLevel++;

        ShowShopToast("Удочка улучшена до уровня " + rodLevel + "!");
        RefreshShop();
        RefreshGear();
        if (inventoryBuilt) RefreshInventory();
    }

    private void EnsureShopUI()
    {
        if (shopBuilt) return;

        var canvasGO = GameObject.Find("Canvas");
        if (canvasGO == null) return;

        // Подсказка у лавки
        shopPrompt = new GameObject("ShopPrompt", typeof(RectTransform));
        shopPrompt.transform.SetParent(canvasGO.transform, false);
        var promptText = shopPrompt.AddComponent<Text>();
        promptText.font = GetFont();
        promptText.text = "E — Рыбацкая лавка";
        promptText.fontSize = 30;
        promptText.fontStyle = FontStyle.Bold;
        promptText.color = new Color(1f, 0.87f, 0.45f);
        promptText.alignment = TextAnchor.MiddleCenter;
        promptText.horizontalOverflow = HorizontalWrapMode.Overflow;
        promptText.raycastTarget = false;
        var promptOutline = shopPrompt.AddComponent<Outline>();
        promptOutline.effectColor = new Color(0f, 0f, 0f, 0.9f);
        promptOutline.effectDistance = new Vector2(2f, -2f);
        var promptRect = (RectTransform)shopPrompt.transform;
        promptRect.anchorMin = new Vector2(0.5f, 0f);
        promptRect.anchorMax = new Vector2(0.5f, 0f);
        promptRect.pivot = new Vector2(0.5f, 0f);
        promptRect.sizeDelta = new Vector2(700f, 40f);
        promptRect.anchoredPosition = new Vector2(0f, 120f);
        shopPrompt.SetActive(false);

        // Панель магазина
        shopPanel = new GameObject("ShopPanel", typeof(RectTransform), typeof(Image));
        shopPanel.transform.SetParent(canvasGO.transform, false);

        var panelRect = (RectTransform)shopPanel.transform;
        panelRect.anchorMin = new Vector2(0.5f, 0.5f);
        panelRect.anchorMax = new Vector2(0.5f, 0.5f);
        panelRect.pivot = new Vector2(0.5f, 0.5f);
        panelRect.sizeDelta = new Vector2(720f, 500f);
        panelRect.anchoredPosition = new Vector2(0f, 20f);

        var panelImage = shopPanel.GetComponent<Image>();
        panelImage.sprite = GetRoundedSprite();
        panelImage.type = Image.Type.Sliced;
        panelImage.color = new Color(0.035f, 0.08f, 0.13f, 0.97f);

        var title = CreateText(shopPanel.transform, "ShopTitle", "РЫБАЦКАЯ ЛАВКА", 38,
            new Color(1f, 0.84f, 0.38f));
        title.fontStyle = FontStyle.Bold;
        title.alignment = TextAnchor.MiddleLeft;
        Place(title.rectTransform, new Vector2(32f, -20f), new Vector2(460f, 48f));
        MakeTextReadable(title, 2f);

        var subtitle = CreateText(shopPanel.transform, "ShopSubtitle", "Здесь продают улов и снасти", 22,
            new Color(0.72f, 0.82f, 0.95f));
        subtitle.alignment = TextAnchor.MiddleLeft;
        Place(subtitle.rectTransform, new Vector2(34f, -68f), new Vector2(460f, 28f));

        shopMoneyText = CreateText(shopPanel.transform, "ShopMoney", "0 руб.", 34,
            new Color(1f, 0.9f, 0.55f));
        shopMoneyText.fontStyle = FontStyle.Bold;
        shopMoneyText.alignment = TextAnchor.MiddleRight;
        var moneyRect = shopMoneyText.rectTransform;
        moneyRect.anchorMin = new Vector2(1f, 1f);
        moneyRect.anchorMax = new Vector2(1f, 1f);
        moneyRect.pivot = new Vector2(1f, 1f);
        moneyRect.sizeDelta = new Vector2(260f, 46f);
        moneyRect.anchoredPosition = new Vector2(-32f, -22f);

        var accent = CreateImage(shopPanel.transform, "ShopAccent", new Color(0.9f, 0.72f, 0.3f, 0.65f));
        Place(accent.rectTransform, new Vector2(32f, -100f), new Vector2(656f, 2f));

        shopBasketText = CreateText(shopPanel.transform, "BasketInfo", "", 23,
            new Color(0.86f, 0.93f, 1f));
        shopBasketText.alignment = TextAnchor.MiddleLeft;
        Place(shopBasketText.rectTransform, new Vector2(34f, -112f), new Vector2(640f, 32f));

        shopRodText = CreateText(shopPanel.transform, "RodInfo", "", 23,
            new Color(0.86f, 0.93f, 1f));
        shopRodText.alignment = TextAnchor.MiddleLeft;
        Place(shopRodText.rectTransform, new Vector2(34f, -148f), new Vector2(640f, 32f));

        shopSellLabel = CreateShopButton(shopPanel.transform, "SellButton", "ПРОДАТЬ УЛОВ",
            new Vector2(76f, -208f), new Vector2(568f, 66f), new Color(0.16f, 0.42f, 0.28f), SellCatch);

        shopUpgradeLabel = CreateShopButton(shopPanel.transform, "UpgradeButton", "УЛУЧШИТЬ УДОЧКУ",
            new Vector2(76f, -286f), new Vector2(568f, 66f), new Color(0.15f, 0.3f, 0.5f), UpgradeRod);

        CreateShopButton(shopPanel.transform, "CloseButton", "ЗАКРЫТЬ  [E]",
            new Vector2(76f, -364f), new Vector2(568f, 58f), new Color(0.16f, 0.18f, 0.22f), CloseShop);

        shopToastText = CreateText(shopPanel.transform, "ShopToast", "", 23,
            new Color(1f, 0.87f, 0.5f));
        shopToastText.fontStyle = FontStyle.Bold;
        shopToastText.alignment = TextAnchor.MiddleCenter;
        var toastRect = shopToastText.rectTransform;
        toastRect.anchorMin = new Vector2(0f, 0f);
        toastRect.anchorMax = new Vector2(1f, 0f);
        toastRect.pivot = new Vector2(0.5f, 0f);
        toastRect.sizeDelta = new Vector2(-40f, 30f);
        toastRect.anchoredPosition = new Vector2(0f, 16f);

        shopPanel.SetActive(false);
        shopBuilt = true;
        RefreshShop();
    }

    private void RefreshShop()
    {
        if (!shopBuilt) return;

        if (shopMoneyText != null) shopMoneyText.text = money + " руб.";

        if (shopBasketText != null)
            shopBasketText.text = "Улов: " + basket.Count + " рыб  •  " + BasketValue() + " руб.";

        if (shopRodText != null)
        {
            int bonus = (rodLevel - 1) * 25;
            shopRodText.text = "Удочка: уровень " + rodLevel + "/" + MaxRodLevel
                + "  •  шанс на крупную рыбу +" + bonus + "%";
        }

        if (shopSellLabel != null)
            shopSellLabel.text = basket.Count > 0
                ? "ПРОДАТЬ УЛОВ (" + basket.Count + ") — " + BasketValue() + " руб."
                : "ПРОДАТЬ УЛОВ — пусто";

        if (shopUpgradeLabel != null)
        {
            if (rodLevel >= MaxRodLevel)
                shopUpgradeLabel.text = "УДОЧКА МАКСИМАЛЬНОГО УРОВНЯ";
            else
                shopUpgradeLabel.text = "УЛУЧШИТЬ УДОЧКУ — " + RodUpgradeCosts[rodLevel] + " руб.";
        }
    }

    private Text CreateShopButton(Transform parent, string name, string label, Vector2 position,
        Vector2 size, Color color, UnityEngine.Events.UnityAction action)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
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

        var button = go.GetComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(action);

        var colors = button.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(1.18f, 1.18f, 1.18f, 1f);
        colors.pressedColor = new Color(0.85f, 0.85f, 0.85f, 1f);
        colors.selectedColor = Color.white;
        colors.fadeDuration = 0.08f;
        button.colors = colors;

        var text = CreateText(go.transform, "Label", label, 26, Color.white);
        text.fontStyle = FontStyle.Bold;
        MakeTextReadable(text, 1.8f);
        var textRect = text.rectTransform;
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        return text;
    }
}
