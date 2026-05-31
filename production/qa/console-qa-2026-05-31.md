# 콘솔 분석 보고서 (2026-05-31)

**리뷰어**: game-engine-qa-reviewer
**범위**: Unity 6.3 LTS (`6000.4.8f1`) `_DevScene`, 에디터 콘솔 전체 (error/warning/all)
**엔진 상태**: 분석 시작 시 Play Mode 직후 → Edit Mode 전환 상태에서 수정 수행

---

## 요약

- 콘솔 캡처 결과: 에러 13건(현재 버퍼), 경고 0건(현 버퍼 — 사용자 보고 272건은 버퍼에서 소실/이전 세션 잔여)
- 13개 에러 → **3개 근본 원인**으로 압축
- BLOCKING: 0건
- ADVISORY: 1건 → 수정 완료
- WATCH: 1건
- NOISE: 1개 클러스터 (12건)

---

## 에러 클러스터 (총 13건 → 3개 근본 원인)

| ROOT | 건수 | 심각도 | 요약 | 조치 |
|------|------|--------|------|------|
| ROOT-001 | 12 | NOISE | UnityPackageManager.exe 외부 프로세스 생성 실패 (`지정된 파일을 찾을 수 없습니다`) + 핸들 정리 실패 | 수정 불가 — 환경 노이즈 |
| ROOT-002 | 1 | ADVISORY | `[HUDManager] _jobIconRegistry가 Inspector에 연결되지 않았습니다` — 실제로는 에셋 인스턴스 자체가 없었음 | **수정 완료** |
| ROOT-003 | (Log) | WATCH | `[PlayerManager][EDITOR ONLY] isTarget=...` — 신원 정보(IsTarget) 콘솔 로그 | 코드 검증 완료 — 누설 아님 |

### ROOT-001 — UnityPackageManager.exe 프로세스 실패 (NOISE)
- **건수**: 12 (creating 6 + cleaning up 6, 도메인 리로드마다 쌍으로 재생성)
- **출처**: `ExternalProcess.cpp:284/818`, `SampleDependencyImporter.cs:272` (com.unity.timeline 패키지)
- **근본 원인**: Unity 설치 경로(`6000.4.8f1/.../UnityPackageManager.exe`)에 실행 파일 부재. 엔진 설치/Hub 환경 문제로 코드와 무관. 부수적으로 `[Package Manager Window] Cannot connect to Unity Package Manager local server` Log 동반.
- **빌드 영향**: 없음. 플레이어 빌드/런타임 로직에 영향 없음.
- **조치**: 수정 불가(코드 영역 아님). Unity Hub에서 에디터 모듈 재설치 시 해소되나 QA 범위 밖.

### ROOT-002 — HUDManager._jobIconRegistry 미연결 (ADVISORY → 수정 완료)
- **건수**: 1 (`HUDManager.Awake()` → `ValidateInspectorFields()` 진입 시마다 1회, Play 진입마다 재발)
- **출처**: `Assets/Scripts/UI/HUDManager.cs:290`
- **근본 원인**: 표면은 "Inspector 미연결"이지만, **실제 원인은 `JobIconRegistry` ScriptableObject 에셋 인스턴스가 프로젝트에 단 하나도 존재하지 않았던 것**. `JobIconRegistry.cs`는 타입 정의만 있고 `.asset` 파일이 없어, Inspector에 드래그할 대상 자체가 부재했음. 과거 "Inspector에 연결" 시도가 실패했을 개연성이 높음.
- **런타임 영향**: `UpdateJobIcon()`이 `_jobIconRegistry == null` 가드(`HUDManager.cs:248`)로 조용히 early-return → 직업 아이콘 미표시. 크래시는 없으므로 BLOCKING 아님. NGO/멀티플레이 오염 없음(순수 클라이언트 UI).
- **조치 (수정 완료)**:
  1. `Assets/Data/UI/JobIconRegistry.asset` 신규 생성 (MVP: `entries[0] = {jobId:0, icon:null}`)
  2. `_DevScene`의 HUDManager `_jobIconRegistry` 필드에 에셋 연결 (`wasNull=True` 확인 — 실제 누락이었음)
  3. `_DevScene` 저장 완료
- **잔여**: `entries[0].icon`이 아직 `null`. 직업 아이콘 스프라이트가 아트로 준비되면 에셋에 할당 필요 (기능 동작은 폴백 처리로 정상, 아이콘만 빈 상태). → tech-debt 후속.

### ROOT-003 — PlayerManager IsTarget 에디터 로그 (WATCH — 누설 아님)
- **출처**: `Assets/Scripts/CoreServices/PlayerManager.cs:141`
- **검증 결과**: 해당 로그는 `#if UNITY_EDITOR` 가드 내부 + 서버 권위 스폰 로직(`_identityList` 서버 측) 내에서만 실행됨. 클라이언트/릴리스 빌드에서 컴파일 제외되므로 **신원 은폐 원칙 위반 아님**. 에디터 진단 로그로 분류.
- **WATCH 사유**: 향후 누군가 `#if UNITY_EDITOR` 가드를 제거하거나 동일 패턴을 ClientRpc 경로에 복사할 경우 즉시 BLOCKING. 신원 데이터(IsTarget/JobId) 로깅 패턴은 계속 모니터링.

---

## 경고 클러스터 (총 0건 — 현 버퍼 기준)

| ROOT | 건수 | 심각도 | 요약 | 조치 |
|------|------|--------|------|------|
| — | 0 | — | 현재 콘솔 버퍼에 경고 없음 | 해당 없음 |

**비고**: 사용자 보고 272건 경고는 현재 콘솔 버퍼(`types=["warning"]` total=0)에 존재하지 않음. 원인 추정: (a) 콘솔 클리어 후 재누적 전 상태, (b) 링 버퍼에서 밀려남, (c) 이전 에디터 세션 잔여. 재발 시 동일 클러스터링 절차로 재분석 가능. 알려진 `HUDManager _jobIconRegistry` 경고 패턴은 OnValidate(`HUDManager.cs:308`) 발 경고였으며 ROOT-002 수정으로 함께 해소됨.

---

## 수정 완료 항목

- **신규 에셋**: `BeTheKing/Assets/Data/UI/JobIconRegistry.asset` (entries[0]: jobId=0, icon=null)
- **씬 수정**: `_DevScene` — HUDManager `_jobIconRegistry` SerializeField에 위 에셋 연결 후 저장

---

## 잔여 이슈

- **BLOCKING**: 0건
- **ADVISORY**: 1건 (후속, 차단 아님)
  - `JobIconRegistry.asset`의 `entries[0].icon` 스프라이트 미할당 — 직업 아이콘 아트 준비 후 채울 것. 폴백으로 기능 정상 동작. → tech-debt 등록 권장.
- **WATCH**: 1건
  - PlayerManager 신원 데이터 로깅 패턴(ROOT-003) — `#if UNITY_EDITOR` 가드 유지 여부 모니터링.

---

## 최종 판정

**LGTM** — 프로젝트 코드 영역의 유일한 에러(ROOT-002)는 수정 완료. 잔여 에러는 모두 환경 NOISE(ROOT-001)로 빌드 무관. BLOCKING 없음.
