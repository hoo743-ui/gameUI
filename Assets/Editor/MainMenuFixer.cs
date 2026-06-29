using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using TMPro;

/// <summary>
/// Tools/UI Setup/Fix All Panel References 메뉴에서 실행.
/// MonsterCollection, FoodCollection, StageSelect 패널의 serialized 참조를 한 번에 모두 연결한다.
/// </summary>
public static class MainMenuFixer
{
    [MenuItem("Tools/UI Setup/Fix All Panel References")]
    public static void FixAll()
    {
        var canvas = GameObject.Find("Canvas");
        if (canvas == null) { Debug.LogError("[MainMenuFixer] Canvas not found! MainMenu 씬을 열고 실행하세요."); return; }

        FixMonsterCollection(canvas.transform);
        FixFoodCollection(canvas.transform);
        FixStageSelect(canvas.transform);
        FixMainMenuPanelRefs(canvas);
        FixGameGuideContent(canvas.transform);
        FixColors(canvas.transform);
        FixPrefabColors();

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        Debug.Log("[MainMenuFixer] ✅ 모든 참조 연결 + 색상 정리 완료 + 씬 저장됨!");
    }

    // ──────────────────────────────────────────────────────────────────────────
    // 1. MonsterCollectionPanel — listParent + detailSection 필드 연결
    // ──────────────────────────────────────────────────────────────────────────
    static void FixMonsterCollection(Transform canvas)
    {
        var panelTF = canvas.Find("MonsterCollectionPanel");
        if (panelTF == null) { Debug.LogError("[MonsterCollection] MonsterCollectionPanel not found"); return; }

        var ui = panelTF.GetComponent<MonsterCollectionPanelUI>();
        if (ui == null) { Debug.LogError("[MonsterCollection] MonsterCollectionPanelUI component missing"); return; }

        var inner         = panelTF.Find("InnerPanel");
        var content       = inner?.Find("ScrollView/Viewport/Content");
        var detailSection = inner?.Find("DetailSection");
        var detailIconTF  = detailSection?.Find("DetailIcon");
        var infoArea      = detailSection?.Find("InfoArea");

        var so = new SerializedObject(ui);
        so.FindProperty("listParent").objectReferenceValue    = content;
        so.FindProperty("detailSection").objectReferenceValue = detailSection?.gameObject;
        so.FindProperty("detailIconImage").objectReferenceValue = detailIconTF?.GetComponent<Image>();

        if (infoArea != null && infoArea.childCount >= 5)
        {
            so.FindProperty("detailNameText").objectReferenceValue      = infoArea.GetChild(0).GetComponent<TextMeshProUGUI>();
            so.FindProperty("detailStageText").objectReferenceValue     = infoArea.GetChild(1).GetComponent<TextMeshProUGUI>();
            so.FindProperty("detailDescText").objectReferenceValue      = infoArea.GetChild(2).GetComponent<TextMeshProUGUI>();
            so.FindProperty("detailKillCountText").objectReferenceValue = infoArea.GetChild(3).GetComponent<TextMeshProUGUI>();
            so.FindProperty("detailDropItemText").objectReferenceValue  = infoArea.GetChild(4).GetComponent<TextMeshProUGUI>();
        }
        so.ApplyModifiedProperties();

        // CloseButton onClick
        WireButton(inner?.Find("CloseButton"), ui.OnCloseClick);

        EditorUtility.SetDirty(ui);
        Debug.Log("[MonsterCollection] ✅ 참조 연결 완료");
    }

    // ──────────────────────────────────────────────────────────────────────────
    // 2. FoodCollectionPanel (CollectionPanelUI) — prefab + 탭 + 골드 연결
    // ──────────────────────────────────────────────────────────────────────────
    static void FixFoodCollection(Transform canvas)
    {
        var panelTF = canvas.Find("FoodCollectionPanel");
        if (panelTF == null) { Debug.LogError("[FoodCollection] FoodCollectionPanel not found"); return; }

        var ui = panelTF.GetComponent<CollectionPanelUI>();
        if (ui == null) { Debug.LogError("[FoodCollection] CollectionPanelUI component missing"); return; }

        var topBar  = panelTF.Find("TopBar");
        var content = panelTF.Find("ScrollView/Viewport/Content");
        var tab0    = topBar?.Find("Tab0");
        var tab1    = topBar?.Find("Tab1");
        var tab2    = topBar?.Find("Tab2");

        var basicPrefab  = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/UI/CollectionItem.prefab");
        var recipePrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/UI/RecipeItem.prefab");

        if (basicPrefab  == null) Debug.LogWarning("[FoodCollection] CollectionItem.prefab not found at Assets/Prefabs/UI/");
        if (recipePrefab == null) Debug.LogWarning("[FoodCollection] RecipeItem.prefab not found at Assets/Prefabs/UI/");

        // Content: GridLayoutGroup → VerticalLayoutGroup 으로 교체 (기본재료/레시피 공통)
        var glg = content?.GetComponent<GridLayoutGroup>();
        if (glg != null)
        {
            Object.DestroyImmediate(glg);
            var vlg = content.gameObject.AddComponent<VerticalLayoutGroup>();
            vlg.childControlWidth  = true;
            vlg.childControlHeight = false;
            vlg.childForceExpandWidth  = true;
            vlg.childForceExpandHeight = false;
            vlg.spacing = 6f;
            vlg.padding = new RectOffset(8, 8, 8, 8);
        }

        var so = new SerializedObject(ui);
        so.FindProperty("listParent").objectReferenceValue       = content;
        so.FindProperty("basicItemPrefab").objectReferenceValue  = basicPrefab;
        so.FindProperty("recipeItemPrefab").objectReferenceValue = recipePrefab;
        so.FindProperty("goldText").objectReferenceValue         = topBar?.Find("GoldText")?.GetComponent<TextMeshProUGUI>();

        var btnsArr = so.FindProperty("tabButtons");   btnsArr.arraySize = 3;
        var hlArr   = so.FindProperty("tabHighlights"); hlArr.arraySize   = 3;
        btnsArr.GetArrayElementAtIndex(0).objectReferenceValue = tab0?.GetComponent<Button>();
        btnsArr.GetArrayElementAtIndex(1).objectReferenceValue = tab1?.GetComponent<Button>();
        btnsArr.GetArrayElementAtIndex(2).objectReferenceValue = tab2?.GetComponent<Button>();
        hlArr.GetArrayElementAtIndex(0).objectReferenceValue   = tab0?.GetComponent<Image>();
        hlArr.GetArrayElementAtIndex(1).objectReferenceValue   = tab1?.GetComponent<Image>();
        hlArr.GetArrayElementAtIndex(2).objectReferenceValue   = tab2?.GetComponent<Image>();
        so.ApplyModifiedProperties();

        // 탭 버튼 onClick
        WireButton(tab0, ui.OnTabBasicClick);
        WireButton(tab1, ui.OnTabTrendyClick);
        WireButton(tab2, ui.OnTabUltimateClick);

        // 닫기 버튼 onClick
        WireButton(topBar?.Find("CloseButton"), ui.OnCloseClick);

        EditorUtility.SetDirty(ui);
        Debug.Log("[FoodCollection] ✅ 참조 연결 완료");
    }

    // ──────────────────────────────────────────────────────────────────────────
    // 3. StageSelectPanel (StageSelectPanelUI) — 4개 슬롯 연결
    // ──────────────────────────────────────────────────────────────────────────
    static void FixStageSelect(Transform canvas)
    {
        var panelTF = canvas.Find("StageSelectPanel");
        if (panelTF == null) { Debug.LogError("[StageSelect] StageSelectPanel not found"); return; }

        var ui = panelTF.GetComponent<StageSelectPanelUI>();
        if (ui == null) { Debug.LogError("[StageSelect] StageSelectPanelUI component missing"); return; }

        var contentTF = panelTF.Find("Box/ScrollView/Viewport/Content");

        var so = new SerializedObject(ui);
        var slotsP = so.FindProperty("slots");
        slotsP.arraySize = 4;

        // 존 색상: 숲/동굴/사막/설원
        Color[] zoneColors = {
            new Color(0.22f, 0.42f, 0.22f, 1f),  // 숲
            new Color(0.28f, 0.22f, 0.16f, 1f),  // 동굴
            new Color(0.45f, 0.35f, 0.12f, 1f),  // 사막
            new Color(0.18f, 0.28f, 0.48f, 1f),  // 설원
        };

        for (int i = 0; i < 4; i++)
        {
            var card  = contentTF?.Find("SlotCard_" + i);
            var slotP = slotsP.GetArrayElementAtIndex(i);

            // IconBg 직접 참조 (IconBg/IconImage 경로 없음)
            slotP.FindPropertyRelative("iconImage").objectReferenceValue   = card?.Find("IconBg")?.GetComponent<Image>();
            slotP.FindPropertyRelative("nameText").objectReferenceValue    = card?.Find("NameText")?.GetComponent<TextMeshProUGUI>();
            slotP.FindPropertyRelative("startButton").objectReferenceValue = card?.Find("StartButton")?.GetComponent<Button>();
            // LockedLabel을 lockedOverlay로 사용
            slotP.FindPropertyRelative("lockedOverlay").objectReferenceValue = card?.Find("LockedLabel")?.gameObject;

            // 카드 배경 존 색상 적용
            if (card != null)
            {
                var cardImg = card.GetComponent<Image>();
                if (cardImg != null) cardImg.color = zoneColors[i];

                // Sidebar 강조색
                var sidebar = card.Find("Sidebar");
                if (sidebar != null)
                {
                    var sImg = sidebar.GetComponent<Image>();
                    if (sImg != null)
                    {
                        var zc = zoneColors[i];
                        sImg.color = new Color(zc.r + 0.15f, zc.g + 0.15f, zc.b + 0.15f, 1f);
                    }
                }
                EditorUtility.SetDirty(card.gameObject);
            }
        }
        so.ApplyModifiedProperties();

        // 닫기 버튼 onClick
        WireButton(panelTF.Find("Box/Header/CloseButton"), ui.OnCloseClick);

        EditorUtility.SetDirty(ui);
        Debug.Log("[StageSelect] ✅ 슬롯 참조 연결 완료");
    }

    // ──────────────────────────────────────────────────────────────────────────
    // 4. MainMenuUI — 패널 참조 + 버튼 이벤트
    // ──────────────────────────────────────────────────────────────────────────
    static void FixMainMenuPanelRefs(GameObject canvasGO)
    {
        var ui = canvasGO.GetComponent<MainMenuUI>();
        if (ui == null) { Debug.LogError("[MainMenuUI] MainMenuUI component missing on Canvas"); return; }

        var tf = canvasGO.transform;
        var so = new SerializedObject(ui);
        so.FindProperty("monsterCollectionPanel").objectReferenceValue = tf.Find("MonsterCollectionPanel")?.gameObject;
        so.FindProperty("foodCollectionPanel").objectReferenceValue    = tf.Find("FoodCollectionPanel")?.gameObject;
        so.FindProperty("stageSelectPanel").objectReferenceValue       = tf.Find("StageSelectPanel")?.gameObject;
        so.FindProperty("gameGuidePanel").objectReferenceValue         = tf.Find("GameGuidePanel")?.gameObject;
        so.ApplyModifiedProperties();

        // 버튼 이벤트 연결
        WireButton(tf.Find("MonsterCollectionButton"), ui.OnMonsterCollectionClick);
        WireButton(tf.Find("CollectionButton"),         ui.OnFoodCollectionClick);
        WireButton(tf.Find("StartButton"),              ui.OnStartClick);
        WireButton(tf.Find("GameGuideButton"),          ui.OnGameGuideClick);

        EditorUtility.SetDirty(ui);
        Debug.Log("[MainMenuUI] ✅ 패널 참조 + 버튼 이벤트 연결 완료");
    }

    // ──────────────────────────────────────────────────────────────────────────
    // 5. GameGuidePanel — ScrollView 안에 조작/아이템 안내 Content 생성
    // ──────────────────────────────────────────────────────────────────────────
    static void FixGameGuideContent(Transform canvas)
    {
        var panelTF = canvas.Find("GameGuidePanel");
        if (panelTF == null) { Debug.LogWarning("[GameGuide] GameGuidePanel not found"); return; }

        var viewportTF = panelTF.Find("InnerPanel/ScrollView/Viewport");
        if (viewportTF == null) { Debug.LogWarning("[GameGuide] Viewport not found"); return; }

        // 기존 Content 제거 후 재생성
        var existingContent = viewportTF.Find("Content");
        if (existingContent != null) Object.DestroyImmediate(existingContent.gameObject);

        // 폰트: 씬에 있는 TMP에서 가져옴
        TMPro.TMP_FontAsset font = null;
        var anyTMP = Object.FindAnyObjectByType<TMPro.TextMeshProUGUI>();
        if (anyTMP != null) font = anyTMP.font;

        // Content 루트
        var contentGO = new GameObject("Content");
        contentGO.transform.SetParent(viewportTF, false);
        var contentRT = contentGO.AddComponent<RectTransform>();
        contentRT.anchorMin = new Vector2(0, 1);
        contentRT.anchorMax = new Vector2(1, 1);
        contentRT.pivot     = new Vector2(0.5f, 1f);
        contentRT.offsetMin = Vector2.zero;
        contentRT.offsetMax = Vector2.zero;

        var vlg = contentGO.AddComponent<VerticalLayoutGroup>();
        vlg.childControlWidth = true; vlg.childControlHeight = false;
        vlg.childForceExpandWidth = true; vlg.childForceExpandHeight = false;
        vlg.spacing = 12f;
        vlg.padding = new RectOffset(16, 16, 16, 20);

        var csf = contentGO.AddComponent<ContentSizeFitter>();
        csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        // 섹션 데이터
        var sections = new (string title, string body)[]
        {
            ("■ 기본 조작",
             "WASD : 이동\n자동 공격으로 주변 몬스터를 자동으로 공격합니다.\n최대 8종 무기를 동시에 보유할 수 있습니다."),

            ("■ 무기 시스템",
             "레벨업 시 신규 무기 획득 또는 기존 무기 강화를 선택합니다.\n같은 조합의 두 무기가 모두 만렙이면 더 강한 상위 무기로 합성됩니다.\n\n음식 재료 → 유행 음식 → 뇌절 음식 순으로 강해집니다."),

            ("■ 무기 분류",
             "• 음식 재료  : 기본 무기 16종 (피스타치오, 마시멜로우 등)\n• 유행 음식  : 재료 2개 조합 10종 (두쫀쿠, 마라탕 등)\n• 뇌절 음식  : 유행 음식 2개 조합 5종 (두쫀쿠버터떡 등)"),

            ("■ 아이템 안내",
             "• 경험치 젬  : 몬스터 처치 시 드롭 — 가까이 가면 흡수\n• 회복 아이템  : HP를 일정량 회복\n• 자석 아이템  : 화면 내 경험치 젬을 모두 흡수\n• 폭탄 아이템  : 화면 내 모든 적에게 대미지"),

            ("■ 생존 목표",
             "시간이 지날수록 강해지는 몬스터를 물리치며 최대한 오래 생존하세요!\n보스 처치 또는 제한 시간 달성이 최종 목표입니다."),
        };

        foreach (var (title, body) in sections)
        {
            // 섹션 타이틀
            AddGuideText(contentGO.transform, "SectionTitle_" + title[2], title, font,
                         18f, FontStyles.Bold, new Color(1.0f, 0.85f, 0.3f));
            // 구분선
            AddDivider(contentGO.transform);
            // 본문
            AddGuideText(contentGO.transform, "SectionBody", body, font,
                         14f, FontStyles.Normal, new Color(0.85f, 0.85f, 0.9f));
            // 여백
            AddSpacer(contentGO.transform, 8f);
        }

        EditorUtility.SetDirty(contentGO);
        Debug.Log("[GameGuide] ✅ 게임 설명 Content 생성 완료");
    }

    static void AddGuideText(Transform parent, string name, string text,
                              TMPro.TMP_FontAsset font, float size,
                              FontStyles style, Color color)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0, 1); rt.anchorMax = new Vector2(1, 1);

        var tmp = go.AddComponent<TMPro.TextMeshProUGUI>();
        tmp.text      = text;
        tmp.fontSize  = size;
        tmp.fontStyle = style;
        tmp.color     = color;
        tmp.textWrappingMode = TMPro.TextWrappingModes.Normal;
        if (font != null) tmp.font = font;

        var le = go.AddComponent<LayoutElement>();
        le.preferredHeight = tmp.preferredHeight > 0 ? tmp.preferredHeight : size * 2;
    }

    static void AddDivider(Transform parent)
    {
        var go = new GameObject("Divider");
        go.transform.SetParent(parent, false);
        var img = go.AddComponent<Image>();
        img.color = new Color(0.5f, 0.5f, 0.6f, 0.4f);
        var le = go.AddComponent<LayoutElement>();
        le.preferredHeight = 1f;
    }

    static void AddSpacer(Transform parent, float height)
    {
        var go = new GameObject("Spacer");
        go.transform.SetParent(parent, false);
        go.AddComponent<RectTransform>();
        var le = go.AddComponent<LayoutElement>();
        le.preferredHeight = height;
        le.minHeight       = height;
    }

    // ──────────────────────────────────────────────────────────────────────────
    // 6. 씬 내 패널 배경 색상 정리 — 흰색 패널 → 어두운 테마
    // ──────────────────────────────────────────────────────────────────────────
    static void FixColors(Transform canvas)
    {
        // ── FoodCollectionPanel ──────────────────────────────────────────────
        var food = canvas.Find("FoodCollectionPanel");
        if (food != null)
        {
            SetImageColor(food, new Color(0.10f, 0.10f, 0.14f, 0.97f));

            // ScrollView / Viewport를 어둡게
            var sv = food.Find("ScrollView");
            if (sv != null)
            {
                SetImageColor(sv, new Color(0.08f, 0.08f, 0.11f, 0.60f));
                SetImageColor(sv.Find("Viewport"), new Color(0.08f, 0.08f, 0.11f, 1.0f));
            }
            EditorUtility.SetDirty(food.gameObject);
        }

        // ── MonsterCollectionPanel ────────────────────────────────────────────
        var monster = canvas.Find("MonsterCollectionPanel");
        if (monster != null)
        {
            var inner = monster.Find("InnerPanel");
            if (inner != null)
            {
                SetImageColor(inner, new Color(0.11f, 0.11f, 0.15f, 0.98f));
                var sv = inner.Find("ScrollView");
                if (sv != null) SetImageColor(sv.Find("Viewport"), new Color(0.08f, 0.08f, 0.12f, 1.0f));
                SetImageColor(inner.Find("DetailSection"), new Color(0.16f, 0.16f, 0.22f, 1.0f));
            }
            EditorUtility.SetDirty(monster.gameObject);
        }

        // ── StageSelectPanel ──────────────────────────────────────────────────
        var stage = canvas.Find("StageSelectPanel");
        if (stage != null)
        {
            SetImageColor(stage, new Color(0.10f, 0.10f, 0.14f, 0.97f));
            var box = stage.Find("Box");
            if (box != null)
            {
                var bImg = box.GetComponent<Image>();
                if (bImg != null && bImg.color.r > 0.70f)
                    bImg.color = new Color(0.12f, 0.12f, 0.17f, 0.98f);

                // Header 배경
                var header = box.Find("Header");
                if (header != null)
                {
                    var hImg = header.GetComponent<Image>();
                    if (hImg != null && hImg.color.r > 0.70f) hImg.color = new Color(0.18f, 0.18f, 0.24f, 1.0f);
                }

                // SlotCard 구분선/배경
                var content = box.Find("ScrollView/Viewport/Content");
                if (content != null)
                {
                    for (int i = 0; i < content.childCount; i++)
                    {
                        var card = content.GetChild(i);
                        var cardImg = card.GetComponent<Image>();
                        if (cardImg != null && cardImg.color.r > 0.70f)
                            cardImg.color = new Color(0.18f, 0.18f, 0.24f, 1.0f);
                        EditorUtility.SetDirty(card.gameObject);
                    }
                }
            }
            EditorUtility.SetDirty(stage.gameObject);
        }

        // ── GameGuidePanel ────────────────────────────────────────────────────
        var guide = canvas.Find("GameGuidePanel");
        if (guide != null)
        {
            SetImageColor(guide, new Color(0.10f, 0.10f, 0.14f, 0.97f));
            var inner = guide.Find("InnerPanel");
            if (inner != null) SetImageColor(inner, new Color(0.11f, 0.11f, 0.15f, 0.98f));
            EditorUtility.SetDirty(guide.gameObject);
        }

        Debug.Log("[Colors] ✅ 패널 배경 색상 정리 완료");
    }

    // ──────────────────────────────────────────────────────────────────────────
    // 7. RecipeItem 프리팹 색상 — 흰색 → 어두운 테마
    // ──────────────────────────────────────────────────────────────────────────
    static void FixPrefabColors()
    {
        var recipePrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/UI/RecipeItem.prefab");
        if (recipePrefab == null) { Debug.LogWarning("[PrefabColors] RecipeItem.prefab not found"); return; }

        // 루트 배경
        var rootImg = recipePrefab.GetComponent<Image>();
        if (rootImg != null) rootImg.color = new Color(0.15f, 0.15f, 0.20f, 0.95f);

        // LockedView 배경
        var lockedView = recipePrefab.transform.Find("LockedView");
        if (lockedView != null)
        {
            var lImg = lockedView.GetComponent<Image>();
            if (lImg != null) lImg.color = new Color(0.18f, 0.14f, 0.06f, 0.95f);
        }

        // UnlockedView: FoodIconBg / MatAIconBg / MatBIconBg 어둡게
        var unlockedView = recipePrefab.transform.Find("UnlockedView");
        if (unlockedView != null)
        {
            foreach (Transform child in unlockedView)
            {
                if (!child.name.Contains("IconBg")) continue;
                var cImg = child.GetComponent<Image>();
                if (cImg != null) cImg.color = new Color(0.25f, 0.25f, 0.32f, 1.0f);
            }
        }

        EditorUtility.SetDirty(recipePrefab);
        AssetDatabase.SaveAssets();
        Debug.Log("[PrefabColors] ✅ RecipeItem.prefab 색상 정리 완료");
    }

    // ──────────────────────────────────────────────────────────────────────────
    // 공통 유틸: 버튼에 persistent onClick 리스너 연결
    // ──────────────────────────────────────────────────────────────────────────
    static void SetImageColor(Transform tf, Color color)
    {
        if (tf == null) return;
        var img = tf.GetComponent<Image>();
        if (img != null) img.color = color;
    }

    static void WireButton(Transform tf, UnityEngine.Events.UnityAction action)
    {
        if (tf == null) return;
        var btn = tf.GetComponent<Button>();
        if (btn == null) return;

        // persistent listener 완전 제거 (RemoveAllListeners는 runtime 리스너만 제거함)
        var so = new SerializedObject(btn);
        var callsProp = so.FindProperty("m_OnClick.m_PersistentCalls.m_Calls");
        if (callsProp != null) callsProp.ClearArray();
        so.ApplyModifiedProperties();

        UnityEventTools.AddPersistentListener(btn.onClick, action);
        EditorUtility.SetDirty(btn);
    }
}
