# CLAUDE.md

> ⚠️ **이 파일은 매 작업 시작 시 반드시 먼저 읽고, 모든 작업의 기준으로 삼을 것.**

---

## 🎯 가장 중요한 정보 (TL;DR)

- **나(작업자) = 수훈**, **담당 = 아웃게임 UI 단독**
- **메인 브랜치 미진입 상태** → 개인 Unity 프로젝트에서 단독 작업 → 추후 merge
- **수정 가능 폴더**: `Assets/Scripts/UI/`, `Assets/Scenes/`, `Assets/Prefabs/UI/`, `Assets/Art/UI/`, `Assets/Audio/UI/`
- **수정 절대 금지**: 다른 팀원 폴더 (`Scripts/Player/`, `Scripts/Enemy/`, `Scripts/Combat/`, `Scripts/Progression/`)
- **C# 경험 없음** → 코드는 항상 전체 코드 제공, 한국어로 친절히 설명
- **Unity 기초 약함** → 새 개념 등장 시 짧게 풀어서 설명
- **응답 언어**: 한국어

---

## 🎮 프로젝트 정보

- **프로젝트명**: 두쫀쿠 서바이버 — Teamyroom 팀 프로젝트
- **장르**: 뱀파이어 서바이벌류 (액션, 캐주얼, 탄막 슈팅, 핵 앤 슬래시)
- **컨셉**: 헬창 근육질 몬스터들에게 음식을 먹여 타락시키는 멸치 주인공의 황당+유머
- **플랫폼**: Windows
- **엔진**: Unity 6 (6000.3.7f1) · URP 2D · New Input System
- **시점**: 2D 탑다운, 1인 플레이
- **조작**: WASD (이동)

---

## 👤 내 역할: 아웃게임 UI 단독 담당

### 만들 씬 5개
| 씬 이름 | 내용 | 우선순위 |
|---|---|---|
| `Title` | 게임 타이틀, "시작" 버튼 | 1 |
| `MainMenu` | 메뉴 허브 (시작/도감/상점/설정/종료) | 2 |
| `Result` | 결과 화면 (생존시간, 처치수, 골드 등) | 3 |
| `Collection` | 도감 (유물 조합법) | 4 |
| `Cutscene` | 컷씬 3장면 (보류 — 기획서 대기 중) | 5 |

### 만들 공통 시스템
- `SceneLoader` — 씬 전환 매니저
- `GameDataManager` — 영구 데이터 (골드, 해금 정보, 도감 진행도)
- `AudioManager` — BGM/SFX
- `UIManager` — 페이드인/아웃 등 공통 UI 효과

### 게임 흐름도
```
[Title] → [MainMenu] → [Cutscene] → [Game(인게임)] → [Result] → [MainMenu]
              ├─→ [Collection] (도감)
              └─→ [Shop] (상점, 스탯 강화)
```

---

## 🚫 절대 금지 사항

### Unity MCP 작업 시
- ❌ `Game.unity` 씬에 GameObject 추가/삭제/수정 (다른 팀원 작업물)
- ❌ `Scripts/Core/` 단독 수정 (전원 합의 필요)
- ❌ 다른 담당자 폴더 내 파일 수정
- ❌ Core 인터페이스(`IDamageable`, `IExperienceSource`, `GameEvents` 등) 단독 수정

### 코드 작성 시
```csharp
// ❌ 금지 — 타 파트 클래스 직접 참조
PlayerController player = FindObjectOfType<PlayerController>();

// ✅ 허용 — Inspector 주입 / 인터페이스 / 이벤트 버스
[SerializeField] private Transform _playerTransform;
GameEvents.OnPlayerDied += HandlePlayerDied;
```

### 파일/폴더 명명
- ❌ 한글 파일명, 한글 폴더명 (Unity 빌드 이슈)
- ❌ 띄어쓰기 (예: `Main Menu.unity` ❌ → `MainMenu.unity` ✅)
- ✅ PascalCase 사용 (예: `TitleManager`, `MainMenuButton`)

---

## ✅ 작업 원칙 (Claude Code에게)

1. **새 작업 시작 전 이 CLAUDE.md를 먼저 다시 읽을 것**
2. **C# 코드는 부분 수정(`...`) 표기 없이 항상 전체 코드 제공** (작업자가 복붙해서 쓸 수 있게)
3. **새 개념(Canvas, Component, Prefab, ScriptableObject 등) 등장 시 1~2줄 한국어 설명 추가**
4. **단계별로 쪼개서 진행** — 한 번에 여러 파일/기능을 만들지 말고, 한 단계씩 확인 후 진행
5. **파일 만들 때 위치 명확히 명시** — "이 파일은 `Assets/Scripts/UI/Title/` 안에 만드세요" 식으로
6. **씬 이름/스크립트 이름은 영문 PascalCase**
7. **한글 텍스트가 필요한 UI는 TextMeshPro + 한글 폰트 에셋 사용** (LiberationSans는 한글 미지원)
8. **다른 담당자 폴더는 절대 건드리지 않기**
9. **막히는 부분이 생기면 작업자에게 인스펙터/Hierarchy 캡처를 요청**
10. **작업 후 결과 요약과 다음 단계 제안**

---

## 📋 게임 콘텐츠 정보

### 컷씬 내용 (이미 확정)
- **Scene 1**: 자신의 비실한 모습을 보고 좌절하는 주인공
- **Scene 2**: 다른 근육질 몬스터들을 보고 분노
- **Scene 3**: 다른 몬스터들이 음식 먹고 뚱뚱해지는 걸 상상하며 음식을 준비

### 도감 - 유물 조합표 (10개 확정)
| 번호 | 합성 유물 | 재료 A | 재료 B |
|---|---|---|---|
| 1 | 두쫀쿠 | 피스타치오 | 마시멜로우 |
| 2 | 버터떡 | 설탕 | 버터 |
| 3 | 허니버터칩 | 버터 | 꿀 |
| 4 | 마라탕 | 마라 | 중국당면 |
| 5 | 탕후루 | 과일 | 설탕 |
| 6 | 대왕 카스테라 | 계란 | 우유 |
| 7 | 요아정 | 아이스크림 | 과일 |
| 8 | 약과쿠키 | 약과 | 쿠키 |
| 9 | 달고나커피 | 우유 | 커피 |
| 10 | 김피탕 | 김치 | 고기 |

### 인게임 화면 정보 (참고용 — 내 담당 아님)
인게임 UI는 각 담당자가 자기 폴더에서 처리. 나는 **아웃게임 씬에서 인게임 데이터를 받아 결과로 표시**할 뿐.

---

## 🤝 팀 폴더 소유권

| 폴더 | 담당자 | 비고 |
|---|---|---|
| `Scripts/Core/` | 전원 합의 | 단독 수정 금지 |
| `Scripts/Player/` | 정준 | 건드리지 않음 |
| `Scripts/Enemy/` | 유승 | 건드리지 않음 |
| `Scripts/Combat/` | 영빈 | 건드리지 않음 |
| `Scripts/Progression/` | 영빈 | 건드리지 않음 |
| **`Scripts/UI/`** | **수훈 (나)** | **내 작업 영역** |
| **`Scenes/`** | **수훈 (나)** | **씬 추가 시 카톡 공지 필요** |

---

## 📌 현재 진행 상황

- [x] Unity 프로젝트 생성 (`C:\Users\LG\UI\`)
- [x] 폴더 구조 생성 (Scripts/UI/Title, MainMenu, Result, Collection, Cutscene, Common)
- [x] 한글 폰트(Pretendard) 적용 확인
- [x] 공통 시스템 스크립트 완성
  - [x] `GameManagers.cs` — 게임 시작 시 매니저 자동 생성
  - [x] `GameDataManager.cs` — 골드/도감 영구 저장 (PlayerPrefs), 인게임→결과 임시 데이터 전달
  - [x] `AudioManager.cs` — BGM/SFX 재생, 볼륨 조절, BGM 페이드
  - [x] `UIManager.cs` — 씬 전환 페이드인/아웃
  - [x] `SceneLoader.cs` — Load() / LoadWithFade() 정적 메서드
- [x] Title 씬 (`Assets/Scenes/Title.unity`) — Build Index 1
- [x] MainMenu 씬 (`Assets/Scenes/MainMenu.unity`) — Build Index 2
  - 5개 패널: SettingsPanel / ShopPanel(통합됨) / GameGuidePanel / MonsterCollectionPanel / QuitConfirmPanel
  - CollectionPanel: 음식 도감 팝업 (PDF 기준 — CollectionButton이 팝업 열기)
  - GoldText: GameDataManager.TotalGold 연동
- [x] Result 씬 (`Assets/Scenes/Result.unity`) — Build Index 3
  - 골드 공식: 몬스터/50 + 전리품상자×50 + 플레이타임 5분당 100G
  - STAGE CLEAR(30분 생존) / STAGE OVER 런타임 표시
- [x] Collection 씬 (`Assets/Scenes/Collection.unity`) — Build Index 4
  - 탭 3개: 기본재료(16개) / 유행음식(10개) / 뇌절음식(5개)
  - CollectionItem 프리팹: `Assets/Prefabs/UI/CollectionItem.prefab`
- [x] GameDataManager 확장
  - BasicIngredientUnlocked[16], StartingFoodSetCosts[16], SetStartingFoodWithCost()
  - UltimateWeaponUnlocked[5], StartingWeaponIndex
- [x] Editor 유틸: ShopPanelCreator.cs / FullWireSetup.cs / MonsterCollectionWire.cs
- [x] 전체 씬 Inspector 연결 검증 완료 (2026-05-28)
- [x] Build Settings 씬 등록 완료 (Title=0 / MainMenu=1 / Result=2 / Collection=3 / Cutscene=4)
- [x] UI 최종 개선 (2026-05-29)
  - [x] `ButtonEffect.cs` — 버튼 hover/click 스케일 애니메이션 (원하는 버튼에 Add Component)
  - [x] `CountUpText.cs` — 숫자/시간 카운트업 유틸
  - [x] `ResultUI.cs` — 항목 순서대로 등장 + 숫자 카운트업 연출
  - [x] `CollectionItemUI.cs` — 미해금 실루엣 색상 개선
  - [x] `MonsterCollectionPanelUI.cs` — 패널 너비에 맞게 셀 자동 크기 조정
- [x] 파일 구조 정리 (2026-05-29)
  - [x] `ShopPanelUI.cs` → `Scripts/UI/MainMenu/` 로 이동
  - [x] `MonsterItem.prefab` 삭제 (구버전)
  - [x] `GameDataManager.SetLastGameResult()` 추가 — merge 팀원 연동 창구
- [x] GitHub 연동 & 프로젝트 정리 (2026-06-29)
  - [x] 원격 저장소 연결: `https://github.com/hoo743-ui/gameUI.git` (`main` 브랜치)
  - [x] `.gitignore` 추가 (Unity 표준 — `Library/`, `Logs/`, `UserSettings/`, `*.csproj/*.sln` 등 자동 생성물 제외)
  - [x] 쓰레기 파일 정리 (실행에 영향 없음 확인 후 삭제)
    - `pdf_content.txt` (루트) — 기획서 PDF 텍스트 덤프 임시파일
    - `Assets/Scenes/SampleScene.unity` — Unity 기본 샘플 씬 (코드 참조 0건 확인)
    - `Assets/_Recovery/` — Unity 자동 복구 백업본 (`0.unity` 등)
    - `Assets/Screenshots/` — 개발 중 캡처본
  - [x] `EditorBuildSettings`에서 SampleScene 항목 제거 → `Title`이 시작 씬(Index 0)이 됨
  - [x] `.gitignore`에 Screenshots/_Recovery/pdf_content.txt 패턴 추가 (재발 방지)
  - 참고: `Assets/Editor/` 셋업 스크립트는 컴파일/재사용 위해 **삭제하지 않고 그대로 보관**
- [ ] Cutscene 씬 생성 (기획서 대기 중 — 보류)

### ⚠️ 현재 알려진 제한사항
- Game 씬은 팀원 작업 → 게임시작 버튼은 merge 후에야 정상 동작
- **Play 모드에서만 버튼 동작** (Edit 모드에선 클릭 무반응이 정상)
- BGM/SFX AudioClip 미연결 (사운드 팀 대기)
- 스프라이트 미연결 → 아트 완성 후 basicIcons/trendyIcons/ultimateIcons/monsterIcons 배열에 드래그앤드롭
- 인게임 연동 미완 → merge 후 StartingWeaponIndex → 플레이어 시작 무기 적용 필요
- 결과 화면 "조합한 음식" 섹션 미구현 → merge 후 LastEquippedWeapons 전달 필요

새 작업 진행 시 위 체크리스트 갱신할 것.

---

## 🛠️ 환경 정보

- **OS**: Windows / **Unity**: 6000.3.7f1 / **렌더**: URP 2D / **입력**: New Input System
- **프로젝트 경로**: `C:\Users\LG\UI\`
- **MCP 도구**: Unity MCP 사용 가능
- **GitHub 저장소**: `https://github.com/hoo743-ui/gameUI` (`main` 브랜치)

### 📤 작업물 깃허브에 올리는 법 (수정 후 3줄)
```bash
git add -A                       # 변경된 파일 전부 담기
git commit -m "수정 내용 설명"     # 메시지와 함께 저장
git push                         # 깃허브에 업로드
```
