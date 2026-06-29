using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement;

// Canvas: UI 요소들을 담는 컨테이너. 이 스크립트는 검은 패널을 코드로 자동 생성해서 페이드 효과를 냄
public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    private Image _fadeImage;
    public float defaultFadeDuration = 0.4f;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        CreateFadePanel();
    }

    void CreateFadePanel()
    {
        // 화면 전체를 덮는 검은 패널 자동 생성
        GameObject canvasGO = new GameObject("FadeCanvas");
        canvasGO.transform.SetParent(transform);

        Canvas canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode   = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 9999; // 항상 최상단

        canvasGO.AddComponent<CanvasScaler>();
        canvasGO.AddComponent<GraphicRaycaster>();

        GameObject imgGO = new GameObject("FadeImage");
        imgGO.transform.SetParent(canvas.transform, false);

        _fadeImage = imgGO.AddComponent<Image>();
        _fadeImage.color         = Color.clear; // 처음엔 완전 투명
        _fadeImage.raycastTarget = false;

        // 화면 전체를 꽉 채우도록 설정
        RectTransform rt = _fadeImage.rectTransform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    // 페이드와 함께 씬 전환 (SceneLoader에서 호출)
    public void LoadSceneWithFade(string sceneName)
    {
        StartCoroutine(FadeAndLoad(sceneName));
    }

    private IEnumerator FadeAndLoad(string sceneName)
    {
        yield return StartCoroutine(Fade(0f, 1f, defaultFadeDuration)); // 어두워짐
        SceneManager.LoadScene(sceneName);
        yield return StartCoroutine(Fade(1f, 0f, defaultFadeDuration)); // 밝아짐
    }

    // 외부에서 직접 페이드 효과만 쓰고 싶을 때
    public IEnumerator FadeOut(float duration = -1f)
    {
        if (duration < 0) duration = defaultFadeDuration;
        yield return StartCoroutine(Fade(0f, 1f, duration));
    }

    public IEnumerator FadeIn(float duration = -1f)
    {
        if (duration < 0) duration = defaultFadeDuration;
        yield return StartCoroutine(Fade(1f, 0f, duration));
    }

    private IEnumerator Fade(float from, float to, float duration)
    {
        Color c = _fadeImage.color;
        float elapsed = 0f;
        _fadeImage.raycastTarget = true; // 페이드 중 클릭 차단

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            c.a = Mathf.Lerp(from, to, elapsed / duration);
            _fadeImage.color = c;
            yield return null;
        }

        c.a = to;
        _fadeImage.color         = c;
        _fadeImage.raycastTarget = (to > 0.5f); // 화면이 검으면 클릭 차단 유지
    }
}
