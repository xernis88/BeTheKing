# Task Scheduler에 MCP 포트 포워딩 자동 등록 (관리자 권한 필요)
# 실행: powershell -ExecutionPolicy Bypass -File register-task-scheduler.ps1

$TaskName = "WSL2 MCP for Unity Port Forward"
$ScriptPath = (Resolve-Path "$PSScriptRoot\setup-wsl-mcp-port.ps1").Path

# 기존 태스크 제거
Unregister-ScheduledTask -TaskName $TaskName -Confirm:$false -ErrorAction SilentlyContinue

$Action = New-ScheduledTaskAction -Execute "powershell.exe" `
    -Argument "-ExecutionPolicy Bypass -WindowStyle Hidden -File `"$ScriptPath`""

# 로그온 시 + 네트워크 연결 시 실행
$Triggers = @(
    $(New-ScheduledTaskTrigger -AtLogOn),
    $(New-ScheduledTaskTrigger -AtStartup)
)

$Settings = New-ScheduledTaskSettingsSet -ExecutionTimeLimit (New-TimeSpan -Minutes 1) -MultipleInstances IgnoreNew

$Principal = New-ScheduledTaskPrincipal -UserId $env:USERNAME -RunLevel Highest

Register-ScheduledTask -TaskName $TaskName -Action $Action -Trigger $Triggers `
    -Settings $Settings -Principal $Principal -Force | Out-Null

Write-Host "Task registered: '$TaskName'"
Write-Host "Runs at: Logon + Startup (with elevated privileges)"
