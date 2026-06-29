using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using TMPro;

// MainMenu 씬에서 실행: Tools/UI Setup/Fix MainMenu Layout
// PDF 디자인 기준 버튼 재배치:
//   우측 상단(소형): 설정 / 종료
//   좌측 하단(대형): 몬스터 도감 / 음식 도감
//   우측 하단(대형): 게임 설명 / 게임 시작
public static class MainMenuLayoutFix
{
    [MenuItem("Tools/UI Setup/Fix MainMenu Layout")]
    public static void Run()
    {
        var canvasGO = GameObject.Find("Canvas");
        if (canvasGO == null)
        {
            Debug.LogError("Canvas를 찾을 수 없습니다. MainMenu 씬을 열고 실행하세요.");
            return;
        }
        var ct = canvasGO.transform;

        // ── 버튼 컨테이너의 Layout Group 제거 ─────────────────────────────────
        RemoveContainerLayoutGroups(ct);

        // ── 우측 상단 소형 버튼 ───────────────────────────────────────────────
        // anchor/pivot=(1,1): top-right 기준, pos.x=우측으로부터 거리(음수), pos.y=상단으로부터 거리(음수)
        PlaceButton(ct, "SettingsButton", "설정",
            anchorAndPivot: Vector2.one,
            pos: new Vector2(-185f, -25f),
            size: new Vector2(168f, 58f),
            color: new Color(0.35f, 0.35f, 0.42f));

        PlaceButton(ct, "QuitButton", "종료",
            anchorAndPivot: Vector2.one,
            pos: new Vector2(-8f, -25f),
            size: new Vector2(168f, 58f),
            color: new Color(0.35f, 0.35f, 0.42f));

        // ── 좌측 하단 대형 버튼 ───────────────────────────────────────────────
        // anchor/pivot=(0,0): bottom-left 기준, pos.x=좌측으로부터 거리, pos.y=하단으로부터 거리
        PlaceButton(ct, "MonsterCollectionButton", "몬스터 도감",
            anchorAndPivot: Vector2.zero,
            pos: new Vector2(50f, 245f),
            size: new Vector2(260f, 80f),
            color: new Color(0.28f, 0.35f, 0.42f));

        PlaceButton(ct, "CollectionButton", "음식 도감",
            anchorAndPivot: Vector2.zero,
            pos: new Vector2(50f, 155f),
            size: new Vector2(260f, 80f),
            color: new Color(0.28f, 0.35f, 0.42f));

        // ── 우측 하단 대형 버튼 ───────────────────────────────────────────────
        // anchor/pivot=(1,0): bottom-right 기준, pos.x=우측으로부터 거리(음수), pos.y=하단으로부터 거리
        PlaceButton(ct, "GameGuideButton", "게임 설명",
            anchorAndPivot: new Vector2(1f, 0f),
            pos: new Vector2(-50f, 245f),
            size: new Vector2(260f, 80f),
            color: new Color(0.28f, 0.35f, 0.42f));

        PlaceButton(ct, "StartButton", "게임 시작",
            anchorAndPivot: new Vector2(1f, 0f),
            pos: new Vector2(-50f, 155f),
            size: new Vector2(260f, 80f),
            color: new Color(0.28f, 0.52f, 0.32f));

        // ── 상점 버튼 — PDF에 없으므로 숨김 ─────────────────────────────────
        HideGO(ct, "ShopButton");

        // ── 타이틀 텍스트: 좌측 상단 ─────────────────────────────────────────
        var titleTF = ct.Find("TitleText") ?? FindDeep(ct, "TitleText");
        if (titleTF != null)
        {
            SetRectTransform(titleTF, new Vector2(0f, 1f), new Vector2(0f, 1f),
                pos: new Vector2(50f, -30f), size: new Vector2(600f, 120f));
            var tmp = titleTF.GetComponent<TextMeshProUGUI>();
            if (tmp != null) { tmp.fontSize = 48f; tmp.fontStyle = FontStyles.Bold; }
        }

        // ── 골드 텍스트: 우측 상단 (버튼 아래) ───────────────────────────────
        var goldTF = ct.Find("GoldText") ?? FindDeep(ct, "GoldText");
        if (goldTF != null)
            SetRectTransform(goldTF, Vector2.one, Vector2.one,
                pos: new Vector2(-15f, -92f), size: new Vector2(250f, 42f));

        EditorSceneManager.MarkSceneDirty(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene());

        Debug.Log("MainMenu 레이아웃 수정 완료! Ctrl+S로 씬 저장 후 Play 모드로 확인하세요.");
    }

    // ── 헬퍼 메서드 ─────────────────────────────────────────────────────────────

    static void RemoveContainerLayoutGroups(Transform ct)
    {
        // Canvas 직속 자식의 레이아웃 그룹만 제거 (패널 내부는 건드리지 않음)
        foreach (Transform child in ct)
        {
            bool hasBtn = child.GetComponent<Button>() != null;
            // 버튼이 아닌 컨테이너에서만 제거 (버튼 자체에 레이아웃 그룹은 없음)
            if (!hasBtn)
            {
                var hlg = child.GetComponent<HorizontalLayoutGroup>();
                var vlg = child.GetComponent<VerticalLayoutGroup>();
                var glg = child.GetComponent<GridLayoutGroup>();
                var csf = child.GetComponent<ContentSizeFitter>();
                if (hlg != null) Object.DestroyImmediate(hlg);
                if (vlg != null) Object.DestroyImmediate(vlg);
                if (glg != null) Object.DestroyImmediate(glg);
                if (csf != null) Object.DestroyImmediate(csf);
            }
        }
    }

    static void PlaceButton(Transform ct, string goName, string label,
        Vector2 anchorAndPivot, Vector2 pos, Vector2 size, Color color)
    {
        // Canvas 직속 또는 하위에서 버튼 찾기
        var tf = ct.Find(goName) ?? FindDeep(ct, goName);
        if (tf == null)
        {
            Debug.LogWarning($"'{goName}' 없음. MainMenuExtender 먼저 실행했는지 확인하세요.");
            return;
        }

        // Canvas 직속으로 이동 (레이아웃 그룹 컨테이너에서 분리)
        if (tf.parent != ct)
            tf.SetParent(ct, false);

        SetRectTransform(tf, anchorAndPivot, anchorAndPivot, pos, size);

        // 배경 색상
        var img = tf.GetComponent<Image>();
        if (img != null) img.color = color;

        // 레이블 텍스트
        var tmp = tf.GetComponentInChildren<TextMeshProUGUI>(true);
        if (tmp != null)
        {
            tmp.text = label;
            // 소형(설정/종료) vs 대형(도감/시작) 버튼 크기 구분
            tmp.fontSize = size.y >= 70f ? 24f : 20f;
            tmp.color = Color.white;
            tmp.fontStyle = FontStyles.Bold;
            tmp.alignment = TextAlignmentOptions.Center;
        }

        tf.gameObject.SetActive(true);
        Debug.Log($"  ✓ {goName} → \"{label}\" 배치 완료");
    }

    static void SetRectTransform(Transform tf, Vector2 anchorMin, Vector2 anchorMax,
        Vector2 pos, Vector2 size)
    {
        if (tf == null) return;
        var rt = tf.GetComponent<RectTransform>();
        if (rt == null) return;

        rt.anchorMin        = anchorMin;
        rt.anchorMax        = anchorMax;
        rt.pivot            = anchorMin; // pivot = anchor (코너 기준)
        rt.anchoredPosition = pos;
        rt.sizeDelta        = size;
    }

    static void HideGO(Transform ct, string name)
    {
        var tf = ct.Find(name) ?? FindDeep(ct, name);
        if (tf != null) tf.gameObject.SetActive(false);
    }

    static Transform FindDeep(Transform root, string name)
    {
        foreach (Transform child in root)
        {
            if (child.name == name) return child;
            var r = FindDeep(child, name);
            if (r != null) return r;
        }
        return null;
    }
}
