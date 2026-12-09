# XRLumina Unity SDK

제공하는 **Basic Sample을 기준으로 설치, 설정, 실행과 앱 적용 방법을 안내합니다.** 데스크톱 평가와 이벤트 로그 수집에 필요한 SDK 컴포넌트와 설정 어셋이 샘플 프리팹에 연결되어 있습니다.

## 1. 설치와 샘플 가져오기

1. Unity 6000.2 이상 프로젝트의 Package Manager에서 SDK를 Git URL 또는 로컬 패키지로 추가합니다.
2. 샘플에 필요한 **URP, Input System, AI Navigation, UGUI**를 준비합니다. Collections와 SDK의 기본 모듈은 패키지 의존성으로 설치됩니다.
3. Package Manager에서 **XRLumina Unity SDK → Samples → Basic Sample → Import**를 선택합니다.
4. [XRLuminaSampleScene1.unity](./Samples~/BasicSample/Scenes/XRLuminaSampleScene1.unity)와 [XRLuminaSampleScene2.unity](./Samples~/BasicSample/Scenes/XRLuminaSampleScene2.unity)를 Build Profiles의 씬 목록에 추가하고 1번 씬을 엽니다.

제공 워크스페이스에는 필요한 패키지와 `Assets/XRLuminaSample`이 준비되어 있으며 두 씬이 빌드 목록에 등록되어 있습니다. Android는 ARM64와 Minimum API Level 26 이상이 필요합니다.

![Basic Sample의 Game View 미리보기](./README/sample-scene.jpg)

샘플의 이동과 입력은 [XRLuminaSamplePlayerController.cs](./Samples~/BasicSample/Scripts/Components/Player/XRLuminaSamplePlayerController.cs)에서 확인합니다. `XRLuminaClient`는 씬 전환 후에도 유지되므로 최초 실행 씬에 하나를 배치합니다.

1번 씬은 24×24m이고 2번 씬은 12×12m입니다. 하늘색 `SCENE 2` 또는 `SCENE 1` 박스에 상호작용하면 상대 씬의 이동 박스 위치로 이동합니다. 플레이어는 박스를 통과할 수 있으며 겹친 상태에서 상호작용할 수 있습니다. [XRLuminaSampleScenePortal.cs](./Samples~/BasicSample/Scripts/Components/Targets/XRLuminaSampleScenePortal.cs)

샘플은 실행을 시작할 때 `Environment`의 `NavMeshSurface` 설정으로 NavMesh를 생성합니다. 지형을 수정한 뒤 실행하면 수정된 지형을 반영합니다. [XRLuminaSampleNavMesh.cs](./Samples~/BasicSample/Scripts/Components/XRLuminaSampleNavMesh.cs)

샘플 씬은 NavMesh 생성 후 맵을 등록하고, 씬이 내려갈 때 방문을 마감합니다. 앱의 씬 이동 코드에서는 로딩 시작 때 `BeginMapTransition()`을 호출하고, 첫 맵과 새 맵의 지형이 준비된 시점에 `SetMapReady(mapId, mapName, vertices, indices)`를 호출합니다. 반복 방문은 같은 맵 ID를 사용합니다. 지형이 없으면 빈 배열을 전달합니다. 여러 씬을 동시에 사용하는 앱은 해당 맵의 메시 배열을 제공하고 `SetHead` / `SetBody`로 새 리그를 연결합니다. [XRLuminaClientController.cs](./Runtime/Unity/Components/Client/XRLuminaClientController.cs)

## 2. 샘플 설정

샘플의 [Prefabs/XRLuminaClient.prefab](./Samples~/BasicSample/Prefabs/XRLuminaClient.prefab)에는 클라이언트와 네 피처 컨트롤러가 붙어 있습니다. 클라이언트의 **Mirroring, Interaction, Eye Tracking, Event Log** 필드도 각 컨트롤러에 연결되어 있습니다.

![현재 클라이언트의 Head Body 및 네 피처 컨트롤러 연결](./README/client-controller.jpg)

클라이언트의 직렬화 필드와 피처 연결 코드는 [XRLuminaClientController.cs](./Runtime/Unity/Components/Client/XRLuminaClientController.cs#L30)에서 확인합니다. **Head**에는 HMD Camera Transform, **Body**에는 플레이어 루트를 연결합니다. 런타임에 XR Rig가 바뀌면 [XRLuminaClientController.cs → SetHead](./Runtime/Unity/Components/Client/XRLuminaClientController.cs#L176)와 [XRLuminaClientController.cs → SetBody](./Runtime/Unity/Components/Client/XRLuminaClientController.cs#L184)로 교체합니다.

설정은 샘플의 `Settings` 폴더에 있는 어셋에서 변경합니다.

| 설정 어셋 | 연결 위치 | 설정할 내용 |
| --- | --- | --- |
| [XRLuminaClientSampleOptions.asset](./Samples~/BasicSample/Settings/XRLuminaClientSampleOptions.asset) / [XRLuminaClientOptionsAsset.cs](./Runtime/Unity/Configuration/XRLuminaClientOptionsAsset.cs) | Client Controller → Client Options | 데스크톱 연결 사용 여부, 포트와 USB |
| [XRLuminaSampleEventLogSettings.asset](./Samples~/BasicSample/Settings/XRLuminaSampleEventLogSettings.asset) / [XRLuminaEventLogSettings.cs](./Runtime/Unity/Configuration/XRLuminaEventLogSettings.cs) | Event Log Controller → Settings | 사용 여부, 프로젝트앱 인증키, 서버 주소, 배치 전송 |
| [XRLuminaSampleMirroringSettings.asset](./Samples~/BasicSample/Settings/XRLuminaSampleMirroringSettings.asset) / [XRLuminaMirroringSettings.cs](./Runtime/Unity/Configuration/XRLuminaMirroringSettings.cs) | Mirroring Controller → Settings | 전송 여부, 해상도, FPS, JPEG 품질 |
| [XRLuminaSampleInteractionSettings.asset](./Samples~/BasicSample/Settings/XRLuminaSampleInteractionSettings.asset) / [XRLuminaInteractionSettings.cs](./Runtime/Unity/Configuration/XRLuminaInteractionSettings.cs) | Interaction Controller → Settings | 기록 FPS, 데드존, 대상 레이어·거리, 캡처 해상도 |
| [XRLuminaSampleEyeTrackingSettings.asset](./Samples~/BasicSample/Settings/XRLuminaSampleEyeTrackingSettings.asset) / [XRLuminaEyeTrackingSettings.cs](./Runtime/Unity/Configuration/XRLuminaEyeTrackingSettings.cs) | Eye Tracking Controller → Settings | 시선 레이어·거리, 기록 FPS, 파노라마 해상도 |
| [XRLuminaSampleCaptureSettings.asset](./Samples~/BasicSample/Settings/XRLuminaSampleCaptureSettings.asset) / [XRLuminaCaptureSettings.cs](./Runtime/Unity/Configuration/XRLuminaCaptureSettings.cs) | Interaction·Eye Tracking 설정 어셋 → Capture Settings | 자동 캡처 조건 |

처음 실행할 때는 다음 항목을 설정합니다. FPS·해상도·배치 주기 등은 기본값으로 시작할 수 있습니다.

- **데스크톱 평가:** Client Options의 `Desktop Enabled`를 켭니다. 클라이언트의 `Head`에는 HMD Camera Transform, `Body`에는 플레이어 루트를 연결합니다.
- **이벤트 로그:** Event Log Settings의 `Enabled`를 켜고 `Project App Auth Key`에 대시보드의 테스트앱 인증키를 입력합니다. 사용하는 서버가 다르면 `Server Url`도 변경합니다.
- **이벤트 UUID:** 씬에서 각 타깃의 `XRLuminaSampleInteractionTarget`을 선택하고 `Event Log Uuid`에 해당 이벤트 UUID를 입력합니다.

같은 기기에서 실행하는 로컬 WAS에는 `http://localhost`와 WAS의 포트를 지정할 수 있습니다. 외부 WAS에는 HTTPS 주소를 사용합니다.

인증키는 테스트앱을 인증하는 값이고, 이벤트 UUID는 기록할 이벤트를 식별하는 값입니다. 이벤트 수집을 사용하지 않을 때는 Event Log Settings의 `Enabled`를 끕니다. 필요한 설정이나 UUID가 빠지면 Console에 설정 위치가 표시됩니다.

### 데스크톱 연결 옵션 화면

![현재 데스크톱 연결 옵션 어셋](./README/client-options.jpg)

### 이벤트 로그 설정 화면

아래는 인증키를 입력하기 전 기본 설정 어셋의 화면입니다. 샘플에서는 같은 항목을 `XRLuminaSampleEventLogSettings.asset`에서 설정합니다.

![현재 이벤트 로그 설정 어셋의 인증키 서버 주소 및 배치 설정](./README/event-log-settings.jpg)

이벤트 로그의 초기화·접수·종료는 [XRLuminaEventLogController.cs](./Runtime/Unity/Components/Features/XRLuminaEventLogController.cs)에서 처리합니다. 타깃에 입력할 UUID 필드는 [XRLuminaSampleInteractionTarget.cs → eventLogUuid](./Samples~/BasicSample/Scripts/Components/Targets/XRLuminaSampleInteractionTarget.cs#L22), 증가량 `1`을 접수하는 실제 샘플 코드는 [XRLuminaSampleInteractionTarget.cs → RecordEventLog](./Samples~/BasicSample/Scripts/Components/Targets/XRLuminaSampleInteractionTarget.cs#L106)입니다.

### 미러링·인터랙션·아이트래킹 설정 화면

![현재 미러링 설정 어셋](./README/mirroring-settings.jpg)

미러링 설정 전달과 GPU 캡처 코드는 [XRLuminaMirroringController.cs](./Runtime/Unity/Components/Features/XRLuminaMirroringController.cs)에서 확인합니다.

![현재 인터랙션 설정 어셋과 Capture Settings 참조](./README/interaction-settings.jpg)

인터랙션의 위치·입력 기록과 캡처 설정 적용은 [XRLuminaInteractionController.cs](./Runtime/Unity/Components/Features/XRLuminaInteractionController.cs)에서 확인합니다.

![현재 아이트래킹 설정 어셋과 Capture Settings 참조](./README/eye-tracking-settings.jpg)

시선 기록과 파노라마 촬영 설정 적용은 [XRLuminaEyeTrackingController.cs](./Runtime/Unity/Components/Features/XRLuminaEyeTrackingController.cs)에서 확인합니다.

## 3. 실행과 결과 확인

1. Unity에서 Play를 시작합니다.
2. 데스크톱 앱에서 장치를 선택하고 테스트앱 세션을 연결합니다.
3. 데스크톱 명령 또는 샘플 타깃으로 측정을 시작합니다.
4. 타깃과 상호작용하면 상호작용 기록과 지정 UUID의 이벤트 증가량 `1`이 전달됩니다.
5. 측정을 종료하면 수집 데이터의 업로드를 확인합니다.

시작·종료 요청은 [XRLuminaSampleTestActions.cs → StartTest / FinishTest](./Samples~/BasicSample/Scripts/Components/Targets/XRLuminaSampleTestActions.cs#L15)를 참고합니다. 실제 세션 준비는 [XRLuminaClientController.cs → SessionReady](./Runtime/Unity/Components/Client/XRLuminaClientController.cs#L24), 콘텐츠 시작·종료 명령은 [XRLuminaClientController.cs → OnCommand](./Runtime/Unity/Components/Client/XRLuminaClientController.cs#L22)로 받을 수 있습니다. 명령 값은 [MeasurementData.cs → TestAction.Start / Finish](./Runtime/Core/Models/MeasurementData.cs#L5)입니다.

이벤트 로그는 데스크톱 연결이나 측정 시작 전에도 수집됩니다. Console에서 UUID별 접수와 실제 배치 전송 시작·성공·실패를 확인할 수 있습니다. `IsEventLogReady`는 이벤트 로그 인증 상태입니다.

Core는 기본 1초마다 UUID별 증가량을 합산하여 전송합니다. WAS는 수신값을 매분 DB에 저장하므로, 전송 성공 직후에는 현재 분의 값이 DB에 아직 보이지 않을 수 있습니다.

### 샘플 조작과 타깃 실행

| 환경 | 입력 | 동작 |
| --- | --- | --- |
| PC | WASD / 방향키, Left Shift | 이동 / 빠른 이동 |
| PC | 마우스 이동 | 시점 회전 |
| PC | E / 마우스 왼쪽 버튼 | 화면 중앙 타깃 실행 |
| PC | Esc | 커서 잠금 해제 |
| 화면 UI | 왼쪽 / 오른쪽 패드 | 이동 / 시점 회전 |
| 화면 UI | 중앙 과녁 버튼 | 화면 중앙 타깃 실행 |
| VR | HMD | 카메라 위치·회전 갱신 |
| VR | 왼손 스틱 / 오른손 스틱 X축 | 이동 / 좌우 회전 |
| VR | 오른손 트리거 | 화면 중앙 타깃 실행 |

PC에서는 Esc로 커서를 푼 뒤 패드를 조작할 수 있고, UI 밖을 클릭하면 마우스 시점 조작으로 돌아갑니다. 커서를 푼 상태에서는 우클릭 드래그로 시점을 회전할 수 있습니다. 화면 패드·버튼은 [XRLuminaSampleMobileControls.cs](./Samples~/BasicSample/Scripts/Components/UI/XRLuminaSampleMobileControls.cs)에서 연결합니다.

샘플은 HMD 카메라 정면을 기본 6m까지 Raycast하여 대상을 선택합니다. 타깃 선택은 [XRLuminaSamplePlayerController.cs → TryInteractWithTarget](./Samples~/BasicSample/Scripts/Components/Player/XRLuminaSamplePlayerController.cs#L462), 상호작용·UUID 로그 접수는 [XRLuminaSampleInteractionTarget.cs → Interact](./Samples~/BasicSample/Scripts/Components/Targets/XRLuminaSampleInteractionTarget.cs#L88)에서 이어집니다.

### 측정 상태에 따른 동작

| 상태 | 미러링 | 위치·상호작용·시선·자동 캡처 | 이벤트 로그 |
| --- | --- | --- | --- |
| HMD 선택 전 | 대기 | 대기 | 설정이 활성화되어 있으면 독립 수집 |
| HMD 선택 완료 | 코어에서 시작 | 대기 | 계속 수집 |
| 측정 시작 | 유지 | 기록·판정 시작 | 계속 수집 |
| 측정 종료 | 중지 | 기록 종료·업로드 | 계속 수집 |

클라이언트에서 할당한 피처를 초기화하는 코드는 [XRLuminaClientController.cs → Start](./Runtime/Unity/Components/Client/XRLuminaClientController.cs#L107)입니다. 측정 피처는 전달받은 클라이언트의 연결·측정 이벤트를 구독합니다. 미러링은 해당 이벤트를 구독하지 않고, 프레임 종료마다 코어의 캡처 요청을 조회해 카메라의 GPU 픽셀만 반환합니다. HMD 선택 메시지 처리, FPS 제어, 픽셀 방향·채널 변환, JPEG 압축과 전송은 네이티브 코어에서 수행합니다. 컴포넌트 비활성화 시 코어 요청을 취소하며, 읽는 중인 렌더 타깃은 GPU 콜백이 끝난 뒤 해제합니다.

## 4. 자동 캡처 조건 변경

![현재 공유 캡처 조건 설정 어셋](./README/capture-settings.jpg)

`XRLuminaSampleCaptureSettings.asset`의 값을 변경합니다. 상호작용·시선 설정 어셋이 이 캡처 어셋을 참조하며, 각 컨트롤러가 독립된 판단 상태를 생성합니다.

| 설정 | 판단 기준 |
| --- | --- |
| Stationary Duration Seconds / Stationary Movement Threshold | 정지 시간과 XZ 누적 이동 거리 |
| Yaw Window Seconds / Yaw Required Reversals / Yaw Minimum Swing Degrees | 일정 시간 동안 머리 방향 반전 |
| Interaction Window Seconds / Interaction Required Count | 동일 대상·입력 반복 |
| Gaze Stationary Duration Ms / Gaze Movement Threshold Meters | 시선 캡처에 사용할 플레이어 정지 구간 |

판정 구현은 [HeuristicCapturePolicy.cs](./Runtime/Unity/Capture/HeuristicCapturePolicy.cs)와 [GazeCapturePolicy.cs](./Runtime/Unity/Capture/GazeCapturePolicy.cs)에서 확인합니다.

시선 기록 간격은 Eye Tracking Settings의 `Frames Per Second`를 사용합니다. 시선 레이캐스트 대상에는 Collider가 있어야 합니다. 캡처 어셋을 비우면 해당 자동 캡처를 생략합니다. 다른 판정 알고리즘이 필요하면 [IXRLuminaHeuristicCapturePolicy.cs](./Runtime/Unity/Contracts/IXRLuminaHeuristicCapturePolicy.cs) 또는 [IXRLuminaGazeCapturePolicy.cs](./Runtime/Unity/Contracts/IXRLuminaGazeCapturePolicy.cs)를 구현하고 [XRLuminaInteractionController.cs → SetCapturePolicy](./Runtime/Unity/Components/Features/XRLuminaInteractionController.cs#L97) / [XRLuminaEyeTrackingController.cs → SetCapturePolicy](./Runtime/Unity/Components/Features/XRLuminaEyeTrackingController.cs#L85)로 등록합니다.

## 5. 내 앱에 적용

샘플에서 확인한 프리팹과 설정 어셋을 사용합니다.

1. 앱의 시작 씬에 `XRLuminaClient` 프리팹을 배치합니다.
2. 설정 어셋을 복제하여 앱에 맞는 값을 지정하고 각 컨트롤러의 필드에 연결합니다. 캡처 설정은 피처 설정 어셋의 `Capture Settings`에 연결합니다.
3. 클라이언트의 `Head`, `Body`를 앱의 카메라와 플레이어에 연결합니다.
4. 앱의 입력·게임 이벤트에서 SDK API를 호출합니다. 샘플의 입력 처리와 UI 코드는 앱에 맞게 바꿀 수 있습니다.

샘플의 일반 호출은 `XRLuminaClientController.Instance`를 사용합니다. 실제 호출 예제는 [XRLuminaSampleInteractionTarget.cs](./Samples~/BasicSample/Scripts/Components/Targets/XRLuminaSampleInteractionTarget.cs#L88)와 [XRLuminaSampleTestActions.cs](./Samples~/BasicSample/Scripts/Components/Targets/XRLuminaSampleTestActions.cs)를 참고합니다.

```csharp
using XRLumina.Unity.Components.Client;

XRLuminaClientController.Instance.EventLog(eventUuid, 1);
```

이벤트 UUID는 샘플 타깃처럼 호출 스크립트의 직렬화 필드에 지정합니다. `EventLog`의 반환값 `true`는 Core 대기열 접수를 뜻합니다.

```csharp
var client = XRLuminaClientController.Instance;
client.RequestStart();
client.RequestFinish();
client.RecordInteractionEvent(kind, target, input);
```

이벤트 종류는 [MeasurementData.cs → EventKind](./Runtime/Core/Models/MeasurementData.cs#L22)의 Task·Npc·Gesture·Controller·Object를 사용합니다.

테스트 시작·종료 요청의 결과는 데스크톱 응답으로 확정됩니다. 현재 상태는 `IsAuthenticated`, `IsMeasuring`, `IsEventLogReady`로 확인합니다. 프리팹을 사용할 때 생성·Tick·종료 처리는 SDK가 관리합니다.

## 이벤트 로그만 사용하는 경우

샘플 프리팹을 사용한다면 Client Options의 `Desktop Enabled`를 끄고 Event Log Settings만 설정합니다. Head, Body와 XR 리그를 연결할 필요가 없습니다.

컴포넌트만 사용하려면 빈 GameObject에 `XRLuminaEventLogController`를 붙이고 `Settings`에 `XRLuminaEventLogSettings` 어셋을 연결합니다. 호출 스크립트의 직렬화 필드에 이 컨트롤러를 할당하고 `EventLog(eventUuid, 1)`을 호출합니다. 이벤트 로그 컨트롤러는 자체적으로 초기화와 종료를 처리합니다. 구현은 [XRLuminaEventLogController.cs](./Runtime/Unity/Components/Features/XRLuminaEventLogController.cs), Core 전달과 전송 로그 출력은 [XRLuminaEventLogClient.cs](./Runtime/Core/API/XRLuminaEventLogClient.cs)에서 확인합니다.

새 어셋은 `Create > XRLumina` 메뉴에서 만들 수 있습니다. SDK의 `Runtime/Unity/Configuration`에 있는 기본 어셋은 SDK 기본 프리팹에 연결되어 있고, 샘플은 위의 샘플용 어셋을 사용합니다.

## 동작하지 않을 때

- **데스크톱 연결:** 장치·테스트앱 세션 선택과 Client Options의 연결 설정을 확인합니다.
- **포트 충돌:** 같은 로컬 포트를 사용하는 프로그램이 있는지 확인합니다.
- **이벤트 로그:** Event Log Settings의 Enabled·인증키·서버 주소와 타깃의 이벤트 UUID, Console 전송 결과를 확인합니다.
- **캡처:** Head의 Camera, Body, 피처 설정 어셋의 Capture Settings 연결을 확인합니다.
- **라이브러리 교체:** 이미 네이티브 라이브러리를 로드한 Unity Editor는 완전히 재실행해야 새 바이너리를 사용합니다.

<details>
<summary>직접 초기화하거나 수집 정책을 구현하는 경우</summary>

## 컴포넌트 없이 C# API 사용

이미 Unity 수명 관리 코드가 있거나 직접 연결하려면 아래 API를 사용합니다. 제공 클라이언트 컴포넌트를 사용하는 경우 코어를 중복 생성하지 않습니다.


```csharp
using System;
using UnityEngine;
using XRLumina.Core.API;
using XRLumina.Core.Contracts;
using XRLumina.Core.Models;
using XRLumina.Unity.Configuration;

XRLuminaClientOptionsAsset options = ScriptableObject.CreateInstance<XRLuminaClientOptionsAsset>();
options.ClientId = "persistent-device-id";
options.Model = "device-model";
options.Name = "device-name";
IXRLuminaTriggers client = XRLuminaClient.Create(options, callbacks);
client.Start();
```

`callbacks`는 콘텐츠에서 구현한 `IXRLuminaCallbacks`입니다. 구현 예제는 [XRLuminaClientController.cs](./Runtime/Unity/Components/Client/XRLuminaClientController.cs)에 있습니다.

| 실행 시점 | 호출 |
| --- | --- |
| 콘텐츠 초기화 | `XRLuminaClient.Create(options, callbacks)` 후 `Start()` |
| 매 갱신 | `Tick(deltaSeconds)` |
| 연결 정지 | `Stop()` |
| 콘텐츠 종료 | `Dispose()` |

생성, 실행, 데이터 제출, Tick과 폐기는 같은 스레드에서 수행합니다. Unity 예제는 `Update`에서 `Time.unscaledDeltaTime`을 전달합니다. 콜백과 시간 제한은 Tick에서 처리하므로 완료를 기다리는 중에도 Tick을 계속 호출합니다.

직접 생성한 옵션 인스턴스는 클라이언트 폐기 후 `UnityEngine.Object.Destroy(options)`로 해제합니다. 제공 컴포넌트는 실행용 옵션의 복제와 해제를 관리합니다.

`ClientId`는 실행마다 바뀌지 않는 장치 식별자입니다. `Host`가 비어 있으면 UDP로 탐색하고, 지정되어 있으면 해당 주소에 접속합니다. 기본 포트는 TCP 9999, 탐색 UDP 9998, Android USB 브리지용 로컬 TCP 10000입니다. USB 활성화는 `UsbEnabled`로 지정합니다.

## 트리거와 콜백

| 트리거 | 동작 |
| --- | --- |
| `RequestStart()`, `RequestFinish()` | 데스크톱에 측정 시작과 종료 요청 |
| `SendTracking(...)` | 사용자 자세 제출 |
| `SendInteractionEvent(...)`, `SendMesh(...)` | 상호작용과 공간 메쉬 제출 |
| `SendGaze(...)`, `SendCameraPose(...)` | 시선과 촬영 자세 제출 |
| `ConfigureMirroring(...)` | 코어 미러링 설정 적용 |
| `PollMirrorCapture(...)` | 코어가 발급한 GPU 캡처 요청 조회 |
| `SubmitMirrorPixels(...)` | 원본 픽셀을 코어 JPEG 인코딩·전송에 제출 |
| `CancelMirrorCapture(...)` | GPU 캡처 실패·자원 해제 통보 |
| `SendMirrorFrame(...)` | 기존 인코딩 이미지 직접 제출 |
| `SendCapture(...)`, `SendScreenshot(...)` | 캡처 이미지와 발생 원인 제출 |
| `Flush(...)` | 업로드 요청 ID 반환 |
| `FlushAsync(...)` | 코어 완료 콜백과 연결된 `Task<FlushResult>` 반환 |

| 콜백 | 전달 내용 |
| --- | --- |
| `OnSessionReady(session)` | 새 세션 정보 |
| `OnSessionAccepted(session)` | 세션 수락 결과 |
| `OnDisconnected()` | 선택 연결 해제 |
| `OnMeasurementStarted()`, `OnMeasurementFinished()` | 데스크톱 명령으로 확정된 측정 상태 |
| `OnCommand(action)` | 측정 시작과 종료 명령 |
| `OnFault(error)` | 코어 또는 콜백 처리 오류 |
| `OnFlushCompleted(id, ok, error)` | 요청 ID에 해당하는 업로드 결과 |

요청의 `true`는 코어 송신 대기열 등록 성공입니다. 측정 상태는 요청 반환값이 아니라 데스크톱 명령에 따른 콜백으로 확정합니다. 잘못된 입력은 예외로 전달되고, 제출할 수 없는 세션·연결·대기열 상태는 `false`로 전달됩니다.

## 데이터 제출

```csharp
bool submitted = client.SendTracking(new Tracking
{
    Timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
    Head = new Pose
    {
        Position = new Vector3 { X = 1, Y = 2, Z = 3 },
        Rotation = new Vector3 { X = 0, Y = 90, Z = 0 },
    },
    Body = new Pose
    {
        Position = new Vector3 { X = 1, Y = 0, Z = 3 },
        Rotation = new Vector3 { X = 0, Y = 90, Z = 0 },
    },
});
XRLuminaClient.RequireSubmitted(submitted);
```

`RequireSubmitted`는 `false`를 예외로 처리하는 선택적 보조 API입니다. 직접 반환값을 확인해 콘텐츠에서 처리해도 됩니다. DTO의 `Vector3`는 `UnityEngine.Vector3`와 다르며 좌표 수집과 변환은 콘텐츠가 수행합니다. 전송 함수는 입력 배열과 문자열을 네이티브 호출 반환 전에 복사합니다.

## 완료 대기

```csharp
FlushResult result = await client.FlushAsync(FlushGroup.Interaction, 0.2f);
if (!result.IsSuccess)
{
    Console.Error.WriteLine(result.Error);
}
```

코어가 요청 ID, 응답과 시간 초과를 관리하고, Interop이 그 콜백을 해당 Task의 결과로 연결합니다. 콘텐츠에서 요청 ID별 대기 사전을 다시 만들 필요가 없습니다. `FlushAsync`를 사용해도 `OnFlushCompleted` 콜백은 동일하게 전달됩니다. 기본 제한 시간은 10초이며, 폐기 시 미완료 Task는 실패 결과로 끝납니다. 잘못된 인자나 폐기된 핸들은 요청 시 예외가 발생합니다.

콜백 계약을 직접 사용할 경우 `Flush`로 받은 ID와 `OnFlushCompleted`의 ID를 연결합니다. Flush 성공은 해당 업로드 요청의 응답이며 전체 분석 완료를 뜻하지 않습니다.

Unity 코루틴을 사용하는 기능은 SDK 클라이언트 컴포넌트의 `WaitForUpload`에서 Task 완료를 기다립니다. 코어가 완료와 시간 제한을 판정하고 Interop이 Task를 연결하므로 콘텐츠가 요청 ID별 대기를 중복 구현하지 않습니다.

## 포함 라이브러리

| 대상 | 파일 |
| --- | --- |
| macOS Editor와 Player | `libxrlumina_core_osx_universal.dylib` |
| Android ARM64 | `libxrlumina_core_android_arm64.so` |
| Android USB | `xrlumina_usb_android.aar` |
| iOS ARM64 | `libxrlumina_core_ios_arm64.a` |
| visionOS ARM64 실기기 | [libxrlumina_core_visionos_arm64.a](./Runtime/Libs/XRLuminaCore/libxrlumina_core_visionos_arm64.a) |

라이브러리는 `Runtime/Libs/XRLuminaCore`에 있으며 `.meta`로 해당 플랫폼에서만 사용하도록 설정합니다. Android USB의 `Activity` 전달과 시작·종료는 SDK 연결 컴포넌트에서 처리합니다. iOS와 visionOS는 `__Internal`로 C API를 호출합니다.

Vision Pro 실기기 빌드에는 visionOS Device SDK를 사용합니다. SDK는 앱에 설명이 없으면 Xcode 프로젝트의 `Info.plist`에 로컬 네트워크 사용 설명을 추가합니다. [XRLuminaVisionOSBuildProcessor.cs](./Editor/XRLuminaVisionOSBuildProcessor.cs)

데스크탑 연결에는 Vision Pro의 로컬 네트워크 접근 권한이 필요합니다. `Host`에 데스크탑 주소를 넣으면 TCP로 직접 연결합니다. UDP 자동 탐색은 앱 서명에 `com.apple.developer.networking.multicast` 권한이 필요합니다.

외부 라이브러리의 고지와 라이선스는 `ThirdPartyNotices.txt`에 포함됩니다.

## 이벤트 로그 직접 생성

컴포넌트 없이 직접 수명을 관리하려면 `new XRLuminaEventLogClient(settings)`로 `XRLuminaEventLogSettings`를 전달하고 Core에 이벤트 UUID와 증가량을 전달한다. 이벤트 수집에는 Tick이나 UnityWebRequest가 필요하지 않으며 Core가 인증·합산·배치·HTTPS 전송·재시도를 자체 처리한다. 인증 전 이벤트도 누적하고 IsReady는 토큰 인증 상태만 나타낸다. 백그라운드 전환 시 Flush로 전송을 시도하지만, 앱 종료 시 전달 완료나 디스크 복구는 보장하지 않는다.

배치 주기 기본 1000ms, 요청 제한 10000ms, 대기 배치 64개다. 서버 API 응답 성공은 메모리 접수이며 1분 로테이션 뒤 DB에 저장된다. 실패한 배치는 같은 배치 ID로 최대 8시간 재시도한다. 서버가 전송된 UUID의 앱 소속을 검증한다. 정수 증가량만 지원하며 원본 이벤트 이력·카테고리·기기별 키는 추가하지 않는다.

새 `xrl_log_*` 함수를 포함한 Core 라이브러리가 필요하다. macOS/Android/iOS/visionOS 바이너리를 패키지에 반영했으며 Windows는 Windows 환경에서 Core를 빌드해야 한다. 이미 네이티브 라이브러리를 로드한 Unity Editor는 재시작 후 새 바이너리를 사용한다.

## 구성

| 위치 | 역할 |
| --- | --- |
| `Runtime/Libs/XRLuminaCore` | 네이티브 공용 코어와 Android USB 라이브러리 |
| `Runtime/Core/API` | 클라이언트 생성과 설정 |
| `Runtime/Core/Contracts` | `IXRLuminaTriggers`, `IXRLuminaCallbacks` 공개 규약 |
| `Runtime/Core/Models` | 측정 데이터와 세션 및 완료 결과 DTO |
| `Runtime/Core/Interop` | 내부 C ABI 호출, 메모리 수명, 데이터와 콜백 변환 |
| `Runtime/Unity/Components/Client` | 코어를 Unity 생명주기에 연결하는 클라이언트 컴포넌트 |
| `Runtime/Unity/Components/Features` | 기록, 시선과 미러링 기능 컴포넌트 |
| `Runtime/Unity/Capture`, `Models`, `Contracts` | 촬영 내부 구현, 기록 데이터와 콘텐츠 정책 연결 규약 |
| `Samples~/BasicSample` | SDK 컴포넌트를 사용하는 콘텐츠 예제 |

공개 네임스페이스는 `XRLumina.Core.API`, `XRLumina.Core.Contracts`, `XRLumina.Core.Models`입니다. `Interop`은 패키지 내부 구현입니다. 호출 측에 FlatBuffers 생성 코드와 런타임을 추가하지 않습니다.

</details>
