# WSL2 MCP for Unity - portproxy 정리 스크립트
# 관리자 권한 필요. Task Scheduler에서 로그온/부팅 시 자동 실행.
#
# [이전 방식] portproxy 생성 → MCP 서버가 "포트 사용 중" 오류로 시작 불가
# [현재 방식] portproxy 전체 삭제 + 방화벽 규칙 추가 → 0.0.0.0 바인딩으로 직접 접속

$McpPorts = @(8080, 8181)

Write-Host "=== MCP for Unity WSL2 포트 정리 ==="

# 1. 모든 MCP 포트의 portproxy 규칙 삭제
$ProxyOutput = netsh interface portproxy show all 2>$null
if ($ProxyOutput) {
    foreach ($Line in $ProxyOutput) {
        # 형식: "  주소     포트    주소     포트" (한국어 출력 포함)
        if ($Line -match "^\s*(\S+)\s+(\d+)\s+\S+\s+\d+\s*$") {
            $ListenAddr = $Matches[1]
            $ListenPort = [int]$Matches[2]
            if ($McpPorts -contains $ListenPort) {
                netsh interface portproxy delete v4tov4 listenport=$ListenPort listenaddress=$ListenAddr 2>$null | Out-Null
                Write-Host "  삭제: portproxy $ListenAddr`:$ListenPort"
            }
        }
    }
}

# 재확인: 삭제 후 남은 규칙 검사
foreach ($Port in $McpPorts) {
    $Check = netsh interface portproxy show all 2>$null | Where-Object { $_ -match ":$Port\s|^\s+\S+\s+$Port\s" }
    if ($Check) {
        Write-Host "  경고: 포트 $Port 규칙이 아직 남아 있음. 수동으로 확인 필요."
    }
}

# 2. 방화벽 인바운드 규칙 확인 (0.0.0.0 바인딩으로 WSL2 직접 접속 허용)
foreach ($Port in $McpPorts) {
    $RuleName = "MCP for Unity Port $Port"
    $existing = Get-NetFirewallRule -DisplayName $RuleName -ErrorAction SilentlyContinue
    if (-not $existing) {
        New-NetFirewallRule -DisplayName $RuleName -Direction Inbound -LocalPort $Port -Protocol TCP -Action Allow | Out-Null
        Write-Host "  방화벽 규칙 추가: $RuleName"
    }
}

Write-Host ""
Write-Host "완료. MCP 서버는 0.0.0.0:8181 바인딩을 사용합니다 — portproxy 불필요."
Write-Host "Unity 설정 확인: MCP for Unity > Advanced > Allow LAN bind = ON, URL = http://0.0.0.0:8181"
