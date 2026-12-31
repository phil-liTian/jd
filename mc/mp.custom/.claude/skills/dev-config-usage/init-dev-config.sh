#!/usr/bin/env bash
# 研发配置初始化脚本
# 用途：为指定商场批量写入研发配置（测试环境初始化用）
# 调用接口：POST /Common/AddMallExtentionConfig（需 MP 端登录 Cookie）
#
# 使用方式：
#   export COOKIE="your_session_cookie"
#   ./init-dev-config.sh <mallId>
#
# 示例：
#   export COOKIE="SESSION=abc123"
#   ./init-dev-config.sh 10001

set -euo pipefail

# ── 参数 ──────────────────────────────────────────────
MALL_ID="${1:?用法: $0 <mallId>}"
MP_HOST="${MP_HOST:-http://localhost:8081}"
COOKIE="${COOKIE:?请先 export COOKIE=<登录后的 Cookie>}"

# ── 待初始化的研发配置 ────────────────────────────────
# 格式：每行 "ConfigKey|ConfigValue|描述"
declare -a CONFIGS=(
  # 光环宠物模块
  "GH_Pet_TagId|9677|宠物主人标签 ID（测试环境）"
)

# ── 工具函数 ──────────────────────────────────────────
add_config() {
  local key="$1"
  local value="$2"
  local desc="$3"

  local body
  body=$(printf '{"mallID":%s,"configKey":"%s","configValue":"%s","description":"%s"}' \
    "$MALL_ID" "$key" "$value" "$desc")

  local resp
  resp=$(curl -s -X POST "${MP_HOST}/Common/AddMallExtentionConfig" \
    -H "Content-Type: application/json" \
    -H "Cookie: ${COOKIE}" \
    -d "$body")

  # 响应格式：{"m":1,"e":"","d":{"m":1,"d":true,"e":""}}
  local m_code
  m_code=$(echo "$resp" | grep -o '"m":[0-9]*' | head -1 | grep -o '[0-9]*')

  if [[ "$m_code" == "1" ]]; then
    echo "  ✓  $key = $value"
  else
    echo "  ✗  $key 写入失败: $resp"
    return 1
  fi
}

# ── 主流程 ────────────────────────────────────────────
echo "初始化研发配置 → mallId=$MALL_ID  host=$MP_HOST"
echo "---"

failed=0
for entry in "${CONFIGS[@]}"; do
  IFS='|' read -r key value desc <<< "$entry"
  add_config "$key" "$value" "$desc" || ((failed++))
done

echo "---"
if [[ $failed -eq 0 ]]; then
  echo "全部完成（共 ${#CONFIGS[@]} 项）"
else
  echo "完成，${failed} 项写入失败，请检查上方日志"
  exit 1
fi
