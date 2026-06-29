using UnityEngine;

public class TitleUI : MonoBehaviour
{
    [SerializeField] private AudioClip titleBGM; // Inspector에서 BGM 클립 연결

    void Start()
    {
        AudioManager.Instance?.PlayBGM(titleBGM);
    }

    // "시작" 버튼의 OnClick()에 연결
    public void OnStartButtonClick()
    {
        SceneLoader.LoadWithFade("MainMenu");
    }
}
