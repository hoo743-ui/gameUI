using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameGuidePanelUI : MonoBehaviour
{
    [Header("UI 참조")]
    [SerializeField] private TextMeshProUGUI guideText;
    [SerializeField] private Image           pageImage;
    [SerializeField] private TextMeshProUGUI pageTitleText;
    [SerializeField] private TextMeshProUGUI pageIndicatorText;
    [SerializeField] private Button          prevButton;
    [SerializeField] private Button          nextButton;

    [Header("이미지 슬롯 — 아트 완성 후 Inspector에서 드래그")]
    [SerializeField] private Sprite page1Image;  // 목표 / 스테이지
    [SerializeField] private Sprite page2Image;  // 조작법 / 플레이어
    [SerializeField] private Sprite page3Image;  // 성장 시스템
    [SerializeField] private Sprite page4Image;  // 무기 단계 / 유형
    [SerializeField] private Sprite page5Image;  // 유행음식 조합표
    [SerializeField] private Sprite page6Image;  // 뇌절음식 조합표
    [SerializeField] private Sprite page7Image;  // 아이템 / 보상 / 도감

    // ── 페이지 데이터 ───────────────────────────────────────
    private static readonly string[] PageTitles =
    {
        "목표 & 스테이지",
        "조작법 & 플레이어",
        "성장 시스템",
        "무기 단계 & 유형",
        "유행음식 조합표",
        "뇌절음식 조합표",
        "아이템 & 보상 & 도감",
    };

    private static readonly string[] PageContents =
    {
        // Page 1 — 목표 & 스테이지
        "<color=#FFD700><b>[ 목표 ]</b></color>\n" +
        "최대 40분 동안 몰려오는 몬스터를 피하며 생존하세요!\n" +
        "30분 이상 생존하면 <color=#FFD700>STAGE CLEAR</color>, 그 전에 쓰러지면 <color=#FF6B6B>STAGE OVER</color>.\n\n" +
        "<color=#FFD700><b>[ 스테이지 ]</b></color>\n" +
        "• 1스테이지 : 숲   (기본 해금)\n" +
        "• 2스테이지 : 동굴 (숲 클리어 시 해금)\n" +
        "• 3스테이지 : 사막 (동굴 클리어 시 해금)\n" +
        "• 4스테이지 : 설원 (사막 클리어 시 해금)\n" +
        "• 시작 전 <color=#AAFFAA>음식 도감</color>에서 시작 무기를 설정할 수 있습니다.",

        // Page 2 — 조작법 & 플레이어
        "<color=#FFD700><b>[ 조작법 ]</b></color>\n" +
        "• WASD : 캐릭터 이동\n" +
        "• 공격 : 자동 (타겟/논타겟 자동 조준)\n" +
        "• 레벨업 선택 : 마우스 클릭\n\n" +
        "<color=#FFD700><b>[ 플레이어 ]</b></color>\n" +
        "• 체력(HP)이 0이 되면 즉시 게임 종료\n" +
        "• 피격 후 0.2초 무적 시간 적용\n" +
        "• 회복 아이템 획득 시 최대 HP 회복",

        // Page 3 — 성장 시스템
        "<color=#FFD700><b>[ 성장 시스템 ]</b></color>\n" +
        "• 몬스터 처치 -> 경험치 젬 획득 -> 레벨업\n" +
        "• 레벨업 시 카드 3장 중 1장 선택 (신규 무기 or 기존 무기 강화)\n" +
        "• 무기는 최대 8개 보유, 각 무기는 최대 레벨까지 강화 가능\n" +
        "• 초과 경험치는 다음 레벨로 자동 이월됩니다.\n\n" +
        "<color=#888888>레벨업 시 선택지 3장 중 1장을 골라 무기를 획득하거나\n" +
        "보유 무기를 강화할 수 있습니다.\n" +
        "무기가 최대 레벨에 도달하면 조합 조건이 충족될 수 있습니다.</color>",

        // Page 4 — 무기 단계 & 유형
        "<color=#FFD700><b>[ 무기 단계 ]</b></color>\n" +
        "<color=#AAFFAA>기본재료 16종</color>  ->  <color=#FFD700>유행음식 10종</color>  ->  <color=#FF6B6B>뇌절음식 5종</color>\n" +
        "• 올바른 조합의 기본재료 2개를 각각 최대 레벨로 올린 뒤\n" +
        "  <color=#FFD700>전리품 상자</color>를 획득하면 유행음식으로 합성!\n" +
        "• 유행음식 2개를 같은 방식으로 합성하면 뇌절음식 무기로 진화!\n\n" +
        "<color=#FFD700><b>[ 무기 유형 8가지 ]</b></color>\n" +
        "• 투척형  : 진행 방향으로 발사\n" +
        "• 유도형  : 가장 가까운 적 자동 추적\n" +
        "• 장판형  : 바닥에 깔아 지속 피해\n" +
        "• 회전형  : 플레이어 주변을 돌며 방어/공격\n" +
        "• 폭발형  : 범위 폭발 피해\n" +
        "• 설치형  : 특정 위치에 설치물 배치\n" +
        "• 튕김형  : 적 사이를 튕기며 연속 타격\n" +
        "• 근접형  : 근거리 강력한 직접 타격",

        // Page 5 — 유행음식 조합표
        "<color=#FFD700><b>[ 유행음식 조합표 ]</b></color>\n\n" +
        "<color=#AAFFAA>피스타치오</color> + <color=#AAFFAA>마시멜로우</color>  ->  <color=#FFD700>두쫀쿠</color>\n" +
        "<color=#AAFFAA>설탕</color> + <color=#AAFFAA>버터</color>  ->  <color=#FFD700>버터떡</color>\n" +
        "<color=#AAFFAA>버터</color> + <color=#AAFFAA>꿀</color>  ->  <color=#FFD700>허니버터칩</color>\n" +
        "<color=#AAFFAA>마라</color> + <color=#AAFFAA>중국당면</color>  ->  <color=#FFD700>마라탕</color>\n" +
        "<color=#AAFFAA>과일</color> + <color=#AAFFAA>설탕</color>  ->  <color=#FFD700>탕후루</color>\n" +
        "<color=#AAFFAA>계란</color> + <color=#AAFFAA>우유</color>  ->  <color=#FFD700>대왕 카스테라</color>\n" +
        "<color=#AAFFAA>아이스크림</color> + <color=#AAFFAA>과일</color>  ->  <color=#FFD700>요아정</color>\n" +
        "<color=#AAFFAA>약과</color> + <color=#AAFFAA>쿠키</color>  ->  <color=#FFD700>약과쿠키</color>\n" +
        "<color=#AAFFAA>우유</color> + <color=#AAFFAA>커피</color>  ->  <color=#FFD700>달고나커피</color>\n" +
        "<color=#AAFFAA>김치</color> + <color=#AAFFAA>고기</color>  ->  <color=#FFD700>김피탕</color>",

        // Page 6 — 뇌절음식 조합표
        "<color=#FF6B6B><b>[ 뇌절음식 조합표 ]</b></color>\n\n" +
        "<color=#FFD700>두쫀쿠</color> + <color=#FFD700>버터떡</color>  ->  <color=#FF6B6B>두쫀쿠버터떡</color>\n" +
        "<color=#FFD700>마라탕</color> + <color=#FFD700>탕후루</color>  ->  <color=#FF6B6B>마라탕후루</color>\n" +
        "<color=#FFD700>약과쿠키</color> + <color=#FFD700>요아정</color>  ->  <color=#FF6B6B>약과쿠키요아정</color>\n" +
        "<color=#FFD700>달고나커피</color> + <color=#FFD700>허니버터칩</color>  ->  <color=#FF6B6B>달고나커피허니버터칩</color>\n" +
        "<color=#FFD700>대왕 카스테라</color> + <color=#FFD700>김피탕</color>  ->  <color=#FF6B6B>대왕카스테라김피탕</color>",

        // Page 7 — 아이템 & 보상 & 도감
        "<color=#FFD700><b>[ 드롭 아이템 ]</b></color>\n" +
        "• 경험치 젬  : 경험치 획득 (처치 시 기본 드롭)\n" +
        "• 회복 아이템 : HP 회복 (낮은 확률)\n" +
        "• 자석  : 주변 경험치 젬 전부 자동 흡수\n" +
        "• 폭탄  : 화면 내 모든 적에게 피해\n" +
        "• 정지  : 일정 시간 모든 몬스터 정지\n\n" +
        "<color=#FFD700><b>[ 골드 획득 ]</b></color>\n" +
        "• 몬스터 50마리 처치당 1골드\n" +
        "• 보물 상자 1개당 10골드\n" +
        "• 전리품 상자 1개당 50골드\n" +
        "• 생존 시간 5분당 100골드\n\n" +
        "<color=#FFD700><b>[ 도감 ]</b></color>\n" +
        "• <color=#AAFFAA>음식 도감</color> : 골드로 기본재료 해금 -> 시작 무기 설정 가능\n" +
        "• <color=#FFD700>몬스터 도감</color> : 최초 처치 시 자동 등록",
    };

    private int _currentPage = 0;

    void OnEnable()
    {
        _currentPage = 0;
        AutoFindRefs();
        ShowPage(_currentPage);
    }

    void AutoFindRefs()
    {
        if (guideText == null)
            foreach (var t in GetComponentsInChildren<TextMeshProUGUI>(true))
                if (t.gameObject.name == "GuideText") { guideText = t; break; }

        if (pageImage == null)
        {
            var tr = GetComponentInChildren<ScrollRect>(true)?.content?.Find("PageImage");
            if (tr != null) pageImage = tr.GetComponent<Image>();
        }
    }

    void ShowPage(int index)
    {
        if (index < 0 || index >= PageContents.Length) return;
        _currentPage = index;

        // 텍스트
        if (guideText != null)
        {
            guideText.richText         = true;
            guideText.textWrappingMode = TextWrappingModes.Normal;
            guideText.overflowMode     = TextOverflowModes.Overflow;
            guideText.fontSize         = 20f;
            guideText.color            = new Color(0.88f, 0.88f, 0.90f);
            guideText.text             = PageContents[index];
        }

        // 페이지 제목
        if (pageTitleText != null)
            pageTitleText.text = PageTitles[index];

        // 페이지 인디케이터
        if (pageIndicatorText != null)
            pageIndicatorText.text = $"{index + 1}  /  {PageContents.Length}";

        // 이전/다음 버튼 활성화
        if (prevButton != null) prevButton.interactable = index > 0;
        if (nextButton != null) nextButton.interactable = index < PageContents.Length - 1;

        // 페이지 이미지 — 스프라이트 없어도 플레이스홀더로 항상 표시
        Sprite[] sprites = { page1Image, page2Image, page3Image, page4Image, page5Image, page6Image, page7Image };
        Sprite   sp      = index < sprites.Length ? sprites[index] : null;
        if (pageImage != null)
        {
            pageImage.gameObject.SetActive(true);
            if (sp != null)
            {
                pageImage.sprite         = sp;
                pageImage.color          = Color.white;
                pageImage.preserveAspect = true;
            }
            else
            {
                pageImage.sprite = null;
                pageImage.color  = GetPagePlaceholderColor(index);
            }

            // 플레이스홀더 레이블 표시/숨김
            var label = pageImage.transform.Find("PlaceholderLabel");
            if (label != null)
            {
                label.gameObject.SetActive(sp == null);
                var lt = label.GetComponent<TextMeshProUGUI>();
                if (lt != null) lt.text = $"[ {PageTitles[index]} 이미지 ]\n아트 연결 후 자동 표시";
            }
        }

        // 스크롤 맨 위로
        var sr = GetComponentInChildren<ScrollRect>(true);
        if (sr != null) sr.verticalNormalizedPosition = 1f;

        Canvas.ForceUpdateCanvases();
    }

    public void OnPrevClick() { if (_currentPage > 0) ShowPage(_currentPage - 1); }
    public void OnNextClick() { if (_currentPage < PageContents.Length - 1) ShowPage(_currentPage + 1); }
    public void OnCloseClick() => gameObject.SetActive(false);

    static Color GetPagePlaceholderColor(int index)
    {
        switch (index)
        {
            case 0: return new Color(0.12f, 0.14f, 0.20f); // 목표/스테이지 — 청색
            case 1: return new Color(0.14f, 0.18f, 0.14f); // 조작법 — 녹색
            case 2: return new Color(0.18f, 0.14f, 0.10f); // 성장 — 갈색
            case 3: return new Color(0.20f, 0.12f, 0.08f); // 무기 — 주황
            case 4: return new Color(0.18f, 0.10f, 0.08f); // 유행음식 — 빨강
            case 5: return new Color(0.16f, 0.08f, 0.10f); // 뇌절음식 — 자주
            case 6: return new Color(0.10f, 0.14f, 0.18f); // 보상/도감 — 하늘
            default: return new Color(0.12f, 0.12f, 0.14f);
        }
    }
}
