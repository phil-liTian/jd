# 审计详情一键取消熔断 Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 在审计日志详情抽屉中，对仍处于熔断（OPEN/HALF_OPEN）的 `circuit_open` 记录提供一键「取消熔断」，复用现有 circuit API。

**Architecture:** 纯前端改动。`AuditView` 打开详情时若 `statusCode===circuit_open` 且 `channelId/businessTag/toolType` 齐全，则调用已有 `fetchCircuitStatus`；仅实时状态为 OPEN/HALF_OPEN 时在「调用状态」行旁显示按钮。确认后调用 `resetCircuit`，Toast + 刷新实时状态，抽屉不关。交互文案对齐 `SettingsDialog` 熔断恢复 Tab。

**Tech Stack:** Vue 3 + TypeScript、Element Plus（`ElMessage` / `ElMessageBox`）、现有 `mc-frontend/src/api/index.ts` 中的 `fetchCircuitStatus` / `resetCircuit`。

**Spec:** `docs/superpowers/specs/2026-07-14-audit-circuit-reset-design.md`

---

## 文件结构

| 文件 | 责任 |
|---|---|
| Modify: `mc-frontend/src/views/AuditView.vue` | 详情抽屉熔断查询/展示/恢复（唯一实现文件） |
| 参考: `mc-frontend/src/components/SettingsDialog.vue` | 确认框文案、`showResetButton` 条件、API 调用方式 |
| 复用: `mc-frontend/src/api/index.ts` | 已有 API，**不修改** |
| 后端 | **不修改** |

> 本仓库 `mc-frontend` 无 vitest/jest。逻辑验证以手工测试为主；关键分支条件写在注释清晰的 computed / 纯函数式本地 helper 中，便于目视核对。

---

## 约束

- 全文案简体中文
- 不传 `reason`
- 不刷新列表、不改历史行 `statusCode`
- 切换详情用代次守卫丢弃过期回调
- 魔法值：`circuit_open` / `OPEN` / `HALF_OPEN` 提为 script 内 `const`（与后端/设置页字符串一致）

---

### Task 1: AuditView — 状态、查询与按钮可见性逻辑

**Files:**
- Modify: `mc-frontend/src/views/AuditView.vue`（`<script setup>` 段）

- [ ] **Step 1: 扩展 import 与常量**

将 script 顶部改为（保留原有 `useBusinessOptions` 等）：

```ts
import { ref, computed, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { fetchAuditLogs, fetchCircuitStatus, resetCircuit } from '../api'
import { useBusinessOptions } from '../composables/useBusinessOptions'

const STATUS_CIRCUIT_OPEN = 'circuit_open'
const STATE_OPEN = 'OPEN'
const STATE_HALF_OPEN = 'HALF_OPEN'
```

- [ ] **Step 2: 增加详情级熔断状态**

在 `selected` 定义之后追加：

```ts
type CircuitLive = {
  exists?: boolean
  circuitState?: string
  failureCount?: number
  message?: string
}

const circuitLive = ref<CircuitLive | null>(null)
const circuitLoading = ref(false)
const circuitError = ref(false)
let circuitQueryGen = 0

function hasCircuitKey(row: any): boolean {
  return !!(row?.channelId && row?.businessTag && row?.toolType)
}

const showCircuitPanel = computed(() =>
  selected.value?.statusCode === STATUS_CIRCUIT_OPEN && hasCircuitKey(selected.value)
)

const showResetButton = computed(() => {
  const live = circuitLive.value
  if (!showCircuitPanel.value || !live || live.exists === false) return false
  const s = live.circuitState
  return s === STATE_OPEN || s === STATE_HALF_OPEN
})

const circuitLiveText = computed(() => {
  if (circuitLoading.value) return '加载中…'
  if (circuitError.value) return '实时状态获取失败'
  const live = circuitLive.value
  if (!live) return '-'
  if (live.exists === false) return live.message || '无熔断记录'
  const s = live.circuitState
  if (s === STATE_OPEN || s === STATE_HALF_OPEN) {
    const n = live.failureCount
    return n != null ? `${s} · 失败 ${n} 次` : s
  }
  return '当前已恢复'
})
```

- [ ] **Step 3: 实现 loadCircuitLive / 改写 openDetail**

```ts
async function loadCircuitLive(row: any, gen: number) {
  circuitLoading.value = true
  circuitError.value = false
  circuitLive.value = null
  try {
    const r = await fetchCircuitStatus({
      channelId: String(row.channelId).trim(),
      businessTag: String(row.businessTag).trim(),
      toolType: String(row.toolType).trim(),
    })
    if (gen !== circuitQueryGen) return
    if (!r || r.exists === false) circuitLive.value = { exists: false, message: r?.message }
    else circuitLive.value = r
  } catch {
    if (gen !== circuitQueryGen) return
    circuitError.value = true
    circuitLive.value = null
  } finally {
    if (gen === circuitQueryGen) circuitLoading.value = false
  }
}

function openDetail(row: any) {
  selected.value = row
  drawerVisible.value = true
  circuitLive.value = null
  circuitError.value = false
  const gen = ++circuitQueryGen
  if (row?.statusCode === STATUS_CIRCUIT_OPEN && hasCircuitKey(row)) {
    void loadCircuitLive(row, gen)
  }
}
```

- [ ] **Step 4: 实现 doResetCircuit**

```ts
async function doResetCircuit() {
  if (!showResetButton.value || !selected.value) return
  try {
    await ElMessageBox.confirm(
      '将清零失败计数并关闭熔断。恢复后需要你手动重试一次排障/查询以验证是否已恢复。',
      '确认恢复？',
      { type: 'warning', confirmButtonText: '恢复', cancelButtonText: '取消' }
    )
  } catch {
    return
  }

  const row = selected.value
  const gen = circuitQueryGen
  circuitLoading.value = true
  try {
    await resetCircuit({
      channelId: String(row.channelId).trim(),
      businessTag: String(row.businessTag).trim(),
      toolType: String(row.toolType).trim(),
    })
    if (gen !== circuitQueryGen) return
    ElMessage.success('已恢复，可重试')
    await loadCircuitLive(row, gen)
  } catch {
    if (gen !== circuitQueryGen) return
    ElMessage.error('恢复失败')
  } finally {
    if (gen === circuitQueryGen) circuitLoading.value = false
  }
}
```

- [ ] **Step 5: 目视核对逻辑表**

对照 spec「异常与边界」自检（不必跑命令）：

| 输入 | 期望 |
|---|---|
| statusCode≠circuit_open | `showCircuitPanel=false`，不调 API |
| 缺 channelId | 不调 API |
| exists=false | 无按钮，文案无熔断记录 |
| circuitState=CLOSED | 无按钮，文案当前已恢复 |
| circuitState=OPEN | 有按钮 |
| API throw | circuitError，无按钮 |

- [ ] **Step 6: Commit（若用户要求提交；否则跳过等用户明示）**

```bash
git add mc-frontend/src/views/AuditView.vue
git commit -m "$(cat <<'EOF'
feat(audit): 详情抽屉支持查询实时熔断状态

为 circuit_open 审计行拉取 status，供内联取消熔断按钮判断。
EOF
)"
```

> 仓库约定：未获用户明确要求时不要 commit。实现 agent 在 Task 结束时询问是否提交。

---

### Task 2: AuditView — 模板内联按钮与实时熔断行

**Files:**
- Modify: `mc-frontend/src/views/AuditView.vue`（`<template>` 详情 drawer 段）

- [ ] **Step 1: 改「调用状态」描述项**

将：

```vue
          <el-descriptions-item label="调用状态">
            <el-tag :type="statusTagType(selected.statusCode) as any" size="small">
              {{ selected.statusCode }}
            </el-tag>
          </el-descriptions-item>
```

替换为：

```vue
          <el-descriptions-item label="调用状态">
            <span style="display:inline-flex;align-items:center;gap:8px;flex-wrap:wrap">
              <el-tag :type="statusTagType(selected.statusCode) as any" size="small">
                {{ selected.statusCode }}
              </el-tag>
              <el-button
                v-if="showResetButton"
                link
                type="warning"
                size="small"
                :loading="circuitLoading"
                @click="doResetCircuit"
              >取消熔断</el-button>
            </span>
          </el-descriptions-item>
```

- [ ] **Step 2: 在调用状态项后插入「实时熔断」**

```vue
          <el-descriptions-item v-if="showCircuitPanel" label="实时熔断">
            {{ circuitLiveText }}
          </el-descriptions-item>
```

- [ ] **Step 3: 本地 dev 冒烟（有后端时）**

```bash
cd mc-frontend && npm run dev
```

打开 `http://localhost:5173/a/troubleshooting/audit`：

1. 筛选「熔断」或找到 `circuit_open` 行 → 打开详情
2. 应出现「实时熔断」行；若 Key 仍 OPEN，应出现「取消熔断」
3. 点取消确认框 → 不变；确认 → Toast「已恢复，可重试」，按钮消失，实时文案变为已恢复/CLOSED 对应文案
4. 打开非熔断行 → 无「实时熔断」、无按钮

若本地无 OPEN 熔断，可用设置页「熔断恢复」对照同一 Key 的 status，或先对某工具制造连续失败（非本任务范围）。

- [ ] **Step 4: Commit（仅用户要求时）**

```bash
git add mc-frontend/src/views/AuditView.vue docs/superpowers/specs/2026-07-14-audit-circuit-reset-design.md docs/superpowers/plans/2026-07-14-audit-circuit-reset.md
git commit -m "$(cat <<'EOF'
feat(audit): 审计详情支持一键取消熔断

circuit_open 详情查实时状态，OPEN/HALF_OPEN 时可确认后调用既有 reset API。
EOF
)"
```

---

## Spec 覆盖自检

| Spec 要求 | 对应任务 |
|---|---|
| 打开详情查实时状态，仅 OPEN/HALF_OPEN 出按钮 | Task 1 |
| 确认框、无 reason | Task 1 `doResetCircuit` |
| 成功 Toast + 刷新状态 + 隐藏按钮、抽屉不关 | Task 1 |
| 布局 C：状态行内联 + 实时熔断项 | Task 2 |
| 缺字段不请求 | Task 1 `hasCircuitKey` / `openDetail` |
| 代次守卫 | Task 1 `circuitQueryGen` |
| 零后端 / 不改 api/index | 文件结构已声明 |
| 手工测试清单 | Task 2 Step 3 |

---

## 执行交接

Plan 已保存到 `docs/superpowers/plans/2026-07-14-audit-circuit-reset.md`。

**两种执行方式：**

1. **Subagent-Driven（推荐）** — 每任务派独立子 agent，任务间复查  
2. **Inline Execution** — 本会话按 executing-plans 逐步改，带检查点  

选哪种？
