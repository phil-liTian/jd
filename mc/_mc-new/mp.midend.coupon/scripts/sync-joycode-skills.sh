# 从 .joycode/skills/ 同步 skill 文件到 .claude/skills/
# 使 Claude Code 的 Skill 工具能识别并调用 .joycode 下维护的 skill
#
# 同步规则:
# - .joycode/skills/<name>/SKILL.md  →  .claude/skills/<name>/  (标准结构,整个目录复制,含 templates 等子目录)
# - .joycode/skills/<dir>/<name>.md  →  .claude/skills/<name>/SKILL.md  (平铺结构,文件名作 skill name,需带 frontmatter)
# - .joycode/skills/SKILL.md         →  .claude/skills/layout-skill/SKILL.md  (根目录的独立 skill)
# - 无 SKILL.md 且无带 frontmatter 的 .md 文件的目录跳过
#
# 触发时机:
# - pnpm install 后自动执行(prepare 钩子)
# - 手动执行:bash scripts/sync-joycode-skills.sh 或 pnpm sync:skills

set -euo pipefail

ROOT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
SRC_DIR="$ROOT_DIR/.joycode/skills"
DST_DIR="$ROOT_DIR/.claude/skills"

# 检测 .md 文件是否带 frontmatter(以 --- 开头)
has_frontmatter() {
  head -1 "$1" | grep -q '^---$'
}

if [ ! -d "$SRC_DIR" ]; then
  echo "[sync-joycode-skills] 源目录不存在: $SRC_DIR,跳过同步"
  exit 0
fi

echo "[sync-joycode-skills] 清空目标目录: $DST_DIR"
rm -rf "$DST_DIR"
mkdir -p "$DST_DIR"

# 同步子目录形式的 skill
for src_subdir in "$SRC_DIR"/*/; do
  [ -d "$src_subdir" ] || continue
  skill_name="$(basename "$src_subdir")"
  if [ -f "$src_subdir/SKILL.md" ]; then
    # 标准结构:<name>/SKILL.md,整个目录复制
    dst_subdir="$DST_DIR/$skill_name"
    mkdir -p "$dst_subdir"
    cp -R "$src_subdir/." "$dst_subdir/"
    echo "[sync-joycode-skills] 同步 skill(标准结构): $skill_name"
  else
    # 平铺结构:遍历目录下带 frontmatter 的 .md 文件,每个作为独立 skill
    flat_count=0
    for md_file in "$src_subdir"*.md; do
      [ -f "$md_file" ] || continue
      if has_frontmatter "$md_file"; then
        flat_name="$(basename "$md_file" .md)"
        dst_subdir="$DST_DIR/$flat_name"
        mkdir -p "$dst_subdir"
        cp "$md_file" "$dst_subdir/SKILL.md"
        echo "[sync-joycode-skills] 同步 skill(平铺结构): $flat_name"
        flat_count=$((flat_count + 1))
      fi
    done
    if [ "$flat_count" -eq 0 ]; then
      echo "[sync-joycode-skills] 跳过(无 SKILL.md 且无带 frontmatter 的 .md): $skill_name"
    fi
  fi
done

# 同步根目录的独立 SKILL.md(layout-skill)
if [ -f "$SRC_DIR/SKILL.md" ]; then
  dst_subdir="$DST_DIR/layout-skill"
  mkdir -p "$dst_subdir"
  cp "$SRC_DIR/SKILL.md" "$dst_subdir/SKILL.md"
  echo "[sync-joycode-skills] 同步根 skill: layout-skill"
fi

echo "[sync-joycode-skills] 同步完成"
