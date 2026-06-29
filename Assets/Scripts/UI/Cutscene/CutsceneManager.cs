using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;

public class CutsceneManager : MonoBehaviour
{
    [Header("UI 참조")]
    [SerializeField] private Image           bgImage;
    [SerializeField] private Image           sceneImage;
    [SerializeField] private TextMeshProUGUI subtitleText;
    [SerializeField] private TextMeshProUGUI clickPromptText;
    [SerializeField] private TextMeshProUGUI sceneNumberText;
    [SerializeField] private Image           fadePanel;

    [Header("이미지 슬롯 — 아트 완성 후 Inspector에서 드래그")]
    [SerializeField] private Sprite scene1Sprite;  // Scene 1: 좌절하는 주인공 (거울 앞)
    [SerializeField] private Sprite scene2Sprite;  // Scene 2: 분노하는 주인공 (몬스터들을 보며)
    [SerializeField] private Sprite scene3Sprite;  // Scene 3: 음식 준비하는 주인공

    [Header("설정")]
    [SerializeField] private float fadeDuration   = 0.5f;
    [SerializeField] private float autoAdvanceTime = 0f;   // 0 = 클릭으로만 진행

    // 각 장면 자막
    private static readonly string[] Subtitles =
    {
        "거울 앞에 선 주인공.\n비실비실한 자신의 모습에 주먹을 쥔다.",
        "저 멀리, 근육질 몬스터들이 활개를 치고 있다.\n주인공의 눈에 분노의 불꽃이 타오른다.",
        "\"그래... 음식으로 저 녀석들을 타락시키면 돼.\"\n주인공은 음식 재료를 챙기기 시작한다."
    };

    private int   _currentScene = 0;
    private bool  _isTransitioning = false;

    void Start()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayBGM(null);

        fadePanel.color = Color.black;
        ShowScene(0, instant: true);
        StartCoroutine(FadeIn());
    }

    void Update()
    {
        if (_isTransitioning) return;
        bool clicked = (Mouse.current != null    && Mouse.current.leftButton.wasPressedThisFrame)
                    || (Keyboard.current != null && (Keyboard.current.spaceKey.wasPressedThisFrame
                                                  || Keyboard.current.enterKey.wasPressedThisFrame));
        if (clicked) AdvanceScene();
    }

    public void OnSkipClick()
    {
        if (_isTransitioning) return;
        StartCoroutine(EndCutscene());
    }

    void AdvanceScene()
    {
        if (_currentScene < Subtitles.Length - 1)
            StartCoroutine(TransitionToScene(_currentScene + 1));
        else
            StartCoroutine(EndCutscene());
    }

    void ShowScene(int index, bool instant = false)
    {
        if (index < 0 || index >= Subtitles.Length) return;

        _currentScene = index;

        // 이미지 슬롯 — 스프라이트 있으면 표시, 없으면 플레이스홀더
        Sprite sprite = index == 0 ? scene1Sprite : index == 1 ? scene2Sprite : scene3Sprite;
        if (sceneImage != null)
        {
            sceneImage.sprite         = sprite;
            sceneImage.color          = sprite != null ? Color.white : GetPlaceholderColor(index);
            sceneImage.preserveAspect = sprite != null;

            // PlaceholderLabel — 스프라이트 없을 때만 표시
            var label = sceneImage.transform.Find("PlaceholderLabel");
            if (label != null)
            {
                label.gameObject.SetActive(sprite == null);
                var labelTMP = label.GetComponent<TMPro.TextMeshProUGUI>();
                if (labelTMP != null && sprite == null)
                {
                    string[] sceneDescs = {
                        "[ Scene 1 ]\n좌절하는 주인공\n\n아트 에셋 연결 후 자동 교체됩니다",
                        "[ Scene 2 ]\n분노하는 주인공\n\n아트 에셋 연결 후 자동 교체됩니다",
                        "[ Scene 3 ]\n음식 준비하는 주인공\n\n아트 에셋 연결 후 자동 교체됩니다"
                    };
                    labelTMP.text = sceneDescs[index];
                }
            }
        }

        // 자막
        if (subtitleText != null)
            subtitleText.text = Subtitles[index];

        // 씬 번호
        if (sceneNumberText != null)
            sceneNumberText.text = $"{index + 1} / {Subtitles.Length}";

        // 클릭 안내
        if (clickPromptText != null)
            clickPromptText.text = index < Subtitles.Length - 1
                ? "클릭 또는 Space로 다음 장면"
                : "클릭 또는 Space로 게임 시작";
    }

    IEnumerator TransitionToScene(int nextIndex)
    {
        _isTransitioning = true;
        yield return StartCoroutine(FadeOut());
        ShowScene(nextIndex);
        yield return StartCoroutine(FadeIn());
        _isTransitioning = false;
    }

    IEnumerator EndCutscene()
    {
        _isTransitioning = true;
        yield return StartCoroutine(FadeOut());
        SceneLoader.Load("Game");
    }

    IEnumerator FadeIn()
    {
        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            fadePanel.color = new Color(0f, 0f, 0f, 1f - Mathf.Clamp01(t / fadeDuration));
            yield return null;
        }
        fadePanel.color = new Color(0f, 0f, 0f, 0f);
    }

    IEnumerator FadeOut()
    {
        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            fadePanel.color = new Color(0f, 0f, 0f, Mathf.Clamp01(t / fadeDuration));
            yield return null;
        }
        fadePanel.color = Color.black;
    }

    // 아트 없을 때 장면 구분용 플레이스홀더 색상
    static Color GetPlaceholderColor(int index)
    {
        switch (index)
        {
            case 0: return new Color(0.15f, 0.15f, 0.25f);  // 어두운 파랑 — 거울 앞 좌절
            case 1: return new Color(0.25f, 0.10f, 0.10f);  // 어두운 빨강 — 분노
            case 2: return new Color(0.10f, 0.20f, 0.10f);  // 어두운 초록 — 음식 준비
            default: return new Color(0.1f, 0.1f, 0.1f);
        }
    }
}
