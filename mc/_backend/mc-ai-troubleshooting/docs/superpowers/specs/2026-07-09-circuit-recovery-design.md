# 熔断恢复（Circuit Recovery）设计

## 背景

后端工具基类 `AbstractFunctionTool` 已实现基础熔断机制：

- 熔断 Key：`limitKey = channelId + ":" + businessTag + ":" + toolType`
- 触发：连续 `error/timeout/未知非健康状态` 累计达到阈值（当前为 10）后置 `OPEN`
- 自动恢复：`OPEN` 状态冷却 `60s` 后自动转 `HALF_OPEN` 探测；探测成功（`success/no_data`）会清零失败计数并回到 `CLOSED`

现缺口是**人工可控**的恢复能力：当运营确认外部接口已恢复或误触发熔断时，需要“一键恢复”某个熔断 Key，避免等待 TTL 或多次重试造成体验不佳。

本设计在前后端新增“熔断恢复”功能，强调：

- **恢复粒度精确到单个 Key**（最小风险）
- **前端入口集中在系统设置/诊断页**（不侵入推理面板）
- **恢复后仅提示，不自动重试/不自动触发新一轮排障**

## 目标

1. 提供后端 API：按 `channelId + businessTag + toolType` **幂等**恢复熔断状态
2. 提供前端诊断入口：查询熔断状态并执行“恢复”操作
3. 可审计：记录谁在什么时间对哪个 Key 做了恢复

## 非目标

- 不调整熔断策略（阈值、TTL、指数退避等不在本期）
- 不支持批量恢复（按 businessTag/channelId 批量清理不在本期）
- 不在推理面板（PLAN 行）内嵌恢复按钮（入口集中在设置/诊断页）
- 不做恢复后自动重试、自动重新跑 loop

## 术语与现状

### 熔断 Key

`limitKey = channelId:businessTag:toolType`

其中：
- `channelId`：排障通道/连接标识（与 SSE/WS 通道一致）
- `businessTag`：业务标识（如 `park`）
- `toolType`：工具类型（如 `biz_log` / `trace` / `central_log` / `operate_log` / `plugin` 等）

### 熔断状态（现状）

`ToolRateLimit.circuitState` 使用字符串：
- `CLOSED`
- `OPEN`
- `HALF_OPEN`

（本期不强制重构为枚举，但新增代码不得在逻辑中散落魔法值，应集中常量。）

## 一、后端设计

### 1.1 数据模型

复用现有 Mongo 集合与文档：
- 集合：`mc_tool_rate_limit`
- 文档：`ToolRateLimit`

恢复操作的实际效果是：对指定 `limitKey` 的记录执行状态回写。

### 1.2 接口设计

统一放到“系统诊断”语义的 API 下（避免耦合排障主链路）。

#### 1) 查询熔断状态

```
GET /api/system/circuit/status?channelId=...&businessTag=...&toolType=...
```

**Response**（示例）：

```json
{
  "key": "ch1:park:biz_log",
  "channelId": "ch1",
  "businessTag": "park",
  "toolType": "biz_log",
  "circuitState": "OPEN",
  "failureCount": 12,
  "circuitOpenAt": "2026-07-09T12:34:56Z",
  "lastFailureAt": "2026-07-09T12:35:10Z",
  "updatedAt": "2026-07-09T12:35:10Z"
}
```

若不存在记录，返回 `200` + `{ exists:false }` 或返回 `null`（实现时二选一，优先 `exists=false` 便于前端展示“暂无记录”）。

#### 2) 熔断恢复（重置）

```
POST /api/system/circuit/reset
```

**Request**：

```json
{
  "channelId": "ch1",
  "businessTag": "park",
  "toolType": "biz_log",
  "reason": "人工恢复"
}
```

**行为**（幂等）：
- 计算 `key = channelId:businessTag:toolType`
- 若 `ToolRateLimit` 不存在：
  - 返回成功（不抛错），并提示“无熔断记录”
- 若存在：
  - `failureCount = 0`
  - `circuitState = CLOSED`
  - `circuitOpenAt = null`
  - `updatedAt = now`
  - 其他字段（如 `lastFailureAt`）保留，便于追溯

**Response**：返回重置后的状态（同 status 返回结构），并附带 `message` 便于前端 toast。

### 1.3 权限与审计

#### 权限

- 与现有系统设置 API 一致：登录运营可用（mp_session）
- 不新增角色体系（一期放开，后续可在网关层加白名单/权限位）

#### 审计

恢复操作必须落审计，建议新增专用审计集合（更清晰），而非混用 `mc_setting_audit`：

- 集合：`mc_circuit_audit`
- 字段建议：
  - `id`
  - `operatorId` / `operatorName`
  - `key` / `channelId` / `businessTag` / `toolType`
  - `action`：`RESET`
  - `reason`
  - `before`：关键字段快照（`circuitState/failureCount/circuitOpenAt/updatedAt`）
  - `after`：同上
  - `at`

（若一期希望零建表，也可退化为写 `mc_setting_audit`，scope 固定 `"circuit"`，key 用 `limitKey`，before/after 存 JSON。）

### 1.4 错误处理

- 入参缺失：`400`（缺 `channelId/businessTag/toolType` 任一）
- 数据库异常：`500`，返回统一错误结构
- reset 幂等：对同一个 key 多次 reset 返回 success

## 二、前端设计

### 2.1 入口与页面位置

入口：`SettingsDialog`（系统设置）内新增一个 Tab 或区块：
- 名称：`诊断` / `熔断恢复`
- 面向：运营（与系统设置同级）

### 2.2 交互设计

页面包含两块：

1) **查询区**
- 输入项：
  - `channelId`（必填，文本输入）
  - `businessTag`（必填，下拉选择，复用 `GET /api/config/business/enabled` 的动态业务列表）
  - `toolType`（必填，下拉选择：`biz_log/trace/central_log/operate_log/plugin/...`，按后端实际 toolType 枚举列表维护）
- 按钮：`查询`

2) **状态展示 + 操作区**
- 若无记录：展示“暂无熔断记录”
- 若有记录：展示字段
  - `circuitState`（OPEN/HALF_OPEN/CLOSED）
  - `failureCount`
  - `circuitOpenAt/lastFailureAt/updatedAt`
- 操作按钮：
  - 当 `circuitState` 为 `OPEN` 或 `HALF_OPEN`：显示 `恢复` 按钮
  - 点击 `恢复`：
    - 二次确认弹窗：提示将清零失败计数并关闭熔断
    - 成功：toast `已恢复，可重试`；并自动刷新一次状态
  - 当 `CLOSED`：按钮置灰或隐藏（避免误操作）

### 2.3 恢复后动作

恢复成功后：
- **仅提示 + 刷新状态**（不自动触发任何工具调用，不自动发起 /answer）

## 三、测试策略

### 3.1 后端

- 单测：
  - reset：存在记录 → CLOSED + failureCount=0 + circuitOpenAt=null
  - reset：不存在记录 → success + message=无记录
  - status：不存在/存在返回结构
- 集成：
  - 通过接口创建/模拟一条 OPEN 记录 → reset → 再 status 校验字段回写

### 3.2 前端

- 手测：
  - 正常查询/无记录提示
  - OPEN/HALF_OPEN 显示恢复按钮
  - 恢复成功 toast + 状态刷新为 CLOSED
  - CLOSED 不允许重复恢复（或恢复后仍幂等返回成功但 UI 不鼓励）

## 四、变更面清单（实现阶段参考）

- 后端：
  - 新增 `CircuitController`（status/reset）
  - 新增 `CircuitService`（封装 key 计算与 DB 操作）
  - 新增 `CircuitAudit`（可选）+ Repository
  - 消灭魔法值：`CLOSED/OPEN/HALF_OPEN` 统一常量或枚举
- 前端：
  - `SettingsDialog` 新增 Tab
  - 新增 API 方法：`getCircuitStatus` / `resetCircuit`
  - 业务下拉复用 `useBusinessOptions`

