using UnityEngine;
using UnityEngine.UI;
using TMPro;

// 상점 패널 — 기본재료 해금 + 시작 음식 설정 (2단계 기능 분리)
//
// [상태별 동작]
//   미해금       : "해금하기" 버튼 (코인 부족 시 비활성화)
//   해금완료     : "시작 설정" 버튼 (코인 부족 시 비활성화)
//   시작음식설정 : "설정 완료" 표시 (비활성화)
//
// [Inspector 연결 목록] — 기존 연결 그대로 사용 가능
//   Gold Text         : 상단 코인 표시 TMP (goldText 슬롯)
//   Main Menu UI      : 닫힐 때 코인 갱신용 참조
//   Item Name Texts   : 재료 이름 TMP × 16
//   Cost Texts        : 비용/상태 TMP × 16
//   Buy Buttons       : 행동 버튼 × 16
//   Buy Button Texts  : 버튼 텍스트 TMP × 16
public class ShopPanelUI : MonoBehaviour
{
    [Header("코인 표시")]
    [SerializeField] private TextMeshProUGUI goldText;

    [Header("메인메뉴 참조 (닫힐 때 코인 갱신용)")]
    [SerializeField] private MainMenuUI mainMenuUI;

    [Header("재료 슬롯 UI — 각각 16개, 순서: 피스타치오~고기")]
    [SerializeField] private TextMeshProUGUI[] itemNameTexts;
    [SerializeField] private TextMeshProUGUI[] costTexts;
    [SerializeField] private Button[]          buyButtons;
    [SerializeField] private TextMeshProUGUI[] buyButtonTexts;

    void Awake()
    {
        for (int i = 0; i < buyButtons.Length && i < GameDataManager.BASIC_INGREDIENT_COUNT; i++)
        {
            int idx = i;
            buyButtons[i]?.onClick.AddListener(() => OnActionClick(idx));
        }
    }

    void OnEnable()  => Refresh();
    void OnDisable() => mainMenuUI?.RefreshGoldDisplay();

    public void Refresh()
    {
        if (GameDataManager.Instance == null) return;

        int    coins      = GameDataManager.Instance.TotalGold;
        bool[] unlocked   = GameDataManager.Instance.BasicIngredientUnlocked;
        int    startingIdx = GameDataManager.Instance.StartingWeaponIndex;

        if (goldText != null)
            goldText.text = $"보유 코인: {coins}";

        for (int i = 0; i < GameDataManager.BASIC_INGREDIENT_COUNT; i++)
        {
            bool isUnlocked = i < unlocked.Length && unlocked[i];
            bool isStarting = startingIdx == i;
            int  unlockCost = GameDataManager.BasicIngredientUnlockCosts[i];
            int  setCost    = GameDataManager.StartingFoodSetCosts[i];

            if (i < itemNameTexts.Length && itemNameTexts[i] != null)
                itemNameTexts[i].text = GameDataManager.BasicIngredientNames[i];

            if (!isUnlocked)
            {
                // ── 미해금 ──
                bool canAfford = coins >= unlockCost;
                SetSlot(i,
                    cost:   $"해금: {unlockCost}코인",
                    btnTxt: canAfford ? "해금하기" : "코인 부족",
                    active: canAfford);
            }
            else if (!isStarting)
            {
                // ── 해금 완료, 시작 음식 아님 ──
                bool canAfford = coins >= setCost;
                SetSlot(i,
                    cost:   $"설정: {setCost}코인",
                    btnTxt: canAfford ? "시작 설정" : "코인 부족",
                    active: canAfford);
            }
            else
            {
                // ── 시작 음식 설정 완료 ──
                SetSlot(i,
                    cost:   "★ 시작 음식",
                    btnTxt: "설정 완료",
                    active: false);
            }
        }
    }

    void SetSlot(int i, string cost, string btnTxt, bool active)
    {
        if (i < costTexts.Length && costTexts[i] != null)
            costTexts[i].text = cost;
        if (i < buyButtons.Length && buyButtons[i] != null)
            buyButtons[i].interactable = active;
        if (i < buyButtonTexts.Length && buyButtonTexts[i] != null)
            buyButtonTexts[i].text = btnTxt;
    }

    void OnActionClick(int index)
    {
        if (GameDataManager.Instance == null) return;

        bool isUnlocked = index < GameDataManager.BASIC_INGREDIENT_COUNT
                          && GameDataManager.Instance.BasicIngredientUnlocked[index];

        if (!isUnlocked)
            GameDataManager.Instance.UnlockBasicIngredient(index);
        else
            GameDataManager.Instance.SetStartingFoodWithCost(index);

        Refresh();
    }

    public void OnCloseClick() => gameObject.SetActive(false);
}
