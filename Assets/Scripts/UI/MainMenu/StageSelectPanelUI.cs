using UnityEngine;
using UnityEngine.UI;
using TMPro;

// 기획서 3.1~3.2 기준: 스테이지 선택
// 해금 조건: 숲(항상 해금) → 이전 스테이지 클리어 시 순서대로 해금
public class StageSelectPanelUI : MonoBehaviour
{
    [System.Serializable]
    public struct StageSlot
    {
        public Image           bgImage;
        public Image           iconImage;
        public TextMeshProUGUI nameText;
        public TextMeshProUGUI subtitleText;
        public TextMeshProUGUI descriptionText;
        public Button          startButton;
        public GameObject      lockedOverlay;
    }

    [Header("스테이지 슬롯 (4개)")]
    [SerializeField] private StageSlot[] slots = new StageSlot[4];

    [Header("스테이지 아이콘 (아트 완성 후 연결)")]
    [SerializeField] private Sprite[] stageIcons = new Sprite[4];

    // ── 기획서 스테이지 데이터 ────────────────────────────────────────────────
    private static readonly string[] StageSubtitles = { "Stage 1", "Stage 2", "Stage 3", "Stage 4" };
    private static readonly string[] StageDescriptions =
    {
        "자연 속 숲에서\n고블린과 오크의\n물결을 헤쳐나가라!",
        "어두운 동굴 속\n박쥐와 광부들의\n공격을 막아내라!",
        "뜨거운 사막에서\n검투사와 미라의\n난공을 돌파하라!",
        "얼어붙은 설원에서\n야만전사와 골렘의\n포위를 뚫어라!"
    };
    private static readonly Color[] StageBgColors =
    {
        new Color(0.10f, 0.35f, 0.13f, 1f),  // 숲  — 진초록
        new Color(0.10f, 0.10f, 0.20f, 1f),  // 동굴 — 어두운 청회색
        new Color(0.42f, 0.26f, 0.05f, 1f),  // 사막 — 황토
        new Color(0.12f, 0.25f, 0.46f, 1f),  // 설원 — 차가운 파랑
    };

    void OnEnable() => RefreshSlots();

    void RefreshSlots()
    {
        bool[] stageUnlocked = GameDataManager.Instance?.StageUnlocked
                               ?? new bool[] { true, false, false, false };

        for (int i = 0; i < slots.Length; i++)
        {
            bool locked = !stageUnlocked[i];
            string stageName = i < GameDataManager.StageNames.Length
                               ? GameDataManager.StageNames[i] : $"Stage {i + 1}";

            if (slots[i].bgImage != null)
                slots[i].bgImage.color = locked
                    ? new Color(0.10f, 0.10f, 0.13f, 1f)
                    : StageBgColors[i];

            if (slots[i].nameText != null)
                slots[i].nameText.text = stageName;

            if (slots[i].subtitleText != null)
                slots[i].subtitleText.text = StageSubtitles[i];

            if (slots[i].descriptionText != null)
                slots[i].descriptionText.text = locked ? "이전 스테이지를 클리어하면 해금됩니다." : StageDescriptions[i];

            if (slots[i].iconImage != null)
            {
                slots[i].iconImage.sprite = (stageIcons != null && i < stageIcons.Length)
                                            ? stageIcons[i] : null;
                slots[i].iconImage.color  = locked ? new Color(0.22f, 0.22f, 0.25f, 1f) : Color.white;
            }

            if (slots[i].startButton != null)
            {
                slots[i].startButton.interactable = !locked;
                slots[i].startButton.onClick.RemoveAllListeners();

                if (!locked)
                {
                    int idx = i;
                    slots[i].startButton.onClick.AddListener(() => OnStageStart(idx));
                }
            }

            if (slots[i].lockedOverlay != null)
                slots[i].lockedOverlay.SetActive(locked);
        }
    }

    void OnStageStart(int index)
    {
        // 선택한 스테이지 저장 후 게임 씬 이동
        GameDataManager.Instance?.SetSelectedStage(index);
        SceneLoader.LoadWithFade("Game");
    }

    public void OnCloseClick() => gameObject.SetActive(false);
}
