using UnityEngine;
using UnityEngine.UI;
using TMPro;

// PDF 기획서 v0.2 기준:
//   잠금 상태  → "해금 X,XXX G" 버튼 (코인 소모)
//   해금 완료  → "시작 무기 X,XXX G" 버튼 (코인 소모)
//   설정 완료  → "설정 완료" 버튼 (비활성화, 재클릭 시 해제)
public class CollectionItemUI : MonoBehaviour
{
    [Header("카드 UI 연결")]
    [SerializeField] private Image           iconImage;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI descriptionText;
    [SerializeField] private Button          actionButton;
    [SerializeField] private TextMeshProUGUI actionButtonText;
    [SerializeField] private Image           actionButtonImage;

    [Header("미해금 오버레이")]
    [SerializeField] private GameObject lockedOverlay;

    private int _index;
    private bool _isUnlocked;
    private int  _unlockCost;
    private int  _startCost;
    private System.Action<int> _onAction;

    public void Setup(string itemName, string description, bool unlocked, Sprite icon,
                      bool isBasicIngredient, int index,
                      int unlockCost, int startCost,
                      System.Action<int> onActionClick)
    {
        _index      = index;
        _isUnlocked = unlocked;
        _unlockCost = unlockCost;
        _startCost  = startCost;
        _onAction   = onActionClick;

        if (nameText)        nameText.text        = unlocked ? itemName    : "???";
        if (descriptionText) descriptionText.text = unlocked ? description : "미해금 항목입니다.";

        if (iconImage)
        {
            iconImage.sprite = icon;
            if (unlocked)
            {
                // 해금 완료: 아이콘 있으면 컬러, 없으면 회색 플레이스홀더
                iconImage.color = (icon != null) ? Color.white : new Color(0.45f, 0.45f, 0.5f);
            }
            else
            {
                // 미해금: 아이콘 있으면 형태가 보이는 어두운 실루엣, 없으면 완전 검정
                iconImage.color = (icon != null) ? new Color(0.18f, 0.18f, 0.22f, 1f)
                                                 : new Color(0.08f, 0.08f, 0.10f, 1f);
            }
        }

        if (lockedOverlay != null) lockedOverlay.SetActive(!unlocked);

        if (actionButton != null)
        {
            bool showBtn = isBasicIngredient;
            actionButton.gameObject.SetActive(showBtn);
            if (showBtn)
            {
                actionButton.onClick.RemoveAllListeners();
                actionButton.onClick.AddListener(() => _onAction?.Invoke(_index));
                RefreshButtonState();
            }
        }
    }

    public void RefreshButtonState()
    {
        if (actionButton == null || !actionButton.gameObject.activeSelf) return;

        int gold = GameDataManager.Instance?.TotalGold ?? 0;
        bool isCurrentStart = GameDataManager.Instance?.StartingWeaponIndex == _index;

        if (!_isUnlocked)
        {
            bool canAfford = gold >= _unlockCost;
            SetButtonStyle(
                canAfford ? new Color(0.45f, 0.28f, 0.10f) : new Color(0.3f, 0.3f, 0.3f),
                canAfford ? $"해금  -{_unlockCost:N0} G" : "코인 부족");
            actionButton.interactable = canAfford;
        }
        else if (isCurrentStart)
        {
            SetButtonStyle(new Color(0.1f, 0.35f, 0.6f), "설정 완료 (해제)");
            actionButton.interactable = true;
        }
        else
        {
            bool canAfford = gold >= _startCost;
            SetButtonStyle(
                canAfford ? new Color(0.15f, 0.5f, 0.25f) : new Color(0.3f, 0.3f, 0.3f),
                canAfford ? $"시작 무기  -{_startCost:N0} G" : "코인 부족");
            actionButton.interactable = canAfford;
        }
    }

    void SetButtonStyle(Color bg, string label)
    {
        if (actionButtonImage) actionButtonImage.color = bg;
        if (actionButtonText)  actionButtonText.text   = label;
    }
}
