#!/usr/bin/env bash
# 前端热部署：本地构建 → 单 tar 包经 mckube pod cp 上传容器 → 容器内原子替换 /mnt/myapp。
# 绕过 Jenkins 发布链，秒级~分钟级生效；Pod 重建或平台重新发布会还原（预期行为）。
#
# 用法：
#   npm run build:product && scripts/hot-deploy.sh          # 构建后部署到 paascrm 环境
#   scripts/hot-deploy.sh --no-build                        # 跳过构建，部署现有 dist/
#   scripts/hot-deploy.sh --check                            # 只上传到 /tmp 并 MD5 对账，不动线上文件
#   scripts/hot-deploy.sh --target all                       # 同时部署 paascrm + 基准版两个环境
#   HOT_DEPLOY_DIST=/path scripts/hot-deploy.sh --no-build  # 指定产物目录（测试用）
#
# 已知坑（2026-09-04 实测，均已有对策）：
#   1. mckube pod cp 在本镜像（nginx 官方）容器上必报 30s 超时，但文件实际完整落盘
#      （3.7MB tar MD5 对账一致）。对策：忽略 cp 的退出码，用 exec 独立通道 MD5 对账，
#      对账不过不落正式目录。
#   2. cp 每次泄漏若干交互 shell 进程（bash -il / sh -i）。对策：替换完成后精确匹配清理。
#   3. 多副本必须逐个 --pod 写入，流量在副本间负载均衡。
#   4. 两个环境必须分别构建（2026-09-14 实踩白屏）：构建期把 VITE_API_BASE_URL /
#      VITE_MF_BASE_REMOTE / VITE_MPRES_MANIFEST 烤进 bundle，paascrm 产物里的资源地址全指向
#      paascrm.mallcoo.cn；同一份产物发到基准版后，基准版页面跨域拉 paascrm 的
#      /a/mf/mf-manifest.json（该路径无 ACAO 放行）被 CORS 拦死 → 页面白屏。
#      基线版必须用 build:base（.env.base 全指向 mp-base.mallcoo.net）。本脚本按目标各自构建，
#      --no-build 时只支持单目标手工预构建的产物（dist/ 与 --target 不匹配会发错环境，自行负责）。
set -euo pipefail

MCKUBE="${MCKUBE:-$HOME/.local/bin/mckube}"
REPO_ROOT="$(cd "$(dirname "$0")/.." && pwd)"
DIST_DIR="${HOT_DEPLOY_DIST:-$REPO_ROOT/dist}"
WORKLOAD="clyconfig-a-paascrm"
CONTAINER_DEST="/mnt/myapp"     # nginx 根目录（vite.config.ts base=/a/clyconfig 对应）
REMOTE_TMP="/tmp/hd.tar.gz"

# ---------- 参数解析 ----------
TARGET=""
BUILD=true
CHECK=false
for a in "$@"; do
  case "$a" in
    --no-build) BUILD=false ;;
    --check)    CHECK=true ;;
    --target)   : ;;
    paascrm|base|all) TARGET="$a" ;;
    *) echo "未知参数: ${a}（可用：--no-build --check --target paascrm|base|all）"; exit 2 ;;
  esac
done
[[ -z "$TARGET" ]] && TARGET="paascrm"

# 目标环境表：别名|profile|命名空间|验证URL|构建命令（两环境构建产物不可共用，见上方坑 4）
declare -A TARGETS=(
  [paascrm]="localcmdb/paascrm|paascrm|https://paascrm.mallcoo.cn/a/clyconfig/|build:product"
  [base]="localcmdb/基准版|midend|https://mp-base.mallcoo.net/a/clyconfig/|build:base"
)

TARBALL=""
trap '[[ -n "$TARBALL" ]] && rm -f "$TARBALL"' EXIT

# 打包 dist/ 并重算 MD5/SHA256（每个目标环境构建后各自打包）
pack_dist() {
  local target="$1"
  [[ -f "$DIST_DIR/index.html" ]] || { echo "✗ $DIST_DIR/index.html 不存在，先构建或去掉 --no-build"; return 1; }
  # 产物-目标硬校验（2026-09-14 白屏事故的机械保险）：发基准版时 dist 必须指向基准版域名，
  # 发 paascrm 时不得指向基准版域名——任何预构建路径（--no-build/人工 build）发错环境直接拦住
  local expect forbid
  if [[ "$target" == "base" ]]; then expect="mp-base.mallcoo.net"; forbid="paascrm.mallcoo.cn|paascrm-base.mallcoo.net";
  else expect="paascrm.mallcoo.cn"; forbid="paascrm-base.mallcoo.net"; fi
  if ! grep -rq "$expect" "$DIST_DIR/index.html" "$DIST_DIR/js/" 2>/dev/null; then
    echo "✗ dist/ 中没找到目标环境域名 $expect 的引用——产物与目标环境 [$target] 不匹配，拒绝发布";
    return 1;
  fi
  if grep -rqE "$forbid" "$DIST_DIR/index.html" "$DIST_DIR/js/" 2>/dev/null; then
    echo "✗ dist/ 中残留对方环境域名 $forbid 的引用——产物与目标环境 [$target] 不匹配，拒绝发布";
    return 1;
  fi
  rm -f "$TARBALL"
  TARBALL="$(mktemp -t hotdeploy).tar.gz"
  tar czf "$TARBALL" -C "$DIST_DIR" .
  TAR_MD5=$(md5 -q "$TARBALL")
  TAR_SHA256=$(shasum -a 256 "$TARBALL" | cut -d' ' -f1)
  echo "  产物打包：$(du -h "$TARBALL" | cut -f1)（md5 ${TAR_MD5:0:10}…）"
}

# ---------- 工具函数 ----------
discover_pods() { # profile ns → stdout: Pod 名列表
  local profile="$1" ns="$2" raw
  # 不带 --yes/--pod 调用必然以 confirmation_required 返回（非零），从 context.pods 拿清单（只读）
  raw=$("$MCKUBE" pod exec "$WORKLOAD" --profile "$profile" --namespace "$ns" -- 'true' 2>/dev/null || true)
  printf '%s' "$raw" | python3 -c "
import json,sys
try:
    d=json.load(sys.stdin)
    ctx=(d.get('error') or {}).get('context',{})
    pods=ctx.get('pods') or [t.get('name') for t in ctx.get('targets') or []]
    pods=[p for p in pods if p]
    print('\n'.join(pods), end='')
except Exception: pass" || true
}

run_exec() { # profile ns pod cmd → stdout: 命令输出；失败返回非零
  local profile="$1" ns="$2" pod="$3" cmd="$4" out rc
  out=$("$MCKUBE" pod exec "$WORKLOAD" --profile "$profile" --namespace "$ns" --pod "$pod" --yes --json -- "$cmd" 2>/dev/null) && rc=0 || rc=$?
  [[ $rc -ne 0 ]] && { echo "$out" | head -c 300; echo; return 1; }
  echo "$out" | python3 -c "
import json,sys
d=json.load(sys.stdin)
ok=d.get('ok') and d['data'].get('completed')
print(d['data'].get('output','') if ok else f'exec未完成: {json.dumps(d.get(\"error\"),ensure_ascii=False)[:200]}')
sys.exit(0 if ok else 1)"
}

deploy_pod() { # profile ns pod
  local profile="$1" ns="$2" pod="$3"

  echo "  [$pod] 上传（cp 超时误报为已知问题，以 MD5 对账为准）..."
  # cp 上传；退出码不可信（nginx 容器上必报超时但数据完整），靠下一步对账兜底
  "$MCKUBE" pod cp "$TARBALL" "$WORKLOAD" --profile "$profile" --namespace "$ns" --pod "$pod" \
    --dest "$REMOTE_TMP" --no-backup --yes --json >/dev/null 2>&1 || true

  echo "  [$pod] MD5 对账..."
  local got
  got=$(run_exec "$profile" "$ns" "$pod" "md5sum $REMOTE_TMP | cut -d' ' -f1") || return 1
  got=$(echo "$got" | tr -d '[:space:]')
  if [[ "$got" != "$TAR_MD5" ]]; then
    echo "✗ [$pod] 上传损坏（本地 ${TAR_MD5:0:10}… / 容器 ${got:0:10}…），放弃本次替换"
    return 1
  fi
  echo "  [$pod] ✓ 上传完整"

  if $CHECK; then
    run_exec "$profile" "$ns" "$pod" "rm -f $REMOTE_TMP" >/dev/null
    echo "  [$pod] ✓ --check 模式：仅上传对账，未动线上文件"
    return 0
  fi

  echo "  [$pod] 解包并原子替换..."
  # 顺序：暂存目录解包 → 清空正式目录 → 拷入 → 清理临时与泄漏 shell
  # 清理交互 shell 用精确匹配（/bin/bash -il、/bin/sh -i），避免误杀自身（本命令 cmdline 含长脚本）
  local swap_cmd="rm -rf /tmp/hd_stage && mkdir /tmp/hd_stage && tar xzf $REMOTE_TMP -C /tmp/hd_stage && \
find $CONTAINER_DEST -mindepth 1 -delete && cp -a /tmp/hd_stage/. $CONTAINER_DEST/ && \
rm -rf /tmp/hd_stage $REMOTE_TMP && \
for p in \$(ls /proc | grep -E '^[0-9]+\$'); do [ \"\$p\" = \"\$\$\" ] && continue; \
c=\$(tr '\0' ' ' < /proc/\$p/cmdline 2>/dev/null); \
[ \"\$c\" = '/bin/bash -il' ] || [ \"\$c\" = '/bin/sh -i' ] || continue; \
kill -9 \$p 2>/dev/null; done; echo SWAP_OK"
  local res
  res=$(run_exec "$profile" "$ns" "$pod" "$swap_cmd") || { echo "✗ [$pod] 替换命令执行失败"; return 1; }
  if [[ "$res" != *SWAP_OK* ]]; then
    echo "✗ [$pod] 替换未确认：$res"
    return 1
  fi
  echo "  [$pod] ✓ 已替换"
}

# ---------- 执行 ----------
TARGET_LIST=("$TARGET"); [[ "$TARGET" == "all" ]] && TARGET_LIST=(paascrm base)
FAIL=0
for t in "${TARGET_LIST[@]}"; do
  IFS='|' read -r profile ns url buildcmd <<<"${TARGETS[$t]}"
  echo "▶ 环境 [$t]（${profile}）"
  if $BUILD; then
    echo "  本地构建[$t]（${buildcmd}）..."
    (cd "$REPO_ROOT" && npm run "$buildcmd") || { echo "✗ [$t] 构建失败"; FAIL=1; continue; }
  fi
  pack_dist "$t" || { FAIL=1; continue; }
  pods=$(discover_pods "$profile" "$ns")
  [[ -z "$pods" ]] && { echo "✗ [$t] 未发现 Pod"; FAIL=1; continue; }
  echo "  副本：$(echo "$pods" | tr '\n' ' ')"
  for pod in $pods; do
    deploy_pod "$profile" "$ns" "$pod" || FAIL=1
  done
done

# ---------- 线上验证 ----------
if ! $CHECK && [[ $FAIL -eq 0 ]]; then
  echo "▶ 线上验证..."
  for t in "${TARGET_LIST[@]}"; do
    IFS='|' read -r profile ns url _buildcmd <<<"${TARGETS[$t]}"
    sleep 1
    code=$(curl -s -o /dev/null -w '%{http_code}' "${url}?_=$(date +%s)")
    if [[ "$code" == "200" ]]; then
      echo "  [$t] ✓ $url 可访问（HTTP 200）"
    else
      echo "  [$t] ? $url 返回 ${code}，请人工打开确认"; FAIL=1
    fi
  done
fi

if [[ $FAIL -ne 0 ]]; then echo "✗ 热部署存在失败项"; exit 1; fi
$CHECK && echo "✅ 通道校验通过（未动线上文件）" || echo "✅ 热部署完成（Pod 重建或平台重新发布会还原本次改动）"
