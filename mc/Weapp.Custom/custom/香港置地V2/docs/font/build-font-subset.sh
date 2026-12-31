#!/usr/bin/env bash
# 香港置地V2 Noto Serif SC 子集字体构建
#
# 流程:
#   1. 可选：重跑 gen-static-chars.py 刷新 static-chars.md（扫描源码新增文案）
#   2. 字符集 = 第 5 节字体快照 ∪ 第 3 节衬线范围全集（即快照 + 第 2 节缺口）∪ --require
#   3. 下载 Google Fonts 可变字体，按 wght 轴实例化 8 个字重
#   4. pyftsubset 子集化为 woff2（8 字重并行，TrueType 轮廓，体积接近现网 180~200KB）
#   5. 校验 8 个 woff2 全部覆盖字符集（含新增字），失败即退出
#
# 用法:
#   bash custom/香港置地V2/docs/font/build-font-subset.sh                  # 扫描 + 构建 + 校验
#   bash custom/香港置地V2/docs/font/build-font-subset.sh --no-scan        # 沿用现有 static-chars.md
#   bash custom/香港置地V2/docs/font/build-font-subset.sh --require 浏     # 额外强制包含指定字符
#   bash custom/香港置地V2/docs/font/build-font-subset.sh --out ./dist-font
#   bash custom/香港置地V2/docs/font/build-font-subset.sh --verify-only    # 只校验已有产物
#   bash custom/香港置地V2/docs/font/build-font-subset.sh --jobs 8         # 指定并发数（默认取 CPU 核数）
#   bash custom/香港置地V2/docs/font/build-font-subset.sh --no-progress    # 关闭动态进度条（CI/重定向）
#
# 注意:
#   - 产物默认输出 <仓库>/font-out/香港置地V2/（已 gitignore，且不会被拷进 dist）
#   - /tmp 在 Finder 中不可见，勿只留在 /tmp
#   - 每个字重的实例化进程峰值内存约 350MB，并发 8 约 3GB，低配机器用 --jobs 调小
#   - 固定 head.modified（--no-recalc-timestamp），同字符集重复构建产物字节一致，便于比对
#   - 本脚本只生成文件，不发布。构建完成后还需人工做 3 步（脚本结束时会再打印一次）：
#       1) 同步资源仓 Mc_PP.Resource/fonts/custom/ 并推送，再打 release_YYYYMMDD tag
#          正式 CDN 按 tag 发布，只 push master 不打 tag 线上仍是旧包
#       2) 刷新 CDN 缓存（extra.scss 里 8 个 font URL 没有版本参数）
#       3) gen-static-chars.py --font <输出目录>/NotoSerifSC-Regular.woff2（用脚本打印的 $PY 解释器）
#          读新包 cmap 回写 static-chars.md 第 5 节快照，作为下次构建的字符基线
#   - 本脚本只处理 docs/font 产物，不参与 gulp 构建
set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
REPO_ROOT="$(cd "$SCRIPT_DIR/../../../.." && pwd)"
MD="$SCRIPT_DIR/static-chars.md"
GEN="$SCRIPT_DIR/gen-static-chars.py"

WORK="${WORK:-/tmp/fontbuild}"
OUT_DIR="$REPO_ROOT/font-out/香港置地V2"
CHARS_FILE="$WORK/chars.txt"
VAR_FONT="$WORK/NotoSerifSC-var.ttf"
OUT_SET=0
CHARS_SET=0
FONT_SET=0
VAR_FONT_URL="https://raw.githubusercontent.com/google/fonts/main/ofl/notoserifsc/NotoSerifSC%5Bwght%5D.ttf"
WEIGHTS="200 300 400 500 600 700 800 900"
REQUIRE=""
DO_SCAN=1
FORCE=0
VERIFY_ONLY=0
COPY_TO=""
JOBS=0
SHOW_PROGRESS=auto
STATUS_DIR=""
TMP_INST=""
PIDS=()

usage() {
  awk 'NR > 1 { if ($0 !~ /^#/) exit; sub(/^# ?/, ""); print }' "${BASH_SOURCE[0]}"
}

while [ $# -gt 0 ]; do
  case "$1" in
    --chars) CHARS_FILE="$2"; CHARS_SET=1; shift 2 ;;
    --font) VAR_FONT="$2"; FONT_SET=1; shift 2 ;;
    --font-url) VAR_FONT_URL="$2"; shift 2 ;;
    --out) OUT_DIR="$2"; OUT_SET=1; shift 2 ;;
    --work) WORK="$2"; shift 2 ;;
    --weights) WEIGHTS="$2"; shift 2 ;;
    --require) REQUIRE="$2"; shift 2 ;;
    --copy-to) COPY_TO="$2"; shift 2 ;;
    --no-scan) DO_SCAN=0; shift ;;
    --force) FORCE=1; shift ;;
    --verify-only) VERIFY_ONLY=1; shift ;;
    --jobs) JOBS="$2"; shift 2 ;;
    --no-progress) SHOW_PROGRESS=0; shift ;;
    -h|--help) usage; exit 0 ;;
    *) echo "未知参数: $1（--help 查看用法）" >&2; exit 2 ;;
  esac
done

case "$JOBS" in
  ''|*[!0-9]*) echo "--jobs 需要非负整数，收到: $JOBS" >&2; exit 2 ;;
esac

[ "$OUT_SET" -eq 1 ] || OUT_DIR="$REPO_ROOT/font-out/香港置地V2"
[ "$CHARS_SET" -eq 1 ] || CHARS_FILE="$WORK/chars.txt"
[ "$FONT_SET" -eq 1 ] || VAR_FONT="$WORK/NotoSerifSC-var.ttf"

log() { printf '\033[36m[font]\033[0m %s\n' "$*"; }
die() { printf '\033[31m[font] %s\033[0m\n' "$*" >&2; exit 1; }

cpu_count() {
  if command -v sysctl >/dev/null 2>&1; then
    sysctl -n hw.ncpu 2>/dev/null && return 0
  fi
  if command -v nproc >/dev/null 2>&1; then
    nproc 2>/dev/null && return 0
  fi
  echo 4
}

now() { date +%s; }

fmt_size() { awk -v b="$1" 'BEGIN { printf "%.1fKB", b / 1024 }'; }

# ---------- 进度显示 ----------
is_unicode() {
  local cs
  cs="$(locale charmap 2>/dev/null || true)"
  case "$cs" in *UTF-8*|*utf8*|*UTF8*) return 0 ;; esac
  case "${LC_ALL:-}${LC_CTYPE:-}${LANG:-}" in *UTF-8*|*utf8*) return 0 ;; esac
  return 1
}

init_progress() {
  if [ "$SHOW_PROGRESS" = auto ]; then
    if [ -t 1 ]; then SHOW_PROGRESS=1; else SHOW_PROGRESS=0; fi
  fi
  BAR_FILL='#'
  BAR_EMPTY='-'
  ICON_OK='[ok]'
  ICON_FAIL='[!!]'
  if [ "$SHOW_PROGRESS" -eq 1 ] && is_unicode; then
    BAR_FILL='█'
    BAR_EMPTY='░'
    ICON_OK='✔'
    ICON_FAIL='✘'
  fi
}

repeat_char() {
  local n="$1" c="$2" out=""
  while [ "$n" -gt 0 ]; do
    out="$out$c"
    n=$((n - 1))
  done
  printf '%s' "$out"
}

term_cols() {
  local c=""
  if [ -t 1 ] && command -v tput >/dev/null 2>&1; then
    c="$(tput cols 2>/dev/null || true)"
  fi
  case "$c" in ''|*[!0-9]*) c="${COLUMNS:-0}" ;; esac
  case "$c" in ''|*[!0-9]*) c=80 ;; esac
  echo "$c"
}

# 单行定宽进度：只显示阶段计数，避免长描述换行导致重复刷帧
draw_progress() {
  local done="$1" total="$2" summary="$3" elapsed="$4" jobs="$5"
  local cols bar_width=8 filled=0 pct=0 line bar eta
  if [ "$SHOW_PROGRESS" -ne 1 ]; then
    return 0
  fi
  cols="$(term_cols)"
  if [ "$cols" -ge 90 ]; then
    bar_width=20
  elif [ "$cols" -ge 72 ]; then
    bar_width=14
  fi
  # 窄窗口只保留进度条与耗时，避免换行破坏单行覆盖
  if [ "$cols" -lt 60 ]; then
    summary=""
  fi
  if [ "$total" -gt 0 ]; then
    filled=$((done * bar_width / total))
    pct=$((done * 100 / total))
  fi
  bar="$(repeat_char "$filled" "$BAR_FILL")$(repeat_char $((bar_width - filled)) "$BAR_EMPTY")"
  line="  [$bar] $done/$total $pct%"
  if [ -n "$summary" ]; then
    line="$line | $summary"
  fi
  line="$line | ${elapsed}s"
  if [ "$done" -gt 0 ] && [ "$done" -lt "$total" ] && [ "$cols" -ge 50 ]; then
    eta=$(( (total - done) * elapsed / done / jobs ))
    if [ "$eta" -lt 1 ]; then eta=1; fi
    line="$line ETA ${eta}s"
  fi
  if [ "$line" = "${LAST_LINE:-}" ]; then
    return 0
  fi
  LAST_LINE="$line"
  printf '\r\033[K%s' "$line"
}

progress_event() {
  local icon="$1" name="$2" size="$3" note="$4"
  LAST_LINE=""
  if [ "$SHOW_PROGRESS" -eq 1 ]; then
    printf '\r\033[K'
  fi
  printf '  %s %-10s %8s  %s\n' "$icon" "$name" "$size" "$note"
}

progress_clear() {
  LAST_LINE=""
  if [ "$SHOW_PROGRESS" -eq 1 ]; then
    printf '\r\033[K'
  fi
}

cleanup() {
  local p
  for p in ${PIDS[@]+"${PIDS[@]}"}; do
    if [ -z "$p" ]; then
      continue
    fi
    kill "$p" 2>/dev/null || true
  done
  if [ -n "$TMP_INST" ]; then rm -rf "$TMP_INST"; fi
  if [ -n "$STATUS_DIR" ]; then rm -rf "$STATUS_DIR"; fi
}
trap cleanup EXIT
trap 'exit 130' INT TERM

weight_name() {
  case "$1" in
    200) echo ExtraLight ;;
    300) echo Light ;;
    400) echo Regular ;;
    500) echo Medium ;;
    600) echo SemiBold ;;
    700) echo Bold ;;
    800) echo ExtraBold ;;
    900) echo Black ;;
    *) echo "W$1" ;;
  esac
}

# ---------- 1. Python 环境（fonttools + brotli）----------
resolve_python() {
  mkdir -p "$WORK"
  if [ -n "${PYTHON:-}" ]; then
    PY="$PYTHON"
  else
    PY="$WORK/venv/bin/python"
    if [ ! -x "$PY" ]; then
      log "创建 venv: $WORK/venv"
      python3 -m venv "$WORK/venv" || die "创建 venv 失败，可用 PYTHON=/path/to/python3 指定已有环境"
    fi
  fi
  if ! "$PY" -c 'import fontTools, brotli' >/dev/null 2>&1; then
    log "安装依赖: fonttools brotli"
    "$PY" -m pip install -q --disable-pip-version-check fonttools brotli \
      || die "安装 fonttools/brotli 失败（可手动 pip install 后用 PYTHON=\$(which python3) 重跑）"
  fi
  log "Python: $("$PY" -c 'import sys; print(sys.version.split()[0])')"
}

# ---------- 2. 扫描并生成字符集 ----------
build_charset() {
  [ -f "$MD" ] || die "缺少 $MD，请先运行 gen-static-chars.py"
  local count
  count=$("$PY" - "$MD" "$CHARS_FILE" "$REQUIRE" <<'PY'
import re
import sys

md_path, out_path, require = sys.argv[1], sys.argv[2], sys.argv[3]
text = open(md_path, encoding='utf-8').read()

snap = re.search(r'<!--FONT-CHARS-BEGIN-->\s*([\s\S]*?)\s*<!--FONT-CHARS-END-->', text)
if not snap:
    sys.stderr.write('static-chars.md 缺少字体快照标记，请重跑 gen-static-chars.py\n')
    sys.exit(1)
snapshot = ''.join(snap.group(1).split())

def section(start_no, end_no):
    ms = re.search(r'^## %d\.[^\n]*\n' % start_no, text, re.M)
    me = re.search(r'^## %d\.' % end_no, text, re.M)
    if not ms or not me or me.start() <= ms.end():
        return ''
    return ''.join(text[ms.end():me.start()].split())

chars = set(snapshot) | set(section(3, 4)) | set(require) | {' '}
# 保留半角空格（0x20，正文分词需要真实 space 字形），仅剔除换行/制表等控制空白
chars = {c for c in chars if c == ' ' or not c.isspace()}
ordered = sorted(chars, key=ord)
with open(out_path, 'w', encoding='utf-8') as f:
    f.write(''.join(ordered))
print(len(ordered))
PY
) || die "生成字符集失败"
  log "字符集: $count 字 -> $CHARS_FILE"
  if [ -n "$REQUIRE" ]; then
    log "强制包含: $REQUIRE"
  fi
}

# ---------- 3. 可变字体 ----------
fetch_var_font() {
  if [ ! -f "$VAR_FONT" ]; then
    mkdir -p "$(dirname "$VAR_FONT")"
    log "下载可变字体: $VAR_FONT_URL"
    curl -fL --retry 3 --connect-timeout 15 -o "$VAR_FONT.part" "$VAR_FONT_URL" \
      || die "下载失败，可用 --font /path/NotoSerifSC[wght].ttf 指定本地文件"
    mv "$VAR_FONT.part" "$VAR_FONT"
  fi
  "$PY" - "$VAR_FONT" <<'PY' || die "可变字体校验失败（需含 wght 轴）"
import sys
from fontTools.ttLib import TTFont

font = TTFont(sys.argv[1])
axes = [a.axisTag for a in font['fvar'].axes] if 'fvar' in font else []
if 'wght' not in axes:
    sys.stderr.write('字体不含 wght 可变轴: %s\n' % axes)
    sys.exit(1)
PY
}

# ---------- 4. 实例化 + 子集化（按字重并行）----------
run_weight_job() {
  local w="$1" name="$2" out="$3" inst="$4"
  local sf="$STATUS_DIR/$w.state"
  local lf="$STATUS_DIR/$w.log"
  local rc=0
  set +e
  printf 'run %s instancing\n' "$(now)" > "$sf"
  "$PY" -m fontTools.varLib.instancer "$VAR_FONT" "wght=$w" --update-name-table --no-recalc-timestamp -o "$inst" > "$lf" 2>&1
  rc=$?
  if [ "$rc" -ne 0 ]; then
    printf 'fail %s instancing\n' "$rc" > "$sf"
    return "$rc"
  fi
  printf 'run %s subsetting\n' "$(now)" > "$sf"
  "$PY" -m fontTools.subset "$inst" \
    --output-file="$out" \
    --flavor=woff2 \
    --text-file="$CHARS_FILE" \
    --layout-features='*' \
    --symbol-cmap --legacy-cmap \
    --notdef-glyph --notdef-outline \
    --recommended-glyphs \
    --name-IDs='*' --name-legacy --name-languages='*' >> "$lf" 2>&1
  rc=$?
  if [ "$rc" -ne 0 ]; then
    printf 'fail %s subsetting\n' "$rc" > "$sf"
    return "$rc"
  fi
  rm -f "$inst"
  printf 'done 0 %s %s\n' "$(wc -c < "$out" | tr -d ' ')" "$(now)" > "$sf"
}

build_weights() {
  mkdir -p "$OUT_DIR"
  local total=0 w
  for w in $WEIGHTS; do total=$((total + 1)); done
  local jobs="$JOBS"
  if [ "$jobs" -le 0 ]; then
    jobs="$(cpu_count)"
  fi
  if [ "$jobs" -gt "$total" ]; then
    jobs="$total"
  fi

  STATUS_DIR="$(mktemp -d "$WORK/status.XXXXXX")"
  TMP_INST="$(mktemp -d "$WORK/inst.XXXXXX")"

  local -a names=() wl=() pids=() started=() finished=() ok=() size=() fin_ts=()
  local i=0
  for w in $WEIGHTS; do
    wl[$i]="$w"
    names[$i]="$(weight_name "$w")"
    pids[$i]=""
    started[$i]=0
    finished[$i]=0
    ok[$i]=0
    size[$i]=0
    fin_ts[$i]=0
    i=$((i + 1))
  done

  log "并行构建 ${total} 个字重（并发 ${jobs}）"
  local start_ts
  start_ts=$(now)
  local next=0 running=0 done_n=0 failed=0
  local desc stg st rc bytes ts elapsed

  while [ "$done_n" -lt "$total" ]; do
    while [ "$next" -lt "$total" ] && [ "$running" -lt "$jobs" ]; do
      started[$next]=$(now)
      run_weight_job "${wl[$next]}" "${names[$next]}" \
        "$OUT_DIR/NotoSerifSC-${names[$next]}.woff2" \
        "$TMP_INST/NotoSerifSC-${names[$next]}.ttf" &
      pids[$next]=$!
      PIDS[$next]=$!
      next=$((next + 1))
      running=$((running + 1))
    done

    i=0
    while [ "$i" -lt "$total" ]; do
      if [ "${finished[$i]}" -eq 0 ]; then
        st=""
        if [ -f "$STATUS_DIR/${wl[$i]}.state" ]; then
          st="$(tail -n 1 "$STATUS_DIR/${wl[$i]}.state" 2>/dev/null || true)"
        fi
        case "$st" in
          done\ *)
            rc="$(printf '%s' "$st" | awk '{print $2}')"
            bytes="$(printf '%s' "$st" | awk '{print $3}')"
            ts="$(printf '%s' "$st" | awk '{print $4}')"
            elapsed=$((ts - ${started[$i]}))
            if [ "$elapsed" -lt 0 ]; then elapsed=0; fi
            finished[$i]=1
            running=$((running - 1))
            done_n=$((done_n + 1))
            if [ "$rc" -eq 0 ]; then
              ok[$i]=1
              size[$i]="$bytes"
              fin_ts[$i]="$ts"
              progress_event "$ICON_OK" "${names[$i]}" "$(fmt_size "$bytes")" \
                "(${wl[$i]}) ${elapsed}s  [$done_n/$total]"
            else
              failed=1
              progress_event "$ICON_FAIL" "${names[$i]}" "-" \
                "(${wl[$i]}) 返回码 $rc  [$done_n/$total]"
            fi
            wait "${pids[$i]}" 2>/dev/null || true
            PIDS[$i]=""
            ;;
          fail\ *)
            rc="$(printf '%s' "$st" | awk '{print $2}')"
            stg="$(printf '%s' "$st" | awk '{print $3}')"
            finished[$i]=1
            running=$((running - 1))
            done_n=$((done_n + 1))
            failed=1
            progress_event "$ICON_FAIL" "${names[$i]}" "-" \
              "(${wl[$i]}) ${stg} 失败，返回码 $rc  [$done_n/$total]"
            wait "${pids[$i]}" 2>/dev/null || true
            PIDS[$i]=""
            ;;
          *)
            if [ -n "${pids[$i]}" ] && ! kill -0 "${pids[$i]}" 2>/dev/null; then
              finished[$i]=1
              running=$((running - 1))
              done_n=$((done_n + 1))
              failed=1
              progress_event "$ICON_FAIL" "${names[$i]}" "-" \
                "(${wl[$i]}) 进程异常退出  [$done_n/$total]"
              wait "${pids[$i]}" 2>/dev/null || true
              PIDS[$i]=""
            fi
            ;;
        esac
      fi
      i=$((i + 1))
    done

    local n_inst=0 n_sub=0 n_other=0
    i=0
    while [ "$i" -lt "$total" ]; do
      if [ "${finished[$i]}" -eq 0 ]; then
        stg=""
        if [ -f "$STATUS_DIR/${wl[$i]}.state" ]; then
          stg="$(tail -n 1 "$STATUS_DIR/${wl[$i]}.state" 2>/dev/null | awk '{print $3}')"
        fi
        case "$stg" in
          instancing) n_inst=$((n_inst + 1)) ;;
          subsetting) n_sub=$((n_sub + 1)) ;;
          *) n_other=$((n_other + 1)) ;;
        esac
      fi
      i=$((i + 1))
    done
    desc=""
    if [ "$n_inst" -gt 0 ]; then
      desc="实例化 $n_inst"
    fi
    if [ "$n_sub" -gt 0 ]; then
      if [ -n "$desc" ]; then desc="$desc · "; fi
      desc="${desc}子集化 $n_sub"
    fi
    if [ -z "$desc" ] && [ "$n_other" -gt 0 ]; then
      desc="准备 $n_other"
    fi
    draw_progress "$done_n" "$total" "$desc" $(( $(now) - start_ts )) "$jobs"
    if [ "$done_n" -lt "$total" ]; then
      sleep 0.2
    fi
  done
  progress_clear

  if [ "$failed" -ne 0 ]; then
    i=0
    while [ "$i" -lt "$total" ]; do
      if [ "${ok[$i]}" -eq 0 ]; then
        printf '\n%s 构建日志（%s）:\n' "${names[$i]}" "${wl[$i]}" >&2
        tail -n 20 "$STATUS_DIR/${wl[$i]}.log" 2>/dev/null >&2 || true
      fi
      i=$((i + 1))
    done
    die "并行构建失败：${total} 个字重中有失败项"
  fi
  log "并行构建完成：${total} 个字重，用时 $(( $(now) - start_ts ))s（并发 ${jobs}）"
}

# ---------- 5. 覆盖校验 ----------
verify_weights() {
  local require="${1:-}"
  "$PY" - "$OUT_DIR" "$CHARS_FILE" "$WEIGHTS" "$require" <<'PY'
import os
import sys

from fontTools.ttLib import TTFont

out_dir, chars_path, weights, require = sys.argv[1:5]
chars = set(open(chars_path, encoding='utf-8').read())
chars |= set(require) | {' '}
chars = {c for c in chars if c == ' ' or not c.isspace()}

if not os.path.isdir(out_dir):
    sys.stderr.write('输出目录不存在: %s\n' % out_dir)
    sys.exit(1)

names = {
    '200': 'ExtraLight', '300': 'Light', '400': 'Regular', '500': 'Medium',
    '600': 'SemiBold', '700': 'Bold', '800': 'ExtraBold', '900': 'Black',
}
failed = False
rows = []
for w in weights.split():
    name = names.get(w, 'W' + w)
    path = os.path.join(out_dir, 'NotoSerifSC-%s.woff2' % name)
    if not os.path.exists(path):
        rows.append((name, '-', '缺失'))
        failed = True
        continue
    cmap = TTFont(path).getBestCmap()
    missing = sorted((c for c in chars if ord(c) not in cmap), key=ord)
    size = os.path.getsize(path) / 1024.0
    status = 'OK' if not missing else '缺 %d 字: %s' % (len(missing), ''.join(missing[:20]))
    rows.append((name, '%.1fKB' % size, status))
    if missing:
        failed = True

width = max(len(r[0]) for r in rows)
print('  %-*s  %8s  %s' % (width, '字重', '体积', '覆盖'))
for name, size, status in rows:
    print('  %-*s  %8s  %s' % (width, name, size, status))

if failed:
    sys.stderr.write('\n校验失败：请检查字符集/源字体\n')
    sys.exit(1)
print('\n覆盖校验通过：%d 字，%d 个字重全部命中' % (len(chars), len(rows)))
PY
}

init_progress

if [ "$VERIFY_ONLY" -eq 0 ]; then
  resolve_python
  if [ "$DO_SCAN" -eq 1 ]; then
    log "扫描源码刷新 static-chars.md"
    "$PY" "$GEN" >/dev/null || die "gen-static-chars.py 执行失败"
  else
    log "跳过扫描，使用现有 $MD（可能过期）"
  fi
  build_charset
  if [ "$FORCE" -eq 1 ] || [ ! -f "$VAR_FONT" ]; then
    fetch_var_font
  else
    log "复用可变字体: $VAR_FONT"
  fi
  build_weights
else
  resolve_python
  [ -f "$CHARS_FILE" ] || die "--verify-only 需要已有字符集: $CHARS_FILE"
fi

log "校验产物: $OUT_DIR"
verify_weights "$REQUIRE"

if [ -n "$COPY_TO" ]; then
  mkdir -p "$COPY_TO"
  for w in $WEIGHTS; do
    name="$(weight_name "$w")"
    cp -f "$OUT_DIR/NotoSerifSC-$name.woff2" "$COPY_TO/"
  done
  log "已复制到: $COPY_TO"
fi

print_next_steps() {
  local char_count weight_count tag
  char_count="$("$PY" -c 'import sys; print(len(open(sys.argv[1], encoding="utf-8").read()))' "$CHARS_FILE" 2>/dev/null || echo '?')"
  set -- $WEIGHTS
  weight_count=$#
  tag="release_$(date +%Y%m%d)"

  echo
  if [ "$VERIFY_ONLY" -eq 1 ]; then
    log "校验完成（仅有产物，未重新构建）：${weight_count} 个字重 / ${char_count} 字"
  else
    log "构建完成：${weight_count} 个字重 / ${char_count} 字"
  fi
  log "产物目录：$OUT_DIR"
  echo
  log "脚本只生成文件，不发布。发布还需人工完成下面 3 步："
  echo
  printf '  1) 同步资源仓并打 tag\n'
  printf '     把上面 %s 个 woff2 拷到 Mc_PP.Resource/fonts/custom/，提交并 push master\n' "$weight_count"
  printf '     然后打 tag %s 并 push，正式 CDN 才会切换到新包\n' "$tag"
  printf '     （只 push master 不打 tag：线上仍是旧字体，新增字会显示成方框）\n'
  echo
  printf '  2) 刷新 CDN 缓存\n'
  printf '     extra.scss 的 %s 个 @font-face URL 没有版本参数，文件名不变\n' "$weight_count"
  printf '     不刷缓存，客户端会继续命中旧文件，看起来像没生效\n'
  echo
  printf '  3) 回写字符快照（只改文档，不改字体内容）\n'
  printf '     %s %s --font %s/NotoSerifSC-Regular.woff2\n' "$PY" "$GEN" "$OUT_DIR"
  printf '     作用：读取新包 cmap，把 static-chars.md 第 5 节快照、第 2 节缺口、第 1 节统计刷新为真实覆盖\n'
  printf '     跳过这步：下次构建仍按旧基线算字符集，本次新增的字会被漏掉\n'
  echo
  log "完成。"
}

print_next_steps
