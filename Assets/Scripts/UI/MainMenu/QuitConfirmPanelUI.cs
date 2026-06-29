using UnityEngine;

public class QuitConfirmPanelUI : MonoBehaviour
{
    public void OnConfirmClick()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    public void OnCancelClick()
    {
        gameObject.SetActive(false);
    }
}
