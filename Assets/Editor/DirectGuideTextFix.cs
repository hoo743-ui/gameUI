using UnityEngine;
using UnityEditor;
using TMPro;
using UnityEngine.UI;

// MainMenu 씬 열고 실행: Tools/UI Setup/Direct Fix Guide Text
public static class DirectGuideTextFix
{
    [MenuItem("Tools/UI Setup/Direct Fix Guide Text")]
    public static void Run()
    {
        // 1. Canvas 찾기
        var canvas = GameObject.Find("Canvas");
        if (canvas == null)
        {
            Debug.LogError("Canvas를 찾지 못했습니다. MainMenu 씬을 열고 실행하세요.");
            return;
        }

        // 2. GameGuidePanel 찾기
        var guidePanel = canvas.transform.Find("GameGuidePanel");
        if (guidePanel == null)
        {
            Debug.LogError("GameGuidePanel을 찾지 못했습니다.");
            return;
        }

        // 3. GuideText 찾기 (모든 자식에서 재귀 탐색)
        TextMeshProUGUI guideText = FindTMPByName(guidePanel, "GuideText");

        if (guideText == null)
        {
            // GuideText 없으면 새로 생성
            guideText = CreateGuideTextInPanel(guidePanel);
            if (guideText == null)
            {
                Debug.LogError("GuideText 생성 실패. Panel 구조를 확인하세요.");
                return;
            }
        }

        // 4. TMP 설정
        guideText.richText = true;
        guideText.fontSize = 14f;
        guideText.color = new Color(0.88f, 0.88f, 0.90f);
        guideText.alignment = TextAlignmentOptions.TopLeft;
        guideText.textWrappingMode = TextWrappingModes.Normal;
        guideText.overflowMode = TextOverflowModes.Overflow;

        // 5. 텍스트 내용 직접 설정 (씬에 바로 저장됨)
        guideText.text = GetGuideContent();

        // 6. GameGuidePanelUI 컴포넌트에 guideText 연결
        var panelUI = guidePanel.GetComponent<GameGuidePanelUI>();
        if (panelUI != null)
        {
            var so = new SerializedObject(panelUI);
            var prop = so.FindProperty("guideText");
            if (prop != null)
            {
                prop.objectReferenceValue = guideText;
                so.ApplyModifiedProperties();
            }
        }

        // 7. 씬 저장 마킹
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene());

        Debug.Log("[DirectGuideTextFix] GuideText 내용 업데이트 완료! Ctrl+S로 저장하세요.");
        Selection.activeGameObject = guideText.gameObject;
    }

    static TextMeshProUGUI FindTMPByName(Transform root, string name)
    {
        foreach (Transform child in root)
        {
            if (child.name == name)
            {
                var t = child.GetComponent<TextMeshProUGUI>();
                if (t != null) return t;
            }
            var found = FindTMPByName(child, name);
            if (found != null) return found;
        }
        return null;
    }

    static TextMeshProUGUI CreateGuideTextInPanel(Transform guidePanel)
    {
        // Content 찾기
        Transform content = FindByName(guidePanel, "Content");
        if (content == null) content = guidePanel;

        var go = new GameObject("GuideText");
        go.transform.SetParent(content, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(1f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = new Vector2(0f, 500f);
        var le = go.AddComponent<LayoutElement>();
        le.flexibleWidth = 1f;
        return go.AddComponent<TextMeshProUGUI>();
    }

    static Transform FindByName(Transform root, string name)
    {
        foreach (Transform child in root)
        {
            if (child.name == name) return child;
            var found = FindByName(child, name);
            if (found != null) return found;
        }
        return null;
    }

    static string GetGuideContent() =>
        "<color=#FFD700><b>[ 목표 ]</b></color>\n" +
        "제한 시간 동안 몰려오는 몬스터를 무찌르고 생존하세요!\n\n" +
        "<color=#FFD700><b>[ 조작법 ]</b></color>\n" +
        "• WASD : 캐릭터 이동\n" +
        "• 공격 : 자동 공격 (방향/범위 자동 조준)\n\n" +
        "<color=#FFD700><b>[ 성장 시스템 ]</b></color>\n" +
        "• 몬스터 처치 -> 경험치 획득 -> 레벨업\n" +
        "• 레벨업 시 카드 3장 중 1장 선택\n" +
        "• 무기 최대 8개 보유 가능\n\n" +
        "<color=#FFD700><b>[ 무기 유형 8가지 ]</b></color>\n" +
        "• 투척형 : 진행 방향으로 발사\n" +
        "• 유도형 : 가장 가까운 적 자동 추적\n" +
        "• 장판형 : 바닥에 깔아 지속 피해\n" +
        "• 회전형 : 플레이어 주변 회전\n" +
        "• 폭발형 : 범위 폭발 피해\n" +
        "• 설치형 : 특정 위치에 설치물 배치\n" +
        "• 튕김형 : 적 사이를 튕기며 연속 타격\n" +
        "• 근접형 : 근거리 강력한 직접 타격\n\n" +
        "<color=#FFD700><b>[ 무기 단계 ]</b></color>\n" +
        "<color=#AAFFAA>기본재료 16종</color> -> <color=#FFD700>유행음식 10종</color> -> <color=#FF6B6B>뇌절음식 5종</color>\n" +
        "• 기본재료 2개를 최대 레벨로 올리면 유행음식으로 합성!\n" +
        "• 유행음식 2개를 합성하면 뇌절음식 무기로!\n\n" +
        "<color=#FFD700><b>[ 유행음식 조합표 ]</b></color>\n" +
        "<color=#AAFFAA>피스타치오 + 마시멜로우</color> -> 두쫀쿠\n" +
        "<color=#AAFFAA>설탕 + 버터</color> -> 버터떡\n" +
        "<color=#AAFFAA>버터 + 꿀</color> -> 허니버터칩\n" +
        "<color=#AAFFAA>마라 + 중국당면</color> -> 마라탕\n" +
        "<color=#AAFFAA>과일 + 설탕</color> -> 탕후루\n" +
        "<color=#AAFFAA>계란 + 우유</color> -> 대왕 카스테라\n" +
        "<color=#AAFFAA>아이스크림 + 과일</color> -> 요아정\n" +
        "<color=#AAFFAA>약과 + 쿠키</color> -> 약과쿠키\n" +
        "<color=#AAFFAA>우유 + 커피</color> -> 달고나커피\n" +
        "<color=#AAFFAA>김치 + 고기</color> -> 김피탕\n\n" +
        "<color=#FF6B6B><b>[ 뇌절음식 조합표 ]</b></color>\n" +
        "<color=#FFD700>두쫀쿠 + 버터떡</color> -> 두쫀쿠버터떡\n" +
        "<color=#FFD700>마라탕 + 탕후루</color> -> 마라탕후루\n" +
        "<color=#FFD700>약과쿠키 + 요아정</color> -> 약과쿠키요아정\n" +
        "<color=#FFD700>달고나커피 + 허니버터칩</color> -> 달고나커피허니버터칩\n" +
        "<color=#FFD700>대왕카스테라 + 김피탕</color> -> 대왕카스테라김피탕\n\n" +
        "<color=#FFD700><b>[ 드롭 아이템 ]</b></color>\n" +
        "• 경험치 젬 : 경험치 획득\n" +
        "• 회복 아이템 : HP 회복\n" +
        "• 자석 : 주변 경험치 전부 흡수\n" +
        "• 폭탄 : 화면 내 적에게 대미지\n\n" +
        "<color=#FFD700><b>[ 상점 ]</b></color>\n" +
        "• 골드로 최대 5단계 업그레이드\n" +
        "• 최대 체력 / 이동 속도 / 공격력\n" +
        "• 공격 속도 / 경험치 획득 범위\n\n" +
        "<color=#FFD700><b>[ 도감 ]</b></color>\n" +
        "• 기본재료: 골드로 해금 -> 시작 무기 설정 가능\n" +
        "• 유행음식/뇌절음식: 인게임 합성 시 자동 해금\n\n" +
        "<color=#FFD700><b>[ 결과 화면 ]</b></color>\n" +
        "• 생존 시간, 처치 수, 획득 골드 기록";
}
