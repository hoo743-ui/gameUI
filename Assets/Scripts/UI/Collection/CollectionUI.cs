using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// 기획서 2.2 기준 도감 구조
//   메인탭 0: 몬스터 도감 — 처치한 몬스터 정보 (1마리 처치 시 해금)
//   메인탭 1: 음식 도감   — 서브탭: 기본재료(상점 구매) / 유행음식(조합) / 뇌절음식(조합)
public class CollectionUI : MonoBehaviour
{
    // ── 음식 데이터 ──────────────────────────────────────────────────────────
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

    private static readonly string[] TrendyNames = {
        "두쫀쿠","버터떡","허니버터칩","마라탕","탕후루",
        "대왕 카스테라","요아정","약과쿠키","달고나커피","김피탕"
    };
    private static readonly string[] TrendyMatA = {
        "피스타치오","설탕","버터","마라","과일","계란","아이스크림","약과","우유","김치"
    };
    private static readonly string[] TrendyMatB = {
        "마시멜로우","버터","꿀","중국당면","설탕","우유","과일","쿠키","커피","고기"
    };
    private static readonly string[] TrendyDescriptions = {
        "탄성+직선의 연쇄 튕김 무기.",
        "근접 타격 + 둔화의 묵직한 무기.",
        "고속 회전으로 주변을 갈아내는 무기.",
        "광역 마라 장판으로 지역을 제압하는 무기.",
        "강화된 관통 투사체로 적 줄을 꿰뚫는 무기.",
        "거대한 설치물로 구역을 장악하는 무기.",
        "다수의 토핑이 자동 추적하는 유도 무기.",
        "적 무리 사이를 연속 튕기는 광역 무기.",
        "강렬한 폭발 한 방의 폭발형 무기.",
        "폭발+독장판의 대범위 광역 무기."
    };

    private static readonly string[] UltimateNames = {
        "두쫀쿠버터떡","마라탕후루","약과쿠키요아정","달고나커피허니버터칩","대왕카스테라김피탕"
    };
    private static readonly string[] UltimateMatA = {
        "두쫀쿠","마라탕","약과쿠키","달고나커피","대왕 카스테라"
    };
    private static readonly string[] UltimateMatB = {
        "버터떡","탕후루","요아정","허니버터칩","김피탕"
    };
    private static readonly string[] UltimateDescriptions = {
        "충격파로 주변을 제압하는 최종 근접 무기.",
        "관통 후 마라 장판을 남기는 최종 돌파 무기.",
        "다중 자동 추적의 최종 유도 무기.",
        "회전+폭발로 주변을 위험지대로 만드는 무기.",
        "설치 후 거대 폭발로 구역을 뒤집는 무기."
    };

    // ── Inspector 연결 ────────────────────────────────────────────────────────
    [SerializeField] private Transform  listParent;
    [SerializeField] private GameObject itemPrefab;

    [Header("메인 탭 (0=몬스터도감 / 1=음식도감)")]
    [SerializeField] private Button[] mainTabButtons;
    [SerializeField] private Image[]  mainTabHighlights;

    [Header("음식 도감 서브탭 그룹 (음식 탭 선택 시만 표시)")]
    [SerializeField] private GameObject foodSubTabGroup;

    [Header("음식 도감 서브탭 (0=기본재료 / 1=유행음식 / 2=뇌절음식)")]
    [SerializeField] private Button[] foodSubTabButtons;
    [SerializeField] private Image[]  foodSubTabHighlights;

    [Header("헤더 — 보유 골드")]
    [SerializeField] private TextMeshProUGUI goldText;

    [Header("상세 팝업 패널")]
    [SerializeField] private CollectionDetailPanelUI detailPanel;

    [Header("아이콘 스프라이트 — 아트팀: label 확인 후 sprite 연결")]
    [SerializeField] private SpriteSlot[] basicIcons    = new SpriteSlot[16];
    [SerializeField] private SpriteSlot[] trendyIcons   = new SpriteSlot[10];
    [SerializeField] private SpriteSlot[] ultimateIcons = new SpriteSlot[5];
    [SerializeField] private SpriteSlot[] monsterIcons  = new SpriteSlot[32];

    private int _mainTab    = 0; // 0=몬스터, 1=음식
    private int _foodSubTab = 0; // 0=기본재료, 1=유행음식, 2=뇌절음식
    private readonly List<GameObject> _spawnedItems = new();

    void Reset()      => InitSlotLabels();
    void OnValidate() => InitSlotLabels();

    void InitSlotLabels()
    {
        SetLabels(ref basicIcons,    BasicNames);
        SetLabels(ref trendyIcons,   TrendyNames);
        SetLabels(ref ultimateIcons, UltimateNames);
        SetLabels(ref monsterIcons,  GameDataManager.MonsterNames);
    }

    static void SetLabels(ref SpriteSlot[] slots, string[] names)
    {
        if (slots == null || names == null) return;
        if (slots.Length != names.Length)
            System.Array.Resize(ref slots, names.Length);
        for (int i = 0; i < names.Length; i++)
        {
            if (slots[i].label != names[i])
            {
                var s = slots[i];
                s.label = names[i];
                slots[i] = s;
            }
        }
    }

    void Start()
    {
        RefreshGold();
        SwitchMainTab(0);
    }

    void RefreshGold()
    {
        if (goldText != null && GameDataManager.Instance != null)
            goldText.text = $"골드: {GameDataManager.Instance.TotalGold:N0} G";
    }

    // ── 메인 탭 전환 ─────────────────────────────────────────────────────────
    public void OnMonsterTabClick() => SwitchMainTab(0);
    public void OnFoodTabClick()    => SwitchMainTab(1);

    void SwitchMainTab(int index)
    {
        _mainTab = index;

        for (int i = 0; i < mainTabHighlights?.Length; i++)
        {
            if (mainTabHighlights[i] != null)
                mainTabHighlights[i].color = i == index
                    ? new Color(1f, 0.8f, 0.2f)
                    : new Color(0.25f, 0.25f, 0.3f);
        }

        // 음식 서브탭은 음식도감 탭일 때만 표시
        foodSubTabGroup?.SetActive(index == 1);
        BuildList();
    }

    // ── 음식 서브탭 전환 ─────────────────────────────────────────────────────
    public void OnFoodSubBasicClick()    => SwitchFoodSubTab(0);
    public void OnFoodSubTrendyClick()   => SwitchFoodSubTab(1);
    public void OnFoodSubUltimateClick() => SwitchFoodSubTab(2);

    void SwitchFoodSubTab(int index)
    {
        _foodSubTab = index;

        for (int i = 0; i < foodSubTabHighlights?.Length; i++)
        {
            if (foodSubTabHighlights[i] != null)
                foodSubTabHighlights[i].color = i == index
                    ? new Color(1f, 0.8f, 0.2f)
                    : new Color(0.25f, 0.25f, 0.3f);
        }

        BuildList();
    }

    // ── 목록 빌드 ─────────────────────────────────────────────────────────────
    public void BuildList()
    {
        foreach (var go in _spawnedItems) Destroy(go);
        _spawnedItems.Clear();
        RefreshGold();

        if (_mainTab == 0)
            BuildMonsterList();
        else
            BuildFoodList();
    }

    // ── 몬스터 도감 ──────────────────────────────────────────────────────────
    void BuildMonsterList()
    {
        bool[] unlocked = GameDataManager.Instance?.MonsterUnlocked ?? new bool[32];

        for (int i = 0; i < GameDataManager.MonsterNames.Length; i++)
        {
            Sprite icon      = GetSprite(monsterIcons, i);
            bool   isUnlocked = i < unlocked.Length && unlocked[i];
            string name      = isUnlocked ? GameDataManager.MonsterNames[i] : "???";
            string stage     = isUnlocked ? $"출몰 스테이지: {GameDataManager.MonsterStages[i]}" : "처치하면 해금됩니다.";

            SpawnMonsterItem(name, stage, isUnlocked, icon, i);
        }
    }

    void SpawnMonsterItem(string monsterName, string description, bool unlocked, Sprite icon, int index)
    {
        GameObject item = Instantiate(itemPrefab, listParent);
        _spawnedItems.Add(item);

        var itemUI = item.GetComponent<CollectionItemUI>();
        itemUI?.Setup(monsterName, description, unlocked, icon, false, index, 0, 0, null);

        // 해금된 몬스터만 클릭으로 상세 팝업 열기
        if (!unlocked) return;

        var btn = item.GetComponent<Button>() ?? item.AddComponent<Button>();
        ApplyButtonColors(btn);
        int ci = index; Sprite cc = icon;
        btn.onClick.AddListener(() => OpenMonsterDetail(ci, cc));
    }

    // ── 음식 도감 ────────────────────────────────────────────────────────────
    void BuildFoodList()
    {
        switch (_foodSubTab)
        {
            case 0: BuildBasicList();    break;
            case 1: BuildTrendyList();   break;
            case 2: BuildUltimateList(); break;
        }
    }

    void BuildBasicList()
    {
        bool[] unlocked = GameDataManager.Instance?.BasicIngredientUnlocked ?? new bool[16];
        for (int i = 0; i < BasicNames.Length; i++)
        {
            Sprite icon      = GetSprite(basicIcons, i);
            bool   isUnlocked = i < unlocked.Length && unlocked[i];
            SpawnFoodItem(BasicNames[i], BasicDescriptions[i], isUnlocked, icon,
                          isBasic: true, index: i, foodSubTab: 0);
        }
    }

    void BuildTrendyList()
    {
        bool[] unlocked = GameDataManager.Instance?.CollectionUnlocked ?? new bool[10];
        for (int i = 0; i < TrendyNames.Length; i++)
        {
            Sprite icon      = GetSprite(trendyIcons, i);
            bool   isUnlocked = i < unlocked.Length && unlocked[i];
            string desc      = $"{TrendyMatA[i]}  +  {TrendyMatB[i]}\n{TrendyDescriptions[i]}";
            SpawnFoodItem(TrendyNames[i], desc, isUnlocked, icon,
                          isBasic: false, index: i, foodSubTab: 1);
        }
    }

    void BuildUltimateList()
    {
        bool[] unlocked = GameDataManager.Instance?.UltimateWeaponUnlocked ?? new bool[5];
        for (int i = 0; i < UltimateNames.Length; i++)
        {
            Sprite icon      = GetSprite(ultimateIcons, i);
            bool   isUnlocked = i < unlocked.Length && unlocked[i];
            string desc      = $"{UltimateMatA[i]}  +  {UltimateMatB[i]}\n{UltimateDescriptions[i]}";
            SpawnFoodItem(UltimateNames[i], desc, isUnlocked, icon,
                          isBasic: false, index: i, foodSubTab: 2);
        }
    }

    void SpawnFoodItem(string itemName, string description, bool unlocked, Sprite icon,
                       bool isBasic, int index, int foodSubTab)
    {
        GameObject item = Instantiate(itemPrefab, listParent);
        _spawnedItems.Add(item);

        var itemUI = item.GetComponent<CollectionItemUI>();
        if (itemUI != null)
        {
            // Collection 씬에서는 비용 없이 시작 무기 설정 (cost=0)
            itemUI.Setup(itemName, description, unlocked, icon, isBasic, index,
                unlockCost: 0, startCost: 0,
                onActionClick: isBasic ? (idx) => HandleStartWeaponClick(idx) : null);
        }

        var btn = item.GetComponent<Button>() ?? item.AddComponent<Button>();
        ApplyButtonColors(btn);

        int ci = index; int ct = foodSubTab; bool cu = unlocked; Sprite cc = icon;
        btn.onClick.AddListener(() => OpenFoodDetail(ci, ct, cu, cc));
    }

    void HandleStartWeaponClick(int index)
    {
        int current = GameDataManager.Instance?.StartingWeaponIndex ?? -1;
        int next    = current == index ? -1 : index;
        GameDataManager.Instance?.SetStartingWeapon(next);
        BuildList();
    }

    // ── 상세 팝업 열기 ───────────────────────────────────────────────────────
    void OpenMonsterDetail(int index, Sprite icon)
    {
        detailPanel?.Open(index, CollectionDetailPanelUI.CollectionCategory.Monster, true, icon, BuildList);
    }

    void OpenFoodDetail(int index, int foodSubTab, bool unlocked, Sprite icon)
    {
        // foodSubTab 0→BasicIngredient(1), 1→TrendyFood(2), 2→UltimateFood(3)
        var category = (CollectionDetailPanelUI.CollectionCategory)(foodSubTab + 1);
        detailPanel?.Open(index, category, unlocked, icon, BuildList);
    }

    // ── 유틸 ─────────────────────────────────────────────────────────────────
    static Sprite GetSprite(SpriteSlot[] slots, int index)
    {
        if (slots == null || index >= slots.Length) return null;
        return slots[index].sprite;
    }

    static void ApplyButtonColors(Button btn)
    {
        var colors = btn.colors;
        colors.highlightedColor = new Color(0.85f, 0.9f, 1f);
        colors.pressedColor     = new Color(0.7f, 0.75f, 0.9f);
        btn.colors = colors;
    }

    public void OnBackClick() => SceneLoader.LoadWithFade("MainMenu");
}
