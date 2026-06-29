using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.Events;
using TMPro;

// 기획서 13.3 기준: 상점 = 기본 재료 16개 구매
public static class ShopPanelCreator
{
    [MenuItem("Tools/UI Setup/Rebuild Shop Panel (16 Ingredients)")]
    public static void RebuildShopPanel()
    {
        var canvasGO = GameObject.Find("Canvas");
        if (canvasGO == null) { Debug.LogError("Canvas를 찾을 수 없습니다. MainMenu 씬을 열어주세요."); return; }

        var mainMenuUI = canvasGO.GetComponent<MainMenuUI>();
        if (mainMenuUI == null) { Debug.LogError("MainMenuUI를 찾을 수 없습니다."); return; }

        // 기존 ShopPanel 제거
        var existing = canvasGO.transform.Find("ShopPanel");
        if (existing != null)
        {
            GameObject.DestroyImmediate(existing.gameObject);
            Debug.Log("기존 ShopPanel 제거됨");
        }

        // ── ShopPanel 루트 ─────────────────────────────────────────────────
        var shopPanel = new GameObject("ShopPanel");
        shopPanel.transform.SetParent(canvasGO.transform, false);
        var spRT = shopPanel.AddComponent<RectTransform>();
        spRT.anchorMin = Vector2.zero; spRT.anchorMax = Vector2.one;
        spRT.offsetMin = Vector2.zero; spRT.offsetMax = Vector2.zero;
        shopPanel.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.85f);
        var shopUI = shopPanel.AddComponent<ShopPanelUI>();
        shopPanel.SetActive(false);

        // ── InnerPanel ────────────────────────────────────────────────────
        var inner = new GameObject("InnerPanel");
        inner.transform.SetParent(shopPanel.transform, false);
        var innerRT = inner.AddComponent<RectTransform>();
        innerRT.anchorMin = innerRT.anchorMax = new Vector2(0.5f, 0.5f);
        innerRT.pivot = new Vector2(0.5f, 0.5f);
        innerRT.sizeDelta = new Vector2(680f, 780f);
        inner.AddComponent<Image>().color = new Color(0.13f, 0.13f, 0.18f, 1f);

        // ── 제목 ──────────────────────────────────────────────────────────
        MakeTMP("TitleText", inner.transform,
            new Vector2(0, 1), new Vector2(1, 1),
            new Vector2(0, -30), new Vector2(-40, 50),
            "상  점", 34, Color.white);

        // ── 골드 텍스트 ───────────────────────────────────────────────────
        var goldTMP = MakeTMP("GoldText", inner.transform,
            new Vector2(0, 1), new Vector2(1, 1),
            new Vector2(0, -78), new Vector2(-40, 36),
            "보유 골드: 0 G", 22, new Color(1f, 0.85f, 0.2f));

        // ── 스크롤뷰 (16개 슬롯) ─────────────────────────────────────────
        var scrollGO = new GameObject("ScrollView");
        scrollGO.transform.SetParent(inner.transform, false);
        var scrollRT = scrollGO.AddComponent<RectTransform>();
        scrollRT.anchorMin = new Vector2(0.02f, 0.08f);
        scrollRT.anchorMax = new Vector2(0.98f, 0.84f);
        scrollRT.offsetMin = scrollRT.offsetMax = Vector2.zero;
        scrollGO.AddComponent<Image>().color = new Color(0.1f, 0.1f, 0.13f, 0.5f);
        var scrollRect = scrollGO.AddComponent<ScrollRect>();
        scrollRect.horizontal = false;

        var viewport = new GameObject("Viewport");
        viewport.transform.SetParent(scrollGO.transform, false);
        var vpRT = viewport.AddComponent<RectTransform>();
        vpRT.anchorMin = Vector2.zero; vpRT.anchorMax = Vector2.one;
        vpRT.offsetMin = vpRT.offsetMax = Vector2.zero;
        viewport.AddComponent<Image>().color = new Color(0, 0, 0, 0);
        viewport.AddComponent<Mask>().showMaskGraphic = false;
        scrollRect.viewport = vpRT;

        var content = new GameObject("Content");
        content.transform.SetParent(viewport.transform, false);
        var contentRT = content.AddComponent<RectTransform>();
        contentRT.anchorMin = new Vector2(0, 1);
        contentRT.anchorMax = new Vector2(1, 1);
        contentRT.pivot = new Vector2(0.5f, 1f);
        contentRT.anchoredPosition = Vector2.zero;
        contentRT.sizeDelta = new Vector2(0, 16 * 64f);
        scrollRect.content = contentRT;

        var vlg = content.AddComponent<VerticalLayoutGroup>();
        vlg.spacing = 4f;
        vlg.padding = new RectOffset(8, 8, 8, 8);
        vlg.childForceExpandWidth  = true;
        vlg.childForceExpandHeight = false;
        vlg.childAlignment = TextAnchor.UpperCenter;

        var csf = content.AddComponent<ContentSizeFitter>();
        csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        // ── 재료 슬롯 16개 ───────────────────────────────────────────────
        var nameTexts    = new TextMeshProUGUI[16];
        var costTexts    = new TextMeshProUGUI[16];
        var buyButtons   = new Button[16];
        var buyBtnTexts  = new TextMeshProUGUI[16];

        string[] ingredientNames = GameDataManager.BasicIngredientNames;
        int[]    ingredientCosts = GameDataManager.BasicIngredientUnlockCosts;

        for (int i = 0; i < 16; i++)
        {
            var row = new GameObject($"IngredientRow_{i}");
            row.transform.SetParent(content.transform, false);
            var rowRT = row.AddComponent<RectTransform>();
            rowRT.sizeDelta = new Vector2(0, 58f);
            row.AddComponent<Image>().color = new Color(0.18f, 0.18f, 0.24f, 1f);

            var hlg = row.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 8f;
            hlg.padding = new RectOffset(12, 12, 8, 8);
            hlg.childForceExpandWidth  = false;
            hlg.childForceExpandHeight = true;
            hlg.childAlignment = TextAnchor.MiddleLeft;

            // 이름 텍스트
            var nameGO = new GameObject("NameText");
            nameGO.transform.SetParent(row.transform, false);
            var nameLE = nameGO.AddComponent<LayoutElement>();
            nameLE.flexibleWidth = 1f;
            var nameTMP = nameGO.AddComponent<TextMeshProUGUI>();
            nameTMP.text = ingredientNames[i];
            nameTMP.fontSize = 18f;
            nameTMP.color = Color.white;
            nameTMP.alignment = TextAlignmentOptions.MidlineLeft;
            nameTexts[i] = nameTMP;

            // 가격 텍스트
            var costGO = new GameObject("CostText");
            costGO.transform.SetParent(row.transform, false);
            var costLE = costGO.AddComponent<LayoutElement>();
            costLE.minWidth = 90f;
            var costTMP = costGO.AddComponent<TextMeshProUGUI>();
            costTMP.text = $"{ingredientCosts[i]} G";
            costTMP.fontSize = 17f;
            costTMP.color = new Color(1f, 0.85f, 0.2f);
            costTMP.alignment = TextAlignmentOptions.MidlineRight;
            costTexts[i] = costTMP;

            // 구매 버튼
            var btnGO = new GameObject("BuyButton");
            btnGO.transform.SetParent(row.transform, false);
            var btnLE = btnGO.AddComponent<LayoutElement>();
            btnLE.minWidth = 80f;
            btnGO.AddComponent<Image>().color = new Color(0.18f, 0.55f, 0.85f, 1f);
            var btn = btnGO.AddComponent<Button>();
            buyButtons[i] = btn;

            var btnTxtGO = new GameObject("Text");
            btnTxtGO.transform.SetParent(btnGO.transform, false);
            var btnTxtRT = btnTxtGO.AddComponent<RectTransform>();
            btnTxtRT.anchorMin = Vector2.zero; btnTxtRT.anchorMax = Vector2.one;
            btnTxtRT.offsetMin = btnTxtRT.offsetMax = Vector2.zero;
            var btnTMP = btnTxtGO.AddComponent<TextMeshProUGUI>();
            btnTMP.text = "구매";
            btnTMP.fontSize = 16f;
            btnTMP.color = Color.white;
            btnTMP.alignment = TextAlignmentOptions.Center;
            buyBtnTexts[i] = btnTMP;
        }

        // ── 닫기 버튼 ─────────────────────────────────────────────────────
        var closeGO = new GameObject("CloseButton");
        closeGO.transform.SetParent(inner.transform, false);
        var cRT = closeGO.AddComponent<RectTransform>();
        cRT.anchorMin = new Vector2(0.2f, 0f); cRT.anchorMax = new Vector2(0.8f, 0f);
        cRT.pivot = new Vector2(0.5f, 0f);
        cRT.anchoredPosition = new Vector2(0f, 16f); cRT.sizeDelta = new Vector2(0f, 48f);
        closeGO.AddComponent<Image>().color = new Color(0.7f, 0.2f, 0.2f, 1f);
        var closeBtn = closeGO.AddComponent<Button>();
        UnityEventTools.AddPersistentListener(closeBtn.onClick, shopUI.OnCloseClick);

        var cl = new GameObject("Text");
        cl.transform.SetParent(closeGO.transform, false);
        var clRT = cl.AddComponent<RectTransform>();
        clRT.anchorMin = Vector2.zero; clRT.anchorMax = Vector2.one;
        clRT.offsetMin = clRT.offsetMax = Vector2.zero;
        var clTMP = cl.AddComponent<TextMeshProUGUI>();
        clTMP.text = "닫기"; clTMP.fontSize = 20;
        clTMP.color = Color.white; clTMP.alignment = TextAlignmentOptions.Center;

        // ── ShopPanelUI 필드 연결 ─────────────────────────────────────────
        var so = new SerializedObject(shopUI);
        so.FindProperty("goldText").objectReferenceValue = goldTMP;
        so.FindProperty("mainMenuUI").objectReferenceValue = mainMenuUI;

        var nameA = so.FindProperty("itemNameTexts"); nameA.arraySize = 16;
        var costA = so.FindProperty("costTexts");     costA.arraySize = 16;
        var btnA  = so.FindProperty("buyButtons");    btnA.arraySize  = 16;
        var bntA  = so.FindProperty("buyButtonTexts"); bntA.arraySize = 16;

        for (int k = 0; k < 16; k++)
        {
            nameA.GetArrayElementAtIndex(k).objectReferenceValue = nameTexts[k];
            costA.GetArrayElementAtIndex(k).objectReferenceValue = costTexts[k];
            btnA.GetArrayElementAtIndex(k).objectReferenceValue  = buyButtons[k];
            bntA.GetArrayElementAtIndex(k).objectReferenceValue  = buyBtnTexts[k];
        }
        so.ApplyModifiedProperties();

        // ── MainMenuUI.shopPanel 연결 ─────────────────────────────────────
        var mso = new SerializedObject(mainMenuUI);
        mso.FindProperty("shopPanel").objectReferenceValue = shopPanel;
        mso.ApplyModifiedProperties();

        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene());

        Debug.Log("[ShopPanel] 기본재료 16개 구매 ShopPanel 생성 완료! Canvas > ShopPanel 확인하세요.");
        Selection.activeGameObject = shopPanel;
    }

    [MenuItem("Tools/UI Setup/Fix Settings Slider Events")]
    public static void FixSettingsSliderEvents()
    {
        var canvasGO = GameObject.Find("Canvas");
        if (canvasGO == null) { Debug.LogError("Canvas를 찾을 수 없습니다."); return; }
        var settingsTF = canvasGO.transform.Find("SettingsPanel");
        if (settingsTF == null) { Debug.LogError("SettingsPanel을 찾을 수 없습니다."); return; }

        var spUI = settingsTF.GetComponent<SettingsPanelUI>();
        if (spUI == null) { Debug.LogError("SettingsPanelUI를 찾을 수 없습니다."); return; }

        var bgmSlider = settingsTF.Find("BGMSlider")?.GetComponent<Slider>();
        var sfxSlider = settingsTF.Find("SFXSlider")?.GetComponent<Slider>();

        if (bgmSlider == null || sfxSlider == null) { Debug.LogError("슬라이더를 찾을 수 없습니다."); return; }

        bgmSlider.onValueChanged.RemoveAllListeners();
        sfxSlider.onValueChanged.RemoveAllListeners();
        UnityEventTools.AddPersistentListener(bgmSlider.onValueChanged, spUI.OnBGMSliderChanged);
        UnityEventTools.AddPersistentListener(sfxSlider.onValueChanged, spUI.OnSFXSliderChanged);

        var closeBtn = settingsTF.Find("CloseButton")?.GetComponent<Button>();
        if (closeBtn != null)
        {
            closeBtn.onClick.RemoveAllListeners();
            UnityEventTools.AddPersistentListener(closeBtn.onClick, spUI.OnCloseClick);
        }

        EditorUtility.SetDirty(bgmSlider);
        EditorUtility.SetDirty(sfxSlider);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        Debug.Log("[Settings] 슬라이더 이벤트 연결 완료!");
    }

    static TextMeshProUGUI MakeTMP(string name, Transform parent,
        Vector2 ancMin, Vector2 ancMax, Vector2 pos, Vector2 size,
        string text, float fontSize, Color color,
        TextAlignmentOptions align = TextAlignmentOptions.Center)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = ancMin; rt.anchorMax = ancMax;
        rt.anchoredPosition = pos; rt.sizeDelta = size;
        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = text; tmp.fontSize = fontSize;
        tmp.color = color; tmp.alignment = align;
        return tmp;
    }
}
