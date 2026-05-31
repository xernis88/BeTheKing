#!/bin/bash
# WSL2 시작 시 .mcp.json의 Windows 호스트 IP를 현재 게이트웨이 IP로 자동 업데이트.
# portproxy 생성은 하지 않음 - MCP 서버가 0.0.0.0:8181에 바인딩되어 직접 접속.
#
# 등록 방법 (한 번만):
#   echo 'bash /mnt/d/AI/Claude/Game/tools/update-mcp-unity-url.sh' >> ~/.bashrc

MCP_JSON="/mnt/d/AI/Claude/Game/.mcp.json"
MCP_PORT=8181

GATEWAY=$(ip route show 2>/dev/null | grep default | awk '{print $3}' | head -1)

if [ -z "$GATEWAY" ]; then
    echo "MCP host update skipped: Windows host IP 감지 실패" >&2
    exit 0
fi

# 현재 .mcp.json의 IP와 비교 — 변경된 경우만 업데이트
CURRENT=$(grep -oP "http://\K[0-9.]+" "$MCP_JSON" 2>/dev/null | head -1)
if [ "$CURRENT" = "$GATEWAY" ]; then
    exit 0
fi

sed -i "s|\"url\": \"http://[0-9.]*:${MCP_PORT}/mcp\"|\"url\": \"http://${GATEWAY}:${MCP_PORT}/mcp\"|g" "$MCP_JSON"
echo "MCP host 업데이트: $CURRENT -> $GATEWAY (http://${GATEWAY}:${MCP_PORT}/mcp)"
