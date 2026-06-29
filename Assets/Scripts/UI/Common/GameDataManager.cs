using UnityEngine;

public class GameDataManager : MonoBehaviour
{
    public static GameDataManager Instance { get; private set; }

    // ── 인게임 → 결과 화면 임시 데이터 ──────────────────────────────────────
    public float LastSurvivalTime        { get; set; }
    public int   LastKillCount           { get; set; }
    public int   LastTreasureBoxCount    { get; set; } // 보물상자 개수 (×10골드)
    public int   LastTrophyBoxCount      { get; set; } // 전리품상자 개수 (×100골드)
    public int   LastNewCollectionCount  { get; set; } // 이번 판 신규 도감 해금 수 (×500골드)

    // ── 영구 저장 데이터 ──────────────────────────────────────────────────────
    public int    TotalGold                 { get; private set; }
    public bool[] CollectionUnlocked        { get; private set; } // 유행음식 10개
    public bool[] BasicIngredientUnlocked   { get; private set; } // 기본재료 16개
    public bool[] UltimateWeaponUnlocked    { get; private set; } // 뇌절음식 5개
    public bool[] MonsterUnlocked           { get; private set; } // 몬스터 도감 32마리
    public bool[] StageUnlocked             { get; private set; } // 스테이지 4개
    public int    StartingWeaponIndex       { get; private set; } = -1;
    public int    SelectedStageIndex        { get; private set; } = 0;

    // ── 상수 ────────────────────────────────────────────────────────────────
    public const int BASIC_INGREDIENT_COUNT = 16;
    public const int ULTIMATE_WEAPON_COUNT  = 5;
    public const int MONSTER_COUNT          = 32;
    public const int STAGE_COUNT            = 4;

    // ── 몬스터 데이터 (기획서 6.3 기준) ─────────────────────────────────────
    public static readonly string[] MonsterNames =
    {
        // 숲 (인덱스 0~7)
        "숲 고블린 전사", "덩굴 오크", "야생 트롤", "나무껍질 골렘",
        "버섯 광전사", "사슴뿔 야만전사", "늑대인간", "숲의 대장 오크",
        // 동굴 (인덱스 8~15)
        "동굴 고블린 광부", "바위 오크", "수정 도깨비 전사", "지하 트롤 채굴꾼",
        "박쥐 수인", "암석 골렘", "용암 광부 오우거", "심연의 채굴소장",
        // 사막 (인덱스 16~23)
        "사막 도적", "모래 오크 검투사", "전갈 수인 파이터", "미라 레슬러",
        "모래 골렘", "태양 부족 전사", "사막 하이에나 수인", "황금 투기장 챔피언",
        // 설원 (인덱스 24~31)
        "설원 야만전사", "얼음 오크", "흰곰 수인", "빙결 트롤",
        "서리 도끼병", "눈사태 골렘", "늑대가죽 광전사", "얼음 대장군"
    };

    public static readonly string[] MonsterStages =
    {
        "숲","숲","숲","숲","숲","숲","숲","숲",
        "동굴","동굴","동굴","동굴","동굴","동굴","동굴","동굴",
        "사막","사막","사막","사막","사막","사막","사막","사막",
        "설원","설원","설원","설원","설원","설원","설원","설원"
    };

    public static readonly string[] StageNames = { "숲", "동굴", "사막", "설원" };

    // ── 기본재료 데이터 ────────────────────────────────────────────────────────
    public static readonly string[] BasicIngredientNames =
    {
        "피스타치오", "마시멜로우", "설탕", "버터", "꿀", "마라", "중국당면", "과일",
        "계란", "우유", "아이스크림", "약과", "쿠키", "커피", "김치", "고기"
    };

    // 상점에서 기본재료 해금 비용 (낮게 — 선택지 확장용)
    public static readonly int[] BasicIngredientUnlockCosts =
    {
        50, 50, 50, 50, 60, 80, 60, 50, 60, 50, 70, 70, 70, 70, 80, 80
    };

    // 시작 음식으로 설정하는 비용 (해금 비용보다 높음 — 고점 플레이용)
    public static readonly int[] StartingFoodSetCosts =
    {
        200, 200, 200, 200, 250, 300, 250, 200, 250, 200, 250, 250, 250, 250, 300, 300
    };

    // ── PlayerPrefs 키 ─────────────────────────────────────────────────────────
    private const string KEY_GOLD             = "TotalGold";
    private const string KEY_COLLECTION_PREFIX = "Collection_";
    private const string KEY_BASIC_PREFIX      = "BasicUnlocked_";
    private const string KEY_ULTIMATE_PREFIX   = "UltimateUnlocked_";
    private const string KEY_MONSTER_PREFIX    = "MonsterUnlocked_";
    private const string KEY_STAGE_PREFIX      = "StageUnlocked_";
    private const string KEY_STARTING_WEAPON  = "StartingWeapon";
    private const string KEY_SELECTED_STAGE   = "SelectedStage";

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        LoadData();
    }

    void LoadData()
    {
        TotalGold = PlayerPrefs.GetInt(KEY_GOLD, 0);

        CollectionUnlocked = new bool[10];
        for (int i = 0; i < 10; i++)
            CollectionUnlocked[i] = PlayerPrefs.GetInt(KEY_COLLECTION_PREFIX + i, 0) == 1;

        BasicIngredientUnlocked = new bool[BASIC_INGREDIENT_COUNT];
        for (int i = 0; i < BASIC_INGREDIENT_COUNT; i++)
            BasicIngredientUnlocked[i] = PlayerPrefs.GetInt(KEY_BASIC_PREFIX + i, 0) == 1;

        UltimateWeaponUnlocked = new bool[ULTIMATE_WEAPON_COUNT];
        for (int i = 0; i < ULTIMATE_WEAPON_COUNT; i++)
            UltimateWeaponUnlocked[i] = PlayerPrefs.GetInt(KEY_ULTIMATE_PREFIX + i, 0) == 1;

        MonsterUnlocked = new bool[MONSTER_COUNT];
        for (int i = 0; i < MONSTER_COUNT; i++)
            MonsterUnlocked[i] = PlayerPrefs.GetInt(KEY_MONSTER_PREFIX + i, 0) == 1;

        StageUnlocked = new bool[STAGE_COUNT];
        StageUnlocked[0] = true; // 숲은 항상 해금
        for (int i = 1; i < STAGE_COUNT; i++)
            StageUnlocked[i] = PlayerPrefs.GetInt(KEY_STAGE_PREFIX + i, 0) == 1;

        StartingWeaponIndex = PlayerPrefs.GetInt(KEY_STARTING_WEAPON, -1);
        SelectedStageIndex  = PlayerPrefs.GetInt(KEY_SELECTED_STAGE, 0);
    }

    public void SaveData()
    {
        PlayerPrefs.SetInt(KEY_GOLD, TotalGold);
        for (int i = 0; i < 10; i++)
            PlayerPrefs.SetInt(KEY_COLLECTION_PREFIX + i, CollectionUnlocked[i] ? 1 : 0);
        for (int i = 0; i < BASIC_INGREDIENT_COUNT; i++)
            PlayerPrefs.SetInt(KEY_BASIC_PREFIX + i, BasicIngredientUnlocked[i] ? 1 : 0);
        for (int i = 0; i < ULTIMATE_WEAPON_COUNT; i++)
            PlayerPrefs.SetInt(KEY_ULTIMATE_PREFIX + i, UltimateWeaponUnlocked[i] ? 1 : 0);
        for (int i = 0; i < MONSTER_COUNT; i++)
            PlayerPrefs.SetInt(KEY_MONSTER_PREFIX + i, MonsterUnlocked[i] ? 1 : 0);
        for (int i = 1; i < STAGE_COUNT; i++)
            PlayerPrefs.SetInt(KEY_STAGE_PREFIX + i, StageUnlocked[i] ? 1 : 0);
        PlayerPrefs.Save();
    }

    // ── 골드 ───────────────────────────────────────────────────────────────────
    public void AddGold(int amount) { TotalGold += amount; SaveData(); }

    public void SpendGold(int amount)
    {
        TotalGold = Mathf.Max(0, TotalGold - amount);
        SaveData();
    }

    // ── 도감 해금 ──────────────────────────────────────────────────────────────
    public void UnlockCollection(int index)
    {
        if (index < 0 || index >= 10) return;
        CollectionUnlocked[index] = true;
        SaveData();
    }

    // 상점에서 기본재료 구매 — 성공하면 true
    public bool UnlockBasicIngredient(int index)
    {
        if (index < 0 || index >= BASIC_INGREDIENT_COUNT) return false;
        if (BasicIngredientUnlocked[index]) return false;
        int cost = BasicIngredientUnlockCosts[index];
        if (TotalGold < cost) return false;
        SpendGold(cost);
        BasicIngredientUnlocked[index] = true;
        SaveData();
        return true;
    }

    // 인게임 조합 시 뇌절음식 해금
    public void UnlockUltimateWeapon(int index)
    {
        if (index < 0 || index >= ULTIMATE_WEAPON_COUNT) return;
        UltimateWeaponUnlocked[index] = true;
        SaveData();
    }

    // 몬스터 첫 처치 시 도감 해금
    public void UnlockMonster(int index)
    {
        if (index < 0 || index >= MONSTER_COUNT) return;
        MonsterUnlocked[index] = true;
        SaveData();
    }

    // 스테이지 해금 (이전 스테이지 클리어 시 호출)
    public void UnlockStage(int index)
    {
        if (index < 1 || index >= STAGE_COUNT) return;
        StageUnlocked[index] = true;
        SaveData();
    }

    // ── 설정 ───────────────────────────────────────────────────────────────────
    public void SetStartingWeapon(int index)
    {
        StartingWeaponIndex = index;
        PlayerPrefs.SetInt(KEY_STARTING_WEAPON, index);
        PlayerPrefs.Save();
    }

    // 상점에서 코인을 소비해 시작 음식 설정
    //  반환값:  1 = 성공
    //           0 = 이미 설정된 음식 (코인 차감 없음)
    //          -1 = 미해금 상태
    //          -2 = 코인 부족
    public int SetStartingFoodWithCost(int index)
    {
        if (index < 0 || index >= BASIC_INGREDIENT_COUNT) return -1;
        if (!BasicIngredientUnlocked[index]) return -1;
        if (StartingWeaponIndex == index) return 0;
        int cost = StartingFoodSetCosts[index];
        if (TotalGold < cost) return -2;
        SpendGold(cost);
        SetStartingWeapon(index);
        return 1;
    }

    public void SetSelectedStage(int index)
    {
        SelectedStageIndex = index;
        PlayerPrefs.SetInt(KEY_SELECTED_STAGE, index);
        PlayerPrefs.Save();
    }

    // ── merge 연동 창구 ────────────────────────────────────────────────────────
    // 인게임 씬이 끝날 때 팀원이 이 메서드 하나만 호출하면 됨
    // 예) GameDataManager.Instance.SetLastGameResult(survivalTime, killCount, treasureCount, trophyCount);
    public void SetLastGameResult(float survivalTime, int killCount,
                                   int treasureBoxCount = 0, int trophyBoxCount = 0)
    {
        LastSurvivalTime     = survivalTime;
        LastKillCount        = killCount;
        LastTreasureBoxCount = treasureBoxCount;
        LastTrophyBoxCount   = trophyBoxCount;
    }

    public void ResetAllData()
    {
        PlayerPrefs.DeleteAll();
        LoadData();
    }
}
