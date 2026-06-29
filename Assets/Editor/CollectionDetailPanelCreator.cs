using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.Events;
using TMPro;

// Collection 씬에서 실행: Tools/UI Setup/Create Collection Detail Panel
public static class CollectionDetailPanelCreator
{
    [MenuItem("Tools/UI Setup/Create Collection Detail Panel")]
    public static void CreateDetailPanel()
    {
        var canvasGO = GameObject.Find("Canvas");
        if (canvasGO == null) { Debug.LogError("Canvas not found. Collection 씬을 열고 실행하세요."); return; }

        var collectionUI = canvasGO.GetComponent<CollectionUI>();
        if (collectionUI == null) { Debug.LogError("CollectionUI not found on Canvas."); return; }

        if (canvasGO.transform.Find("CollectionDetailPanel") != null)
        {
            Debug.LogWarning("CollectionDetailPanel이 이미 존재합니다. 삭제 후 다시 실행하세요.");
            return;
        }

        // ── 루트 패널 (전체 화면 어두운 오버레이) ─────────────────────────
        var root = new GameObject("CollectionDetailPanel");
        root.transform.SetParent(canvasGO.transform, false);
        var rootRT = root.AddComponent<RectTransform>();
        rootRT.anchorMin = Vector2.zero; rootRT.anchorMax = Vector2.one;
        rootRT.offsetMin = Vector2.zero; rootRT.offsetMax = Vector2.zero;
        root.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.8f);

        // 배경 클릭 시 닫힘용 버튼
        var rootBtn = root.AddComponent<Button>();
        var rootColors = rootBtn.colors;
        rootColors.normalColor = new Color(1,1,1,0); rootColors.highlightedColor = new Color(1,1,1,0);
        rootColors.pressedColor = new Color(1,1,1,0); rootColors.selectedColor = new Color(1,1,1,0);
        rootBtn.colors = rootColors;

        var detailPanelUI = root.AddComponent<CollectionDetailPanelUI>();
        root.SetActive(false);

        // ── InnerPanel (실제 카드, 중앙에 위치) ───────────────────────────
        var inner = new GameObject("InnerPanel");
        inner.transform.SetParent(root.transform, false);
        var innerRT = inner.AddComponent<RectTransform>();
        innerRT.anchorMin = innerRT.anchorMax = new Vector2(0.5f, 0.5f);
        innerRT.pivot = new Vector2(0.5f, 0.5f);
        innerRT.sizeDelta = new Vector2(520f, 600f);
        inner.AddComponent<Image>().color = new Color(0.12f, 0.12f, 0.16f, 1f);

        // ── [해금 뷰] ──────────────────────────────────────────────────────
        var unlockedView = new GameObject("UnlockedView");
        unlockedView.transform.SetParent(inner.transform, false);
        var uvRT = unlockedView.AddComponent<RectTransform>();
        uvRT.anchorMin = Vector2.zero; uvRT.anchorMax = Vector2.one;
        uvRT.offsetMin = Vector2.zero; uvRT.offsetMax = Vector2.zero;

        // 아이콘 (상단 중앙)
        var iconGO = new GameObject("IconImage");
        iconGO.transform.SetParent(unlockedView.transform, false);
        var iconRT = iconGO.AddComponent<RectTransform>();
        iconRT.anchorMin = new Vector2(0.5f, 1f); iconRT.anchorMax = new Vector2(0.5f, 1f);
        iconRT.pivot = new Vector2(0.5f, 1f);
        iconRT.anchoredPosition = new Vector2(0f, -24f);
        iconRT.sizeDelta = new Vector2(140f, 140f);
        var iconImg = iconGO.AddComponent<Image>();
        iconImg.color = new Color(0.5f, 0.5f, 0.5f);

        // 유물 이름
        var nameTMP = MakeTMP("NameText", unlockedView.transform,
            new Vector2(0,1), new Vector2(1,1), new Vector2(0,-178), new Vector2(-24,48),
            "유물 이름", 30, Color.white);

        // 분류 뱃지 (유행음식)
        var tierTMP = MakeTMP("TierText", unlockedView.transform,
            new Vector2(0,1), new Vector2(1,1), new Vector2(0,-228), new Vector2(-24,30),
            "유행음식", 18, new Color(1f,0.75f,0.2f));

        // 구분선
        var divGO = new GameObject("Divider");
        divGO.transform.SetParent(unlockedView.transform, false);
        var divRT = divGO.AddComponent<RectTransform>();
        divRT.anchorMin = new Vector2(0.05f,1f); divRT.anchorMax = new Vector2(0.95f,1f);
        divRT.pivot = new Vector2(0.5f,1f);
        divRT.anchoredPosition = new Vector2(0f,-264f); divRT.sizeDelta = new Vector2(0f,2f);
        divGO.AddComponent<Image>().color = new Color(1f,1f,1f,0.15f);

        // 조합식
        var recipeLabelTMP = MakeTMP("RecipeLabel", unlockedView.transform,
            new Vector2(0,1), new Vector2(1,1), new Vector2(0,-284), new Vector2(-24,22),
            "조합식", 14, new Color(0.6f,0.6f,0.6f));

        var recipeTMP = MakeTMP("RecipeText", unlockedView.transform,
            new Vector2(0,1), new Vector2(1,1), new Vector2(0,-310), new Vector2(-24,30),
            "재료A  +  재료B", 20, new Color(0.85f,0.95f,1f));

        // 공격 유형
        var typeLabelTMP = MakeTMP("TypeLabel", unlockedView.transform,
            new Vector2(0,1), new Vector2(1,1), new Vector2(0,-352), new Vector2(-24,22),
            "공격 유형", 14, new Color(0.6f,0.6f,0.6f));

        var typeTMP = MakeTMP("TypeText", unlockedView.transform,
            new Vector2(0,1), new Vector2(1,1), new Vector2(0,-378), new Vector2(-24,26),
            "튕김형", 18, new Color(0.4f,1f,0.55f));

        // 설명
        var descLabelTMP = MakeTMP("DescLabel", unlockedView.transform,
            new Vector2(0,1), new Vector2(1,1), new Vector2(0,-416), new Vector2(-24,22),
            "설명", 14, new Color(0.6f,0.6f,0.6f));

        var descGO = new GameObject("DescriptionText");
        descGO.transform.SetParent(unlockedView.transform, false);
        var descRT = descGO.AddComponent<RectTransform>();
        descRT.anchorMin = new Vector2(0,1); descRT.anchorMax = new Vector2(1,1);
        descRT.pivot = new Vector2(0.5f,1f);
        descRT.anchoredPosition = new Vector2(0,-442); descRT.sizeDelta = new Vector2(-32,80);
        var descTMP = descGO.AddComponent<TextMeshProUGUI>();
        descTMP.text = "유물 설명"; descTMP.fontSize = 15;
        descTMP.color = new Color(0.88f,0.88f,0.88f);
        descTMP.alignment = TextAlignmentOptions.Center;
        descTMP.textWrappingMode = TMPro.TextWrappingModes.Normal;

        // ── [미해금 뷰] ────────────────────────────────────────────────────
        var lockedView = new GameObject("LockedView");
        lockedView.transform.SetParent(inner.transform, false);
        var lvRT = lockedView.AddComponent<RectTransform>();
        lvRT.anchorMin = Vector2.zero; lvRT.anchorMax = Vector2.one;
        lvRT.offsetMin = Vector2.zero; lvRT.offsetMax = Vector2.zero;

        MakeTMP("LockedIcon", lockedView.transform,
            new Vector2(0.5f,0.5f), new Vector2(0.5f,0.5f), new Vector2(0,60), new Vector2(120,100),
            "?", 80, new Color(0.5f,0.5f,0.5f));

        MakeTMP("LockedText", lockedView.transform,
            new Vector2(0,0.5f), new Vector2(1,0.5f), new Vector2(0,-20), new Vector2(-32,40),
            "아직 해금되지 않은 유물입니다.", 18, new Color(0.65f,0.65f,0.65f));

        // ── 닫기 버튼 (InnerPanel 우측 상단) ──────────────────────────────
        var closeGO = new GameObject("CloseButton");
        closeGO.transform.SetParent(inner.transform, false);
        var cRT = closeGO.AddComponent<RectTransform>();
        cRT.anchorMin = new Vector2(1f,1f); cRT.anchorMax = new Vector2(1f,1f);
        cRT.pivot = new Vector2(1f,1f);
        cRT.anchoredPosition = new Vector2(-8f,-8f); cRT.sizeDelta = new Vector2(44f,44f);
        closeGO.AddComponent<Image>().color = new Color(0.7f,0.2f,0.2f,0.9f);
        var closeBtn = closeGO.AddComponent<Button>();
        UnityEventTools.AddPersistentListener(closeBtn.onClick, detailPanelUI.OnCloseClick);

        var clTMP = MakeTMP("Text", closeGO.transform,
            Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero,
            "✕", 22, Color.white);

        // 배경 클릭도 닫기로 연결
        UnityEventTools.AddPersistentListener(rootBtn.onClick, detailPanelUI.OnCloseClick);

        // ── CollectionDetailPanelUI 필드 연결 ─────────────────────────────
        var so = new SerializedObject(detailPanelUI);
        so.FindProperty("unlockedView").objectReferenceValue     = unlockedView;
        so.FindProperty("lockedView").objectReferenceValue       = lockedView;
        so.FindProperty("iconImage").objectReferenceValue        = iconImg;
        so.FindProperty("nameText").objectReferenceValue         = nameTMP;
        so.FindProperty("tierText").objectReferenceValue         = tierTMP;
        so.FindProperty("recipeText").objectReferenceValue       = recipeTMP;
        so.FindProperty("typeText").objectReferenceValue         = typeTMP;
        so.FindProperty("descriptionText").objectReferenceValue  = descTMP;
        so.ApplyModifiedProperties();

        // ── CollectionUI.detailPanel 연결 ─────────────────────────────────
        var cso = new SerializedObject(collectionUI);
        cso.FindProperty("detailPanel").objectReferenceValue = detailPanelUI;
        cso.ApplyModifiedProperties();

        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene());

        Debug.Log("CollectionDetailPanel 생성 완료! Canvas > CollectionDetailPanel 확인하세요.");
        Selection.activeGameObject = root;
    }

    private static TextMeshProUGUI MakeTMP(string name, Transform parent,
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
