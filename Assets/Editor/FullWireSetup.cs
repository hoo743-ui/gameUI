using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using TMPro;

// Tools/UI Setup/Wire All Connections (Full)
// MainMenu 씬에서 실행 — 모든 Inspector 연결 + 버튼 onClick 한 번에 처리
public static class FullWireSetup
{
    [MenuItem("Tools/UI Setup/Wire All Connections (Full)")]
    public static void Run()
    {
        var canvasGO = GameObject.Find("Canvas");
        if (canvasGO == null) { Debug.LogError("Canvas를 찾을 수 없습니다. MainMenu 씬을 열고 실행하세요."); return; }

        var mainMenuUI = canvasGO.GetComponent<MainMenuUI>();
        if (mainMenuUI == null) { Debug.LogError("MainMenuUI가 없습니다."); return; }

        WireMainMenuUI(canvasGO, mainMenuUI);
        WireMonsterCollectionPanel(canvasGO, mainMenuUI);
        WireStageSelectPanel(canvasGO);
        WireSettingsPanel(canvasGO);
        WireShopPanel(canvasGO, mainMenuUI);
        WireQuitConfirmPanel(canvasGO, mainMenuUI);
        WireNoticePanel(canvasGO, mainMenuUI);

        EditorSceneManager.MarkSceneDirty(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene());

        Debug.Log("✅ 전체 연결 완료! Ctrl+S 저장 후 Play 모드에서 확인하세요.");
    }

    // ── MainMenuUI 필드 + 메인 버튼 onClick ──────────────────────────────────
    static void WireMainMenuUI(GameObject canvasGO, MainMenuUI mainMenuUI)
    {
        var so = new SerializedObject(mainMenuUI);

        WireField(so, "goldText",              canvasGO.transform.Find("GoldText")?.GetComponent<TextMeshProUGUI>());
        WireField(so, "settingsPanel",         canvasGO.transform.Find("SettingsPanel")?.gameObject);
        WireField(so, "shopPanel",             canvasGO.transform.Find("ShopPanel")?.gameObject);
        WireField(so, "gameGuidePanel",        canvasGO.transform.Find("GameGuidePanel")?.gameObject);
        WireField(so, "monsterCollectionPanel",canvasGO.transform.Find("MonsterCollectionPanel")?.gameObject);
        WireField(so, "stageSelectPanel",      canvasGO.transform.Find("StageSelectPanel")?.gameObject);
        WireField(so, "quitConfirmPanel",      canvasGO.transform.Find("QuitConfirmPanel")?.gameObject);
        WireField(so, "noticePanel",           canvasGO.transform.Find("NoticePanel")?.gameObject);

        // noticeText — NoticePanel 자식 중 첫 TMP
        var noticePanelTF = canvasGO.transform.Find("NoticePanel");
        if (noticePanelTF != null)
            WireField(so, "noticeText", noticePanelTF.GetComponentInChildren<TextMeshProUGUI>(true));

        so.ApplyModifiedProperties();
        EditorUtility.SetDirty(mainMenuUI);
        Debug.Log("  ✓ MainMenuUI 필드 연결");

        // 버튼 onClick
        WireBtn(canvasGO, "StartButton",              mainMenuUI.OnStartClick);
        WireBtn(canvasGO, "CollectionButton",         mainMenuUI.OnFoodCollectionClick);
        WireBtn(canvasGO, "MonsterCollectionButton",  mainMenuUI.OnMonsterCollectionClick);
        WireBtn(canvasGO, "ShopButton",               mainMenuUI.OnShopClick);
        WireBtn(canvasGO, "SettingsButton",           mainMenuUI.OnSettingsClick);
        WireBtn(canvasGO, "GameGuideButton",          mainMenuUI.OnGameGuideClick);
        WireBtn(canvasGO, "QuitButton",               mainMenuUI.OnQuitClick);
    }

    // ── MonsterCollectionPanelUI 내부 필드 + 닫기 버튼 ───────────────────────
    static void WireMonsterCollectionPanel(GameObject canvasGO, MainMenuUI mainMenuUI)
    {
        var panelTF = canvasGO.transform.Find("MonsterCollectionPanel");
        if (panelTF == null) { Debug.LogWarning("MonsterCollectionPanel 없음"); return; }

        var script = panelTF.GetComponent<MonsterCollectionPanelUI>();
        if (script == null) { Debug.LogWarning("MonsterCollectionPanelUI 없음"); return; }

        var so = new SerializedObject(script);

        WireField(so, "listParent",       panelTF.Find("InnerPanel/ScrollView/Viewport/Content"));
        WireField(so, "detailSection",    panelTF.Find("InnerPanel/DetailSection")?.gameObject);
        WireField(so, "detailIconImage",  panelTF.Find("InnerPanel/DetailSection/IconArea/IconImage")?.GetComponent<Image>());
        WireField(so, "detailNameText",   panelTF.Find("InnerPanel/DetailSection/NameText")?.GetComponent<TextMeshProUGUI>());
        WireField(so, "detailStageText",  panelTF.Find("InnerPanel/DetailSection/StageText")?.GetComponent<TextMeshProUGUI>());
        WireField(so, "detailDescText",   panelTF.Find("InnerPanel/DetailSection/DescText")?.GetComponent<TextMeshProUGUI>());
        WireField(so, "detailKillCountText",panelTF.Find("InnerPanel/DetailSection/KillCountText")?.GetComponent<TextMeshProUGUI>());
        WireField(so, "detailDropItemText", panelTF.Find("InnerPanel/DetailSection/DropItemText")?.GetComponent<TextMeshProUGUI>());

        so.ApplyModifiedProperties();
        EditorUtility.SetDirty(script);
        Debug.Log("  ✓ MonsterCollectionPanelUI 내부 필드 연결");

        // MainMenuUI.monsterCollectionPanel도 연결
        var mso = new SerializedObject(mainMenuUI);
        WireField(mso, "monsterCollectionPanel", panelTF.gameObject);
        mso.ApplyModifiedProperties();

        // 닫기 버튼
        var closeBtn = panelTF.Find("InnerPanel/TitleBar/CloseButton")?.GetComponent<Button>();
        if (closeBtn != null)
        {
            closeBtn.onClick.RemoveAllListeners();
            UnityEventTools.AddPersistentListener(closeBtn.onClick, script.OnCloseClick);
            EditorUtility.SetDirty(closeBtn);
            Debug.Log("  ✓ MonsterCollectionPanel 닫기 버튼 연결");
        }
    }

    // ── StageSelectPanelUI slots 배열 + 닫기 버튼 ────────────────────────────
    static void WireStageSelectPanel(GameObject canvasGO)
    {
        var panelTF = canvasGO.transform.Find("StageSelectPanel");
        if (panelTF == null) { Debug.LogWarning("StageSelectPanel 없음"); return; }

        var script = panelTF.GetComponent<StageSelectPanelUI>();
        if (script == null) { Debug.LogWarning("StageSelectPanelUI 없음"); return; }

        var so = new SerializedObject(script);
        var slotsArray = so.FindProperty("slots");
        slotsArray.arraySize = 4;

        var stageFolderNames = new[] { "Stage_0_숲", "Stage_1_동굴", "Stage_2_사막", "Stage_3_설원" };
        for (int i = 0; i < 4; i++)
        {
            var stageTF = panelTF.Find("InnerPanel/StageGrid/" + stageFolderNames[i]);
            if (stageTF == null) { Debug.LogWarning($"스테이지 슬롯 없음: {stageFolderNames[i]}"); continue; }

            var slotProp = slotsArray.GetArrayElementAtIndex(i);
            SetStructField(slotProp, "bgImage",        stageTF.GetComponent<Image>());
            SetStructField(slotProp, "iconImage",      stageTF.Find("IconImage")?.GetComponent<Image>());
            SetStructField(slotProp, "nameText",       stageTF.Find("NameText")?.GetComponent<TextMeshProUGUI>());
            SetStructField(slotProp, "subtitleText",   stageTF.Find("SubtitleText")?.GetComponent<TextMeshProUGUI>());
            SetStructField(slotProp, "descriptionText",stageTF.Find("DescriptionText")?.GetComponent<TextMeshProUGUI>());
            SetStructField(slotProp, "startButton",    stageTF.Find("StartButton")?.GetComponent<Button>());
            // lockedOverlay는 없으므로 null (코드에서 ?. 처리)
        }

        so.ApplyModifiedProperties();
        EditorUtility.SetDirty(script);
        Debug.Log("  ✓ StageSelectPanelUI slots 연결");

        // 닫기 버튼
        var closeBtn = panelTF.Find("InnerPanel/CloseButton")?.GetComponent<Button>();
        if (closeBtn != null)
        {
            closeBtn.onClick.RemoveAllListeners();
            UnityEventTools.AddPersistentListener(closeBtn.onClick, script.OnCloseClick);
            EditorUtility.SetDirty(closeBtn);
            Debug.Log("  ✓ StageSelectPanel 닫기 버튼 연결");
        }
    }

    // ── SettingsPanelUI 슬라이더 연결 ────────────────────────────────────────
    static void WireSettingsPanel(GameObject canvasGO)
    {
        var panelTF = canvasGO.transform.Find("SettingsPanel");
        if (panelTF == null) { Debug.LogWarning("SettingsPanel 없음"); return; }

        var script = panelTF.GetComponentInChildren<SettingsPanelUI>(true);
        if (script == null) { Debug.LogWarning("SettingsPanelUI 없음"); return; }

        // BGMSlider, SFXSlider 자동 탐색
        var bgmSlider = FindInChildren<Slider>(panelTF, "BGMSlider");
        var sfxSlider = FindInChildren<Slider>(panelTF, "SFXSlider");

        var so = new SerializedObject(script);
        if (bgmSlider != null) WireField(so, "bgmSlider", bgmSlider);
        if (sfxSlider != null) WireField(so, "sfxSlider", sfxSlider);
        so.ApplyModifiedProperties();
        EditorUtility.SetDirty(script);

        // 슬라이더 onValueChanged
        if (bgmSlider != null)
        {
            bgmSlider.onValueChanged.RemoveAllListeners();
            UnityEventTools.AddPersistentListener(bgmSlider.onValueChanged, script.OnBGMSliderChanged);
            EditorUtility.SetDirty(bgmSlider);
        }
        if (sfxSlider != null)
        {
            sfxSlider.onValueChanged.RemoveAllListeners();
            UnityEventTools.AddPersistentListener(sfxSlider.onValueChanged, script.OnSFXSliderChanged);
            EditorUtility.SetDirty(sfxSlider);
        }

        // 닫기 버튼
        var closeBtn = FindInChildren<Button>(panelTF, "CloseButton");
        if (closeBtn != null)
        {
            closeBtn.onClick.RemoveAllListeners();
            UnityEventTools.AddPersistentListener(closeBtn.onClick, script.OnCloseClick);
            EditorUtility.SetDirty(closeBtn);
        }

        Debug.Log("  ✓ SettingsPanelUI 연결");
    }

    // ── ShopPanelUI mainMenuUI 참조 연결 ─────────────────────────────────────
    static void WireShopPanel(GameObject canvasGO, MainMenuUI mainMenuUI)
    {
        var panelTF = canvasGO.transform.Find("ShopPanel");
        if (panelTF == null) { Debug.LogWarning("ShopPanel 없음"); return; }

        var script = panelTF.GetComponent<ShopPanelUI>();
        if (script == null) { Debug.LogWarning("ShopPanelUI 없음"); return; }

        var so = new SerializedObject(script);
        WireField(so, "mainMenuUI", mainMenuUI);
        so.ApplyModifiedProperties();
        EditorUtility.SetDirty(script);

        // 닫기 버튼
        var closeBtn = FindInChildren<Button>(panelTF, "CloseButton");
        if (closeBtn != null)
        {
            closeBtn.onClick.RemoveAllListeners();
            UnityEventTools.AddPersistentListener(closeBtn.onClick, script.OnCloseClick);
            EditorUtility.SetDirty(closeBtn);
        }

        Debug.Log("  ✓ ShopPanelUI mainMenuUI 연결");
    }

    // ── QuitConfirmPanel 버튼 연결 ────────────────────────────────────────────
    static void WireQuitConfirmPanel(GameObject canvasGO, MainMenuUI mainMenuUI)
    {
        var panelTF = canvasGO.transform.Find("QuitConfirmPanel");
        if (panelTF == null) { Debug.LogWarning("QuitConfirmPanel 없음"); return; }

        // YesButton
        var yesBtn = FindInChildren<Button>(panelTF, "YesButton");
        if (yesBtn != null)
        {
            yesBtn.onClick.RemoveAllListeners();
            UnityEventTools.AddPersistentListener(yesBtn.onClick, mainMenuUI.OnQuitConfirmYes);
            EditorUtility.SetDirty(yesBtn);
        }

        // NoButton
        var noBtn = FindInChildren<Button>(panelTF, "NoButton");
        if (noBtn != null)
        {
            noBtn.onClick.RemoveAllListeners();
            UnityEventTools.AddPersistentListener(noBtn.onClick, mainMenuUI.OnQuitConfirmNo);
            EditorUtility.SetDirty(noBtn);
        }

        Debug.Log("  ✓ QuitConfirmPanel 버튼 연결");
    }

    // ── NoticePanel 닫기 버튼 ────────────────────────────────────────────────
    static void WireNoticePanel(GameObject canvasGO, MainMenuUI mainMenuUI)
    {
        var panelTF = canvasGO.transform.Find("NoticePanel");
        if (panelTF == null) { Debug.LogWarning("NoticePanel 없음"); return; }

        var closeBtn = FindInChildren<Button>(panelTF, "CloseButton");
        if (closeBtn != null)
        {
            closeBtn.onClick.RemoveAllListeners();
            UnityEventTools.AddPersistentListener(closeBtn.onClick, mainMenuUI.OnNoticePanelClose);
            EditorUtility.SetDirty(closeBtn);
        }

        Debug.Log("  ✓ NoticePanel 닫기 버튼 연결");
    }

    // ── 헬퍼 ────────────────────────────────────────────────────────────────

    static void WireField(SerializedObject so, string propName, Object obj)
    {
        var prop = so.FindProperty(propName);
        if (prop != null)
            prop.objectReferenceValue = obj;
        else
            Debug.LogWarning($"  프로퍼티 없음: {propName}");
    }

    static void SetStructField(SerializedProperty parentProp, string childName, Object obj)
    {
        var prop = parentProp.FindPropertyRelative(childName);
        if (prop != null)
            prop.objectReferenceValue = obj;
        else
            Debug.LogWarning($"  struct 필드 없음: {childName}");
    }

    // canvasGO 직접 자식에서 Button 찾기
    static void WireBtn(GameObject canvasGO, string childName, UnityEngine.Events.UnityAction action)
    {
        var tf = canvasGO.transform.Find(childName);
        if (tf == null) { Debug.LogWarning($"  버튼 없음: {childName}"); return; }
        var btn = tf.GetComponent<Button>();
        if (btn == null) { Debug.LogWarning($"  Button 컴포넌트 없음: {childName}"); return; }
        btn.onClick.RemoveAllListeners();
        UnityEventTools.AddPersistentListener(btn.onClick, action);
        EditorUtility.SetDirty(btn);
        Debug.Log($"  ✓ {childName}.onClick 연결");
    }

    // 이름으로 하위 오브젝트에서 컴포넌트 탐색
    static T FindInChildren<T>(Transform root, string name) where T : Component
    {
        foreach (Transform tf in root.GetComponentsInChildren<Transform>(true))
            if (tf.name == name) { var c = tf.GetComponent<T>(); if (c != null) return c; }
        return null;
    }
}
