using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.Events;
using TMPro;

// MainMenu 씬을 열고 실행: Tools/UI Setup/Rebuild Stage & Guide Panels
public static class StageAndGuidePanelFix
{
    [MenuItem("Tools/UI Setup/Rebuild Stage & Guide Panels")]
    public static void Run()
    {
        var canvas = GameObject.Find("Canvas");
        if (canvas == null) { Debug.LogError("Canvas 없음. MainMenu 씬을 열고 실행하세요."); return; }

        var mmUI = canvas.GetComponent<MainMenuUI>();

        RebuildStageSelectPanel(canvas, mmUI);
        RebuildGameGuidePanel(canvas, mmUI);

        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene());

        Debug.Log("[StageAndGuidePanelFix] StageSelectPanel + GameGuidePanel 재생성 완료!");
    }

    // ════════════════════════════════════════════════════════════════════════
    // StageSelectPanel
    // ════════════════════════════════════════════════════════════════════════

    static void RebuildStageSelectPanel(GameObject canvas, MainMenuUI mmUI)
    {
        // 기존 삭제
        var old = canvas.transform.Find("StageSelectPanel");
        if (old != null) Object.DestroyImmediate(old.gameObject);

        // ── 전체 오버레이 ────────────────────────────────────────────────────
        var root = NewGO("StageSelectPanel", canvas.transform);
        Stretch(root.AddComponent<RectTransform>());
        root.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.88f);
        var panelUI = root.AddComponent<StageSelectPanelUI>();
        root.SetActive(false);

        // ── 가운데 패널 ──────────────────────────────────────────────────────
        var inner = NewGO("InnerPanel", root.transform);
        var innerRT = inner.AddComponent<RectTransform>();
        Center(innerRT, new Vector2(740f, 580f));
        inner.AddComponent<Image>().color = new Color(0.10f, 0.10f, 0.14f, 1f);

        // 제목
        MakeTMP("TitleText", inner.transform,
            new Vector2(0f, 1f), new Vector2(1f, 1f),
            new Vector2(0f, -28f), new Vector2(-24f, 46f),
            "스테이지 선택", 26f, Color.white, TextAlignmentOptions.Center, true);

        // ── 스테이지 카드 그리드 (2×2) ──────────────────────────────────────
        var grid = NewGO("StageGrid", inner.transform);
        var gridRT = grid.AddComponent<RectTransform>();
        gridRT.anchorMin = new Vector2(0f, 0f);
        gridRT.anchorMax = new Vector2(1f, 1f);
        gridRT.offsetMin = new Vector2(16f, 56f);
        gridRT.offsetMax = new Vector2(-16f, -60f);

        var glg = grid.AddComponent<GridLayoutGroup>();
        glg.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        glg.constraintCount = 2;
        glg.cellSize = new Vector2(336f, 210f);
        glg.spacing = new Vector2(12f, 12f);
        glg.padding = new RectOffset(0, 0, 0, 0);
        glg.childAlignment = TextAnchor.MiddleCenter;

        // 기획서 스테이지 데이터
        string[] names    = { "숲", "동굴", "사막", "설원" };
        string[] subtitles = { "Stage 1", "Stage 2", "Stage 3", "Stage 4" };
        string[] descs =
        {
            "자연 속 숲에서\n고블린과 오크의 물결을 헤쳐나가라!",
            "어두운 동굴 속\n박쥐와 광부들의 공격을 막아내라!",
            "뜨거운 사막에서\n검투사와 미라의 난공을 돌파하라!",
            "얼어붙은 설원에서\n야만전사와 골렘의 포위를 뚫어라!"
        };
        Color[] bgColors =
        {
            new Color(0.10f, 0.36f, 0.13f, 1f),
            new Color(0.10f, 0.10f, 0.20f, 1f),
            new Color(0.42f, 0.26f, 0.05f, 1f),
            new Color(0.12f, 0.25f, 0.46f, 1f),
        };
        Color[] nameColors =
        {
            new Color(0.65f, 1.00f, 0.65f),
            new Color(0.65f, 0.75f, 1.00f),
            new Color(1.00f, 0.85f, 0.50f),
            new Color(0.70f, 0.90f, 1.00f),
        };
        bool[] locked = { false, true, true, true };

        var slots = new StageSelectPanelUI.StageSlot[4];

        for (int i = 0; i < 4; i++)
        {
            // 카드 배경
            var card = NewGO($"Stage_{i}_{names[i]}", grid.transform);
            var cardImg = card.AddComponent<Image>();
            cardImg.color = locked[i] ? new Color(0.12f, 0.12f, 0.16f, 1f) : bgColors[i];
            slots[i].bgImage = cardImg;

            // ── 아이콘 영역 (상단 40%) ───────────────────────────────────────
            var iconGO = NewGO("IconImage", card.transform);
            var iconRT = iconGO.AddComponent<RectTransform>();
            iconRT.anchorMin = new Vector2(0.15f, 0.55f);
            iconRT.anchorMax = new Vector2(0.85f, 0.97f);
            iconRT.offsetMin = Vector2.zero;
            iconRT.offsetMax = Vector2.zero;
            var iconImg = iconGO.AddComponent<Image>();
            iconImg.color = locked[i]
                ? new Color(0.20f, 0.20f, 0.22f, 0.6f)
                : new Color(1f, 1f, 1f, 0.15f);
            slots[i].iconImage = iconImg;

            // ── 스테이지 이름 ────────────────────────────────────────────────
            var nameTMP = MakeTMP("NameText", card.transform,
                new Vector2(0f, 0.38f), new Vector2(1f, 0.55f),
                Vector2.zero, Vector2.zero,
                names[i], 22f,
                locked[i] ? new Color(0.35f, 0.35f, 0.38f) : nameColors[i],
                TextAlignmentOptions.Center, true);
            slots[i].nameText = nameTMP;

            // ── Stage N 라벨 ─────────────────────────────────────────────────
            var subTMP = MakeTMP("SubtitleText", card.transform,
                new Vector2(0f, 0.28f), new Vector2(1f, 0.38f),
                Vector2.zero, Vector2.zero,
                subtitles[i], 12f,
                locked[i] ? new Color(0.28f, 0.28f, 0.30f) : new Color(0.75f, 0.85f, 0.75f),
                TextAlignmentOptions.Center, false);
            slots[i].subtitleText = subTMP;

            // ── 설명 ─────────────────────────────────────────────────────────
            var descTMP = MakeTMP("DescriptionText", card.transform,
                new Vector2(0.05f, 0.12f), new Vector2(0.95f, 0.28f),
                Vector2.zero, Vector2.zero,
                locked[i] ? "준비 중..." : descs[i], 11f,
                locked[i] ? new Color(0.28f, 0.28f, 0.30f) : new Color(0.90f, 0.95f, 0.90f),
                TextAlignmentOptions.Center, false);
            slots[i].descriptionText = descTMP;

            if (!locked[i])
            {
                // ── 시작 버튼 ─────────────────────────────────────────────────
                var btnGO = NewGO("StartButton", card.transform);
                var btnRT = btnGO.AddComponent<RectTransform>();
                btnRT.anchorMin = new Vector2(0.12f, 0.02f);
                btnRT.anchorMax = new Vector2(0.88f, 0.12f);
                btnRT.offsetMin = Vector2.zero;
                btnRT.offsetMax = Vector2.zero;
                var btnImg = btnGO.AddComponent<Image>();
                btnImg.color = new Color(0.18f, 0.72f, 0.28f);
                var btn = btnGO.AddComponent<Button>();
                var bc = btn.colors;
                bc.highlightedColor = new Color(0.25f, 0.90f, 0.38f);
                bc.pressedColor     = new Color(0.12f, 0.52f, 0.20f);
                btn.colors = bc;
                MakeTMP("Text", btnGO.transform,
                    Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero,
                    "시작하기", 14f, Color.white, TextAlignmentOptions.Center, true);
                slots[i].startButton = btn;
            }
            else
            {
                // ── 잠금 오버레이 ─────────────────────────────────────────────
                var lockGO = NewGO("LockedOverlay", card.transform);
                var lockRT = lockGO.AddComponent<RectTransform>();
                Stretch(lockRT);
                lockGO.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.62f);
                MakeTMP("LockText", lockGO.transform,
                    Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero,
                    "LOCK\n준비 중", 16f, new Color(0.42f, 0.42f, 0.46f),
                    TextAlignmentOptions.Center, false);
                slots[i].lockedOverlay = lockGO;
            }
        }

        // ── 닫기 버튼 ────────────────────────────────────────────────────────
        var closeBtn = MakeCloseButton(inner.transform);
        UnityEventTools.AddPersistentListener(closeBtn.onClick, panelUI.OnCloseClick);

        // ── StageSelectPanelUI 필드 연결 ─────────────────────────────────────
        var so = new SerializedObject(panelUI);
        var slotsProp = so.FindProperty("slots");
        if (slotsProp != null && slotsProp.isArray)
        {
            slotsProp.arraySize = 4;
            for (int i = 0; i < 4; i++)
            {
                var elem = slotsProp.GetArrayElementAtIndex(i);
                SetRef(elem, "bgImage",          slots[i].bgImage);
                SetRef(elem, "iconImage",         slots[i].iconImage);
                SetRef(elem, "nameText",          slots[i].nameText);
                SetRef(elem, "subtitleText",      slots[i].subtitleText);
                SetRef(elem, "descriptionText",   slots[i].descriptionText);
                SetRef(elem, "startButton",       slots[i].startButton);
                SetRef(elem, "lockedOverlay",     slots[i].lockedOverlay);
            }
        }
        so.ApplyModifiedProperties();

        // ── MainMenuUI 연결 ──────────────────────────────────────────────────
        if (mmUI != null)
        {
            var mso = new SerializedObject(mmUI);
            var p = mso.FindProperty("stageSelectPanel");
            if (p != null) { p.objectReferenceValue = root; mso.ApplyModifiedProperties(); }
        }

        Debug.Log("[Fix] StageSelectPanel 생성 완료.");
    }

    // ════════════════════════════════════════════════════════════════════════
    // GameGuidePanel
    // ════════════════════════════════════════════════════════════════════════

    static void RebuildGameGuidePanel(GameObject canvas, MainMenuUI mmUI)
    {
        // 기존 삭제
        var old = canvas.transform.Find("GameGuidePanel");
        if (old != null) Object.DestroyImmediate(old.gameObject);

        // ── 전체 오버레이 ────────────────────────────────────────────────────
        var root = NewGO("GameGuidePanel", canvas.transform);
        Stretch(root.AddComponent<RectTransform>());
        root.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.88f);
        var guideUI = root.AddComponent<GameGuidePanelUI>();
        root.SetActive(false);

        // ── 가운데 패널 ──────────────────────────────────────────────────────
        var inner = NewGO("InnerPanel", root.transform);
        var innerRT = inner.AddComponent<RectTransform>();
        Center(innerRT, new Vector2(620f, 700f));
        inner.AddComponent<Image>().color = new Color(0.10f, 0.10f, 0.14f, 1f);

        MakeTMP("TitleText", inner.transform,
            new Vector2(0f, 1f), new Vector2(1f, 1f),
            new Vector2(0f, -28f), new Vector2(-24f, 46f),
            "게임 설명", 26f, Color.white, TextAlignmentOptions.Center, true);

        // ── 스크롤뷰 ─────────────────────────────────────────────────────────
        var sv = NewGO("ScrollView", inner.transform);
        var svRT = sv.AddComponent<RectTransform>();
        svRT.anchorMin = new Vector2(0f, 0f);
        svRT.anchorMax = new Vector2(1f, 1f);
        svRT.offsetMin = new Vector2(16f, 56f);
        svRT.offsetMax = new Vector2(-16f, -60f);
        sv.AddComponent<Image>().color = Color.clear;
        var sr = sv.AddComponent<ScrollRect>();
        sr.horizontal = false;

        var vp = NewGO("Viewport", sv.transform);
        var vpRT = vp.AddComponent<RectTransform>();
        Stretch(vpRT);
        vp.AddComponent<Image>().color = Color.clear;
        vp.AddComponent<Mask>().showMaskGraphic = false;
        sr.viewport = vpRT;

        var content = NewGO("Content", vp.transform);
        var cRT = content.AddComponent<RectTransform>();
        cRT.anchorMin = new Vector2(0f, 1f);
        cRT.anchorMax = new Vector2(1f, 1f);
        cRT.pivot = new Vector2(0.5f, 1f);
        cRT.anchoredPosition = Vector2.zero;
        cRT.sizeDelta = Vector2.zero;
        var vlg = content.AddComponent<VerticalLayoutGroup>();
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;
        vlg.padding = new RectOffset(10, 10, 8, 8);
        var csf = content.AddComponent<ContentSizeFitter>();
        csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        sr.content = cRT;

        // ── 가이드 텍스트 ─────────────────────────────────────────────────────
        var textGO = NewGO("GuideText", content.transform);
        var tRT = textGO.AddComponent<RectTransform>();
        tRT.anchorMin = new Vector2(0f, 1f);
        tRT.anchorMax = new Vector2(1f, 1f);
        tRT.pivot = new Vector2(0.5f, 1f);
        tRT.anchoredPosition = Vector2.zero;
        tRT.sizeDelta = Vector2.zero;
        var tTMP = textGO.AddComponent<TextMeshProUGUI>();
        tTMP.text = "";          // OnEnable에서 GameGuidePanelUI가 채워줌
        tTMP.fontSize = 14f;
        tTMP.color = new Color(0.88f, 0.88f, 0.90f);
        tTMP.alignment = TextAlignmentOptions.TopLeft;
        tTMP.richText = true;
        tTMP.textWrappingMode = TextWrappingModes.Normal;
        var le = textGO.AddComponent<LayoutElement>();
        le.flexibleWidth = 1f;

        // ── 닫기 버튼 ────────────────────────────────────────────────────────
        var closeBtn = MakeCloseButton(inner.transform);
        UnityEventTools.AddPersistentListener(closeBtn.onClick, guideUI.OnCloseClick);

        // ── GameGuidePanelUI.guideText 연결 ──────────────────────────────────
        var so = new SerializedObject(guideUI);
        var gtProp = so.FindProperty("guideText");
        if (gtProp != null) { gtProp.objectReferenceValue = tTMP; so.ApplyModifiedProperties(); }

        // ── MainMenuUI 연결 ──────────────────────────────────────────────────
        if (mmUI != null)
        {
            var mso = new SerializedObject(mmUI);
            var p = mso.FindProperty("gameGuidePanel");
            if (p != null) { p.objectReferenceValue = root; mso.ApplyModifiedProperties(); }
        }

        Debug.Log("[Fix] GameGuidePanel 생성 완료.");
    }

    // ════════════════════════════════════════════════════════════════════════
    // 공용 헬퍼
    // ════════════════════════════════════════════════════════════════════════

    static GameObject NewGO(string name, Transform parent)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        return go;
    }

    static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    static void Center(RectTransform rt, Vector2 size)
    {
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = size;
    }

    static TextMeshProUGUI MakeTMP(string name, Transform parent,
        Vector2 ancMin, Vector2 ancMax, Vector2 pos, Vector2 size,
        string text, float fontSize, Color color,
        TextAlignmentOptions align, bool bold)
    {
        var go = NewGO(name, parent);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = ancMin; rt.anchorMax = ancMax;
        rt.anchoredPosition = pos; rt.sizeDelta = size;
        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = text; tmp.fontSize = fontSize;
        tmp.color = color; tmp.alignment = align;
        if (bold) tmp.fontStyle = FontStyles.Bold;
        return tmp;
    }

    static Button MakeCloseButton(Transform parent)
    {
        var go = NewGO("CloseButton", parent);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(1f, 1f);
        rt.anchoredPosition = new Vector2(-8f, -8f);
        rt.sizeDelta = new Vector2(44f, 44f);
        go.AddComponent<Image>().color = new Color(0.72f, 0.18f, 0.18f, 0.95f);
        var btn = go.AddComponent<Button>();
        MakeTMP("Text", go.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero,
            "X", 22f, Color.white, TextAlignmentOptions.Center, true);
        return btn;
    }

    static void SetRef(SerializedProperty parent, string field, Object value)
    {
        var p = parent.FindPropertyRelative(field);
        if (p != null) p.objectReferenceValue = value;
    }
}
