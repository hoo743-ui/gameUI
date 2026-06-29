using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CollectionDetailPanelUI : MonoBehaviour
{
    // 0=몬스터, 1=기본재료, 2=유행음식, 3=뇌절음식
    public enum CollectionCategory { Monster = 0, BasicIngredient = 1, TrendyFood = 2, UltimateFood = 3 }

    // ── 기본재료 데이터 ──────────────────────────────────────────────────────
    private static readonly string[] BasicNames = {
        "피스타치오", "마시멜로우", "설탕", "버터", "꿀", "마라", "중국당면", "과일",
        "계란", "우유", "아이스크림", "약과", "쿠키", "커피", "김치", "고기"
    };
    private static readonly string[] BasicTypes = {
        "투척형", "튕김형", "장판형", "장판형", "장판형", "폭발형", "근접형", "투척형",
        "폭발형", "유도형", "설치형", "회전형", "튕김형", "유도형", "장판형", "근접형"
    };
    private static readonly string[] BasicDescriptions = {
        "직선으로 날아가는 기본 투척 무기.\n진행 방향으로 발사되며 초보자도 쉽게 다룰 수 있다.",
        "탄성 있게 튀어오르는 무기.\n적에게 맞으면 연쇄 튕김으로 주변 적을 함께 공격한다.",
        "바닥에 달콤한 장판을 깔아\n접근하는 적에게 지속 피해를 준다.",
        "미끄러운 버터 장판으로\n적의 이동속도를 감소시키는 보조 무기.",
        "끈적한 꿀 장판으로 적을 느리게 하며\n광역 무기와 함께 쓸 때 시너지가 뛰어나다.",
        "강렬한 폭발을 일으키는 무기.\n쿨타임이 길지만 순간 정리 능력이 높다.",
        "긴 사거리의 근접 무기.\n채찍처럼 휘둘러 주변 적을 쓸어낸다.",
        "여러 방향으로 던지는 다중 투척 무기.\n넓은 범위를 커버해 안정적으로 잡몹을 처리한다.",
        "투척 후 깨지며 폭발하는 무기.\n중거리 광역 공격에 효과적이다.",
        "자동으로 가장 가까운 적을 추적해\n공격하는 유도 무기.",
        "특정 위치에 설치해 구역을 장악하는\n설치형 무기. 쿨타임이 길다.",
        "플레이어 주변을 돌며\n접근하는 적을 자동으로 방어한다.",
        "빠르고 단단하게 튕기는\n공격형 튕김 무기.",
        "빠른 자동 추적으로 적을 정리하는\n공격형 유도 무기.",
        "부식성 장판으로 적을 약화시키는\n공격형 장판 무기.",
        "가장 묵직한 근접 고화력 무기.\n강한 넉백으로 적을 밀어낸다."
    };

    // ── 유행음식 데이터 ──────────────────────────────────────────────────────
    private static readonly string[] TrendyNames = {
        "두쫀쿠", "버터떡", "허니버터칩", "마라탕", "탕후루",
        "대왕 카스테라", "요아정", "약과쿠키", "달고나커피", "김피탕"
    };
    private static readonly string[] TrendyMatA = {
        "피스타치오", "설탕", "버터", "마라", "과일",
        "계란", "아이스크림", "약과", "우유", "김치"
    };
    private static readonly string[] TrendyMatB = {
        "마시멜로우", "버터", "꿀", "중국당면", "설탕",
        "우유", "과일", "쿠키", "커피", "고기"
    };
    private static readonly string[] TrendyTypes = {
        "튕김형", "근접형", "회전형", "장판형", "투척형 (관통)",
        "설치형", "유도형", "튕김형", "폭발형", "폭발형"
    };
    private static readonly string[] TrendyDescriptions = {
        "피스타치오의 직선성과 마시멜로우의 탄성이 합쳐진 무기.\n주변에 적이 많을수록 연쇄 타격으로 더 강력해진다.",
        "설탕의 장판성과 버터의 묵직함이 결합된 근접 무기.\n범위 내 적을 강하게 밀어내고 이동 속도를 감소시킨다.",
        "버터의 회전 방어력과 꿀의 끈적임이 결합된 회전 무기.\n플레이어 주변을 지속적으로 회전하며 접근하는 적을 갈아낸다.",
        "마라의 폭발력과 중국당면의 광역성이 결합된 장판 무기.\n지나간 자리에 타오르는 마라 장판을 남겨 지속 피해를 준다.",
        "과일의 투척성과 단단한 설탕 코팅이 결합된 관통 무기.\n강화된 투사체가 전방의 적 줄을 꿰뚫고 지나간다.",
        "계란과 우유의 부드러움이 거대한 설치물로 변신한 무기.\n특정 구역을 장악해 적의 접근을 막고 지속적인 피해를 준다.",
        "아이스크림의 냉각력과 과일의 다중성이 결합된 유도 무기.\n다수의 토핑이 자동으로 가장 가까운 적을 추적해 공격한다.",
        "약과의 회전성과 쿠키의 탄성이 결합된 연쇄 타격 무기.\n투사체가 적 무리 사이를 연속으로 튕겨다니며 광역 피해를 준다.",
        "우유와 커피의 유도성을 버리고 폭발력으로 재탄생한 무기.\n강렬한 한 방으로 주변 범위 내 적에게 강력한 피해를 준다.",
        "김치의 부식성과 고기의 타격감이 결합된 광역 폭발 무기.\n폭발과 독 장판으로 주변 모든 적을 한 번에 강타한다."
    };

    // ── 뇌절음식 데이터 ──────────────────────────────────────────────────────
    private static readonly string[] UltimateNames = {
        "두쫀쿠버터떡", "마라탕후루", "약과쿠키요아정", "달고나커피허니버터칩", "대왕카스테라김피탕"
    };
    private static readonly string[] UltimateMatA = {
        "두쫀쿠", "마라탕", "약과쿠키", "달고나커피", "대왕 카스테라"
    };
    private static readonly string[] UltimateMatB = {
        "버터떡", "탕후루", "요아정", "허니버터칩", "김피탕"
    };
    private static readonly string[] UltimateTypes = {
        "근접형 (충격파)", "투척형 (관통+장판)", "유도형 (다중 추적)", "회전형 (폭발)", "설치형 (폭발)"
    };
    private static readonly string[] UltimateDescriptions = {
        "두쫀쿠의 탄성과 버터떡의 근접 타격감이 합쳐진 최종 근접 제압 무기.\n폭넓은 충격파로 주변 모든 적을 강타한다.",
        "마라탕의 광역 장판과 탕후루의 직선 관통이 합쳐진 최종 돌파 무기.\n적 줄을 뚫고 지나가며 마라 장판을 남긴다.",
        "약과쿠키의 연속 타격과 요아정의 자동 추적이 합쳐진 최종 유도 무기.\n조작 없이 다수의 적을 자동으로 정리한다.",
        "달고나커피의 폭발과 허니버터칩의 회전 방어가 합쳐진 최종 회전 무기.\n플레이어 주변을 위험지대로 만들어 근접 몬스터를 갈아낸다.",
        "대왕 카스테라의 설치 장악과 김피탕의 광역 폭발이 합쳐진 최종 설치 무기.\n구역을 장악하다가 마지막에 거대한 폭발로 마무리한다."
    };

    // ── Inspector 연결 ─────────────────────────────────────────────────────
    [Header("뷰 전환")]
    [SerializeField] private GameObject unlockedView;
    [SerializeField] private GameObject lockedView;

    [Header("해금 뷰 UI")]
    [SerializeField] private Image           iconImage;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI tierText;
    [SerializeField] private TextMeshProUGUI recipeText;
    [SerializeField] private TextMeshProUGUI typeText;
    [SerializeField] private TextMeshProUGUI descriptionText;
    [SerializeField] private Button          startingWeaponButton;
    [SerializeField] private TextMeshProUGUI startingWeaponBtnText;

    [Header("미해금 뷰 UI")]
    [SerializeField] private TextMeshProUGUI lockedMessageText;

    // ── 내부 상태 ───────────────────────────────────────────────────────────
    private int                _currentIndex;
    private CollectionCategory _currentCategory;
    private Sprite             _currentIcon;
    private System.Action      _onRefresh;

    // ── 열기 ───────────────────────────────────────────────────────────────
    public void Open(int index, CollectionCategory category, bool unlocked,
                     Sprite icon = null, System.Action onRefresh = null)
    {
        gameObject.SetActive(true);
        _currentIndex    = index;
        _currentCategory = category;
        _currentIcon     = icon;
        _onRefresh       = onRefresh;

        unlockedView?.SetActive(unlocked);
        lockedView?.SetActive(!unlocked);

        if (!unlocked)
        {
            SetupLockedView(category);
            return;
        }

        SetupUnlockedView(index, category, icon);
    }

    void SetupLockedView(CollectionCategory category)
    {
        string msg = category == CollectionCategory.BasicIngredient
            ? "상점에서 구매하면 해금됩니다."
            : category == CollectionCategory.Monster
            ? "처치하면 자동으로 해금됩니다."
            : "인게임에서 무기를 조합하면 해금됩니다.";

        if (lockedMessageText != null)
            lockedMessageText.text = msg;
    }

    void SetupUnlockedView(int index, CollectionCategory category, Sprite icon)
    {
        string itemName, tier, recipe, type, desc;

        switch (category)
        {
            case CollectionCategory.Monster:
                itemName = index < GameDataManager.MonsterNames.Length
                           ? GameDataManager.MonsterNames[index] : "";
                tier     = "몬스터";
                recipe   = "출몰 스테이지: " + (index < GameDataManager.MonsterStages.Length
                           ? GameDataManager.MonsterStages[index] : "");
                type     = "";
                desc     = "";
                break;

            case CollectionCategory.BasicIngredient:
                itemName = index < BasicNames.Length        ? BasicNames[index]        : "";
                tier     = "기본재료";
                recipe   = "—";
                type     = index < BasicTypes.Length        ? BasicTypes[index]        : "";
                desc     = index < BasicDescriptions.Length ? BasicDescriptions[index] : "";
                break;

            case CollectionCategory.TrendyFood:
                itemName = index < TrendyNames.Length        ? TrendyNames[index]        : "";
                tier     = "유행음식";
                recipe   = index < TrendyMatA.Length
                           ? $"{TrendyMatA[index]}  +  {TrendyMatB[index]}" : "";
                type     = index < TrendyTypes.Length        ? TrendyTypes[index]        : "";
                desc     = index < TrendyDescriptions.Length ? TrendyDescriptions[index] : "";
                break;

            default: // UltimateFood
                itemName = index < UltimateNames.Length        ? UltimateNames[index]        : "";
                tier     = "뇌절음식";
                recipe   = index < UltimateMatA.Length
                           ? $"{UltimateMatA[index]}  +  {UltimateMatB[index]}" : "";
                type     = index < UltimateTypes.Length        ? UltimateTypes[index]        : "";
                desc     = index < UltimateDescriptions.Length ? UltimateDescriptions[index] : "";
                break;
        }

        if (iconImage != null)
        {
            iconImage.sprite = icon;
            iconImage.color  = icon != null ? Color.white : new Color(0.5f, 0.5f, 0.5f);
        }
        if (nameText != null)        nameText.text        = itemName;
        if (tierText != null)        tierText.text        = tier;
        if (recipeText != null)      recipeText.text      = recipe;
        if (typeText != null)        typeText.text        = type;
        if (descriptionText != null) descriptionText.text = desc;

        // 시작 무기 설정 버튼: 기본재료만 표시
        bool showStartBtn = category == CollectionCategory.BasicIngredient;
        startingWeaponButton?.gameObject.SetActive(showStartBtn);
        if (showStartBtn) RefreshStartingWeaponBtn();
    }

    void RefreshStartingWeaponBtn()
    {
        if (startingWeaponBtnText == null) return;
        bool isSelected = GameDataManager.Instance?.StartingWeaponIndex == _currentIndex;
        startingWeaponBtnText.text = isSelected ? "✓ 현재 시작 음식" : "상점에서 설정 가능";
        // 시작 음식 설정은 상점에서 코인을 사용해야 함 — 도감은 상태 표시 전용
        if (startingWeaponButton != null)
            startingWeaponButton.interactable = false;
    }

    // ── 버튼 콜백 ──────────────────────────────────────────────────────────
    public void OnStartingWeaponClick()
    {
        // 시작 음식 설정은 상점(ShopPanel)에서 코인을 사용해 진행합니다.
        // 도감 화면의 이 버튼은 현재 설정 상태 표시 전용입니다.
    }

    public void OnCloseClick() => gameObject.SetActive(false);
}
