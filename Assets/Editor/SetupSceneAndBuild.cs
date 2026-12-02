using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class SetupSceneAndBuild
{
    private static Font defaultFont;

    [MenuItem("CookingGame/Setup And Build Everything")]
    public static void RunAll()
    {
        Debug.Log("=== [1/4] Reimporting Sprites as 2D Sprites ===");
        ConfigureSprites();

        Debug.Log("=== [2/4] Creating Floating Text Prefab ===");
        GameObject floatingPrefab = CreateFloatingTextPrefab();

        Debug.Log("=== [3/4] Building Complete Kitchen Scene ===");
        BuildKitchenScene(floatingPrefab);

        Debug.Log("=== [4/4] Building Standalone Windows Executable ===");
        BuildWindowsExecutable();

        Debug.Log("=== ALL STEPS FINISHED SUCCESSFULLY ===");
    }

    private static Font GetFont()
    {
        if (defaultFont == null)
        {
            defaultFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (defaultFont == null)
                defaultFont = Resources.GetBuiltinResource<Font>("Arial.ttf");
        }
        return defaultFont;
    }

    private static void ConfigureSprites()
    {
        AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
        string spriteFolder = "Assets/Sprites";
        string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { spriteFolder });

        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.alphaIsTransparency = true;
                importer.spritePixelsPerUnit = 100;
                importer.SaveAndReimport();
            }
        }
        AssetDatabase.Refresh();
    }

    private static GameObject CreateFloatingTextPrefab()
    {
        if (!Directory.Exists("Assets/Prefabs"))
        {
            Directory.CreateDirectory("Assets/Prefabs");
        }

        GameObject go = new GameObject("FloatingText", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text), typeof(FloatingText));
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(350, 50);

        Text txt = go.GetComponent<Text>();
        txt.font = GetFont();
        txt.fontSize = 24;
        txt.fontStyle = FontStyle.Bold;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.color = Color.yellow;

        string prefabPath = "Assets/Prefabs/FloatingText.prefab";
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, prefabPath);
        Object.DestroyImmediate(go);
        return prefab;
    }

    private static void BuildKitchenScene(GameObject floatingTextPrefab)
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // 1. Camera WITH AudioListener (CRITICAL FOR SOUND!)
        GameObject camGo = new GameObject("Main Camera");
        Camera cam = camGo.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.18f, 0.14f, 0.12f);
        cam.orthographic = true;
        cam.orthographicSize = 5f;
        cam.nearClipPlane = 0.3f;
        cam.farClipPlane = 1000f;
        cam.cullingMask = ~0;
        camGo.transform.position = new Vector3(0, 0, -10);
        camGo.tag = "MainCamera";

        // Add AudioListener to camera so player can hear all sounds!
        camGo.AddComponent<AudioListener>();

        // 2. EventSystem
        GameObject esGo = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

        // 3. SoundManager
        GameObject smGo = new GameObject("SoundManager");
        SoundManager sm = smGo.AddComponent<SoundManager>();
        sm.sfxSizzle = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/sfx_sizzle.wav");
        sm.sfxPlop = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/sfx_plop.wav");
        sm.sfxDing = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/sfx_ding.wav");
        sm.sfxCoin = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/sfx_coin.wav");
        sm.sfxBuzz = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/sfx_buzz.wav");
        sm.sfxWin = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/sfx_win.wav");
        sm.bgmCafe = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/bgm_cafe.wav");

        // 4. Main Canvas (1280x720 reference)
        GameObject canvasGo = new GameObject("CookingCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.pixelPerfect = false;

        RectTransform canvasRt = canvasGo.GetComponent<RectTransform>();
        canvasRt.localScale = Vector3.one;
        canvasRt.anchorMin = Vector2.zero;
        canvasRt.anchorMax = Vector2.one;
        canvasRt.sizeDelta = Vector2.zero;
        canvasRt.anchoredPosition = Vector2.zero;

        CanvasScaler scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720);
        scaler.matchWidthOrHeight = 1.0f; // Match height only → width scales freely, no horizontal clipping

        // Load Sprites
        Sprite sprBg = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/bg_kitchen.png");
        Sprite sprWajan = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/wajan_pan.png");
        Sprite sprStove = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/stove_burner.png");
        Sprite sprPlate = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/plate.png");
        Sprite sprBoard = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/cutting_board.png");
        Sprite sprBunBot = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/burger_bun_bottom.png");
        Sprite sprBunTop = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/burger_bun_top.png");
        Sprite sprPattyRaw = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/patty_raw.png");
        Sprite sprPattyCook = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/patty_cooked.png");
        Sprite sprPattyBurnt = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/patty_burnt.png");
        Sprite sprCheese = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/cheese_slice.png");
        Sprite sprLettuce = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/lettuce_leaf.png");
        Sprite sprTomato = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/tomato_slices.png");
        Sprite sprDrink = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/drink_cup_full.png");
        Sprite sprTrash = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/trash_can.png");
        Sprite sprCust1 = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/customer_1.png");
        Sprite sprCust2 = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/customer_2.png");
        Sprite sprCust3 = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/customer_3.png");
        Sprite sprBubble = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/bubble_order.png");
        Sprite sprCoin = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/icon_coin.png");
        Sprite sprHeart = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/icon_heart.png");
        Sprite sprStar = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/icon_star.png");
        Sprite sprBtnGreen = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/button_green.png");
        Sprite sprBtnOrange = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/button_orange.png");
        Sprite sprPanelWood = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/panel_wood.png");

        // High quality full-burger and combo order icons
        Sprite sprOrderClassic = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/icon_order_classic.png");
        Sprite sprOrderCheese = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/icon_order_cheese.png");
        Sprite sprOrderDeluxe = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/icon_order_deluxe.png");
        Sprite sprOrderCombo = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/icon_order_combo.png");
        Sprite sprOrderComboDeluxe = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/icon_order_combo_deluxe.png");

        // 4.1 Background Image
        CreateUIImage("Background", canvasGo.transform, sprBg, Vector2.zero, new Vector2(1280, 720));

        // 4.2 Top HUD Bar (Anchored, responsive, non-clipping)
        GameObject hudGo = new GameObject("HUD", typeof(RectTransform));
        hudGo.transform.SetParent(canvasGo.transform, false);
        RectTransform hudRt = hudGo.GetComponent<RectTransform>();
        hudRt.anchorMin = new Vector2(0, 1);
        hudRt.anchorMax = new Vector2(1, 1);
        hudRt.pivot = new Vector2(0.5f, 1);
        hudRt.anchoredPosition = Vector2.zero;
        hudRt.sizeDelta = new Vector2(0, 60);

        // Dark translucent banner stretching across full screen
        GameObject hudBg = CreateUIImage("HudBg", hudGo.transform, null, Vector2.zero, Vector2.zero);
        RectTransform hudBgRt = hudBg.GetComponent<RectTransform>();
        hudBgRt.anchorMin = Vector2.zero;
        hudBgRt.anchorMax = Vector2.one;
        hudBgRt.sizeDelta = Vector2.zero;
        hudBgRt.anchoredPosition = Vector2.zero;
        hudBg.GetComponent<Image>().color = new Color(0.12f, 0.08f, 0.06f, 0.95f);

        // --- LEFT HUD GROUP (Anchored to Left Edge) ---
        // Coin Icon
        GameObject coinGo = CreateUIImage("CoinIcon", hudGo.transform, sprCoin, Vector2.zero, new Vector2(32, 32));
        RectTransform coinRt = coinGo.GetComponent<RectTransform>();
        coinRt.anchorMin = new Vector2(0f, 0.5f);
        coinRt.anchorMax = new Vector2(0f, 0.5f);
        coinRt.pivot = new Vector2(0f, 0.5f);
        coinRt.anchoredPosition = new Vector2(15, 0);

        // Money Text
        GameObject moneyTextGo = CreateUIText("TextMoney", hudGo.transform, "Pendapatan: Rp 0", 18, TextAnchor.MiddleLeft, Vector2.zero, new Vector2(230, 36));
        RectTransform moneyRt = moneyTextGo.GetComponent<RectTransform>();
        moneyRt.anchorMin = new Vector2(0f, 0.5f);
        moneyRt.anchorMax = new Vector2(0f, 0.5f);
        moneyRt.pivot = new Vector2(0f, 0.5f);
        moneyRt.anchoredPosition = new Vector2(55, 0);
        Text txtMoney = moneyTextGo.GetComponent<Text>();
        txtMoney.color = new Color(1f, 0.88f, 0.15f);
        txtMoney.fontStyle = FontStyle.Bold;

        // Target Text
        GameObject targetTextGo = CreateUIText("TextTarget", hudGo.transform, "Target: Rp 150.000", 13, TextAnchor.MiddleLeft, Vector2.zero, new Vector2(160, 36));
        RectTransform targetRt = targetTextGo.GetComponent<RectTransform>();
        targetRt.anchorMin = new Vector2(0f, 0.5f);
        targetRt.anchorMax = new Vector2(0f, 0.5f);
        targetRt.pivot = new Vector2(0f, 0.5f);
        targetRt.anchoredPosition = new Vector2(295, 0);
        Text txtTarget = targetTextGo.GetComponent<Text>();
        txtTarget.color = new Color(0.85f, 0.85f, 0.85f);

        // --- CENTER HUD GROUP (Anchored to Center) ---
        // Timer Display
        GameObject timerTextGo = CreateUIText("TextTimer", hudGo.transform, "01:40", 28, TextAnchor.MiddleCenter, Vector2.zero, new Vector2(130, 42));
        RectTransform timerRt = timerTextGo.GetComponent<RectTransform>();
        timerRt.anchorMin = new Vector2(0.5f, 0.5f);
        timerRt.anchorMax = new Vector2(0.5f, 0.5f);
        timerRt.pivot = new Vector2(0.5f, 0.5f);
        timerRt.anchoredPosition = new Vector2(0, 0);
        Text txtTimer = timerTextGo.GetComponent<Text>();
        txtTimer.fontStyle = FontStyle.Bold;
        txtTimer.color = Color.white;

        // Combo Display (centered, 55px below HUD bar)
        GameObject comboTextGo = CreateUIText("TextCombo", hudGo.transform, "COMBO x2!", 24, TextAnchor.MiddleCenter, Vector2.zero, new Vector2(220, 36));
        RectTransform comboRt = comboTextGo.GetComponent<RectTransform>();
        comboRt.anchorMin = new Vector2(0.5f, 0.5f);
        comboRt.anchorMax = new Vector2(0.5f, 0.5f);
        comboRt.pivot = new Vector2(0.5f, 0.5f);
        comboRt.anchoredPosition = new Vector2(0, -55);
        Text txtCombo = comboTextGo.GetComponent<Text>();
        txtCombo.fontStyle = FontStyle.Bold;
        txtCombo.color = new Color(1f, 0.65f, 0.1f);
        comboTextGo.SetActive(false);

        // --- RIGHT HUD GROUP (Anchored to Right Edge with negative offsets) ---
        // 1. Quick Quit Button
        GameObject btnQuitGo = CreateAnchoredHUDButton("BtnQuickQuit", hudGo.transform, sprBtnOrange, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-15, 0), new Vector2(80, 38), "Keluar", 13);

        // 2. Pause / Menu Button
        GameObject btnPauseGo = CreateAnchoredHUDButton("BtnPause", hudGo.transform, sprBtnOrange, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-102, 0), new Vector2(80, 38), "Menu", 13);

        // 3. Help / Recipe Guide Button
        GameObject btnHelpGo = CreateAnchoredHUDButton("BtnHelp", hudGo.transform, sprBtnGreen, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-189, 0), new Vector2(100, 38), "Cara Main", 13);

        // 4. Fullscreen Toggle Button (F11)
        GameObject btnFullscreenGo = CreateAnchoredHUDButton("BtnFullscreen", hudGo.transform, sprBtnGreen, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-296, 0), new Vector2(140, 38), "Layar Penuh (F11)", 12);

        // Fullscreen Manager
        GameObject fsmGo = new GameObject("FullscreenManager", typeof(FullscreenManager));
        FullscreenManager fsm = fsmGo.GetComponent<FullscreenManager>();
        fsm.btnToggleFullscreen = btnFullscreenGo.GetComponent<Button>();
        fsm.textFullscreenBtn = btnFullscreenGo.GetComponentInChildren<Text>();

        // 4.3 Customer Section (Top counter)
        CustomerSlot[] customerSlots = new CustomerSlot[3];
        float[] slotX = new float[] { -380f, 0f, 380f };

        for (int i = 0; i < 3; i++)
        {
            GameObject slotGo = new GameObject($"CustomerSlot_{i + 1}", typeof(RectTransform), typeof(CustomerSlot));
            slotGo.transform.SetParent(canvasGo.transform, false);
            RectTransform srt = slotGo.GetComponent<RectTransform>();
            srt.anchoredPosition = new Vector2(slotX[i], 120);
            srt.sizeDelta = new Vector2(240, 270);

            CustomerSlot slot = slotGo.GetComponent<CustomerSlot>();

            // Ready Glow background (pulsing golden halo when order matches!)
            GameObject glowGo = CreateUIImage("ReadyGlow", slotGo.transform, sprPanelWood, new Vector2(0, 0), new Vector2(230, 260));
            Image glowImg = glowGo.GetComponent<Image>();
            glowImg.color = new Color(1f, 0.85f, 0.2f, 0.45f);
            slot.readyGlow = glowGo;
            glowGo.SetActive(false);

            // Customer Character Image
            GameObject charImgGo = CreateUIImage("CharacterImg", slotGo.transform, sprCust1, Vector2.zero, new Vector2(175, 225));
            slot.customerImage = charImgGo.GetComponent<Image>();

            // Transparent Button over customer for direct click serving
            GameObject btnCustServe = new GameObject("ServeClickArea", typeof(RectTransform), typeof(Button), typeof(Image));
            btnCustServe.transform.SetParent(slotGo.transform, false);
            RectTransform bcsRt = btnCustServe.GetComponent<RectTransform>();
            bcsRt.anchoredPosition = Vector2.zero;
            bcsRt.sizeDelta = new Vector2(190, 230);
            Image bcsImg = btnCustServe.GetComponent<Image>();
            bcsImg.color = new Color(0, 0, 0, 0);
            slot.serveButton = btnCustServe.GetComponent<Button>();

            // Ready Hint Text (appears above customer when food is ready!)
            GameObject readyHintGo = CreateUIText("ReadyHint", slotGo.transform, "★ KLIK UNTUK SAJIKAN! ★", 14, TextAnchor.MiddleCenter, new Vector2(0, -95), new Vector2(220, 28));
            Text rht = readyHintGo.GetComponent<Text>();
            rht.fontStyle = FontStyle.Bold;
            rht.color = new Color(1f, 0.9f, 0.15f);
            slot.readyHintText = rht;
            readyHintGo.SetActive(false);

            // Order Bubble (above customer)
            GameObject bubbleGo = CreateUIImage("OrderBubble", slotGo.transform, sprBubble, new Vector2(25, 120), new Vector2(175, 125));
            slot.orderBubble = bubbleGo;

            // Food icon inside bubble (prominent burger/drink icon)
            GameObject foodIconGo = CreateUIImage("FoodIcon", bubbleGo.transform, sprOrderCheese, new Vector2(0, 24), new Vector2(85, 54));
            slot.orderFoodIcon = foodIconGo.GetComponent<Image>();

            // Order name text - clean, crisp dark charcoal, bold, NO shadow
            GameObject nameTextGo = CreateUIText("OrderName", bubbleGo.transform, "Burger Keju", 14, TextAnchor.MiddleCenter, new Vector2(0, -12), new Vector2(165, 26));
            slot.orderNameText = nameTextGo.GetComponent<Text>();
            slot.orderNameText.color = new Color(0.15f, 0.15f, 0.15f);
            slot.orderNameText.fontStyle = FontStyle.Bold;

            // Order price text - crisp clean emerald green, bold, NO shadow
            GameObject priceTextGo = CreateUIText("OrderPrice", bubbleGo.transform, "Rp 28.000", 14, TextAnchor.MiddleCenter, new Vector2(0, -32), new Vector2(165, 22));
            slot.orderPriceText = priceTextGo.GetComponent<Text>();
            slot.orderPriceText.color = new Color(0.08f, 0.52f, 0.12f);
            slot.orderPriceText.fontStyle = FontStyle.Bold;

            // Patience Slider (under customer)
            GameObject sliderGo = CreateUISlider("PatienceSlider", slotGo.transform, new Vector2(0, -122), new Vector2(145, 14));
            slot.patienceSlider = sliderGo.GetComponent<Slider>();
            slot.patienceFill = sliderGo.transform.Find("Fill Area/Fill").GetComponent<Image>();

            // Heart icon next to slider
            CreateUIImage("HeartIcon", sliderGo.transform, sprHeart, new Vector2(-80, 0), new Vector2(20, 20));

            // Sprites references for order matching
            slot.sprBurgerSimple = sprOrderClassic;
            slot.sprBurgerCheese = sprOrderCheese;
            slot.sprBurgerDeluxe = sprOrderDeluxe;
            slot.sprBurgerCombo = sprOrderCombo;
            slot.sprComboDeluxe = sprOrderComboDeluxe;
            slot.sprDrink = sprDrink;

            customerSlots[i] = slot;
        }

        // 4.4 Cooking Station (Bottom Left: Stove & Wajan Pan)
        GameObject cookStationGo = new GameObject("CookingStation", typeof(RectTransform));
        cookStationGo.transform.SetParent(canvasGo.transform, false);
        RectTransform csRt = cookStationGo.GetComponent<RectTransform>();
        csRt.anchoredPosition = new Vector2(-400, -190);
        csRt.sizeDelta = new Vector2(250, 250);

        // Stove Burner behind Pan
        CreateUIImage("StoveBurner", cookStationGo.transform, sprStove, Vector2.zero, new Vector2(220, 220));

        // Wajan Pan Button
        GameObject panGo = new GameObject("WajanPan", typeof(RectTransform), typeof(Image), typeof(Button), typeof(CookingPan));
        panGo.transform.SetParent(cookStationGo.transform, false);
        RectTransform panRt = panGo.GetComponent<RectTransform>();
        panRt.anchoredPosition = Vector2.zero;
        panRt.sizeDelta = new Vector2(200, 200);
        Image panImg = panGo.GetComponent<Image>();
        panImg.sprite = sprWajan;

        CookingPan panComp = panGo.GetComponent<CookingPan>();
        panComp.panButton = panGo.GetComponent<Button>();
        panComp.rawSprite = sprPattyRaw;
        panComp.cookedSprite = sprPattyCook;
        panComp.burntSprite = sprPattyBurnt;

        // Golden Pan Highlight (active when cooked)
        GameObject panHlGo = CreateUIImage("PanHighlight", panGo.transform, sprPlate, Vector2.zero, new Vector2(215, 215));
        Image panHlImg = panHlGo.GetComponent<Image>();
        panHlImg.color = new Color(1f, 0.85f, 0.1f, 0.5f);
        panComp.panHighlight = panHlImg;
        panHlGo.SetActive(false);

        // Patty inside pan
        GameObject pattyInPan = CreateUIImage("PattyInPan", panGo.transform, sprPattyRaw, new Vector2(-15, 0), new Vector2(130, 80));
        panComp.pattyImage = pattyInPan.GetComponent<Image>();

        // Cooking Slider
        GameObject cookSliderGo = CreateUISlider("CookProgress", panGo.transform, new Vector2(0, 95), new Vector2(135, 14));
        panComp.progressBar = cookSliderGo.GetComponent<Slider>();
        panComp.progressFill = cookSliderGo.transform.Find("Fill Area/Fill").GetComponent<Image>();

        // Pan Status Text
        GameObject panStatusGo = CreateUIText("PanStatusText", panGo.transform, "Klik untuk Masak Daging", 14, TextAnchor.MiddleCenter, new Vector2(0, -95), new Vector2(220, 30));
        panComp.statusText = panStatusGo.GetComponent<Text>();
        panComp.statusText.fontStyle = FontStyle.Bold;
        panComp.statusText.color = Color.white;

        // 4.5 Assembly Station (Bottom Center: Cutting Board & Plate)
        GameObject assemblyStationGo = new GameObject("AssemblyStation", typeof(RectTransform), typeof(AssemblyPlate));
        assemblyStationGo.transform.SetParent(canvasGo.transform, false);
        RectTransform asRt = assemblyStationGo.GetComponent<RectTransform>();
        asRt.anchoredPosition = new Vector2(-15, -190);
        asRt.sizeDelta = new Vector2(400, 250);

        AssemblyPlate plateComp = assemblyStationGo.GetComponent<AssemblyPlate>();
        panComp.assemblyPlate = plateComp;

        // Cutting Board
        CreateUIImage("CuttingBoard", assemblyStationGo.transform, sprBoard, new Vector2(-20, 0), new Vector2(360, 235));

        // Plate
        CreateUIImage("Plate", assemblyStationGo.transform, sprPlate, new Vector2(-40, 0), new Vector2(210, 150));

        // Stacked Burger Layers on Plate
        GameObject lBunBot = CreateUIImage("Layer_BunBottom", assemblyStationGo.transform, sprBunBot, new Vector2(-40, -10), new Vector2(140, 70));
        GameObject lPatty = CreateUIImage("Layer_Patty", assemblyStationGo.transform, sprPattyCook, new Vector2(-40, 5), new Vector2(135, 65));
        GameObject lCheese = CreateUIImage("Layer_Cheese", assemblyStationGo.transform, sprCheese, new Vector2(-40, 15), new Vector2(130, 70));
        GameObject lLettuce = CreateUIImage("Layer_Lettuce", assemblyStationGo.transform, sprLettuce, new Vector2(-40, 25), new Vector2(135, 65));
        GameObject lTomato = CreateUIImage("Layer_Tomato", assemblyStationGo.transform, sprTomato, new Vector2(-40, 35), new Vector2(130, 60));
        GameObject lBunTop = CreateUIImage("Layer_BunTop", assemblyStationGo.transform, sprBunTop, new Vector2(-40, 45), new Vector2(140, 85));

        plateComp.imgBottomBun = lBunBot.GetComponent<Image>();
        plateComp.imgPatty = lPatty.GetComponent<Image>();
        plateComp.imgCheese = lCheese.GetComponent<Image>();
        plateComp.imgLettuce = lLettuce.GetComponent<Image>();
        plateComp.imgTomato = lTomato.GetComponent<Image>();
        plateComp.imgTopBun = lBunTop.GetComponent<Image>();

        // Burger Plate Status Text
        GameObject plateTextGo = CreateUIText("PlateStatus", assemblyStationGo.transform, "① Goreng & Taruh Daging", 14, TextAnchor.MiddleCenter, new Vector2(-40, -95), new Vector2(240, 30));
        plateComp.burgerStatusText = plateTextGo.GetComponent<Text>();
        plateComp.burgerStatusText.fontStyle = FontStyle.Bold;
        plateComp.burgerStatusText.color = Color.white;

        // Enhanced Topping Buttons on right side with clear icons + text
        GameObject btnCheeseGo = CreateUIButton("BtnAddCheese", assemblyStationGo.transform, sprBtnGreen, new Vector2(135, 75), new Vector2(85, 38), "+ Keju");
        btnCheeseGo.GetComponentInChildren<Text>().fontSize = 13;

        GameObject btnLettuceGo = CreateUIButton("BtnAddLettuce", assemblyStationGo.transform, sprBtnGreen, new Vector2(135, 25), new Vector2(85, 38), "+ Selada");
        btnLettuceGo.GetComponentInChildren<Text>().fontSize = 13;

        GameObject btnTomatoGo = CreateUIButton("BtnAddTomato", assemblyStationGo.transform, sprBtnGreen, new Vector2(135, -25), new Vector2(85, 38), "+ Tomat");
        btnTomatoGo.GetComponentInChildren<Text>().fontSize = 13;

        GameObject btnBunTopGo = CreateUIButton("BtnAddBunTop", assemblyStationGo.transform, sprBtnOrange, new Vector2(135, -75), new Vector2(85, 38), "+ Tutup");
        btnBunTopGo.GetComponentInChildren<Text>().fontSize = 13;

        // Reset Plate Button
        GameObject btnTrashGo = CreateUIButton("BtnTrashPlate", assemblyStationGo.transform, sprTrash, new Vector2(-175, -70), new Vector2(45, 65), "");

        plateComp.btnAddCheese = btnCheeseGo.GetComponent<Button>();
        plateComp.btnAddLettuce = btnLettuceGo.GetComponent<Button>();
        plateComp.btnAddTomato = btnTomatoGo.GetComponent<Button>();
        plateComp.btnAddTopBun = btnBunTopGo.GetComponent<Button>();
        plateComp.btnTrash = btnTrashGo.GetComponent<Button>();

        // 4.6 Drink Station (Bottom Right)
        GameObject drinkStationGo = new GameObject("DrinkStation", typeof(RectTransform), typeof(DrinkMachine));
        drinkStationGo.transform.SetParent(canvasGo.transform, false);
        RectTransform dsRt = drinkStationGo.GetComponent<RectTransform>();
        dsRt.anchoredPosition = new Vector2(285, -190);
        dsRt.sizeDelta = new Vector2(150, 250);

        DrinkMachine drinkComp = drinkStationGo.GetComponent<DrinkMachine>();

        GameObject drinkCupGo = CreateUIImage("DrinkCup", drinkStationGo.transform, sprDrink, new Vector2(0, 10), new Vector2(90, 130));
        drinkComp.drinkImage = drinkCupGo.GetComponent<Image>();

        GameObject btnPourGo = CreateUIButton("BtnPourDrink", drinkStationGo.transform, sprBtnGreen, new Vector2(0, -65), new Vector2(135, 42), "Tuang Minum");
        drinkComp.btnPourDrink = btnPourGo.GetComponent<Button>();

        GameObject drinkStatusGo = CreateUIText("DrinkStatusText", drinkStationGo.transform, "Klik untuk Tuang", 13, TextAnchor.MiddleCenter, new Vector2(0, -95), new Vector2(150, 25));
        drinkComp.drinkStatusText = drinkStatusGo.GetComponent<Text>();
        drinkComp.drinkStatusText.fontStyle = FontStyle.Bold;
        drinkComp.drinkStatusText.color = Color.white;

        // 4.7 Master Serve Button (Bottom Far-Right)
        GameObject btnMasterServe = CreateUIButton("BtnMasterServe", canvasGo.transform, sprBtnOrange, new Vector2(505, -190), new Vector2(185, 75), "SAJIKAN!");
        Text txtMasterServe = btnMasterServe.GetComponentInChildren<Text>();
        txtMasterServe.fontSize = 22;

        // 4.8 Recipe / Help Guide Modal Panel
        GameObject helpPanelGo = new GameObject("RecipeGuidePanel", typeof(RectTransform));
        helpPanelGo.transform.SetParent(canvasGo.transform, false);
        RectTransform hpRt = helpPanelGo.GetComponent<RectTransform>();
        hpRt.anchoredPosition = Vector2.zero;
        hpRt.sizeDelta = new Vector2(760, 540);

        // Dark curtain
        GameObject helpCurtain = CreateUIImage("Curtain", helpPanelGo.transform, null, Vector2.zero, new Vector2(1280, 720));
        helpCurtain.GetComponent<Image>().color = new Color(0, 0, 0, 0.78f);

        // Wooden board frame
        CreateUIImage("Frame", helpPanelGo.transform, sprPanelWood, Vector2.zero, new Vector2(740, 520));

        // Title
        GameObject hpTitle = CreateUIText("Title", helpPanelGo.transform, "📖 CARA BERMAIN & BUKU RESEP", 26, TextAnchor.MiddleCenter, new Vector2(0, 215), new Vector2(700, 45));
        hpTitle.GetComponent<Text>().color = new Color(0.4f, 0.2f, 0.1f);
        hpTitle.GetComponent<Text>().fontStyle = FontStyle.Bold;

        // Instructions text content
        string helpContent = 
            "<b>1. MENGGORENG DAGING:</b>\n" +
            "• Klik <b>Wajan</b> untuk mulai menggoreng daging mentah.\n" +
            "• Tunggu sampai bar masak penuh menjadi <b>MATANG!</b> (warna emas).\n" +
            "• Klik wajan saat matang untuk memindahkannya ke piring saji.\n" +
            "• <i>Awas: jika dibiarkan terlalu lama daging akan GOSONG!</i>\n\n" +
            "<b>2. MEMBUAT BURGER:</b>\n" +
            "• <b>Burger Klasik:</b> Daging Panggang + Tutup Roti.\n" +
            "• <b>Burger Keju:</b> Daging + Tombol [+Keju] + Tutup Roti.\n" +
            "• <b>Burger Spesial:</b> Daging + [+Keju] + [+Selada] + [+Tomat] + Tutup Roti.\n\n" +
            "<b>3. MINUMAN & PENYAJIAN:</b>\n" +
            "• Klik <b>[Tuang Minum]</b> untuk menuang segelas Es Jeruk Segar.\n" +
            "• Perhatikan balon pesanan di atas kepala pelanggan!\n" +
            "• Pelanggan yang pesanannya cocok akan berkedip emas (★ KLIK SAYA!).\n" +
            "• <b>Klik Pelanggan</b> atau tombol <b>[SAJIKAN!]</b> untuk menyajikan.";

        GameObject hpBody = CreateUIText("Body", helpPanelGo.transform, helpContent, 16, TextAnchor.UpperLeft, new Vector2(0, 25), new Vector2(660, 320));
        hpBody.GetComponent<Text>().color = new Color(0.2f, 0.15f, 0.1f);

        // Dismiss button
        GameObject btnCloseHelpGo = CreateUIButton("BtnCloseHelp", helpPanelGo.transform, sprBtnGreen, new Vector2(0, -205), new Vector2(280, 52), "MENGERTI, MULAI MASAK!");
        helpPanelGo.SetActive(false);

        // 4.9 Pause Menu Modal Panel
        GameObject pausePanelGo = new GameObject("PausePanel", typeof(RectTransform));
        pausePanelGo.transform.SetParent(canvasGo.transform, false);
        RectTransform ppRt = pausePanelGo.GetComponent<RectTransform>();
        ppRt.anchoredPosition = Vector2.zero;
        ppRt.sizeDelta = new Vector2(460, 420);

        GameObject pauseCurtain = CreateUIImage("Curtain", pausePanelGo.transform, null, Vector2.zero, new Vector2(1280, 720));
        pauseCurtain.GetComponent<Image>().color = new Color(0, 0, 0, 0.8f);

        CreateUIImage("Frame", pausePanelGo.transform, sprPanelWood, Vector2.zero, new Vector2(440, 400));

        GameObject pTitle = CreateUIText("Title", pausePanelGo.transform, "⏸️ PERMAINAN DIJEDA", 24, TextAnchor.MiddleCenter, new Vector2(0, 145), new Vector2(400, 40));
        pTitle.GetComponent<Text>().color = new Color(0.4f, 0.2f, 0.1f);
        pTitle.GetComponent<Text>().fontStyle = FontStyle.Bold;

        GameObject btnResumeGo = CreateUIButton("BtnResume", pausePanelGo.transform, sprBtnGreen, new Vector2(0, 85), new Vector2(260, 45), "LANJUTKAN (ESC)");
        GameObject btnMuteGo = CreateUIButton("BtnMute", pausePanelGo.transform, sprBtnGreen, new Vector2(0, 30), new Vector2(260, 45), "Suara: NYALA (Klik Matikan)");
        GameObject btnPauseHelpGo = CreateUIButton("BtnPauseHelp", pausePanelGo.transform, sprBtnGreen, new Vector2(0, -25), new Vector2(260, 45), "Buku Resep & Bantuan");
        GameObject btnPauseRestartGo = CreateUIButton("BtnPauseRestart", pausePanelGo.transform, sprBtnOrange, new Vector2(0, -80), new Vector2(260, 45), "Ulangi Shift Hari Ini");
        GameObject btnPauseQuitGo = CreateUIButton("BtnPauseQuit", pausePanelGo.transform, sprBtnOrange, new Vector2(0, -135), new Vector2(260, 45), "Keluar Game");
        pausePanelGo.SetActive(false);

        // 4.10 Quit Confirmation Modal
        GameObject quitModalGo = new GameObject("QuitModalPanel", typeof(RectTransform));
        quitModalGo.transform.SetParent(canvasGo.transform, false);
        RectTransform qmRt = quitModalGo.GetComponent<RectTransform>();
        qmRt.anchoredPosition = Vector2.zero;
        qmRt.sizeDelta = new Vector2(440, 260);

        GameObject quitCurtain = CreateUIImage("Curtain", quitModalGo.transform, null, Vector2.zero, new Vector2(1280, 720));
        quitCurtain.GetComponent<Image>().color = new Color(0, 0, 0, 0.85f);

        CreateUIImage("Frame", quitModalGo.transform, sprPanelWood, Vector2.zero, new Vector2(420, 240));

        GameObject qTitle = CreateUIText("Title", quitModalGo.transform, "KELUAR DARI GAME?", 22, TextAnchor.MiddleCenter, new Vector2(0, 50), new Vector2(380, 40));
        qTitle.GetComponent<Text>().color = new Color(0.4f, 0.2f, 0.1f);
        qTitle.GetComponent<Text>().fontStyle = FontStyle.Bold;

        GameObject qSubtitle = CreateUIText("Sub", quitModalGo.transform, "Kemajuan shift saat ini tidak tersimpan.", 14, TextAnchor.MiddleCenter, new Vector2(0, 10), new Vector2(380, 30));
        qSubtitle.GetComponent<Text>().color = new Color(0.35f, 0.35f, 0.35f);

        GameObject btnQYesGo = CreateUIButton("BtnQuitYes", quitModalGo.transform, sprBtnOrange, new Vector2(-95, -50), new Vector2(160, 45), "YA, KELUAR");
        GameObject btnQNoGo = CreateUIButton("BtnQuitNo", quitModalGo.transform, sprBtnGreen, new Vector2(95, -50), new Vector2(160, 45), "BATAL");
        quitModalGo.SetActive(false);

        // 4.11 End Day Panel (Modal)
        GameObject endDayPanelGo = new GameObject("EndDayPanel", typeof(RectTransform));
        endDayPanelGo.transform.SetParent(canvasGo.transform, false);
        RectTransform edRt = endDayPanelGo.GetComponent<RectTransform>();
        edRt.anchoredPosition = Vector2.zero;
        edRt.sizeDelta = new Vector2(540, 420);

        GameObject modalCurtain = CreateUIImage("Curtain", endDayPanelGo.transform, null, Vector2.zero, new Vector2(1280, 720));
        modalCurtain.GetComponent<Image>().color = new Color(0, 0, 0, 0.75f);

        CreateUIImage("BoardFrame", endDayPanelGo.transform, sprPanelWood, Vector2.zero, new Vector2(520, 390));

        GameObject edTitleGo = CreateUIText("Title", endDayPanelGo.transform, "HARI SUKSES BESAR!", 26, TextAnchor.MiddleCenter, new Vector2(0, 140), new Vector2(480, 50));
        Text txtEdTitle = edTitleGo.GetComponent<Text>();
        txtEdTitle.fontStyle = FontStyle.Bold;
        txtEdTitle.color = new Color(0.4f, 0.2f, 0.1f);

        Image[] edStars = new Image[3];
        for (int s = 0; s < 3; s++)
        {
            float sx = (s - 1) * 75f;
            GameObject starGo = CreateUIImage($"Star_{s + 1}", endDayPanelGo.transform, sprStar, new Vector2(sx, 75), new Vector2(60, 60));
            edStars[s] = starGo.GetComponent<Image>();
        }

        GameObject edRankGo = CreateUIText("Rank", endDayPanelGo.transform, "Gelar: Master Chef Bintang 3!", 20, TextAnchor.MiddleCenter, new Vector2(0, 20), new Vector2(480, 35));
        Text txtEdRank = edRankGo.GetComponent<Text>();
        txtEdRank.fontStyle = FontStyle.Bold;
        txtEdRank.color = new Color(0.85f, 0.45f, 0.05f);

        GameObject edMoneyGo = CreateUIText("Money", endDayPanelGo.transform, "Total Pendapatan: Rp 210.000", 20, TextAnchor.MiddleCenter, new Vector2(0, -25), new Vector2(480, 35));
        Text txtEdMoney = edMoneyGo.GetComponent<Text>();
        txtEdMoney.fontStyle = FontStyle.Bold;
        txtEdMoney.color = new Color(0.15f, 0.5f, 0.15f);

        GameObject edServedGo = CreateUIText("Served", endDayPanelGo.transform, "Pelanggan Puas: 8 orang | Gosong: 0", 16, TextAnchor.MiddleCenter, new Vector2(0, -65), new Vector2(480, 30));
        Text txtEdServed = edServedGo.GetComponent<Text>();
        txtEdServed.color = new Color(0.3f, 0.3f, 0.3f);

        GameObject btnPlayAgainGo = CreateUIButton("BtnPlayAgain", endDayPanelGo.transform, sprBtnGreen, new Vector2(-120, -125), new Vector2(200, 55), "MAIN LAGI");
        GameObject btnQuitEndGo = CreateUIButton("BtnQuitEnd", endDayPanelGo.transform, sprBtnOrange, new Vector2(120, -125), new Vector2(200, 55), "KELUAR");
        endDayPanelGo.SetActive(false);

        // 5. CookingGameManager
        GameObject gmGo = new GameObject("CookingGameManager");
        CookingGameManager gm = gmGo.AddComponent<CookingGameManager>();
        gm.customerSlots = customerSlots;
        gm.customerSprites = new Sprite[] { sprCust1, sprCust2, sprCust3 };
        gm.assemblyPlate = plateComp;
        gm.drinkMachine = drinkComp;
        gm.cookingPan = panComp;

        gm.textMoney = txtMoney;
        gm.textTimer = txtTimer;
        gm.textTarget = txtTarget;
        gm.textCombo = txtCombo;
        gm.btnServeAll = btnMasterServe.GetComponent<Button>();
        gm.btnServeText = txtMasterServe;

        gm.btnOpenPause = btnPauseGo.GetComponent<Button>();
        gm.btnOpenHelp = btnHelpGo.GetComponent<Button>();
        gm.btnQuickQuit = btnQuitGo.GetComponent<Button>();

        gm.floatingTextPrefab = floatingTextPrefab;
        gm.mainCanvas = canvas;

        // Modals linkage
        gm.pausePanel = pausePanelGo;
        gm.btnResume = btnResumeGo.GetComponent<Button>();
        gm.btnPauseRestart = btnPauseRestartGo.GetComponent<Button>();
        gm.btnPauseHelp = btnPauseHelpGo.GetComponent<Button>();
        gm.btnPauseQuit = btnPauseQuitGo.GetComponent<Button>();
        gm.btnPauseMute = btnMuteGo.GetComponent<Button>();
        gm.textPauseMute = btnMuteGo.GetComponentInChildren<Text>();

        gm.recipeGuidePanel = helpPanelGo;
        gm.btnCloseHelp = btnCloseHelpGo.GetComponent<Button>();

        gm.quitModalPanel = quitModalGo;
        gm.btnQuitYes = btnQYesGo.GetComponent<Button>();
        gm.btnQuitNo = btnQNoGo.GetComponent<Button>();

        gm.endDayPanel = endDayPanelGo;
        gm.endDayTitleText = txtEdTitle;
        gm.endDayMoneyText = txtEdMoney;
        gm.endDayServedText = txtEdServed;
        gm.endDayRankText = txtEdRank;
        gm.starImages = edStars;
        gm.btnPlayAgain = btnPlayAgainGo.GetComponent<Button>();
        gm.btnQuitEnd = btnQuitEndGo.GetComponent<Button>();

        // Set UI Layer recursively on Canvas
        SetLayerRecursively(canvasGo, LayerMask.NameToLayer("UI"));

        // Save Scene
        if (!Directory.Exists("Assets/Scenes"))
        {
            Directory.CreateDirectory("Assets/Scenes");
        }
        string scenePath = "Assets/Scenes/SampleScene.unity";
        EditorSceneManager.SaveScene(scene, scenePath);
        Debug.Log("Saved scene to: " + scenePath);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        // Update PlayerSettings
        PlayerSettings.runInBackground = true;
        PlayerSettings.defaultScreenWidth = 1280;
        PlayerSettings.defaultScreenHeight = 720;
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        PlayerSettings.resizableWindow = true;

        // Update EditorBuildSettings with real GUID
        GUID sceneGuid = AssetDatabase.GUIDFromAssetPath(scenePath);
        Debug.Log($"Scene saved: {scenePath}, GUID: {sceneGuid}");
        EditorBuildSettings.scenes = new EditorBuildSettingsScene[]
        {
            new EditorBuildSettingsScene(sceneGuid, true)
        };
        AssetDatabase.SaveAssets();
    }

    private static void SetLayerRecursively(GameObject obj, int newLayer)
    {
        if (obj == null) return;
        obj.layer = newLayer;
        foreach (Transform child in obj.transform)
        {
            if (child != null)
                SetLayerRecursively(child.gameObject, newLayer);
        }
    }

    private static GameObject CreateUIImage(string name, Transform parent, Sprite sprite, Vector2 pos, Vector2 size)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        Image img = go.GetComponent<Image>();
        img.sprite = sprite;
        return go;
    }

    private static GameObject CreateUIText(string name, Transform parent, string text, int fontSize, TextAnchor alignment, Vector2 pos, Vector2 size)
    {
        // Pure crisp, single-pass text without blur or ghosting
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        Text txt = go.GetComponent<Text>();
        txt.font = GetFont();
        txt.text = text;
        txt.fontSize = fontSize;
        txt.alignment = alignment;
        txt.color = Color.white;
        return go;
    }

    private static GameObject CreateAnchoredHUDButton(string name, Transform parent, Sprite sprite, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size, string text, int fontSize)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        RectTransform r = go.GetComponent<RectTransform>();
        r.anchorMin = anchor;
        r.anchorMax = anchor;
        r.pivot = pivot;
        r.anchoredPosition = pos;
        r.sizeDelta = size;
        Image img = go.GetComponent<Image>();
        img.sprite = sprite;

        if (!string.IsNullOrEmpty(text))
        {
            GameObject tg = CreateUIText("Text", go.transform, text, fontSize, TextAnchor.MiddleCenter, Vector2.zero, size);
            Text t = tg.GetComponent<Text>();
            t.fontStyle = FontStyle.Bold;
            t.color = Color.white;
        }
        return go;
    }

    private static GameObject CreateUIButton(string name, Transform parent, Sprite sprite, Vector2 pos, Vector2 size, string text)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        Image img = go.GetComponent<Image>();
        img.sprite = sprite;

        if (!string.IsNullOrEmpty(text))
        {
            GameObject txtGo = CreateUIText("Text", go.transform, text, 16, TextAnchor.MiddleCenter, Vector2.zero, size);
            txtGo.GetComponent<Text>().fontStyle = FontStyle.Bold;
        }
        return go;
    }

    private static GameObject CreateUISlider(string name, Transform parent, Vector2 pos, Vector2 size)
    {
        GameObject sliderGo = new GameObject(name, typeof(RectTransform), typeof(Slider));
        sliderGo.transform.SetParent(parent, false);
        RectTransform srt = sliderGo.GetComponent<RectTransform>();
        srt.anchoredPosition = pos;
        srt.sizeDelta = size;

        Slider slider = sliderGo.GetComponent<Slider>();
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.value = 1f;

        // Background
        GameObject bgGo = new GameObject("Background", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        bgGo.transform.SetParent(sliderGo.transform, false);
        RectTransform bgRt = bgGo.GetComponent<RectTransform>();
        bgRt.anchorMin = Vector2.zero;
        bgRt.anchorMax = Vector2.one;
        bgRt.sizeDelta = Vector2.zero;
        bgGo.GetComponent<Image>().color = new Color(0.2f, 0.2f, 0.2f, 0.8f);

        // Fill Area
        GameObject fillAreaGo = new GameObject("Fill Area", typeof(RectTransform));
        fillAreaGo.transform.SetParent(sliderGo.transform, false);
        RectTransform faRt = fillAreaGo.GetComponent<RectTransform>();
        faRt.anchorMin = Vector2.zero;
        faRt.anchorMax = Vector2.one;
        faRt.sizeDelta = Vector2.zero;

        // Fill
        GameObject fillGo = new GameObject("Fill", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        fillGo.transform.SetParent(fillAreaGo.transform, false);
        RectTransform fRt = fillGo.GetComponent<RectTransform>();
        fRt.anchorMin = Vector2.zero;
        fRt.anchorMax = Vector2.one;
        fRt.sizeDelta = Vector2.zero;
        Image fillImg = fillGo.GetComponent<Image>();
        fillImg.color = new Color(0.2f, 0.85f, 0.2f);

        slider.fillRect = fRt;
        slider.targetGraphic = fillImg;
        return sliderGo;
    }

    public static void BuildWindowsExecutable()
    {
        string buildPath = "C:/coding/Unity/CookingGame/Build";
        if (!Directory.Exists(buildPath))
        {
            Directory.CreateDirectory(buildPath);
        }

        string exePath = buildPath + "/CookingGame.exe";

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = new[] { "Assets/Scenes/SampleScene.unity" },
            locationPathName = exePath,
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None
        };

        var report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded)
        {
            Debug.Log($"BUILD SUCCEEDED: {exePath} ({report.summary.totalSize} bytes)");
        }
        else
        {
            Debug.LogError($"BUILD FAILED with errors: {report.summary.totalErrors}");
        }
    }
}
