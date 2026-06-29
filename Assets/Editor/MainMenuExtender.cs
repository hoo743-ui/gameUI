using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.Events;
using TMPro;

// MainMenu 씬에서 실행: Tools/UI Setup/Extend MainMenu (Monster + Guide)
// 1) 몬스터 도감 버튼 + MonsterCollectionPanel 생성
// 2) 게임 설명 버튼 + GameGuidePanel 생성
// 3) MainMenuUI 필드 연결
public static class MainMenuExtender
{
    [MenuItem("Tools/UI Setup/Extend MainMenu (Monster + Guide)")]
    public static void Run()
    {
        var canvasGO = GameObject.Find("Canvas");
        if (canvasGO == null) { Debug.LogError("Canvas not found. MainMenu 씬을 열고 실행하세요."); return; }

        var mainMenuUI = canvasGO.GetComponent<MainMenuUI>();
        if (mainMenuUI == null) { Debug.LogError("MainMenuUI not found on Canvas."); return; }

        if (canvasGO.transform.Find("MonsterCollectionPanel") != null)
        {
            Debug.LogWarning("MonsterCollectionPanel 이미 존재합니다. 삭제 후 다시 실행하세요.");
            return;
        }

        // ── MonsterItem 프리팹 생성 ──────────────────────────────────────────
        var monsterItemPrefab = CreateMonsterItemPrefab();

        // ── MonsterCollectionPanel 생성 ─────────────────────────────────────
        var monsterPanel = CreateMonsterCollectionPanel(canvasGO, monsterItemPrefab);

        // ── GameGuidePanel 생성 ─────────────────────────────────────────────
        var guidePanel = CreateGameGuidePanel(canvasGO);

        // ── 새 버튼 2개 추가 ────────────────────────────────────────────────
        // 기존 버튼 그룹 찾기 (다양한 이름 시도)
        Transform btnGroup = FindButtonGroup(canvasGO.transform);

        var monsterBtn = CreateExtraButton("MonsterCollectionButton", "몬스터 도감",
            new Color(0.3f, 0.65f, 0.45f), btnGroup, canvasGO.transform, new Vector2(0f, -300f));
        var guideBtn   = CreateExtraButton("GameGuideButton", "게임 설명",
            new Color(0.4f, 0.5f, 0.75f), btnGroup, canvasGO.transform, new Vector2(0f, -360f));

        // 버튼 onClick 연결
        UnityEventTools.AddPersistentListener(monsterBtn.onClick, mainMenuUI.OnMonsterCollectionClick);
        UnityEventTools.AddPersistentListener(guideBtn.onClick,   mainMenuUI.OnGameGuideClick);

        // ── MainMenuUI 필드 연결 ─────────────────────────────────────────────
        var mso = new SerializedObject(mainMenuUI);
        var monsterPanelProp = mso.FindProperty("monsterCollectionPanel");
        var guidePanelProp   = mso.FindProperty("gameGuidePanel");
        if (monsterPanelProp != null) monsterPanelProp.objectReferenceValue = monsterPanel;
        if (guidePanelProp   != null) guidePanelProp.objectReferenceValue   = guidePanel;
        mso.ApplyModifiedProperties();

        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene());

        Debug.Log("MainMenu 확장 완료! MonsterCollectionPanel / GameGuidePanel 확인하세요.");
        Selection.activeGameObject = monsterPanel;
    }

    // ── MonsterItem 프리팹 ───────────────────────────────────────────────────

    static GameObject CreateMonsterItemPrefab()
    {
        const string path = "Assets/Prefabs/UI/MonsterItem.prefab";

        // 이미 존재하면 로드
        var existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (existing != null) return existing;

        // 프리팹 루트
        var root = new GameObject("MonsterItem");
        var rootRT = root.AddComponent<RectTransform>();
        rootRT.sizeDelta = new Vector2(500f, 80f);
        root.AddComponent<Image>().color = new Color(0.18f, 0.18f, 0.22f);

        // 아이콘 (왼쪽)
        var iconGO = new GameObject("IconImage");
        iconGO.transform.SetParent(root.transform, false);
        var iconRT = iconGO.AddComponent<RectTransform>();
        iconRT.anchorMin = new Vector2(0f, 0.5f);
        iconRT.anchorMax = new Vector2(0f, 0.5f);
        iconRT.pivot = new Vector2(0f, 0.5f);
        iconRT.anchoredPosition = new Vector2(10f, 0f);
        iconRT.sizeDelta = new Vector2(60f, 60f);
        iconGO.AddComponent<Image>().color = new Color(0.4f, 0.4f, 0.45f);

        // 이름 텍스트
        var nameGO = new GameObject("NameText");
        nameGO.transform.SetParent(root.transform, false);
        var nameRT = nameGO.AddComponent<RectTransform>();
        nameRT.anchorMin = new Vector2(0f, 0.5f);
        nameRT.anchorMax = new Vector2(1f, 0.5f);
        nameRT.pivot = new Vector2(0f, 1f);
        nameRT.anchoredPosition = new Vector2(82f, 0f);
        nameRT.sizeDelta = new Vector2(-90f, 30f);
        var nameTMP = nameGO.AddComponent<TextMeshProUGUI>();
        nameTMP.text = "몬스터 이름";
        nameTMP.fontSize = 18f;
        nameTMP.color = Color.white;
        nameTMP.alignment = TextAlignmentOptions.Left;
        nameTMP.fontStyle = FontStyles.Bold;

        // 유형 텍스트
        var typeGO = new GameObject("TypeText");
        typeGO.transform.SetParent(root.transform, false);
        var typeRT = typeGO.AddComponent<RectTransform>();
        typeRT.anchorMin = new Vector2(0f, 0.5f);
        typeRT.anchorMax = new Vector2(1f, 0.5f);
        typeRT.pivot = new Vector2(0f, 1f);
        typeRT.anchoredPosition = new Vector2(82f, -30f);
        typeRT.sizeDelta = new Vector2(-90f, 24f);
        var typeTMP = typeGO.AddComponent<TextMeshProUGUI>();
        typeTMP.text = "기본 추적형";
        typeTMP.fontSize = 14f;
        typeTMP.color = new Color(0.65f, 0.65f, 0.75f);
        typeTMP.alignment = TextAlignmentOptions.Left;

        // 저장
        System.IO.Directory.CreateDirectory("Assets/Prefabs/UI");
        var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
        Object.DestroyImmediate(root);
        AssetDatabase.Refresh();
        return prefab;
    }

    // ── MonsterCollectionPanel ────────────────────────────────────────────────

    static GameObject CreateMonsterCollectionPanel(GameObject canvasGO, GameObject monsterItemPrefab)
    {
        // 루트 (오버레이)
        var root = new GameObject("MonsterCollectionPanel");
        root.transform.SetParent(canvasGO.transform, false);
        var rootRT = root.AddComponent<RectTransform>();
        rootRT.anchorMin = Vector2.zero; rootRT.anchorMax = Vector2.one;
        rootRT.offsetMin = Vector2.zero; rootRT.offsetMax = Vector2.zero;
        root.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.82f);

        var panelUI = root.AddComponent<MonsterCollectionPanelUI>();
        root.SetActive(false);

        // InnerPanel
        var inner = new GameObject("InnerPanel");
        inner.transform.SetParent(root.transform, false);
        var innerRT = inner.AddComponent<RectTransform>();
        innerRT.anchorMin = innerRT.anchorMax = new Vector2(0.5f, 0.5f);
        innerRT.pivot = new Vector2(0.5f, 0.5f);
        innerRT.sizeDelta = new Vector2(680f, 740f);
        inner.AddComponent<Image>().color = new Color(0.12f, 0.12f, 0.16f);

        // 타이틀
        MakeTMP("TitleText", inner.transform,
            new Vector2(0f, 1f), new Vector2(1f, 1f),
            new Vector2(0f, -28f), new Vector2(-24f, 40f),
            "몬스터 도감", 26f, Color.white);

        // 존 탭 바
        var zoneBar = new GameObject("ZoneTabBar");
        zoneBar.transform.SetParent(inner.transform, false);
        var zbRT = zoneBar.AddComponent<RectTransform>();
        zbRT.anchorMin = new Vector2(0f, 1f);
        zbRT.anchorMax = new Vector2(1f, 1f);
        zbRT.pivot = new Vector2(0.5f, 1f);
        zbRT.anchoredPosition = new Vector2(0f, -72f);
        zbRT.sizeDelta = new Vector2(-24f, 46f);
        var zbHLG = zoneBar.AddComponent<HorizontalLayoutGroup>();
        zbHLG.spacing = 4f;
        zbHLG.childForceExpandWidth = true;
        zbHLG.childForceExpandHeight = true;

        string[] zoneLabels = { "숲", "동굴", "사막", "설원" };
        Color zoneNormal   = new Color(0.25f, 0.25f, 0.3f);
        Color zoneSelected = new Color(0.4f, 0.8f, 0.5f);

        var zoneBtns       = new Button[4];
        var zoneHighlights = new Image[4];

        for (int i = 0; i < 4; i++)
        {
            var zGO = new GameObject($"Zone_{zoneLabels[i]}");
            zGO.transform.SetParent(zoneBar.transform, false);
            var zImg = zGO.AddComponent<Image>();
            zImg.color = i == 0 ? zoneSelected : zoneNormal;
            zoneHighlights[i] = zImg;

            var zBtn = zGO.AddComponent<Button>();
            var zBC = zBtn.colors;
            zBC.highlightedColor = new Color(0.5f, 0.9f, 0.6f, 0.7f);
            zBC.pressedColor = zoneSelected * 0.8f;
            zBtn.colors = zBC;
            zoneBtns[i] = zBtn;

            var zText = new GameObject("Label");
            zText.transform.SetParent(zGO.transform, false);
            var ztRT = zText.AddComponent<RectTransform>();
            ztRT.anchorMin = Vector2.zero; ztRT.anchorMax = Vector2.one;
            ztRT.offsetMin = Vector2.zero; ztRT.offsetMax = Vector2.zero;
            var zTMP = zText.AddComponent<TextMeshProUGUI>();
            zTMP.text = zoneLabels[i];
            zTMP.fontSize = 16f;
            zTMP.color = Color.white;
            zTMP.alignment = TextAlignmentOptions.Center;
            zTMP.fontStyle = FontStyles.Bold;
        }

        // ScrollView (몬스터 목록)
        var sv = new GameObject("ScrollView");
        sv.transform.SetParent(inner.transform, false);
        var svRT = sv.AddComponent<RectTransform>();
        svRT.anchorMin = new Vector2(0f, 0f);
        svRT.anchorMax = new Vector2(1f, 1f);
        svRT.offsetMin = new Vector2(12f, 60f);
        svRT.offsetMax = new Vector2(-12f, -124f);
        sv.AddComponent<Image>().color = new Color(0.08f, 0.08f, 0.1f);
        var scrollRect = sv.AddComponent<ScrollRect>();
        scrollRect.horizontal = false;

        var viewport = new GameObject("Viewport");
        viewport.transform.SetParent(sv.transform, false);
        var vpRT = viewport.AddComponent<RectTransform>();
        vpRT.anchorMin = Vector2.zero; vpRT.anchorMax = Vector2.one;
        vpRT.offsetMin = Vector2.zero; vpRT.offsetMax = Vector2.zero;
        viewport.AddComponent<Image>().color = Color.clear;
        viewport.AddComponent<Mask>().showMaskGraphic = false;
        scrollRect.viewport = vpRT;

        var content = new GameObject("Content");
        content.transform.SetParent(viewport.transform, false);
        var cRT = content.AddComponent<RectTransform>();
        cRT.anchorMin = new Vector2(0f, 1f); cRT.anchorMax = new Vector2(1f, 1f);
        cRT.pivot = new Vector2(0.5f, 1f);
        cRT.anchoredPosition = Vector2.zero;
        cRT.sizeDelta = new Vector2(0f, 0f);
        var vlg = content.AddComponent<VerticalLayoutGroup>();
        vlg.spacing = 4f;
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;
        vlg.padding = new RectOffset(4, 4, 4, 4);
        var csf = content.AddComponent<ContentSizeFitter>();
        csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        var lcElem = content.AddComponent<LayoutElement>();
        lcElem.minHeight = 0f;
        scrollRect.content = cRT;

        // 닫기 버튼
        var closeGO = new GameObject("CloseButton");
        closeGO.transform.SetParent(inner.transform, false);
        var cRT2 = closeGO.AddComponent<RectTransform>();
        cRT2.anchorMin = new Vector2(1f, 1f); cRT2.anchorMax = new Vector2(1f, 1f);
        cRT2.pivot = new Vector2(1f, 1f);
        cRT2.anchoredPosition = new Vector2(-8f, -8f);
        cRT2.sizeDelta = new Vector2(44f, 44f);
        closeGO.AddComponent<Image>().color = new Color(0.7f, 0.2f, 0.2f, 0.9f);
        var closeBtn = closeGO.AddComponent<Button>();
        MakeTMP("Text", closeGO.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, "✕", 22f, Color.white);

        // MonsterCollectionPanelUI 필드 연결
        var pso = new SerializedObject(panelUI);

        var lpProp     = pso.FindProperty("listParent");
        var prefabProp = pso.FindProperty("monsterItemPrefab");

        if (lpProp     != null) lpProp.objectReferenceValue     = content.GetComponent<RectTransform>();
        if (prefabProp != null) prefabProp.objectReferenceValue = monsterItemPrefab;
        pso.ApplyModifiedProperties();

        UnityEventTools.AddPersistentListener(closeBtn.onClick, panelUI.OnCloseClick);

        return root;
    }

    // ── GameGuidePanel ──────────────────────────────────────────────────────

    static GameObject CreateGameGuidePanel(GameObject canvasGO)
    {
        var root = new GameObject("GameGuidePanel");
        root.transform.SetParent(canvasGO.transform, false);
        var rootRT = root.AddComponent<RectTransform>();
        rootRT.anchorMin = Vector2.zero; rootRT.anchorMax = Vector2.one;
        rootRT.offsetMin = Vector2.zero; rootRT.offsetMax = Vector2.zero;
        root.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.82f);
        var guideUI = root.AddComponent<GameGuidePanelUI>();
        root.SetActive(false);

        // InnerPanel
        var inner = new GameObject("InnerPanel");
        inner.transform.SetParent(root.transform, false);
        var innerRT = inner.AddComponent<RectTransform>();
        innerRT.anchorMin = innerRT.anchorMax = new Vector2(0.5f, 0.5f);
        innerRT.pivot = new Vector2(0.5f, 0.5f);
        innerRT.sizeDelta = new Vector2(600f, 700f);
        inner.AddComponent<Image>().color = new Color(0.12f, 0.12f, 0.16f);

        MakeTMP("TitleText", inner.transform,
            new Vector2(0f, 1f), new Vector2(1f, 1f),
            new Vector2(0f, -28f), new Vector2(-24f, 40f),
            "게임 설명", 26f, Color.white);

        // 안내 텍스트 (ScrollView)
        var sv = new GameObject("ScrollView");
        sv.transform.SetParent(inner.transform, false);
        var svRT = sv.AddComponent<RectTransform>();
        svRT.anchorMin = new Vector2(0f, 0f);
        svRT.anchorMax = new Vector2(1f, 1f);
        svRT.offsetMin = new Vector2(20f, 60f);
        svRT.offsetMax = new Vector2(-20f, -80f);
        sv.AddComponent<Image>().color = Color.clear;
        var scrollRect = sv.AddComponent<ScrollRect>();
        scrollRect.horizontal = false;

        var viewport = new GameObject("Viewport");
        viewport.transform.SetParent(sv.transform, false);
        var vpRT = viewport.AddComponent<RectTransform>();
        vpRT.anchorMin = Vector2.zero; vpRT.anchorMax = Vector2.one;
        vpRT.offsetMin = Vector2.zero; vpRT.offsetMax = Vector2.zero;
        viewport.AddComponent<Image>().color = Color.clear;
        viewport.AddComponent<Mask>().showMaskGraphic = false;
        scrollRect.viewport = vpRT;

        var content = new GameObject("Content");
        content.transform.SetParent(viewport.transform, false);
        var cRT = content.AddComponent<RectTransform>();
        cRT.anchorMin = new Vector2(0f, 1f); cRT.anchorMax = new Vector2(1f, 1f);
        cRT.pivot = new Vector2(0.5f, 1f);
        cRT.anchoredPosition = Vector2.zero; cRT.sizeDelta = Vector2.zero;
        var csf = content.AddComponent<ContentSizeFitter>();
        csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        scrollRect.content = cRT;

        // 안내 텍스트 내용
        var textGO = new GameObject("GuideText");
        textGO.transform.SetParent(content.transform, false);
        var tRT = textGO.AddComponent<RectTransform>();
        tRT.anchorMin = new Vector2(0f, 1f); tRT.anchorMax = new Vector2(1f, 1f);
        tRT.pivot = new Vector2(0.5f, 1f);
        tRT.anchoredPosition = Vector2.zero;
        tRT.sizeDelta = new Vector2(0f, 0f);
        var tTMP = textGO.AddComponent<TextMeshProUGUI>();
        tTMP.text =
            "<b>[ 조작 방법 ]</b>\n" +
            "• 이동: WASD\n" +
            "• 공격: 자동 (방향 자동 조준)\n\n" +
            "<b>[ 게임 목표 ]</b>\n" +
            "• 제한 시간 동안 생존하세요!\n" +
            "• 몬스터를 처치해 경험치를 모으고\n  레벨업 시 강력한 무기를 선택하세요.\n\n" +
            "<b>[ 무기 시스템 ]</b>\n" +
            "• 유행 음식이 무기! 레벨업마다 3개 중 선택\n" +
            "• 기본재료 2개를 최대 레벨로 강화하면\n  합성해 유행음식 무기를 획득할 수 있어요.\n" +
            "• 유행음식 2개를 합성하면 뇌절음식 무기로!\n\n" +
            "<b>[ 도감 (컬렉션) ]</b>\n" +
            "• 기본재료: 골드로 해금해 정보 확인\n" +
            "• 유행음식 / 뇌절음식: 인게임에서 합성 시 해금\n" +
            "• 해금된 기본재료는 시작 무기로 설정 가능!\n\n" +
            "<b>[ 상점 ]</b>\n" +
            "• 골드로 영구 스탯 강화 (최대 5단계)\n" +
            "• 강화 내용: 최대 체력 / 이동 속도 / 공격력\n" +
            "            / 공격 속도 / 경험치 범위\n\n" +
            "<b>[ 결과 ]</b>\n" +
            "• 생존 시간, 처치 수, 획득 골드가 기록됩니다.";
        tTMP.fontSize = 15f;
        tTMP.color = new Color(0.88f, 0.88f, 0.88f);
        tTMP.alignment = TextAlignmentOptions.TopLeft;
        tTMP.textWrappingMode = TMPro.TextWrappingModes.Normal;
        tTMP.richText = true;

        var tlg = content.AddComponent<VerticalLayoutGroup>();
        tlg.childForceExpandWidth = true;
        tlg.childForceExpandHeight = false;
        tlg.padding = new RectOffset(8, 8, 8, 8);
        var lcElem = textGO.AddComponent<LayoutElement>();
        lcElem.flexibleWidth = 1f;

        // 닫기 버튼
        var closeGO = new GameObject("CloseButton");
        closeGO.transform.SetParent(inner.transform, false);
        var cRT2 = closeGO.AddComponent<RectTransform>();
        cRT2.anchorMin = new Vector2(1f, 1f); cRT2.anchorMax = new Vector2(1f, 1f);
        cRT2.pivot = new Vector2(1f, 1f);
        cRT2.anchoredPosition = new Vector2(-8f, -8f);
        cRT2.sizeDelta = new Vector2(44f, 44f);
        closeGO.AddComponent<Image>().color = new Color(0.7f, 0.2f, 0.2f, 0.9f);
        var closeBtn = closeGO.AddComponent<Button>();
        MakeTMP("Text", closeGO.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, "✕", 22f, Color.white);
        UnityEventTools.AddPersistentListener(closeBtn.onClick, guideUI.OnCloseClick);

        return root;
    }

    // ── 버튼 추가 ────────────────────────────────────────────────────────────

    static Transform FindButtonGroup(Transform canvasTransform)
    {
        // 공통 이름으로 검색
        string[] candidates = { "ButtonGroup", "Buttons", "ButtonContainer", "MenuButtons", "ButtonPanel" };
        foreach (var name in candidates)
        {
            var tf = canvasTransform.Find(name);
            if (tf != null) return tf;
        }
        // 못 찾으면 null (직접 Canvas에 추가)
        return null;
    }

    static Button CreateExtraButton(string goName, string label, Color color,
        Transform parent, Transform canvasTF, Vector2 fallbackPos)
    {
        var go = new GameObject(goName);

        if (parent != null)
        {
            // 기존 버튼 그룹에 추가
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(240f, 50f);
        }
        else
        {
            // Canvas 직접 배치
            go.transform.SetParent(canvasTF, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = fallbackPos;
            rt.sizeDelta = new Vector2(240f, 50f);
        }

        go.AddComponent<Image>().color = color;
        var btn = go.AddComponent<Button>();
        var bc = btn.colors;
        bc.highlightedColor = color * 1.2f;
        bc.pressedColor = color * 0.7f;
        btn.colors = bc;

        MakeTMP("Text", go.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero,
            label, 20f, Color.white);

        return btn;
    }

    // ── 공용 TMP 헬퍼 ────────────────────────────────────────────────────────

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
        tmp.fontStyle = FontStyles.Bold;
        return tmp;
    }
}
