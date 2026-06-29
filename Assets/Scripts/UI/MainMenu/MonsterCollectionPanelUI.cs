using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MonsterCollectionPanelUI : MonoBehaviour
{
    private static readonly string[] AllMonsterNames =
    {
        "숲 고블린 전사","덩굴 오크","야생 트롤","나무껍질 골렘",
        "버섯 광전사","사슴뿔 야만전사","늑대인간","숲의 대장 오크",
        "동굴 고블린 광부","바위 오크","수정 도깨비 전사","지하 트롤 채굴꾼",
        "박쥐 수인","암석 골렘","용암 광부 오우거","심연의 채굴소장",
        "사막 도적","모래 오크 검투사","전갈 수인 파이터","미라 레슬러",
        "모래 골렘","태양 부족 전사","사막 하이에나 수인","황금 투기장 챔피언",
        "설원 야만전사","얼음 오크","흰곰 수인","빙결 트롤",
        "서리 도끼병","눈사태 골렘","늑대가죽 광전사","얼음 대장군",
    };

    private static readonly string[] AllMonsterZones =
    {
        "숲","숲","숲","숲","숲","숲","숲","숲",
        "동굴","동굴","동굴","동굴","동굴","동굴","동굴","동굴",
        "사막","사막","사막","사막","사막","사막","사막","사막",
        "설원","설원","설원","설원","설원","설원","설원","설원",
    };

    private static readonly string[] AllMonsterDescs =
    {
        "나뭇잎 갑옷을 입은 근육질 고블린. 숲 깊은 곳을 지키는 파수꾼.",
        "팔과 어깨에 덩굴이 감긴 거구 오크. 느리지만 한 방이 무겁다.",
        "사냥꾼처럼 창을 든 근육질 트롤. 긴 사거리로 플레이어를 압박한다.",
        "나무껍질 피부를 가진 괴물. 넉백 저항이 높아 밀려나지 않는다.",
        "독버섯 포자를 뒤집어쓴 광전사. 접근 시 포자를 뿌린다.",
        "사슴뿔 투구를 쓴 부족 전사. 빠른 이동으로 허를 찌른다.",
        "늑대 머리와 근육질 인간 몸. 무리 지어 달려든다.",
        "거대한 도끼를 든 숲 부족의 우두머리. 강력한 돌진 패턴을 갖는다.",
        "곡괭이를 든 근육질 고블린. 좁은 동굴에서 무리 지어 등장한다.",
        "바위 조각이 피부에 박힌 오크. 방어력이 높다.",
        "몸에 수정이 자라난 도깨비. 원거리 수정 파편을 발사한다.",
        "거대한 망치를 든 트롤. 땅을 내리쳐 충격파를 생성한다.",
        "박쥐 날개와 근육질 인간 몸. 빠르게 날아다니며 기습한다.",
        "인간형 실루엣의 바위 골렘. 체력이 매우 높다.",
        "용암빛 균열이 있는 오우거. 접촉 시 화상을 입힌다.",
        "거대한 드릴 망치를 든 동굴 보스. 바닥에서 솟아오르는 드릴 공격을 한다.",
        "터번과 천 갑옷을 두른 도적. 빠른 기동으로 배후를 노린다.",
        "검투사 장비를 착용한 오크. 방패로 방어 후 반격한다.",
        "전갈 꼬리를 가진 파이터. 독 침으로 도트 피해를 준다.",
        "붕대를 감은 거대한 근육질 미라. 느리지만 체력이 높다.",
        "모래와 돌로 이루어진 골렘. 모래 폭풍을 일으킨다.",
        "태양 문양 장식을 한 부족 전사. 화염 속성 공격을 한다.",
        "하이에나 머리와 근육질 몸. 무리 지어 빠르게 달려든다.",
        "황금 갑옷을 입은 거대한 검투사. 다양한 패턴으로 플레이어를 압박한다.",
        "털가죽을 두른 근육질 북방 전사. 기본 체력과 속도가 높다.",
        "얼음 갑옷을 두른 오크. 방어력이 높고 이동속도를 감소시킨다.",
        "곰 머리와 거대한 인간형 몸. 강한 넉백 공격을 한다.",
        "등에 얼음 결정이 자란 트롤. 원거리 얼음 투사체를 발사한다.",
        "양손 도끼를 든 설원 전사. 빠른 속도로 달려든다.",
        "눈과 바위가 뭉친 골렘. 광역 눈사태 공격을 한다.",
        "늑대가죽을 뒤집어쓴 버서커. 체력이 낮을수록 빨라진다.",
        "거대한 얼음 망치를 든 설원 지배자. 빙결 폭풍으로 광역을 제압한다.",
    };

    private static readonly Color[] ZoneCardColors =
    {
        new Color(0.28f, 0.48f, 0.28f),   // 숲
        new Color(0.38f, 0.30f, 0.22f),   // 동굴
        new Color(0.55f, 0.45f, 0.18f),   // 사막
        new Color(0.24f, 0.34f, 0.56f),   // 설원
    };

    private static readonly Color[] ZoneBadgeColors =
    {
        new Color(0.8f, 1.0f, 0.7f),
        new Color(1.0f, 0.82f, 0.6f),
        new Color(1.0f, 0.95f, 0.5f),
        new Color(0.7f, 0.90f, 1.0f),
    };

    private static readonly string[] ZoneNames  = { "숲", "동굴", "사막", "설원" };
    private static readonly Color[]  ZoneBannerColors =
    {
        new Color(0.45f, 0.75f, 0.35f, 1f),
        new Color(0.75f, 0.55f, 0.25f, 1f),
        new Color(0.85f, 0.75f, 0.20f, 1f),
        new Color(0.35f, 0.65f, 0.90f, 1f),
    };

    [Header("몬스터 격자 (Content 오브젝트 — 32개 자식 셀이 미리 배치됨)")]
    [SerializeField] private Transform listParent;

    [Header("존 탭 버튼 (ZoneTabBar 안 5개 — 전체/숲/동굴/사막/설원)")]
    [SerializeField] private Button[] zoneTabs = new Button[5];

    [Header("DetailSection 존 배너")]
    [SerializeField] private Image           detailZoneBanner;

    // 기획서 6.2 — 몬스터 유형 (index = 몬스터 인덱스 % 4 로 유형 순환)
    private static readonly string[] MonsterTypes =
    {
        "기본 추적형","기본 추적형","원거리형","탱커형",
        "빠른 돌진형","빠른 돌진형","빠른 돌진형","보스",
        "기본 추적형","탱커형","원거리형","기본 추적형",
        "빠른 돌진형","탱커형","원거리형","보스",
        "빠른 돌진형","기본 추적형","빠른 돌진형","탱커형",
        "탱커형","원거리형","빠른 돌진형","보스",
        "기본 추적형","탱커형","탱커형","원거리형",
        "빠른 돌진형","탱커형","빠른 돌진형","보스",
    };

    [Header("인라인 상세 패널")]
    [SerializeField] private GameObject      detailSection;
    [SerializeField] private Image           detailIconImage;
    [SerializeField] private TextMeshProUGUI detailNameText;
    [SerializeField] private TextMeshProUGUI detailStageText;
    [SerializeField] private TextMeshProUGUI detailTypeText;
    [SerializeField] private TextMeshProUGUI detailDescText;
    [SerializeField] private TextMeshProUGUI detailKillCountText;
    [SerializeField] private TextMeshProUGUI detailDropItemText;

    [Header("몬스터 아이콘 스프라이트 (32개 — 이름 라벨 확인 후 드래그)")]
    [SerializeField] private SpriteSlot[] monsterIcons = new SpriteSlot[32];

    private int   _selectedIndex  = -1;
    private int   _selectedZone   = -1;  // -1=전체, 0~3=존
    private Image _selectedCardBg = null;

    void Reset()      => InitSlotLabels();
    void OnValidate() => InitSlotLabels();

    void InitSlotLabels()
    {
        if (monsterIcons == null || monsterIcons.Length != AllMonsterNames.Length) return;
        for (int i = 0; i < AllMonsterNames.Length; i++)
        {
            if (monsterIcons[i].label != AllMonsterNames[i])
            {
                var s = monsterIcons[i];
                s.label = AllMonsterNames[i];
                monsterIcons[i] = s;
            }
        }
    }

    void Awake()
    {
        // 몬스터 셀 클릭 연결
        if (listParent != null)
        {
            for (int i = 0; i < listParent.childCount && i < AllMonsterNames.Length; i++)
            {
                var cell = listParent.GetChild(i).gameObject;
                var btn  = cell.GetComponent<Button>() ?? cell.AddComponent<Button>();
                btn.onClick.RemoveAllListeners();
                int idx = i;
                btn.onClick.AddListener(() => SelectMonster(idx));
                var colors = btn.colors;
                colors.highlightedColor = new Color(0.95f, 0.90f, 0.60f, 0.5f);
                colors.pressedColor     = new Color(1.00f, 0.84f, 0.00f, 0.8f);
                btn.colors = colors;
            }
        }

        // 존 탭 클릭 연결 (Awake에서 처리 — persistent onclick 미지원 시 폴백)
        if (zoneTabs != null)
        {
            int[] zoneIndices = { -1, 0, 1, 2, 3 };
            for (int i = 0; i < zoneTabs.Length; i++)
            {
                if (zoneTabs[i] == null) continue;
                zoneTabs[i].onClick.RemoveAllListeners();
                int zi = zoneIndices[i];
                zoneTabs[i].onClick.AddListener(() => OnZoneTabClick(zi));
            }
        }
    }

    // 존 탭 클릭 — zoneIndex: -1=전체, 0~3=존
    public void OnZoneTabClick(int zoneIndex)
    {
        _selectedZone = zoneIndex;
        _selectedIndex = -1;
        _selectedCardBg = null;
        detailSection?.SetActive(false);
        RefreshAllCells();
        ApplyZoneTabs(zoneIndex);
    }

    void ApplyZoneTabs(int activeZone)
    {
        if (zoneTabs == null) return;
        var gold = new Color(1f, 0.84f, 0f, 1f);
        var inactive = new Color(0.16f, 0.14f, 0.10f, 1f);
        var zoneTabCols = new Color[]{ gold, ZoneBannerColors[0], ZoneBannerColors[1], ZoneBannerColors[2], ZoneBannerColors[3] };
        for (int i = 0; i < zoneTabs.Length; i++)
        {
            if (zoneTabs[i] == null) continue;
            int thisZone = i == 0 ? -1 : i - 1;
            bool active  = thisZone == activeZone;
            var img = zoneTabs[i].GetComponent<Image>();
            if (img != null) img.color = active ? zoneTabCols[i] : inactive;
            var tmp = zoneTabs[i].GetComponentInChildren<TMPro.TextMeshProUGUI>();
            if (tmp != null) tmp.color = active
                ? new Color(0.08f, 0.06f, 0.01f)
                : new Color(0.70f, 0.66f, 0.55f);
        }
    }

    void OnEnable()
    {
        _selectedZone   = -1;
        _selectedIndex  = -1;
        _selectedCardBg = null;
        detailSection?.SetActive(false);

        StartCoroutine(InitAfterLayout());
    }

    // 레이아웃 계산이 끝난 다음 프레임에 셀 크기 조정 후 갱신
    IEnumerator InitAfterLayout()
    {
        yield return new WaitForEndOfFrame();
        AutoResizeCells();
        RefreshAllCells();
    }

    // 패널 크기가 확정될 때 Unity가 자동 호출 — 가장 확실한 타이밍
    void OnRectTransformDimensionsChange()
    {
        if (gameObject.activeInHierarchy)
            AutoResizeCells();
    }

    // 패널 너비를 4등분해서 Grid 셀 크기 설정
    void AutoResizeCells()
    {
        if (listParent == null) return;
        var grid = listParent.GetComponent<GridLayoutGroup>();
        if (grid == null) return;

        // ScrollRect 안의 Viewport 너비를 우선 사용, 없으면 패널 자체 너비
        float panelW = 0f;
        var scroll = GetComponentInChildren<ScrollRect>(true);
        if (scroll != null && scroll.viewport != null)
            panelW = scroll.viewport.rect.width;
        if (panelW <= 1f)
            panelW = GetComponent<RectTransform>().rect.width;
        if (panelW <= 1f) return;

        const int COLS = 4;
        grid.constraint      = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.constraintCount = COLS;

        float available = panelW - grid.padding.left - grid.padding.right;
        float cellW     = Mathf.Max(40f, (available - grid.spacing.x * (COLS - 1)) / COLS);
        grid.cellSize   = new Vector2(cellW, cellW);
    }

    // 셀 전체 갱신 — 해금 상태 + 존 필터 적용
    void RefreshAllCells()
    {
        if (listParent == null) return;

        bool[] unlocked = GameDataManager.Instance?.MonsterUnlocked
                          ?? new bool[AllMonsterNames.Length];

        for (int i = 0; i < listParent.childCount && i < AllMonsterNames.Length; i++)
        {
            var cell        = listParent.GetChild(i);
            bool isUnlocked = i < unlocked.Length && unlocked[i];
            bool isBoss     = (i % 8) == 7;
            int  zoneIndex  = i / 8;

            // 존 탭 필터링 — 선택된 존이 아니면 숨김
            bool showCell = _selectedZone < 0 || zoneIndex == _selectedZone;
            cell.gameObject.SetActive(showCell);
            if (!showCell) continue;

            // 배경 색상 — 잠금: 어둡게
            var cardBg = cell.GetComponent<Image>();
            if (cardBg != null)
                cardBg.color = isUnlocked
                    ? GetCardColor(i)
                    : new Color(0.12f, 0.12f, 0.16f, 1f);

            // 이름 텍스트
            var nameTMP = cell.Find("NameText")?.GetComponent<TextMeshProUGUI>();
            if (nameTMP != null)
            {
                nameTMP.text  = isUnlocked ? AllMonsterNames[i] : "???";
                nameTMP.color = isUnlocked
                    ? (isBoss ? new Color(1f, 0.85f, 0.3f) : Color.white)
                    : new Color(0.45f, 0.45f, 0.5f);
            }

            // 구역 텍스트
            var zoneTMP = cell.Find("ZoneText")?.GetComponent<TextMeshProUGUI>();
            if (zoneTMP != null)
            {
                zoneTMP.text  = isUnlocked ? AllMonsterZones[i] : "";
                zoneTMP.color = isUnlocked
                    ? ZoneBadgeColors[Mathf.Clamp(zoneIndex, 0, ZoneBadgeColors.Length - 1)]
                    : new Color(0.35f, 0.35f, 0.4f);
            }

            // 아이콘
            var iconImg = cell.Find("IconArea/IconImage")?.GetComponent<Image>();
            if (iconImg != null)
            {
                bool hasSprite = monsterIcons != null
                                 && i < monsterIcons.Length
                                 && monsterIcons[i].sprite != null;
                iconImg.sprite = hasSprite ? monsterIcons[i].sprite : null;
                iconImg.color  = isUnlocked
                    ? (hasSprite ? Color.white : new Color(0.35f, 0.35f, 0.4f))
                    : new Color(0.15f, 0.15f, 0.18f);
            }
        }
    }

    void SelectMonster(int index)
    {
        bool[] unlocked = GameDataManager.Instance?.MonsterUnlocked
                          ?? new bool[AllMonsterNames.Length];
        bool isUnlocked = index < unlocked.Length && unlocked[index];

        // 이전 선택 카드 색 복원
        if (_selectedCardBg != null)
            _selectedCardBg.color = GetCardColor(_selectedIndex);

        _selectedIndex = index;

        if (index >= 0 && index < listParent.childCount)
        {
            _selectedCardBg = listParent.GetChild(index).GetComponent<Image>();
            if (_selectedCardBg != null)
                _selectedCardBg.color = new Color(0.9f, 0.85f, 0.3f);
        }

        detailSection?.SetActive(true);

        // ZoneBanner 색상 갱신
        int zone = index / 8;
        if (detailZoneBanner != null && zone < ZoneBannerColors.Length)
            detailZoneBanner.color = ZoneBannerColors[zone];

        if (isUnlocked)
        {
            // 해금된 몬스터: 실제 정보 표시
            if (detailNameText)      detailNameText.text      = AllMonsterNames[index];
            if (detailStageText)     detailStageText.text     = "구역: " + AllMonsterZones[index];
            if (detailTypeText)      detailTypeText.text      = "유형: " + (index < MonsterTypes.Length ? MonsterTypes[index] : "-");
            if (detailDescText)      detailDescText.text      = AllMonsterDescs[index];
            if (detailKillCountText) detailKillCountText.text = "처치 횟수: 0";
            if (detailDropItemText)  detailDropItemText.text  = "드랍 아이템: 경험치 젬";

            if (detailIconImage != null)
            {
                bool hasSprite = monsterIcons != null
                                 && index < monsterIcons.Length
                                 && monsterIcons[index].sprite != null;
                detailIconImage.sprite = hasSprite ? monsterIcons[index].sprite : null;
                detailIconImage.color  = hasSprite ? Color.white : new Color(0.35f, 0.35f, 0.4f);
            }
        }
        else
        {
            // 미발견 몬스터: ??? 표시
            if (detailNameText)      detailNameText.text      = "???";
            if (detailStageText)     detailStageText.text     = "등장 구역: 미발견";
            if (detailTypeText)      detailTypeText.text      = "유형: ???";
            if (detailDescText)      detailDescText.text      = "아직 만나지 못한 몬스터입니다.\n인게임에서 처치하면 정보가 공개됩니다.";
            if (detailKillCountText) detailKillCountText.text = "처치 횟수: 0";
            if (detailDropItemText)  detailDropItemText.text  = "드랍 아이템: -";
            if (detailIconImage != null)
            {
                detailIconImage.sprite = null;
                detailIconImage.color  = new Color(0.15f, 0.15f, 0.18f);
            }
        }
    }

    Color GetCardColor(int index)
    {
        if (index < 0 || index >= AllMonsterNames.Length) return Color.gray;
        int  zoneIndex = index / 8;
        bool isBoss    = (index % 8) == 7;
        Color base_ = ZoneCardColors[Mathf.Clamp(zoneIndex, 0, ZoneCardColors.Length - 1)];
        return isBoss
            ? new Color(base_.r + 0.12f, base_.g + 0.05f, base_.b + 0.05f)
            : base_;
    }

    public void OnCloseClick()
    {
        detailSection?.SetActive(false);
        _selectedIndex  = -1;
        _selectedCardBg = null;
        gameObject.SetActive(false);
    }
}
