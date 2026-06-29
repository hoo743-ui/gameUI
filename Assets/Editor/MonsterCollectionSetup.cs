using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using TMPro;

// MainMenu 씬에서 실행: Tools/UI Setup/Create Monster Collection Panel + Button
// 1) MonsterCollectionButton 생성 및 onClick 연결
// 2) MonsterCollectionPanel 생성 (32개 셀 포함)
// 3) MonsterCollectionPanelUI 연결
// 4) MainMenuUI.monsterCollectionPanel 필드 연결
public static class MonsterCollectionSetup
{
    [MenuItem("Tools/UI Setup/Create Monster Collection Panel + Button")]
    public static void Run()
    {
        var canvasGO = GameObject.Find("Canvas");
        if (canvasGO == null) { Debug.LogError("Canvas를 찾을 수 없습니다. MainMenu 씬을 열고 실행하세요."); return; }

        var mainMenuUI = canvasGO.GetComponent<MainMenuUI>();
        if (mainMenuUI == null) { Debug.LogError("MainMenuUI가 Canvas에 없습니다."); return; }

        if (canvasGO.transform.Find("MonsterCollectionPanel") != null)
        {
            Debug.LogWarning("MonsterCollectionPanel이 이미 존재합니다. 삭제 후 다시 실행하세요.");
            return;
        }

        // ── 1. MonsterCollectionPanel 생성 ─────────────────────────────────
        var panel = CreateMonsterCollectionPanel(canvasGO);

        // ── 2. MonsterCollectionButton 생성 ────────────────────────────────
        var btn = CreateMonsterButton(canvasGO.transform);

        // ── 3. 버튼 onClick → OnMonsterCollectionClick 연결 ────────────────
        UnityEventTools.AddPersistentListener(btn.onClick, mainMenuUI.OnMonsterCollectionClick);

        // ── 4. MainMenuUI.monsterCollectionPanel 필드 연결 ──────────────────
        var so = new SerializedObject(mainMenuUI);
        var prop = so.FindProperty("monsterCollectionPanel");
        if (prop != null) prop.objectReferenceValue = panel;
        so.ApplyModifiedProperties();

        EditorSceneManager.MarkSceneDirty(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene());

        Debug.Log("✅ MonsterCollectionPanel + Button 생성 완료! 저장 후 Play 모드에서 확인하세요.");
    }

    // ─────────────────────────────────────────────────────────────────────
    // MonsterCollectionPanel 전체 구조 생성
    // ─────────────────────────────────────────────────────────────────────
    static GameObject CreateMonsterCollectionPanel(GameObject canvasGO)
    {
        // ── 최상위 패널 (전체화면 반투명 배경) ──────────────────────────────
        var panelGO = new GameObject("MonsterCollectionPanel");
        panelGO.transform.SetParent(canvasGO.transform, false);
        var panelRT = panelGO.AddComponent<RectTransform>();
        StretchFull(panelRT);
        var panelImg = panelGO.AddComponent<Image>();
        panelImg.color = new Color(0f, 0f, 0f, 0.6f);
        panelGO.SetActive(false);

        // ── InnerPanel (중앙 창) ──────────────────────────────────────────
        var inner = MakeChild(panelGO.transform, "InnerPanel");
        var innerRT = inner.GetComponent<RectTransform>();
        innerRT.anchorMin = new Vector2(0.5f, 0.5f);
        innerRT.anchorMax = new Vector2(0.5f, 0.5f);
        innerRT.pivot     = new Vector2(0.5f, 0.5f);
        innerRT.sizeDelta = new Vector2(960f, 680f);
        innerRT.anchoredPosition = Vector2.zero;
        inner.GetComponent<Image>().color = new Color(0.12f, 0.12f, 0.16f);

        // ── 헤더 (타이틀 + 닫기) ─────────────────────────────────────────
        MakeTitleBar(inner.transform);

        // ── 왼쪽: ScrollView + 32개 셀 ────────────────────────────────────
        var content = MakeScrollView(inner.transform);

        // ── 오른쪽: 상세 정보 패널 ────────────────────────────────────────
        var detailSection = MakeDetailSection(inner.transform);

        // ── MonsterCollectionPanelUI 연결 ──────────────────────────────────
        var panelUI = panelGO.AddComponent<MonsterCollectionPanelUI>();
        var pso = new SerializedObject(panelUI);
        pso.FindProperty("listParent").objectReferenceValue = content;
        pso.FindProperty("detailSection").objectReferenceValue = detailSection;
        // 상세 텍스트 필드 연결
        var detailTF = detailSection.transform;
        pso.FindProperty("detailIconImage").objectReferenceValue =
            detailTF.Find("IconArea/IconImage")?.GetComponent<Image>();
        pso.FindProperty("detailNameText").objectReferenceValue =
            detailTF.Find("NameText")?.GetComponent<TextMeshProUGUI>();
        pso.FindProperty("detailStageText").objectReferenceValue =
            detailTF.Find("StageText")?.GetComponent<TextMeshProUGUI>();
        pso.FindProperty("detailDescText").objectReferenceValue =
            detailTF.Find("DescText")?.GetComponent<TextMeshProUGUI>();
        pso.FindProperty("detailKillCountText").objectReferenceValue =
            detailTF.Find("KillCountText")?.GetComponent<TextMeshProUGUI>();
        pso.FindProperty("detailDropItemText").objectReferenceValue =
            detailTF.Find("DropItemText")?.GetComponent<TextMeshProUGUI>();
        // 닫기 버튼 onClick 연결
        var closeBtnTF = inner.transform.Find("TitleBar/CloseButton");
        if (closeBtnTF != null)
            UnityEventTools.AddPersistentListener(
                closeBtnTF.GetComponent<Button>().onClick, panelUI.OnCloseClick);
        pso.ApplyModifiedProperties();

        return panelGO;
    }

    // ── 타이틀 바 ──────────────────────────────────────────────────────────
    static void MakeTitleBar(Transform parent)
    {
        var bar = new GameObject("TitleBar", typeof(RectTransform));
        bar.transform.SetParent(parent, false);
        var rt = bar.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(1f, 1f);
        rt.pivot     = new Vector2(0.5f, 1f);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = new Vector2(0f, 55f);

        // 타이틀 텍스트
        var title = new GameObject("TitleText", typeof(RectTransform));
        title.transform.SetParent(bar.transform, false);
        var titleRT = title.GetComponent<RectTransform>();
        titleRT.anchorMin = new Vector2(0f, 0f); titleRT.anchorMax = new Vector2(1f, 1f);
        titleRT.offsetMin = new Vector2(16f, 0f); titleRT.offsetMax = new Vector2(-60f, 0f);
        var titleTMP = title.AddComponent<TextMeshProUGUI>();
        titleTMP.text = "몬스터 도감"; titleTMP.fontSize = 22f;
        titleTMP.fontStyle = FontStyles.Bold; titleTMP.color = Color.white;
        titleTMP.alignment = TextAlignmentOptions.MidlineLeft;

        // 닫기 버튼
        var closeBtnGO = new GameObject("CloseButton", typeof(RectTransform));
        closeBtnGO.transform.SetParent(bar.transform, false);
        var closeRT = closeBtnGO.GetComponent<RectTransform>();
        closeRT.anchorMin = new Vector2(1f, 0.5f); closeRT.anchorMax = new Vector2(1f, 0.5f);
        closeRT.pivot = new Vector2(1f, 0.5f);
        closeRT.anchoredPosition = new Vector2(-10f, 0f); closeRT.sizeDelta = new Vector2(44f, 36f);
        closeBtnGO.AddComponent<Image>().color = new Color(0.7f, 0.2f, 0.2f);
        var closeBtn = closeBtnGO.AddComponent<Button>();
        SetButtonTransition(closeBtn, new Color(0.9f, 0.3f, 0.3f));
        var closeTxtGO = new GameObject("Text", typeof(RectTransform));
        closeTxtGO.transform.SetParent(closeBtnGO.transform, false);
        StretchFull(closeTxtGO.GetComponent<RectTransform>());
        var closeTMP = closeTxtGO.AddComponent<TextMeshProUGUI>();
        closeTMP.text = "✕"; closeTMP.fontSize = 18f;
        closeTMP.color = Color.white; closeTMP.alignment = TextAlignmentOptions.Center;
    }

    // ── ScrollView + 32개 셀 ──────────────────────────────────────────────
    static Transform MakeScrollView(Transform parent)
    {
        // ScrollView 영역 (왼쪽 600px, 타이틀 아래)
        var svGO = new GameObject("ScrollView", typeof(RectTransform));
        svGO.transform.SetParent(parent, false);
        var svRT = svGO.GetComponent<RectTransform>();
        svRT.anchorMin = new Vector2(0f, 0f); svRT.anchorMax = new Vector2(0.62f, 1f);
        svRT.offsetMin = new Vector2(10f, 10f); svRT.offsetMax = new Vector2(-5f, -60f);

        var scrollRect = svGO.AddComponent<ScrollRect>();
        scrollRect.horizontal = false; scrollRect.vertical = true;

        // Viewport
        var vpGO = new GameObject("Viewport", typeof(RectTransform));
        vpGO.transform.SetParent(svGO.transform, false);
        StretchFull(vpGO.GetComponent<RectTransform>());
        vpGO.AddComponent<Image>().color = new Color(0, 0, 0, 0.01f);
        var mask = vpGO.AddComponent<Mask>();
        mask.showMaskGraphic = false;
        scrollRect.viewport = vpGO.GetComponent<RectTransform>();

        // Content (Grid)
        var contentGO = new GameObject("Content", typeof(RectTransform));
        contentGO.transform.SetParent(vpGO.transform, false);
        var contentRT = contentGO.GetComponent<RectTransform>();
        contentRT.anchorMin = new Vector2(0f, 1f); contentRT.anchorMax = new Vector2(1f, 1f);
        contentRT.pivot = new Vector2(0.5f, 1f); contentRT.anchoredPosition = Vector2.zero;
        contentRT.sizeDelta = Vector2.zero;
        var glg = contentGO.AddComponent<GridLayoutGroup>();
        glg.cellSize        = new Vector2(128f, 150f);
        glg.spacing         = new Vector2(8f, 8f);
        glg.padding         = new RectOffset(12, 12, 12, 12);
        glg.constraint      = GridLayoutGroup.Constraint.FixedColumnCount;
        glg.constraintCount = 4;
        glg.startCorner     = GridLayoutGroup.Corner.UpperLeft;
        glg.childAlignment  = TextAnchor.UpperLeft;
        var csf = contentGO.AddComponent<ContentSizeFitter>();
        csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        scrollRect.content = contentRT;

        // 32개 셀 생성
        string[] zoneNames = { "숲","숲","숲","숲","숲","숲","숲","숲",
                                "동굴","동굴","동굴","동굴","동굴","동굴","동굴","동굴",
                                "사막","사막","사막","사막","사막","사막","사막","사막",
                                "설원","설원","설원","설원","설원","설원","설원","설원" };
        Color[] zoneColors = {
            new Color(0.28f,0.48f,0.28f), new Color(0.38f,0.30f,0.22f),
            new Color(0.55f,0.45f,0.18f), new Color(0.24f,0.34f,0.56f)
        };

        for (int i = 0; i < 32; i++)
        {
            int zoneIdx = i / 8;
            var cell = new GameObject($"MonsterCell_{i}", typeof(RectTransform));
            cell.transform.SetParent(contentGO.transform, false);
            var cellImg = cell.AddComponent<Image>();
            cellImg.color = zoneColors[zoneIdx];
            cell.AddComponent<Button>();

            // IconArea > IconImage
            var iconArea = new GameObject("IconArea", typeof(RectTransform));
            iconArea.transform.SetParent(cell.transform, false);
            var iconAreaRT = iconArea.GetComponent<RectTransform>();
            iconAreaRT.anchorMin = new Vector2(0.1f, 0.28f); iconAreaRT.anchorMax = new Vector2(0.9f, 0.82f);
            iconAreaRT.offsetMin = Vector2.zero; iconAreaRT.offsetMax = Vector2.zero;
            iconArea.AddComponent<Image>().color = new Color(0.2f, 0.2f, 0.25f);

            var iconImg = new GameObject("IconImage", typeof(RectTransform));
            iconImg.transform.SetParent(iconArea.transform, false);
            StretchFull(iconImg.GetComponent<RectTransform>());
            iconImg.AddComponent<Image>().color = new Color(0.35f, 0.35f, 0.4f);

            // NameText
            var nameTxtGO = new GameObject("NameText", typeof(RectTransform));
            nameTxtGO.transform.SetParent(cell.transform, false);
            var nameRT = nameTxtGO.GetComponent<RectTransform>();
            nameRT.anchorMin = new Vector2(0f, 0.82f); nameRT.anchorMax = new Vector2(1f, 1f);
            nameRT.offsetMin = new Vector2(4f, 0f); nameRT.offsetMax = new Vector2(-4f, 0f);
            var nameTMP = nameTxtGO.AddComponent<TextMeshProUGUI>();
            nameTMP.text = "?"; nameTMP.fontSize = 10f;
            nameTMP.color = Color.white; nameTMP.alignment = TextAlignmentOptions.Center;
            nameTMP.fontStyle = FontStyles.Bold;
            nameTMP.textWrappingMode = TMPro.TextWrappingModes.Normal;

            // ZoneText
            var zoneTxtGO = new GameObject("ZoneText", typeof(RectTransform));
            zoneTxtGO.transform.SetParent(cell.transform, false);
            var zoneRT = zoneTxtGO.GetComponent<RectTransform>();
            zoneRT.anchorMin = new Vector2(0f, 0f); zoneRT.anchorMax = new Vector2(1f, 0.28f);
            zoneRT.offsetMin = new Vector2(4f, 2f); zoneRT.offsetMax = new Vector2(-4f, -2f);
            var zoneTMP = zoneTxtGO.AddComponent<TextMeshProUGUI>();
            zoneTMP.text = zoneNames[i]; zoneTMP.fontSize = 9f;
            zoneTMP.color = new Color(0.7f, 0.85f, 1f);
            zoneTMP.alignment = TextAlignmentOptions.Center;
        }

        return contentGO.transform;
    }

    // ── 상세 정보 패널 ─────────────────────────────────────────────────────
    static GameObject MakeDetailSection(Transform parent)
    {
        var sec = new GameObject("DetailSection", typeof(RectTransform));
        sec.transform.SetParent(parent, false);
        var secRT = sec.GetComponent<RectTransform>();
        secRT.anchorMin = new Vector2(0.62f, 0f); secRT.anchorMax = new Vector2(1f, 1f);
        secRT.offsetMin = new Vector2(5f, 10f); secRT.offsetMax = new Vector2(-10f, -60f);
        sec.AddComponent<Image>().color = new Color(0.18f, 0.18f, 0.22f);

        float y = -20f;

        // 아이콘
        var iconArea = new GameObject("IconArea", typeof(RectTransform));
        iconArea.transform.SetParent(sec.transform, false);
        var iaRT = iconArea.GetComponent<RectTransform>();
        iaRT.anchorMin = new Vector2(0.2f, 0.62f); iaRT.anchorMax = new Vector2(0.8f, 0.92f);
        iaRT.offsetMin = Vector2.zero; iaRT.offsetMax = Vector2.zero;
        iconArea.AddComponent<Image>().color = new Color(0.25f, 0.25f, 0.3f);

        var iconImg = new GameObject("IconImage", typeof(RectTransform));
        iconImg.transform.SetParent(iconArea.transform, false);
        StretchFull(iconImg.GetComponent<RectTransform>());
        iconImg.AddComponent<Image>().color = new Color(0.35f, 0.35f, 0.4f);

        // 이름
        MakeDetailText(sec.transform, "NameText",    new Vector2(0.5f, 0.58f), new Vector2(0.5f, 0.62f), 16f, FontStyles.Bold, "몬스터 이름");
        MakeDetailText(sec.transform, "StageText",   new Vector2(0.5f, 0.50f), new Vector2(0.5f, 0.57f), 12f, FontStyles.Normal, "등장 구역: ?");
        MakeDetailText(sec.transform, "DescText",    new Vector2(0.5f, 0.28f), new Vector2(0.5f, 0.49f), 11f, FontStyles.Normal, "몬스터 설명");
        MakeDetailText(sec.transform, "KillCountText",  new Vector2(0.5f, 0.16f), new Vector2(0.5f, 0.27f), 12f, FontStyles.Normal, "처치 횟수: 0");
        MakeDetailText(sec.transform, "DropItemText",   new Vector2(0.5f, 0.05f), new Vector2(0.5f, 0.15f), 12f, FontStyles.Normal, "드랍: 경험치 젬");

        return sec;
    }

    static void MakeDetailText(Transform parent, string name,
        Vector2 anchorMin, Vector2 anchorMax, float fontSize,
        FontStyles style, string placeholder)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin; rt.anchorMax = anchorMax;
        rt.offsetMin = new Vector2(12f, 0f); rt.offsetMax = new Vector2(-12f, 0f);
        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = placeholder; tmp.fontSize = fontSize;
        tmp.color = Color.white; tmp.alignment = TextAlignmentOptions.Center;
        tmp.fontStyle = style;
        tmp.textWrappingMode = TMPro.TextWrappingModes.Normal;
    }

    // ── MonsterCollectionButton ────────────────────────────────────────────
    static Button CreateMonsterButton(Transform canvasTransform)
    {
        // 기존 버튼들 참조용 (StartButton 크기를 기준으로)
        var btnGO = new GameObject("MonsterCollectionButton", typeof(RectTransform));
        btnGO.transform.SetParent(canvasTransform, false);
        var rt = btnGO.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot     = new Vector2(0.5f, 0.5f);
        rt.sizeDelta        = new Vector2(220f, 50f);
        rt.anchoredPosition = new Vector2(0f, -300f);

        var img = btnGO.AddComponent<Image>();
        img.color = new Color(0.3f, 0.65f, 0.45f);
        var btn = btnGO.AddComponent<Button>();
        SetButtonTransition(btn, new Color(0.4f, 0.8f, 0.55f));

        var txtGO = new GameObject("Text", typeof(RectTransform));
        txtGO.transform.SetParent(btnGO.transform, false);
        StretchFull(txtGO.GetComponent<RectTransform>());
        var tmp = txtGO.AddComponent<TextMeshProUGUI>();
        tmp.text = "몬스터 도감"; tmp.fontSize = 18f;
        tmp.color = Color.white; tmp.alignment = TextAlignmentOptions.Center;
        tmp.fontStyle = FontStyles.Bold;

        return btn;
    }

    // ── 헬퍼 ──────────────────────────────────────────────────────────────
    static GameObject MakeChild(Transform parent, string name)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        go.AddComponent<Image>();
        return go;
    }

    static void StretchFull(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
    }

    static void SetButtonTransition(Button btn, Color highlighted)
    {
        var c = btn.colors;
        c.highlightedColor = highlighted;
        c.pressedColor     = new Color(highlighted.r * 0.8f, highlighted.g * 0.8f, highlighted.b * 0.8f);
        btn.colors = c;
    }
}
