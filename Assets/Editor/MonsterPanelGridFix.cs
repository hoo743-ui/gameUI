using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using TMPro;

// MainMenu 씬에서 실행: Tools/UI Setup/Fix Monster Panel Grid
// PDF 디자인 기준:
//   - ZoneTabBar 제거 (PDF에 탭 없음)
//   - 5열 GridLayoutGroup으로 전환
//   - 카드형 MonsterItem 프리팹으로 교체
//   - InnerPanel 크기 확대
public static class MonsterPanelGridFix
{
    [MenuItem("Tools/UI Setup/Fix Monster Panel Grid")]
    public static void Run()
    {
        var canvasGO = GameObject.Find("Canvas");
        if (canvasGO == null) { Debug.LogError("Canvas를 찾을 수 없습니다."); return; }

        var panelTF = canvasGO.transform.Find("MonsterCollectionPanel");
        if (panelTF == null)
        {
            Debug.LogError("MonsterCollectionPanel 없음. 먼저 MainMenuExtender를 실행하세요.");
            return;
        }

        var inner = panelTF.Find("InnerPanel");
        if (inner == null) { Debug.LogError("InnerPanel을 찾을 수 없습니다."); return; }

        // ── 1. InnerPanel 크기 확대 (PDF: 화면 대부분 차지) ──────────────────
        var innerRT = inner.GetComponent<RectTransform>();
        innerRT.sizeDelta = new Vector2(960f, 680f);

        // ── 2. ZoneTabBar 제거 ────────────────────────────────────────────────
        var zoneTabBar = inner.Find("ZoneTabBar");
        if (zoneTabBar != null)
        {
            Object.DestroyImmediate(zoneTabBar.gameObject);
            Debug.Log("  ✓ ZoneTabBar 제거");
        }

        // ── 3. 부제목 텍스트 추가 ────────────────────────────────────────────
        AddOrUpdateSubtitle(inner);

        // ── 4. ScrollView 위치 조정 (탭 바 사라졌으므로 넓게) ────────────────
        var svTF = inner.Find("ScrollView");
        if (svTF != null)
        {
            var svRT = svTF.GetComponent<RectTransform>();
            // 상단 60px(타이틀+부제목) 아래부터, 하단 10px 여백
            svRT.offsetMin = new Vector2(10f, 10f);
            svRT.offsetMax = new Vector2(-10f, -65f);
            Debug.Log("  ✓ ScrollView 위치 조정");

            // ── 5. Content: VerticalLayoutGroup → GridLayoutGroup 5열 ────────
            var viewportTF = svTF.Find("Viewport");
            var contentTF  = viewportTF?.Find("Content");
            if (contentTF != null)
            {
                // 기존 레이아웃 제거
                var vlg = contentTF.GetComponent<VerticalLayoutGroup>();
                var lce = contentTF.GetComponent<LayoutElement>();
                if (vlg != null) Object.DestroyImmediate(vlg);
                if (lce != null) Object.DestroyImmediate(lce);

                // GridLayoutGroup 추가
                var glg = contentTF.GetComponent<GridLayoutGroup>()
                       ?? contentTF.gameObject.AddComponent<GridLayoutGroup>();
                glg.cellSize         = new Vector2(168f, 195f);
                glg.spacing          = new Vector2(10f, 10f);
                glg.padding          = new RectOffset(16, 16, 16, 16);
                glg.constraint       = GridLayoutGroup.Constraint.FixedColumnCount;
                glg.constraintCount  = 5;
                glg.startAxis        = GridLayoutGroup.Axis.Horizontal;
                glg.startCorner      = GridLayoutGroup.Corner.UpperLeft;
                glg.childAlignment   = TextAnchor.UpperLeft;

                // ContentSizeFitter: 세로만 자동 확장
                var csf = contentTF.GetComponent<ContentSizeFitter>()
                       ?? contentTF.gameObject.AddComponent<ContentSizeFitter>();
                csf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
                csf.verticalFit   = ContentSizeFitter.FitMode.PreferredSize;

                Debug.Log("  ✓ GridLayoutGroup 5열 설정");
            }
        }

        // ── 6. MonsterItem 프리팹 → 카드형으로 재생성 ─────────────────────────
        var newPrefab = RebuildMonsterItemPrefab();

        // ── 7. MonsterCollectionPanelUI의 monsterItemPrefab 갱신 ──────────────
        var panelUI = panelTF.GetComponent<MonsterCollectionPanelUI>();
        if (panelUI != null && newPrefab != null)
        {
            var pso = new SerializedObject(panelUI);
            var prop = pso.FindProperty("monsterItemPrefab");
            if (prop != null) prop.objectReferenceValue = newPrefab;
            pso.ApplyModifiedProperties();
            Debug.Log("  ✓ monsterItemPrefab 갱신");
        }

        EditorSceneManager.MarkSceneDirty(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene());

        Debug.Log("몬스터 패널 그리드 수정 완료! Play 모드에서 확인하세요.");
    }

    static void AddOrUpdateSubtitle(Transform inner)
    {
        // 기존 SubtitleText가 있으면 삭제 후 재생성 (RectTransform 보장)
        var existing = inner.Find("SubtitleText");
        if (existing != null) Object.DestroyImmediate(existing.gameObject);

        // RectTransform을 먼저 붙인 채로 생성 (UI 필수)
        var go = new GameObject("SubtitleText", typeof(RectTransform));
        go.transform.SetParent(inner, false);

        var rt = (RectTransform)go.transform;
        rt.anchorMin        = new Vector2(0f, 1f);
        rt.anchorMax        = new Vector2(1f, 1f);
        rt.pivot            = new Vector2(0.5f, 1f);
        rt.anchoredPosition = new Vector2(0f, -44f);
        rt.sizeDelta        = new Vector2(-20f, 24f);

        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text      = "지금까지 만난 몬스터를 확인해 보세요.";
        tmp.fontSize  = 14f;
        tmp.color     = new Color(0.55f, 0.55f, 0.62f);
        tmp.alignment = TextAlignmentOptions.Left;

        Debug.Log("  ✓ 부제목 텍스트 추가");
    }

    // 카드형 MonsterItem 프리팹 재생성
    static GameObject RebuildMonsterItemPrefab()
    {
        const string path = "Assets/Prefabs/UI/MonsterItem.prefab";

        // 기존 프리팹 삭제 후 재생성
        if (AssetDatabase.LoadAssetAtPath<GameObject>(path) != null)
            AssetDatabase.DeleteAsset(path);

        var root = new GameObject("MonsterItem");
        var rootRT = root.AddComponent<RectTransform>();
        rootRT.sizeDelta = new Vector2(168f, 195f);
        root.AddComponent<Image>().color = new Color(0.20f, 0.20f, 0.25f);

        // ── 이름 텍스트 (상단) ───────────────────────────────────────────────
        var nameGO = new GameObject("NameText");
        nameGO.transform.SetParent(root.transform, false);
        var nameRT = nameGO.AddComponent<RectTransform>();
        nameRT.anchorMin        = new Vector2(0f, 1f);
        nameRT.anchorMax        = new Vector2(1f, 1f);
        nameRT.pivot            = new Vector2(0.5f, 1f);
        nameRT.anchoredPosition = new Vector2(0f, -6f);
        nameRT.sizeDelta        = new Vector2(-10f, 42f);
        var nameTMP = nameGO.AddComponent<TextMeshProUGUI>();
        nameTMP.text             = "몬스터 이름";
        nameTMP.fontSize         = 12f;
        nameTMP.color            = Color.white;
        nameTMP.alignment        = TextAlignmentOptions.Center;
        nameTMP.fontStyle        = FontStyles.Bold;
        nameTMP.textWrappingMode = TMPro.TextWrappingModes.Normal;

        // ── 이미지 (중앙, 카드 2/3 높이) ────────────────────────────────────
        var iconGO = new GameObject("IconImage");
        iconGO.transform.SetParent(root.transform, false);
        var iconRT = iconGO.AddComponent<RectTransform>();
        iconRT.anchorMin = new Vector2(0.05f, 0.18f);
        iconRT.anchorMax = new Vector2(0.95f, 0.77f);
        iconRT.offsetMin = Vector2.zero;
        iconRT.offsetMax = Vector2.zero;
        iconGO.AddComponent<Image>().color = new Color(0.32f, 0.32f, 0.38f);

        // ── 존 레이블 (하단 소형) ────────────────────────────────────────────
        var zoneGO = new GameObject("ZoneText");
        zoneGO.transform.SetParent(root.transform, false);
        var zoneRT = zoneGO.AddComponent<RectTransform>();
        zoneRT.anchorMin        = new Vector2(0f, 0f);
        zoneRT.anchorMax        = new Vector2(1f, 0f);
        zoneRT.pivot            = new Vector2(0.5f, 0f);
        zoneRT.anchoredPosition = new Vector2(0f, 6f);
        zoneRT.sizeDelta        = new Vector2(-10f, 22f);
        var zoneTMP = zoneGO.AddComponent<TextMeshProUGUI>();
        zoneTMP.text      = "존";
        zoneTMP.fontSize  = 10f;
        zoneTMP.color     = new Color(0.55f, 0.65f, 0.8f);
        zoneTMP.alignment = TextAlignmentOptions.Center;

        System.IO.Directory.CreateDirectory("Assets/Prefabs/UI");
        var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
        Object.DestroyImmediate(root);
        AssetDatabase.Refresh();

        Debug.Log("  ✓ MonsterItem 카드형 프리팹 재생성");
        return prefab;
    }
}
