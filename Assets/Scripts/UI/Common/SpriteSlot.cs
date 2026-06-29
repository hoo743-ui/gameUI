using UnityEngine;

// Inspector에서 각 슬롯의 이름 라벨이 표시됩니다.
// 아트팀이 스프라이트를 연결할 때 어떤 캐릭터/무기 아이콘인지 바로 확인할 수 있습니다.
// ※ label 필드는 코드로 자동 설정됩니다 — 직접 수정하지 마세요.
[System.Serializable]
public struct SpriteSlot
{
    [Tooltip("항목 이름 — 코드 자동 설정")] public string label;
    public Sprite sprite;
}
