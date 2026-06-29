using UnityEngine;
using TMPro;
using System.Collections;

// 숫자가 0에서 목표값까지 올라가는 연출 유틸
// 사용법: StartCoroutine(CountUpText.Int(text, 350, 1.2f, "획득 골드  ", " G"));
public static class CountUpText
{
    // 정수 카운트업
    public static IEnumerator Int(TextMeshProUGUI text, int target, float duration,
                                   string prefix = "", string suffix = "")
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            int current = Mathf.RoundToInt(Mathf.Lerp(0, target, Mathf.SmoothStep(0f, 1f, elapsed / duration)));
            text.text = prefix + current + suffix;
            yield return null;
        }
        text.text = prefix + target + suffix;
    }

    // 시간(초) 카운트업 → MM:SS 형식
    public static IEnumerator Timer(TextMeshProUGUI text, float targetSeconds, float duration,
                                    string prefix = "")
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float current = Mathf.Lerp(0, targetSeconds, Mathf.SmoothStep(0f, 1f, elapsed / duration));
            int min = (int)(current / 60);
            int sec = (int)(current % 60);
            text.text = prefix + $"{min:00}:{sec:00}";
            yield return null;
        }
        int fMin = (int)(targetSeconds / 60);
        int fSec = (int)(targetSeconds % 60);
        text.text = prefix + $"{fMin:00}:{fSec:00}";
    }
}
