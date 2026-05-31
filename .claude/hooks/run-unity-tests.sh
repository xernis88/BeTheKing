#!/bin/bash
# Claude Code PostToolUse hook: .cs 파일 수정 후 Unity EditMode 테스트 자동 실행
#
# 트리거: Write 또는 Edit 도구 사용 후, BeTheKing/Assets/Scripts/ 아래 .cs 파일 변경 시
# 동작: mcp-for-unity HTTP 서버(8080)에 run_tests 요청 전송
#
# Exit 0 = 항상 통과 (테스트 실패는 경고만 출력, 블로킹 없음)

INPUT=$(cat)

# 수정된 파일 경로 추출
if command -v jq >/dev/null 2>&1; then
    FILE_PATH=$(echo "$INPUT" | jq -r '.tool_input.file_path // empty')
else
    FILE_PATH=$(echo "$INPUT" | grep -oE '"file_path"[[:space:]]*:[[:space:]]*"[^"]*"' | sed 's/"file_path"[[:space:]]*:[[:space:]]*"//;s/"$//')
fi

# .cs 파일이 아니면 스킵
if [[ "$FILE_PATH" != *.cs ]]; then
    exit 0
fi

# BeTheKing/Assets/Scripts/ 아래 파일만 대상 (테스트 파일 자체는 제외)
if [[ "$FILE_PATH" != *"BeTheKing/Assets/Scripts/"* ]]; then
    exit 0
fi

# mcp-for-unity 서버 활성 여부 확인 (타임아웃 1초)
MCP_URL="http://127.0.0.1:8080"
if ! curl -sf --connect-timeout 1 --max-time 2 "$MCP_URL" > /dev/null 2>&1; then
    # 서버 꺼져 있으면 조용히 종료 (Unity Editor 미실행 상태)
    exit 0
fi

echo "[auto-test] .cs 변경 감지: $(basename "$FILE_PATH")" >&2
echo "[auto-test] Unity EditMode 테스트 트리거 중..." >&2

# MCP HTTP Streamable transport — run_tests 호출
RESPONSE=$(curl -s -X POST "http://127.0.0.1:8080/mcp" \
    -H "Content-Type: application/json" \
    -H "Accept: application/json, text/event-stream" \
    -d '{
        "jsonrpc": "2.0",
        "id": 1,
        "method": "tools/call",
        "params": {
            "name": "run_tests",
            "arguments": {
                "testMode": "EditMode"
            }
        }
    }' \
    --connect-timeout 3 \
    --max-time 30 \
    2>/dev/null)

if [ -z "$RESPONSE" ]; then
    echo "[auto-test] ⚠️  mcp-for-unity 응답 없음 (Unity Editor 확인 필요)" >&2
    exit 0
fi

# 테스트 실패 여부 간단 체크
if echo "$RESPONSE" | grep -qi '"failed"[[:space:]]*:[[:space:]]*[1-9]'; then
    echo "[auto-test] ❌ 테스트 실패 감지 — Unity Test Runner 결과 확인 필요" >&2
else
    echo "[auto-test] ✅ 테스트 완료" >&2
fi

exit 0
