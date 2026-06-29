using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;

// Tools/UI Setup/Wire Monster Collection Connections
// MonsterCollectionButton onClick + MainMenuUI.monsterCollectionPanel 연결
public static class MonsterCollectionWire
{
    [MenuItem("Tools/UI Setup/Wire Monster Collection Connections")]
    public static void Run()
    {
        var canvasGO = GameObject.Find("Canvas");
        if (canvasGO == null) { Debug.LogError("Canvas를 찾을 수 없습니다."); return; }

        var mainMenuUI = canvasGO.GetComponent<MainMenuUI>();
        if (mainMenuUI == null) { Debug.LogError("MainMenuUI가 없습니다."); return; }

        // ── 1. MainMenuUI.monsterCollectionPanel 연결 ────────────────────────
        var panelTF = canvasGO.transform.Find("MonsterCollectionPanel");
        if (panelTF == null) { Debug.LogError("MonsterCollectionPanel을 찾을 수 없습니다."); return; }

        var so = new SerializedObject(mainMenuUI);
        var prop = so.FindProperty("monsterCollectionPanel");
        if (prop != null)
        {
            prop.objectReferenceValue = panelTF.gameObject;
            so.ApplyModifiedProperties();
            Debug.Log("  ✓ MainMenuUI.monsterCollectionPanel 연결 완료");
        }
        else
        {
            Debug.LogError("monsterCollectionPanel 필드를 찾을 수 없습니다. MainMenuUI.cs를 확인하세요.");
        }

        // ── 2. MonsterCollectionButton onClick 연결 ──────────────────────────
        var btnTF = canvasGO.transform.Find("MonsterCollectionButton");
        if (btnTF != null)
        {
            var btn = btnTF.GetComponent<Button>();
            if (btn != null)
            {
                // 기존 리스너 제거 후 재연결 (중복 방지)
                btn.onClick.RemoveAllListeners();
                UnityEventTools.AddPersistentListener(btn.onClick, mainMenuUI.OnMonsterCollectionClick);
                EditorUtility.SetDirty(btn);
                Debug.Log("  ✓ MonsterCollectionButton.onClick 연결 완료");
            }
        }
        else
        {
            Debug.LogWarning("MonsterCollectionButton이 없습니다. 버튼을 먼저 생성하세요.");
        }

        // ── 3. ShopButton onClick 확인 ───────────────────────────────────────
        var shopBtnTF = canvasGO.transform.Find("ShopButton");
        if (shopBtnTF != null)
        {
            var shopBtn = shopBtnTF.GetComponent<Button>();
            if (shopBtn != null && shopBtn.onClick.GetPersistentEventCount() == 0)
            {
                UnityEventTools.AddPersistentListener(shopBtn.onClick, mainMenuUI.OnShopClick);
                EditorUtility.SetDirty(shopBtn);
                Debug.Log("  ✓ ShopButton.onClick 연결 완료");
            }
        }

        EditorSceneManager.MarkSceneDirty(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene());

        Debug.Log("✅ 연결 완료! Ctrl+S 저장 후 Play 모드에서 확인하세요.");
    }
}
