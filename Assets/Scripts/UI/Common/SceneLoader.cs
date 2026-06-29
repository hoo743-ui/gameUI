using UnityEngine.SceneManagement;

// MonoBehaviour를 상속받지 않는 순수 static 클래스
// 씬 어디서든 SceneLoader.LoadWithFade("MainMenu") 처럼 바로 호출 가능
public static class SceneLoader
{
    // 페이드 없이 즉시 전환 (필요할 때만 사용)
    public static void Load(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    // 페이드인/아웃 효과와 함께 전환 (일반적으로 이걸 사용)
    public static void LoadWithFade(string sceneName)
    {
        if (UIManager.Instance != null)
            UIManager.Instance.LoadSceneWithFade(sceneName);
        else
            Load(sceneName);
    }
}
