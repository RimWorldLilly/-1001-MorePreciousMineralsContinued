# [1001] More Precious Minerals (Continued)

RimWorld 1.7-only continuation of **More Precious Minerals**. This mod increases the total-value range of precious mineral lumps generated through the Long-Range Mineral Scanner.

- **Default increase:** 50%
- **Configurable range:** 0–500% (whole-number percentages)
- **Setting location:** Options → Mod settings → [1001] More Precious Minerals (Continued)
- **Controls:** a 0–500% slider with a numeric input field to its right
- **Supported RimWorld version:** 1.7

## Features

The mod changes the value range used by the `PreciousLump` generation step. The configured percentage increases the center of the range while keeping the original range spread unchanged.

This changes the generated lump's total-value range. It does not directly change the scanner's research, scanning speed, or the number of items in an already-created lump.

## Settings

**Percent Increase** accepts an integer from **0 to 500**. The default is **50**. Use the slider to the left of the numeric input field, or type a value directly into the field. Both controls update the same setting.

The range is calculated as follows:

```text
center = 5000 × (1 + Percent Increase / 100)
minimum = center - 1500
maximum = center + 1500
```

Examples:

| Percent Increase | Center value | Generated value range |
|---:|---:|---:|
| 0% | 5,000 | 3,500–6,500 |
| 25% | 6,250 | 4,750–7,750 |
| 50% (default) | 7,500 | 6,000–9,000 |
| 75% | 8,750 | 7,250–10,250 |
| 100% | 10,000 | 8,500–11,500 |
| 200% | 15,000 | 13,500–16,500 |
| 500% | 30,000 | 28,500–31,500 |

The setting is saved in the mod settings and restored when the game loads. When the setting is changed, the mod updates the `PreciousLump` generation definition. Mineral lumps that have already been generated are not recalculated retroactively.

## Installation

1. Install the mod from the [Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=2564097416), or place this repository's mod folder in RimWorld's `Mods` directory.
2. Enable **[1001] More Precious Minerals (Continued)** in the in-game Mods menu.
3. Open Mod settings and adjust **Percent Increase** as desired.

This repository targets RimWorld **1.7 only**. Earlier-version folders have been removed.

## Build from source

The repository uses the RimWorld 1.7 layout:

```text
ModRoot/
├─ About/
├─ Assemblies/
├─ Languages/
├─ Source/
│  ├─ Mod.csproj
│  └─ Settings.cs
└─ Build.bat
```

Requirements:

- .NET SDK 10 or 11
- RimWorld 1.7 installation with `Assembly-CSharp.dll` and `UnityStubs.dll` in the game root
- Harmony 3.0 for RimWorld 1.7 in the Steam Workshop location expected by the project

Run `Build.bat` from the mod root. The build script checks the required DLLs, builds Release, and removes intermediate `bin` and `obj` directories afterward. The compiled assembly is written to:

```text
Assemblies/[1001]MorePreciousMineralsContinued.dll
```

The project resolves the game root from `$(MSBuildProjectDirectory)`. Do not pass script-relative values such as `/p:GameRoot="..\\.."` to MSBuild: `Build.bat` and `Source/Mod.csproj` use different relative-path base directories. See the [RimWorldModBase build instructions](https://github.com/RimWorldLilly/RimWorldModBase/blob/master/README.MD) for the path rules.

## Credits and license

- Original mod author: **papercrane1001**
- Original credit: **prophetly**
- Original project: [papercrane1001/-1001-MorePreciousMineralsContinued](https://github.com/papercrane1001/-1001-MorePreciousMineralsContinued)
- RimWorld 1.7 source maintenance: [RimWorldLilly/-1001-MorePreciousMineralsContinued](https://github.com/RimWorldLilly/-1001-MorePreciousMineralsContinued)
- License: [MIT](About/License.txt)

---

# 한국어 안내

이 모드는 **장거리 광물 스캐너(Long-Range Mineral Scanner)**로 생성되는 귀중한 광물 덩어리의 총 가치 범위를 높입니다.

- **기본 증가율:** 50%
- **설정 범위:** 0~500% (정수 단위)
- **설정 위치:** 옵션 → 모드 설정 → [1001] More Precious Minerals (Continued)
- **지원 버전:** 림월드 1.7 전용

## 기능 및 설정

설정의 **증가율 (%)**에서 0~500 사이의 정수를 지정할 수 있습니다. 기본값은 50%입니다. 왼쪽 슬라이더를 움직이거나 오른쪽 숫자 입력칸에 직접 값을 입력할 수 있으며, 두 입력 방식은 같은 설정값을 사용합니다.

이 설정은 광물 덩어리 생성에 사용되는 `PreciousLump`의 가치 범위 중심값을 증가시킵니다. 최소값과 최대값 사이의 폭(총 3,000)은 그대로 유지됩니다.

계산식:

```text
중심값 = 5000 × (1 + 증가율 / 100)
최소값 = 중심값 - 1500
최대값 = 중심값 + 1500
```

| 증가율 | 중심값 | 생성 가치 범위 |
|---:|---:|---:|
| 0% | 5,000 | 3,500~6,500 |
| 25% | 6,250 | 4,750~7,750 |
| 50% (기본값) | 7,500 | 6,000~9,000 |
| 75% | 8,750 | 7,250~10,250 |
| 100% | 10,000 | 8,500~11,500 |
| 200% | 15,000 | 13,500~16,500 |
| 500% | 30,000 | 28,500~31,500 |

설정값은 모드 설정에 저장되며 게임을 불러올 때 복원됩니다. 설정을 변경하면 광물 덩어리 생성 정의에 새 값이 적용됩니다. 이미 생성되어 있는 광물 덩어리의 가치는 소급해서 다시 계산하지 않습니다.

## 설치

1. [Steam 창작마당](https://steamcommunity.com/sharedfiles/filedetails/?id=2564097416)에서 구독하거나, 이 저장소의 모드 폴더를 RimWorld의 `Mods` 폴더에 넣습니다.
2. 게임 내 모드 목록에서 **[1001] More Precious Minerals (Continued)**를 활성화합니다.
3. 모드 설정에서 원하는 증가율을 지정합니다.

이 저장소는 림월드 **1.7만 지원**합니다. 이전 버전용 폴더는 제거되었습니다.

## 소스 빌드

- .NET SDK 10 또는 11
- 게임 루트에 `Assembly-CSharp.dll` 및 `UnityStubs.dll`이 있는 RimWorld 1.7 설치
- 프로젝트가 지정한 Steam Workshop의 Harmony 3.0 / RimWorld 1.7 DLL

모드 루트에서 `Build.bat`을 실행합니다. 빌드 스크립트가 필요한 DLL의 존재를 확인한 뒤 Release 빌드를 수행하고, 중간 산출물인 `bin`과 `obj` 폴더를 정리합니다. 결과 DLL은 `Assemblies` 폴더에 생성됩니다.

**빌드 경로 주의:** `Build.bat`의 상대경로는 모드 루트 기준이고, `Mod.csproj`의 경로는 프로젝트 디렉터리 기준입니다. 따라서 `/p:GameRoot="..\\.."`처럼 배치 파일 기준 상대경로를 MSBuild에 그대로 전달하면 안 됩니다. 자세한 내용은 [RimWorldModBase 빌드 지침](https://github.com/RimWorldLilly/RimWorldModBase/blob/master/README.MD)을 참고하세요.

## 제작자 및 라이선스

- 원작 제작자: **papercrane1001**
- 원작 크레딧: **prophetly**
- 원본 저장소: [papercrane1001/-1001-MorePreciousMineralsContinued](https://github.com/papercrane1001/-1001-MorePreciousMineralsContinued)
- RimWorld 1.7 소스 관리: [RimWorldLilly/-1001-MorePreciousMineralsContinued](https://github.com/RimWorldLilly/-1001-MorePreciousMineralsContinued)
- 라이선스: [MIT](About/License.txt)
