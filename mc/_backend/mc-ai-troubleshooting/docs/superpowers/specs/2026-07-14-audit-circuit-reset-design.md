# 审计详情一键取消熔断设计

## 背景

系统已具备熔断恢复能力（见 `2026-07-09-circuit-recovery-design.md`）：

- API：`GET /api/system/circuit/status`、`POST /api/system/circuit/reset`
- 前端入口：设置弹窗「熔断恢复」Tab（需手动填 `channelId` / `businessTag` / `toolType`）

运营在审计日志页（`/a/troubleshooting/audit`）看到 `circuit_open` 记录时，仍需切到设置页手工拼 Key 才能恢复，路径过长。审计详情已包含恢复所需三维字段，应支持就地取消熔断。

## 目标

1. 在审计详情抽屉中，对**当前仍处于熔断**的工具提供「取消熔断」入口
2. 复用现有 circuit API，零后端改动
3. 交互与设置页恢复确认文案对齐；恢复后不自动重试排障

## 非目标

- 不改熔断策略（阈值、TTL、HALF_OPEN 探测）
- 不新增后端接口、不批量恢复
- 不在列表行内直接出恢复按钮（仅详情）
- 不收集恢复原因（reason 不传）
- 不修改历史审计行的 `statusCode`（历史快照保持 `circuit_open`）

## 已确认产品决策

| 项 | 决策 |
|---|---|
| 按钮出现条件 | 打开详情后查实时状态，仅 `OPEN` / `HALF_OPEN` 时显示 |
| 确认方式 | `ElMessageBox.confirm`，无 reason 输入 |
| 成功反馈 | Toast + 刷新实时状态区 + 隐藏按钮，抽屉不关 |
| 实现路径 | 前端复用 `fetchCircuitStatus` / `resetCircuit` |
| 布局 | 调用状态行内联按钮 + 「实时熔断」描述项 |

## 架构

```
AuditView 详情抽屉
  │
  ├─ openDetail(row)  statusCode===circuit_open 且三字段齐全
  │       └─ GET /api/system/circuit/status
  │              └─ OPEN/HALF_OPEN → 显示「取消熔断」
  │
  └─ 点击「取消熔断」
          └─ confirm → POST /api/system/circuit/reset
                 └─ 成功：Toast + 再查 status + 隐藏按钮
```

熔断 Key 仍为：`channelId:businessTag:toolType`（与 `CircuitService.buildKey` 一致）。

## UI 设计

### 触发与展示

仅当审计行 `statusCode === 'circuit_open'` 时进入熔断相关逻辑。

详情抽屉改动（`AuditView.vue`）：

1. **调用状态**行：条件满足时，`circuit_open` 标签旁增加 `el-button`（link / warning）「取消熔断」；请求中 `loading` 禁用。
2. **实时熔断**描述项（仅 circuit_open 行显示）：
   - 查询中：加载中
   - 仍熔断：展示 `circuitState` + `failureCount`（如有）
   - 已恢复 / 无记录：`当前已恢复` 或 `无熔断记录`，不显示按钮
   - 查询失败：`实时状态获取失败`，不显示按钮

### 确认框文案（对齐 SettingsDialog）

- 标题：`确认恢复？`
- 正文：`将清零失败计数并关闭熔断。恢复后需要你手动重试一次排障/查询以验证是否已恢复。`
- 确认按钮：`恢复`；取消：`取消`

### 成功后

- `ElMessage.success('已恢复，可重试')`
- 重新拉取 status，更新「实时熔断」文案
- 隐藏「取消熔断」按钮
- 抽屉保持打开；不刷新列表（历史行仍为 `circuit_open` 属预期）

## 数据流与状态

前端局部状态（详情级，非列表级）：

| 状态 | 说明 |
|---|---|
| `circuitLive` | 最近一次 status 响应（或 null） |
| `circuitLoading` | status / reset 进行中 |
| `circuitQueryGen` | 打开详情时递增的代次，丢弃过期回调 |

`showResetButton` 计算属性：

```
selected.statusCode === 'circuit_open'
&& !!circuitLive
&& circuitLive.exists !== false
&& (circuitLive.circuitState === 'OPEN' || circuitLive.circuitState === 'HALF_OPEN')
&& 三字段齐全
```

打开详情时若缺 `channelId` / `businessTag` / `toolType` 任一：**不请求 status，不展示「实时熔断」区与按钮**。

## 异常与边界

| 情况 | 行为 |
|---|---|
| 非 `circuit_open` | 无熔断 UI |
| 三字段缺一 | 不请求、不显示按钮 |
| status 失败 | 实时区错误文案，无按钮 |
| 用户取消确认框 | 不调 reset |
| reset 失败 | Toast 错误，按钮保留可重试 |
| 切换另一条详情 | 代次守卫丢弃旧回调 |
| 历史已自动恢复 | 实时区「当前已恢复」，无按钮 |

## 改动文件

| 文件 | 变更 |
|---|---|
| `mc-frontend/src/views/AuditView.vue` | 详情内联恢复交互（主改动） |
| `mc-frontend/src/api/index.ts` | 无改动（已有 `fetchCircuitStatus` / `resetCircuit`） |
| 后端 | 无改动 |

## 测试计划（手工）

1. 构造或找到 `circuit_open` 且对应 Key 仍为 OPEN 的审计行 → 打开详情应有按钮与实时状态
2. 点「取消熔断」→ 取消确认框 → 状态不变
3. 再确认恢复 → Toast 成功、实时变为 CLOSED/无熔断、按钮消失
4. 已自动恢复的历史 `circuit_open` 行 → 无按钮，文案已恢复
5. 非熔断状态行 → 无熔断相关 UI
6.（可选）故意断网测 status/reset 失败文案

## 与既有设计关系

本设计是 `2026-07-09-circuit-recovery-design.md` 的**入口扩展**：同一恢复语义，增加审计详情快捷路径；设置页入口保留。
