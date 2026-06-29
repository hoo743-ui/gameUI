using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using TMPro;

// Tools > UI Setup > Setup Collection Scene Tabs
// Collection 씬의 탭 구조를 기획서 기준으로 재구성합니다
// (몬스터 도감 탭 / 음식 도감 탭 + 서브탭 3개)
public static class CollectionSceneSetup
{
    [MenuItem("Tools/UI Setup/Setup Collection Scene Tabs")]
    static void SetupCollectionTabs()
    {
        // Canvas 찾기
        var canvas = GameObject.Find("Canvas");
        if (canvas == null) { Debug.LogError("[CollectionSetup] Canvas를 찾을 수 없습니다."); return; }

        var collectionUI = canvas.GetComponent<CollectionUI>();
        if (collectionUI == null) { Debug.LogError("[CollectionSetup] CollectionUI 컴포넌트를 찾을 수 없습니다. Collection 씬을 열어주세요."); return; }

        // ── TabArea 메인 탭 버튼 찾기 ──────────────────────────────────────────
        var tabArea = canvas.transform.Find("TabArea");
        if (tabArea == null) { Debug.LogError("[CollectionSetup] TabArea를 찾을 수 없습니다."); return; }

        var mainTab0 = tabArea.Find("MainTab_Monster");
        var mainTab1 = tabArea.Find("MainTab_Food");

        if (mainTab0 == null || mainTab1 == null)
        {
            Debug.LogError("[CollectionSetup] MainTab_Monster 또는 MainTab_Food를 찾을 수 없습니다.\n먼저 MCP로 TabButton_0→MainTab_Monster, TabButton_1→MainTab_Food로 이름 변경이 완료됐는지 확인하세요.");
            return;
        }

        // TabArea RectTransform 위치/크기 파악
        var tabAreaRect = tabArea.GetComponent<RectTransform>();
        float tabAreaBottom = tabAreaRect.anchoredPosition.y - Mathf.Abs(tabAreaRect.rect.height);

        // ── 기존 FoodSubTabGroup 제거 (재실행 대비) ──────────────────────────
        var existingGroup = canvas.transform.Find("FoodSubTabGroup");
        if (existingGroup != null)
        {
            GameObject.DestroyImmediate(existingGroup.gameObject);
            Debug.Log("[CollectionSetup] 기존 FoodSubTabGroup 제거");
        }

        // ── FoodSubTabGroup 생성 ─────────────────────────────────────────────
        var groupGo = new GameObject("FoodSubTabGroup");
        groupGo.transform.SetParent(canvas.transform, false);

        // TabArea 바로 아래에 위치하도록 sibling index 설정
        int tabAreaIndex = tabArea.GetSiblingIndex();
        groupGo.transform.SetSiblingIndex(tabAreaIndex + 1);

        // RectTransform 설정 (TabArea와 같은 수평 위치, 바로 아래)
        var groupRect = groupGo.AddComponent<RectTransform>();
        groupRect.anchorMin = new Vector2(0f, 1f);
        groupRect.anchorMax = new Vector2(1f, 1f);
        groupRect.pivot     = new Vector2(0.5f, 1f);

        // TabArea와 동일한 앵커 설정이면 Y는 TabArea 아래쪽
        float tabAreaHeight = Mathf.Abs(tabAreaRect.sizeDelta.y) > 0 ? tabAreaRect.sizeDelta.y : 60f;
        float tabAreaY      = tabAreaRect.anchoredPosition.y;
        groupRect.anchoredPosition = new Vector2(0f, tabAreaY - tabAreaHeight - 4f);
        groupRect.sizeDelta        = new Vector2(0f, 50f);

        // HorizontalLayoutGroup 추가
        var hlg = groupGo.AddComponent<HorizontalLayoutGroup>();
        hlg.spacing = 6f;
        hlg.childAlignment = TextAnchor.MiddleCenter;
        hlg.childForceExpandWidth  = true;
        hlg.childForceExpandHeight = true;
        hlg.padding = new RectOffset(8, 8, 4, 4);

        // 배경 이미지
        var groupImg = groupGo.AddComponent<Image>();
        groupImg.color = new Color(0.15f, 0.15f, 0.2f, 1f);

        // 기본값: 비활성(음식 탭 선택 시 활성화)
        groupGo.SetActive(false);

        // ── 서브탭 버튼 3개 생성 ────────────────────────────────────────────
        string[] subLabels = { "기본재료", "유행음식", "뇌절음식" };
        string[] subNames  = { "SubTab_Basic", "SubTab_Trendy", "SubTab_Ultimate" };

        var subTabButtons    = new Button[3];
        var subTabHighlights = new Image[3];

        for (int i = 0; i < 3; i++)
        {
            // 버튼 오브젝트
            var btnGo = new GameObject(subNames[i]);
            btnGo.transform.SetParent(groupGo.transform, false);

            var btnRect = btnGo.AddComponent<RectTransform>();
            btnRect.sizeDelta = new Vector2(200f, 44f);

            var btnImg = btnGo.AddComponent<Image>();
            btnImg.color = new Color(0.22f, 0.22f, 0.28f, 1f);

            var btn = btnGo.AddComponent<Button>();
            var btnColors = btn.colors;
            btnColors.highlightedColor = new Color(0.85f, 0.9f, 1f);
            btnColors.pressedColor     = new Color(0.7f, 0.75f, 0.9f);
            btn.colors = btnColors;

            // Highlight 오브젝트 (탭 선택 표시)
            var hlGo   = new GameObject("Highlight");
            hlGo.transform.SetParent(btnGo.transform, false);
            var hlRect = hlGo.AddComponent<RectTransform>();
            hlRect.anchorMin = Vector2.zero;
            hlRect.anchorMax = Vector2.one;
            hlRect.sizeDelta = Vector2.zero;
            var hlImg = hlGo.AddComponent<Image>();
            hlImg.color = new Color(0.25f, 0.25f, 0.3f, 1f); // 기본 어두운 색

            // 텍스트 오브젝트
            var txtGo   = new GameObject("Text");
            txtGo.transform.SetParent(btnGo.transform, false);
            var txtRect = txtGo.AddComponent<RectTransform>();
            txtRect.anchorMin = Vector2.zero;
            txtRect.anchorMax = Vector2.one;
            txtRect.sizeDelta = Vector2.zero;

            var tmp = txtGo.AddComponent<TextMeshProUGUI>();
            tmp.text      = subLabels[i];
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.fontSize  = 18f;
            tmp.color     = Color.white;

            // 기존 MainTab 폰트 복사 시도
            var refTmp = mainTab0.Find("Text")?.GetComponent<TextMeshProUGUI>();
            if (refTmp != null && refTmp.font != null)
                tmp.font = refTmp.font;

            subTabButtons[i]    = btn;
            subTabHighlights[i] = hlImg;
        }

        // ── CollectionUI 스크립트 필드 연결 ─────────────────────────────────
        var so = new SerializedObject(collectionUI);

        // mainTabButtons
        var mainTabButtonsProp = so.FindProperty("mainTabButtons");
        mainTabButtonsProp.arraySize = 2;
        mainTabButtonsProp.GetArrayElementAtIndex(0).objectReferenceValue = mainTab0.GetComponent<Button>();
        mainTabButtonsProp.GetArrayElementAtIndex(1).objectReferenceValue = mainTab1.GetComponent<Button>();

        // mainTabHighlights
        var mainTabHlProp = so.FindProperty("mainTabHighlights");
        mainTabHlProp.arraySize = 2;
        mainTabHlProp.GetArrayElementAtIndex(0).objectReferenceValue = mainTab0.Find("Highlight")?.GetComponent<Image>();
        mainTabHlProp.GetArrayElementAtIndex(1).objectReferenceValue = mainTab1.Find("Highlight")?.GetComponent<Image>();

        // foodSubTabGroup
        var foodGroupProp = so.FindProperty("foodSubTabGroup");
        foodGroupProp.objectReferenceValue = groupGo;

        // foodSubTabButtons
        var foodSubBtnProp = so.FindProperty("foodSubTabButtons");
        foodSubBtnProp.arraySize = 3;
        for (int i = 0; i < 3; i++)
            foodSubBtnProp.GetArrayElementAtIndex(i).objectReferenceValue = subTabButtons[i];

        // foodSubTabHighlights
        var foodSubHlProp = so.FindProperty("foodSubTabHighlights");
        foodSubHlProp.arraySize = 3;
        for (int i = 0; i < 3; i++)
            foodSubHlProp.GetArrayElementAtIndex(i).objectReferenceValue = subTabHighlights[i];

        // monsterIcons 배열 크기를 32로 설정 (기존 값 유지, 크기만 맞춤)
        var monsterIconsProp = so.FindProperty("monsterIcons");
        if (monsterIconsProp.arraySize != 32)
            monsterIconsProp.arraySize = 32;

        so.ApplyModifiedProperties();

        // ── 메인 탭 버튼 onClick 연결 ────────────────────────────────────────
        mainTab0.GetComponent<Button>().onClick.RemoveAllListeners();
        mainTab0.GetComponent<Button>().onClick.AddListener(collectionUI.OnMonsterTabClick);

        mainTab1.GetComponent<Button>().onClick.RemoveAllListeners();
        mainTab1.GetComponent<Button>().onClick.AddListener(collectionUI.OnFoodTabClick);

        // ── 서브탭 버튼 onClick 연결 ────────────────────────────────────────
        subTabButtons[0].onClick.RemoveAllListeners();
        subTabButtons[0].onClick.AddListener(collectionUI.OnFoodSubBasicClick);

        subTabButtons[1].onClick.RemoveAllListeners();
        subTabButtons[1].onClick.AddListener(collectionUI.OnFoodSubTrendyClick);

        subTabButtons[2].onClick.RemoveAllListeners();
        subTabButtons[2].onClick.AddListener(collectionUI.OnFoodSubUltimateClick);

        // 씬 저장
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene());

        Debug.Log("[CollectionSetup] 완료! 서브탭 그룹 + 스크립트 필드 연결 완료. Ctrl+S로 씬 저장하세요.");
    }

    // ── ShopPanel 필드 재연결 헬퍼 ─────────────────────────────────────────
    [MenuItem("Tools/UI Setup/Rebuild Shop Panel (Basic Ingredients)")]
    static void RebuildShopPanel()
    {
        // MainMenu 씬에서 실행
        var shopPanelGo = GameObject.Find("ShopPanel");
        if (shopPanelGo == null)
        {
            Debug.LogError("[ShopSetup] ShopPanel을 찾을 수 없습니다. MainMenu 씬을 열어주세요.");
            return;
        }

        var shopUI = shopPanelGo.GetComponentInChildren<ShopPanelUI>(true);
        if (shopUI == null)
        {
            Debug.LogError("[ShopSetup] ShopPanelUI 컴포넌트를 찾을 수 없습니다.");
            return;
        }

        // 기존 슬롯 수를 알리는 로그만 출력 (슬롯 자동 생성은 씬 구조에 따라 달라 수동 작업 필요)
        Debug.Log($"[ShopSetup] ShopPanelUI를 찾았습니다.\n" +
                  $"Inspector에서 다음 항목을 16개 슬롯에 맞게 연결해주세요:\n" +
                  $"  - Item Name Texts [16]\n" +
                  $"  - Cost Texts [16]\n" +
                  $"  - Buy Buttons [16]\n" +
                  $"  - Buy Button Texts [16]");
    }
}
