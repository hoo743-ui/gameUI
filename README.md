# GameUI — Unity UI/UX

> 넥슨 연계 취업동아리 프로젝트에서 담당한 몬스터 컬렉션 게임의 **아웃게임 UI/UX** 구현

## Overview

게임 플레이 외부의 메뉴와 컬렉션 경험을 담당하며, 씬 전환과 공통 UI 상태를 안정적으로 관리하는 구조를 구현했습니다.

## My Role

- Main / Title / Collection / Result UI 구현
- Scene Transition 및 Fade UI 구현
- Audio / 공통 Manager 구성
- Monster Collection UI 구현
- UI 흐름과 사용자 경험 개선

## Key Implementations

### Bootstrap Manager

게임 시작 시 필요한 데이터·오디오·UI Manager를 초기화하고 `DontDestroyOnLoad`를 활용해 씬 전환 이후에도 공통 상태가 유지되도록 구성했습니다.

### Runtime UI Transition

UIManager가 런타임에 Fade Canvas를 생성해 씬 전환 효과를 처리하도록 구현했습니다.

### Monster Collection

몬스터 목록 → 상세 정보로 이어지는 컬렉션 UI와 메인 메뉴 패널을 구현했습니다.

## Tech Stack

- Unity
- C#
- TextMeshPro
- Unity UI

## Repository Structure

```text
Assets/
├── Scripts/       # C# gameplay / UI scripts
├── Scenes/        # Unity scenes
└── ...
Packages/
ProjectSettings/
```

## Context

학교 취업동아리 주관 넥슨 연계 프로그램의 프로젝트로, 게임의 아웃게임 UI 레이어를 담당했습니다.

## Safety

이 README 변경은 **문서만 수정**합니다. 기존 Unity Assets, Scripts, Packages, ProjectSettings 및 런타임 동작은 변경하지 않았습니다.
