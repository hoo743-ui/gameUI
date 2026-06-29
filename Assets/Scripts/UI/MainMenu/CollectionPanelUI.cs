using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CollectionPanelUI : MonoBehaviour
{
    // ── 기본재료 데이터 ──────────────────────────────────────────────────────
    private static readonly string[] BasicNames = {
        "피스타치오","마시멜로우","설탕","버터","꿀","마라","중국당면","과일",
        "계란","우유","아이스크림","약과","쿠키","커피","김치","고기"
    };
    private static readonly string[] BasicDescriptions = {
        "진행 방향으로 날아가는 기본 투척 무기.",
        "튕기며 주변 적을 연속 타격하는 무기.",
        "바닥에 장판을 깔아 지속 피해를 주는 무기.",
        "적의 이동속도를 낮추는 보조 장판 무기.",
        "끈적한 꿀로 적을 강하게 둔화시키는 무기.",
        "강렬한 폭발로 순간 정리하는 무기.",
        "채찍처럼 휘둘러 주변 적을 쓸어내는 무기.",
        "여러 방향으로 던지는 다중 투척 무기.",
        "투척 후 깨지며 광역 폭발하는 무기.",
        "가장 가까운 적을 자동으로 추적하는 무기.",
        "구역을 지정해 설치하는 냉각 무기.",
        "플레이어 주변을 돌며 방어하는 무기.",
        "빠르게 튕기는 공격형 투척 무기.",
        "빠른 자동 추적으로 적을 정리하는 무기.",
        "독성 장판으로 적을 약화시키는 무기.",
        "묵직한 근접 타격으로 넉백하는 무기."
    };

    // ── 유행음식 데이터 ──────────────────────────────────────────────────────
    private static readonly string[] TrendyNames = {
        "두쫀쿠","버터떡","허니버터칩","마라탕","탕후루",
        "대왕 카스테라","요아정","약과쿠키","달고나커피","김피탕"
    };
    private static readonly string[] TrendyMatA = {
        "피스타치오","설탕","버터","마라","과일",
        "계란","아이스크림","약과","우유","김치"
    };
    private static readonly string[] TrendyMatB = {
        "마시멜로우","버터","꿀","중국당면","설탕",
        "우유","과일","쿠키","커피","고기"
    };

    // ── 뇌절음식 데이터 ──────────────────────────────────────────────────────
    private static readonly string[] UltimateNames = {
        "두쫀쿠버터떡","마라탕후루","약과쿠키요아정","달고나커피허니버터칩","대왕카스테라김피탕"
    };
    private static readonly string[] UltimateMatA = {
        "두쫀쿠","마라탕","약과쿠키","달고나커피","대왕 카스테라"
    };
    private static readonly string[] UltimateMatB = {
        "버터떡","탕후루","요아정","허니버터칩","김피탕"
    };

    [SerializeField] private Transform  listParent;
    [SerializeField] private GameObject basicItemPrefab;
    [SerializeField] private GameObject recipeItemPrefab;

    [Header("탭 버튼 (0=기본재료 / 1=유행음식 / 2=뇌절음식)")]
    [SerializeField] private Button[] tabButtons;
    [SerializeField] private Image[]  tabHighlights;

    [Header("보유 골드 표시")]
    [SerializeField] private TextMeshProUGUI goldText;

    [Header("아이콘 스프라이트")]
    [SerializeField] private SpriteSlot[] basicIcons    = new SpriteSlot[16];
    [SerializeField] private SpriteSlot[] trendyIcons   = new SpriteSlot[10];
    [SerializeField] private SpriteSlot[] ultimateIcons = new SpriteSlot[5];

    private int _currentTab = 0;
    private readonly List<GameObject> _spawnedItems = new List<GameObject>();

    void Reset()      { InitSlotLabels(); }
    void OnValidate() { InitSlotLabels(); }

    void InitSlotLabels()
    {
        SetLabels(ref basicIcons,    BasicNames);
        SetLabels(ref trendyIcons,   TrendyNames);
        SetLabels(ref ultimateIcons, UltimateNames);
    }

    static void SetLabels(ref SpriteSlot[] slots, string[] names)
    {
        if (slots == null || slots.Length != names.Length) return;
        for (int i = 0; i < names.Length; i++)
        {
            if (slots[i].label != names[i])
            {
                var s = slots[i]; s.label = names[i]; slots[i] = s;
            }
        }
    }

    void OnEnable()
    {
        RefreshGold();
        SwitchTab(_currentTab);
    }

    void RefreshGold()
    {
        if (goldText != null && GameDataManager.Instance != null)
            goldText.text = string.Format("{0:N0} G", GameDataManager.Instance.TotalGold);
    }

    public void OnTabBasicClick()    { SwitchTab(0); }
    public void OnTabTrendyClick()   { SwitchTab(1); }
    public void OnTabUltimateClick() { SwitchTab(2); }

    void SwitchTab(int index)
    {
        _currentTab = index;
        for (int i = 0; i < tabHighlights.Length; i++)
        {
            if (tabHighlights[i] != null)
                tabHighlights[i].color = i == index
                    ? new Color(0.05f, 0.05f, 0.05f)
                    : new Color(0.25f, 0.25f, 0.3f);
        }
        BuildList();
    }

    void BuildList()
    {
        foreach (var go in _spawnedItems) Destroy(go);
        _spawnedItems.Clear();
        RefreshGold();

        switch (_currentTab)
        {
            case 0: BuildBasicList();    break;
            case 1: BuildTrendyList();   break;
            case 2: BuildUltimateList(); break;
        }
    }

    void BuildBasicList()
    {
        if (basicItemPrefab == null) return;
        bool[] unlocked = GameDataManager.Instance != null
            ? GameDataManager.Instance.BasicIngredientUnlocked
            : new bool[16];

        for (int i = 0; i < BasicNames.Length; i++)
        {
            bool isUnlocked = i < unlocked.Length && unlocked[i];
            Sprite icon = GetSprite(basicIcons, i);
            var go = Instantiate(basicItemPrefab, listParent);
            _spawnedItems.Add(go);
            var itemUI = go.GetComponent<CollectionItemUI>();
            if (itemUI == null) continue;
            int idx = i;
            int unlockCost = i < GameDataManager.BasicIngredientUnlockCosts.Length
                ? GameDataManager.BasicIngredientUnlockCosts[i] : 50;
            int startCost  = i < GameDataManager.StartingFoodSetCosts.Length
                ? GameDataManager.StartingFoodSetCosts[i] : 200;
            itemUI.Setup(BasicNames[i], BasicDescriptions[i], isUnlocked, icon,
                         true, idx, unlockCost, startCost, (_) => HandleBasicAction(idx));
        }
    }

    void HandleBasicAction(int index)
    {
        if (GameDataManager.Instance == null) return;
        bool isUnlocked = index < GameDataManager.Instance.BasicIngredientUnlocked.Length
                          && GameDataManager.Instance.BasicIngredientUnlocked[index];

        if (!isUnlocked)
        {
            bool ok = GameDataManager.Instance.UnlockBasicIngredient(index);
            if (ok) BuildList();
        }
        else
        {
            // 현재 설정된 시작 무기면 해제 (무료), 아니면 코인 소모하여 설정
            if (GameDataManager.Instance.StartingWeaponIndex == index)
            {
                GameDataManager.Instance.SetStartingWeapon(-1);
                BuildList();
            }
            else
            {
                int result = GameDataManager.Instance.SetStartingFoodWithCost(index);
                if (result == 1 || result == 0) BuildList();
                // result == -2: 코인 부족 (버튼이 이미 비활성이어서 여기까지 오지 않음)
            }
        }
    }

    void BuildTrendyList()
    {
        if (recipeItemPrefab == null) return;
        bool[] unlocked = GameDataManager.Instance != null
            ? GameDataManager.Instance.CollectionUnlocked
            : new bool[10];

        for (int i = 0; i < TrendyNames.Length; i++)
        {
            bool isUnlocked = i < unlocked.Length && unlocked[i];
            Sprite foodSprite = GetSprite(trendyIcons, i);
            Sprite matASprite = GetBasicIconByName(TrendyMatA[i]);
            Sprite matBSprite = GetBasicIconByName(TrendyMatB[i]);
            var go = Instantiate(recipeItemPrefab, listParent);
            _spawnedItems.Add(go);
            var recipeUI = go.GetComponent<RecipeItemUI>();
            if (recipeUI != null)
                recipeUI.Setup(TrendyNames[i], isUnlocked, foodSprite, matASprite, matBSprite);
        }
    }

    void BuildUltimateList()
    {
        if (recipeItemPrefab == null) return;
        bool[] unlocked = GameDataManager.Instance != null
            ? GameDataManager.Instance.UltimateWeaponUnlocked
            : new bool[5];

        for (int i = 0; i < UltimateNames.Length; i++)
        {
            bool isUnlocked = i < unlocked.Length && unlocked[i];
            Sprite foodSprite = GetSprite(ultimateIcons, i);
            Sprite matASprite = GetTrendyIconByName(UltimateMatA[i]);
            Sprite matBSprite = GetTrendyIconByName(UltimateMatB[i]);
            var go = Instantiate(recipeItemPrefab, listParent);
            _spawnedItems.Add(go);
            var recipeUI = go.GetComponent<RecipeItemUI>();
            if (recipeUI != null)
                recipeUI.Setup(UltimateNames[i], isUnlocked, foodSprite, matASprite, matBSprite);
        }
    }

    static Sprite GetSprite(SpriteSlot[] slots, int index)
    {
        if (slots == null || index >= slots.Length) return null;
        return slots[index].sprite;
    }

    Sprite GetBasicIconByName(string name)
    {
        for (int i = 0; i < BasicNames.Length; i++)
            if (BasicNames[i] == name) return GetSprite(basicIcons, i);
        return null;
    }

    Sprite GetTrendyIconByName(string name)
    {
        for (int i = 0; i < TrendyNames.Length; i++)
            if (TrendyNames[i] == name) return GetSprite(trendyIcons, i);
        return null;
    }

    public void OnCloseClick()
    {
        gameObject.SetActive(false);
    }
}
