using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

// 기획서 PDF v0.2 기준 골드 계산
//   몬스터 50마리당   1코인
//   보물 상자 1개당  10코인
//   전리품 상자 1개당 50코인
//   플레이 타임 5분당 100코인
// STAGE CLEAR : 생존 시간 30분 이상 / STAGE OVER : 30분 미만
public class ResultUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI stageTitleText;
    [SerializeField] private TextMeshProUGUI survivalTimeText;
    [SerializeField] private TextMeshProUGUI killCountText;
    [SerializeField] private TextMeshProUGUI goldEarnedText;
    [SerializeField] private TextMeshProUGUI goldBreakdownText;

    [Header("버튼")]
    [SerializeField] private Button mainMenuButton;
    [SerializeField] private Button retryButton;

    [Header("연출 설정")]
    [SerializeField] private float delayBetween  = 0.3f; // 항목 사이 간격(초)
    [SerializeField] private float countDuration = 1.0f; // 숫자 올라가는 시간(초)

    void Start()
    {
        // 버튼은 연출 끝날 때까지 비활성화
        SetButtonsActive(false);

        if (GameDataManager.Instance == null)
        {
            SetButtonsActive(true);
            return;
        }
        StartCoroutine(PlayResultSequence());
    }

    private IEnumerator PlayResultSequence()
    {
        var gd = GameDataManager.Instance;

        // 골드 계산
        int fromKills    = gd.LastKillCount / 50;
        int fromTreasure = gd.LastTreasureBoxCount * 10;
        int fromTrophy   = gd.LastTrophyBoxCount * 50;
        int fromPlaytime = (int)(gd.LastSurvivalTime / 60f / 5f) * 100;
        int totalGold    = fromKills + fromTreasure + fromTrophy + fromPlaytime;

        // ① 타이틀 텍스트 (즉시)
        bool isClear = gd.LastSurvivalTime >= 1800f;
        if (stageTitleText != null)
        {
            stageTitleText.text  = isClear ? "STAGE CLEAR" : "STAGE OVER";
            stageTitleText.color = isClear ? new Color(1f, 0.85f, 0.1f) : new Color(0.8f, 0.3f, 0.3f);
        }

        yield return new WaitForSeconds(delayBetween);

        // ② 생존 시간 카운트업
        if (survivalTimeText != null)
            yield return StartCoroutine(CountUpText.Timer(survivalTimeText, gd.LastSurvivalTime, countDuration, "생존 시간  "));

        yield return new WaitForSeconds(delayBetween);

        // ③ 처치 수 카운트업
        if (killCountText != null)
            yield return StartCoroutine(CountUpText.Int(killCountText, gd.LastKillCount, countDuration, "처치 수  "));

        yield return new WaitForSeconds(delayBetween);

        // ④ 획득 골드 카운트업
        if (goldEarnedText != null)
            yield return StartCoroutine(CountUpText.Int(goldEarnedText, totalGold, countDuration, "획득 골드  ", " G"));

        // ⑤ 세부 내역 표시
        if (goldBreakdownText != null)
        {
            goldBreakdownText.text =
                $"처치 {fromKills}G  |  보물상자 {fromTreasure}G" +
                $"\n전리품 {fromTrophy}G  |  생존시간 {fromPlaytime}G";
        }

        // 영구 골드 합산은 연출 끝난 후에
        gd.AddGold(totalGold);

        yield return new WaitForSeconds(delayBetween);

        // ⑥ 버튼 등장
        SetButtonsActive(true);
    }

    private void SetButtonsActive(bool active)
    {
        if (mainMenuButton != null) mainMenuButton.gameObject.SetActive(active);
        if (retryButton    != null) retryButton.gameObject.SetActive(active);
    }

    public void OnReturnToMenuClick() => SceneLoader.LoadWithFade("MainMenu");
    public void OnRetryClick()        => SceneLoader.LoadWithFade("Game");
}
