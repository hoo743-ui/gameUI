using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MonsterDetailPanelUI : MonoBehaviour
{
    private static readonly string[] Names =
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

    private static readonly string[] Zones =
    {
        "숲","숲","숲","숲","숲","숲","숲","숲",
        "동굴","동굴","동굴","동굴","동굴","동굴","동굴","동굴",
        "사막","사막","사막","사막","사막","사막","사막","사막",
        "설원","설원","설원","설원","설원","설원","설원","설원",
    };

    private static readonly string[] Grades =
    {
        "일반","일반","일반","일반","일반","일반","일반","보스",
        "일반","일반","일반","일반","일반","일반","일반","보스",
        "일반","일반","일반","일반","일반","일반","일반","보스",
        "일반","일반","일반","일반","일반","일반","일반","보스",
    };

    private static readonly string[] Descriptions =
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

    [Header("패널 UI 연결")]
    [SerializeField] private Image           iconImage;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI gradeText;
    [SerializeField] private TextMeshProUGUI zoneText;
    [SerializeField] private TextMeshProUGUI descriptionText;

    [Header("몬스터 아이콘 (32개) — 아트팀: label 확인 후 sprite 연결")]
    [SerializeField] private SpriteSlot[] monsterIcons = new SpriteSlot[32];

    void Reset() => InitSlotLabels();

    void OnValidate() => InitSlotLabels();

    void InitSlotLabels()
    {
        if (monsterIcons == null || monsterIcons.Length != Names.Length) return;
        for (int i = 0; i < Names.Length; i++)
        {
            if (monsterIcons[i].label != Names[i])
            {
                var slot = monsterIcons[i];
                slot.label = Names[i];
                monsterIcons[i] = slot;
            }
        }
    }

    public void Open(int index)
    {
        if (index < 0 || index >= Names.Length) return;
        gameObject.SetActive(true);

        if (nameText)        nameText.text       = Names[index];
        if (gradeText)       gradeText.text       = Grades[index];
        if (zoneText)        zoneText.text        = $"등장 스테이지: {Zones[index]}";
        if (descriptionText) descriptionText.text = Descriptions[index];

        if (iconImage)
        {
            bool hasSprite = monsterIcons != null && index < monsterIcons.Length
                             && monsterIcons[index].sprite != null;
            iconImage.sprite = hasSprite ? monsterIcons[index].sprite : null;
            iconImage.color  = hasSprite ? Color.white : new Color(0.35f, 0.35f, 0.4f);
        }
    }

    public void OnCloseClick() => gameObject.SetActive(false);
}
