using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MainMenuUI : MonoBehaviour
{
    [Header("BGM")]
    [SerializeField] private AudioClip menuBGM;

    [Header("효과음")]
    [SerializeField] private AudioClip buttonClickSFX;

    [Header("UI 참조")]
    [SerializeField] private TextMeshProUGUI goldText;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject shopPanel;
    [SerializeField] private GameObject gameGuidePanel;
    [SerializeField] private GameObject monsterCollectionPanel;
    [SerializeField] private GameObject collectionPanel;      // 음식 도감 팝업 (PDF 기준)
    [SerializeField] private GameObject noticePanel;
    [SerializeField] private TextMeshProUGUI noticeText;
    [SerializeField] private GameObject stageSelectPanel;
    [SerializeField] private GameObject quitConfirmPanel;

    void Start()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetBGMVolume(PlayerPrefs.GetFloat("BGMVolume", 0.7f));
            AudioManager.Instance.SetSFXVolume(PlayerPrefs.GetFloat("SFXVolume", 1.0f));
            AudioManager.Instance.PlayBGM(menuBGM);
        }

        settingsPanel?.SetActive(false);
        shopPanel?.SetActive(false);
        gameGuidePanel?.SetActive(false);
        monsterCollectionPanel?.SetActive(false);
        collectionPanel?.SetActive(false);
        noticePanel?.SetActive(false);
        stageSelectPanel?.SetActive(false);
        quitConfirmPanel?.SetActive(false);

        RefreshGoldDisplay();
    }

    public void RefreshGoldDisplay()
    {
        if (goldText == null || GameDataManager.Instance == null) return;
        goldText.text = $"골드: {GameDataManager.Instance.TotalGold}";
    }

    void PlayClick() => AudioManager.Instance?.PlaySFX(buttonClickSFX);

    void CloseAllPanels()
    {
        settingsPanel?.SetActive(false);
        shopPanel?.SetActive(false);
        gameGuidePanel?.SetActive(false);
        monsterCollectionPanel?.SetActive(false);
        collectionPanel?.SetActive(false);
        noticePanel?.SetActive(false);
        stageSelectPanel?.SetActive(false);
        quitConfirmPanel?.SetActive(false);
    }

    // ── 버튼 OnClick ──────────────────────────────────────────────────────────

    public void OnStartClick()
    {
        PlayClick();
        if (stageSelectPanel != null)
        {
            bool next = !stageSelectPanel.activeSelf;
            CloseAllPanels();
            stageSelectPanel.SetActive(next);
        }
        else
        {
            SceneLoader.LoadWithFade("Game");
        }
    }

    // PDF 기준: 음식 도감은 팝업으로 표시 (별도 씬 없음)
    public void OnFoodCollectionClick()
    {
        PlayClick();
        if (collectionPanel != null)
        {
            bool next = !collectionPanel.activeSelf;
            CloseAllPanels();
            collectionPanel.SetActive(next);
        }
        else ShowNotice("음식 도감은 아직 준비 중입니다!");
    }

    // 하위 호환용 별칭
    public void OnCollectionClick() => OnFoodCollectionClick();

    public void OnMonsterCollectionClick()
    {
        PlayClick();
        if (monsterCollectionPanel != null)
        {
            bool next = !monsterCollectionPanel.activeSelf;
            CloseAllPanels();
            monsterCollectionPanel.SetActive(next);
        }
        else ShowNotice("몬스터 도감은 아직 준비 중입니다!");
    }

    public void OnShopClick()
    {
        PlayClick();
        if (shopPanel != null)
        {
            bool next = !shopPanel.activeSelf;
            CloseAllPanels();
            shopPanel.SetActive(next);
        }
        else ShowNotice("상점은 아직 준비 중입니다!");
    }

    public void OnSettingsClick()
    {
        PlayClick();
        if (settingsPanel == null) return;
        bool next = !settingsPanel.activeSelf;
        CloseAllPanels();
        settingsPanel.SetActive(next);
    }

    public void OnGameGuideClick()
    {
        PlayClick();
        if (gameGuidePanel != null)
        {
            bool next = !gameGuidePanel.activeSelf;
            CloseAllPanels();
            gameGuidePanel.SetActive(next);
        }
        else ShowNotice("게임 설명은 아직 준비 중입니다!");
    }

    public void OnQuitClick()
    {
        PlayClick();
        if (quitConfirmPanel != null)
        {
            bool next = !quitConfirmPanel.activeSelf;
            CloseAllPanels();
            quitConfirmPanel.SetActive(next);
        }
        else
        {
            Application.Quit();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
        }
    }

    public void OnQuitConfirmYes()
    {
        PlayClick();
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    public void OnQuitConfirmNo()
    {
        PlayClick();
        quitConfirmPanel?.SetActive(false);
    }

    void ShowNotice(string message)
    {
        if (noticePanel == null) return;
        if (noticeText != null) noticeText.text = message;
        noticePanel.SetActive(true);
    }

    public void OnNoticePanelClose()
    {
        PlayClick();
        noticePanel?.SetActive(false);
    }
}
