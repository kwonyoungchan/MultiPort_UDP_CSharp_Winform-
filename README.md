# 🛰️ High-Performance UDP Monitoring System (WinForm)

본 프로젝트는 .NET WinForm 환경에서 **10개 이상의 포트**를 통해 고속(50Hz 이상)으로 데이터를 송수신하고, 이를 UI 스레드 중단 없이 실시간으로 모니터링하기 위한 기술적 도전과 해결책을 다룹니다.

---

## 🏗️ 프로젝트 폴더 구조 (Project Structure)

```text
UdpTestApp/
├── Program.cs              # 애플리케이션 진입점 및 폼 동시 실행 제어
├── DataManager.cs          # 비즈니스 로직, 구조체 정의, 파싱 및 엔디안 헬퍼
├── ServerForm.cs           # 메인 서버 UI: 포트별 상태 모니터링 및 수신 로직
├── ServerForm.Designer.cs
├── ClientForm.cs           # 클라이언트 UI: 정밀 주파수(Hz) 데이터 송신 로직
├── ClientForm.Designer.cs
└── PortDetailForm.cs       # 상세 모니터링 팝업: TreeView 기반 실시간 데이터 전시
    └── PortDetailForm.Designer.cs
```


---

## 🛠 핵심 기술 사양 (Tech Stack)
* **Framework**: .NET WinForm (C# / .NET)
* **Protocol**: UDP Unicast
* **Data Format**: Big-Endian Serialization (Manual Parsing)
* **Architecture**: Producer-Consumer Pattern with DataManager

---

## 🚀 주요 학습 및 구현 내용

### 1. 멀티스레드 데이터 무결성 보장
* **문제**: 다중 포트 수신 스레드와 UI/전송 스레드가 공유 리소스에 동시 접근 시 데이터 증발 및 메모리 충돌 발생.
* **해결**: 
    * `ConcurrentQueue<T>` 및 `ConcurrentDictionary<K, V>`를 사용하여 스레드 안전성(Thread-Safety) 확보.
    * 클래스(Class)의 참조 특성으로 인한 데이터 덮어쓰기를 방지하기 위해 **객체 새 인스턴스 생성(Deep Copy)** 원칙 준수.

### 2. 정밀 주파수(Hz) 송신 제어
* **문제**: `Task.Delay`나 일반 타이머는 OS 스케줄러의 영향으로 밀리초 단위의 오차(Jitter)가 발생하여 일정한 Hz 유지가 어려움.
* **해결**: 
    * 전용 스레드(`ThreadPriority.Highest`)를 할당하여 OS VIP 대우 보장.
    * `Stopwatch`를 활용한 **Hybrid Wait (Sleep + SpinWait)** 기법으로 0.1ms 단위의 정밀도 구현.


### 3. 통신 프로토콜 설계 및 마샬링
* **메모리 정렬**: `[StructLayout(LayoutKind.Sequential, Pack = 8)]`을 적용하여 구조체 메모리 최적화.
* **엔디안 제어**: `BitConverter`를 활용한 수동 엔디안 변환기(`EndianHelper`)를 구현하여 네트워크 표준인 **Big-Endian** 전송 보장.
* **계층적 파싱**: `msgHeader`의 `msgCode`를 분석하여 4종류의 가변 `body` 구조체를 정교하게 파싱.

### 4. UI 응답성 최적화 (Anti-Freezing)
* **문제**: 고속 데이터 수신 시 `BeginInvoke` 과다 호출로 인한 UI 메시지 큐 마비 및 폼 멈춤 현상 발생.
* **해결**: 
    * **Timer-based Batch Update**: 수신 즉시 UI를 갱신하지 않고, 별도의 UI 타이머를 통해 일정 주기(예: 5Hz)로 상태 일괄 업데이트.
    * **Smart TreeView Update**: SubForm에서 트리를 매번 지우지 않고 기존 노드의 `Text` 값만 수정하여 렌더링 부하 90% 감소.
    * **Log Buffering**: `ConcurrentQueue`와 `StringBuilder`를 이용해 로그를 일괄 출력하여 `RPC_E_SYS_CALL_FAILED` 오류 차단.

---

## 🏗 시스템 아키텍처
1. **ServerForm**: 동적 버튼 배치를 통해 포트별 수신 상태를 시각화하며, 버튼 클릭 시 상세 모니터링 팝업(SubForm) 전시.
2. **ClientForm**: 정밀 타이머를 통해 고정 주파수 데이터를 송신하고, 서버로부터 에코(Echo)된 데이터를 검증하여 유효성 로그 기록.
3. **DataManager**: 데이터 파싱, 저장, 검증 로직을 UI와 완전히 분리하여 관리하는 비즈니스 로직 계층.

---

## ⚠️ 트러블슈팅 요약
* **SocketException (10054)**: UDP 수신 대기 중 상대방 부재 시 발생하는 ICMP 에러를 `SocketError.ConnectionReset` 예외 필터링으로 처리하여 수신 스레드 생존 보장.
* **UI Deadlock**: `ConfigureAwait(false)`를 적극 활용하여 백그라운드 작업이 UI 스레드의 리소스를 점유하지 않도록 격리.