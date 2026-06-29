using UnityEngine;

// RuntimeInitializeOnLoadMethod: 게임이 시작될 때 Unity가 자동으로 호출해주는 특수 속성
// BeforeSceneLoad: 씬이 로드되기도 전에 실행 → 어떤 씬에서 시작해도 항상 매니저가 먼저 생김
public static class GameManagers
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Init()
    {
        GameObject go = new GameObject("[Managers]");
        go.AddComponent<GameDataManager>();
        go.AddComponent<AudioManager>();
        go.AddComponent<UIManager>();
        Object.DontDestroyOnLoad(go); // 씬 전환해도 파괴되지 않음
    }
}
