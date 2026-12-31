#!/bin/bash
# 获取本周（周一到今天）的 git 提交记录
# 用法: ./get_weekly_commits.sh [repo_path]

REPO=${1:-.}

# 获取本周周一的日期
MONDAY=$(date -v-$(( ($(date +%u) - 1) ))d +%Y-%m-%d 2>/dev/null || \
         date -d "last Monday" +%Y-%m-%d 2>/dev/null || \
         python3 -c "
from datetime import date, timedelta
today = date.today()
monday = today - timedelta(days=today.weekday())
print(monday)
")

TODAY=$(date +%Y-%m-%d)

echo "=== 周报区间: $MONDAY (周一) 到 $TODAY ==="
echo ""

# 获取本人的提交（按日期分组）
git -C "$REPO" log \
  --since="${MONDAY} 00:00:00" \
  --until="${TODAY} 23:59:59" \
  --author="$(git -C "$REPO" config user.name)" \
  --pretty=format:"%ad | %s" \
  --date=format:"%Y-%m-%d(%a)" \
  --no-merges

echo ""
