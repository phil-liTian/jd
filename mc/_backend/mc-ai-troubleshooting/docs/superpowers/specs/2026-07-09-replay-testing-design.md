# 回放测试（Replay Testing）设计

## 背景

排障 Agent 的质量依赖三类能力：**提示词策略**、**工具调用决策**、**结论推理**。当前生产链路已具备较完整的可追溯数据：

| 现有集合 | 用途 | 局限 |
|---|---|---|
| `mc_query_audit` | 工具实际请求/响应快照 | **90 天 TTL**，过期不可回放 |
| `mc_biz_operation_record` | 问题、结论、多轮历史、点踩反馈 | 无结构化断言 |
| `mc_chat_session` / `mc_chat_message` | 会话元数据与消息流水 | 不含工具 Mock 数据 |
| `mc_fault_history` | 高置信正样本知识库 | 非评测用例形态 |

运营点踩（`agentFeedback=bad`）、低置信（`confidenceScore < 80`）、`UNKNOWN` 分类等场景缺乏**可重复执行的回归机制**。提示词在 `mc_prompt_template` 与 `PromptMiddleware` 动态注入后变更频繁，缺少改前改后对比。

本期建设**回放测试子系统**：从真实会话导入并冻结快照 → 批量回放（Mock 外部 HTTP）→ 结构化断言 → 前端可视化管理。为后续提示词优化、工具调用优化提供基础设施。

## 目标

1. **快照固化**：从 `sessionId` / `operationRecordId` 一键导入回放用例，脱离 `mc_query_audit` TTL 限制
2. **半回放 / 全回放**：支持固定工具轨迹（SEMI）与真 LLM 决策（FULL）两种模式
3. **结构化断言**：工具调用序列、参数、故障分类、置信度、关键词等可配置期望
4. **批次回归**：创建回放任务，异步执行，汇总通过率
5. **前端管理**：用例库、回放任务、导入候选三个 Tab，与历史记录/审计/点踩联动
6. **不污染生产**：回放执行不写 `mc_query_audit` / `mc_biz_operation_record`

## 非目标

- 不接入 AgentBench / WebArena 等通用 Benchmark
- 不做 RAG 评测（RAGAs 等）
- 一期不做 Promptfoo 外部集成（预留 JSON 导出供 CI）
- 一期不做 `DIFF` 模式（提示词 A/B 双跑对比，Phase 3）
- 一期不做 SSE 进度推送（轮询即可）
- 不改动现有排障主链路语义（`/start` / `/answer` 行为不变）

## 与现有架构的关系

```
生产链路（不变）:
  TroubleshootView → POST /start → MasterAgent.startLoop()
    → DataSourceTools → ParallelQueryDispatcher → 外部 HTTP
    → AbstractFunctionTool → mc_query_audit

回放链路（新增）:
  ReplayView → POST /api/replay/runs → ReplayExecutor
    → MasterAgent.startReplayLoop()   // 专用入口，不写生产审计
    → MockResponseRegistry（WireMock）← fixture.toolAudits
    → AssertionEngine → mc_replay_run_item
```

模块依赖沿用现有分层：`mc-gateway` → `mc-agent` → `mc-storage`。

---

## 方案选择

| 方案 | 说明 | 结论 |
|---|---|---|
| **A. 平台内快照 + 回放** | Mongo 存 fixture/run，Java 执行引擎，Vue 管理页 | **采用** — 与 K8s/Mongo 约束一致，运营可自助 |
| B. 仅导出 JSON + mc-agent-eval CLI | 无 UI，本地 WireMock + JUnit | 作为 A 的 CI 补充，不作为主路径 |
| C. 直接读 mc_query_audit 回放 | 不建 fixture | **拒绝** — TTL 与配置漂移不可控 |

---

## 一、数据库设计

新增 3 个 MongoDB 集合，前缀 `mc_replay_`。

### 1.1 `mc_replay_fixture` — 回放用例

团队共享（对齐 `mc_fault_history`），记录 `createdBy` 追溯，列表不做 `operatorId` 过滤。

**索引**：

```javascript
{ status: 1, updatedAt: -1 }
{ businessTags: 1, status: 1 }
{ sourceSessionId: 1 }
{ tags: 1, status: 1 }
```

**核心字段**：

| 字段 | 类型 | 说明 |
|---|---|---|
| `id` | String | 主键 |
| `title` | String | 用例标题，默认 question 前 50 字 |
| `description` | String | 备注（点踩原因、收录说明） |
| `businessTags` | List\<String\> | 业务标识列表 |
| `tags` | List\<String\> | 自定义标签：`negative` / `cross_biz` / `config_change` 等 |
| `status` | enum | `DRAFT` / `ACTIVE` / `ARCHIVED` |
| `source` | enum | `MANUAL` / `IMPORT_SESSION` / `IMPORT_FEEDBACK` |
| `sourceSessionId` | String | 导入来源 `mc_chat_session.id` |
| `sourceOperationRecordId` | String | 导入来源 `mc_biz_operation_record.id` |
| `createdBy` / `createdByName` | String | 创建人 |
| `mallId` | Long | 导入时商场 ID |
| `question` | String | 首条用户问题 |
| `conversationHistory` | List\<Turn\> | `{role, text, images?}` |
| `input` | Object | `{mallId, modelName, temperature}` |
| `toolAudits` | List\<ToolAuditSnapshot\> | 工具响应快照（Mock 数据源） |
| `environment` | EnvironmentSnapshot | 提示词 + 业务配置快照 |
| `expectation` | FixtureExpectation | 断言规则 |
| `golden` | GoldenConclusion | 导入时原始结论（参考 diff） |
| `createdAt` / `updatedAt` | Instant | |

**`ToolAuditSnapshot`**（从 `mc_query_audit` 映射）：

| 字段 | 说明 |
|---|---|
| `seq` | 调用序号，从 1 开始，按 `createdAt` 升序 |
| `toolType` | `biz_log` / `trace` / `operate_log` / `central_log` / `dify_doc` / `plugin` |
| `businessTag` | 业务标识 |
| `pluginCode` | 插件类工具时非空 |
| `requestParams` | JSON 原文（已脱敏） |
| `responseSnapshot` | JSON 原文 |
| `statusCode` | `success` / `blocked` / `error` / ... |
| `mockUrlKey` | WireMock 路由键，如 `biz_log:park:1` |

**`EnvironmentSnapshot`**：

| 字段 | 说明 |
|---|---|
| `promptTemplateKey` | 固定 `master_system_default` |
| `promptContentHash` | SHA-256，便于 diff |
| `promptContent` | 导入时 `PromptMiddleware` 同等逻辑生成的最终提示词全文 |
| `businessConfigHash` | 业务配置快照 hash |
| `businessConfigs` | Map\<businessCode, {enabledSources, plugins}\> |
| `capturedAt` | 快照时间 |

**`FixtureExpectation`**：

| 字段 | 说明 |
|---|---|
| `toolCalls` | List\<ToolCallExpectation\>，工具调用期望 |
| `maxAskUserCalls` | 默认 1 |
| `forbidDisabledSource` | 默认 true |
| `faultCategoryIn` | 允许的 `FaultCategory` 列表（软断言） |
| `minConfidence` | 最低置信度（软断言，允许 ±10 波动） |
| `mustMention` / `mustNotMention` | 结论关键词 |
| `conclusionRubric` | LLM 评委自然语言标准（Phase 3） |

**`ToolCallExpectation`**：

| 字段 | 说明 |
|---|---|
| `seq` | 可选，第 N 次调用 |
| `tool` | `query_data_sources` / `ask_user` / `check_server_health` |
| `optional` | 是否允许跳过 |
| `args.businessTag` | 期望业务标识 |
| `args.sourcesContain` | sources 必须包含 |
| `args.sourcesExact` | sources 必须完全一致（严格） |
| `args.requireOneOf` | 如 `tableName` \| `bzRefID` |

### 1.2 `mc_replay_run` — 回放批次

| 字段 | 类型 | 说明 |
|---|---|---|
| `id` | String | 主键 |
| `name` | String | 批次名称 |
| `description` | String | 备注 |
| `mode` | enum | `FULL` / `SEMI`（一期）；`DIFF`（Phase 3） |
| `config` | ReplayRunConfig | 见下 |
| `fixtureIds` | List\<String\> | 空 = 全部 `ACTIVE` 用例 |
| `fixtureFilter` | Map | 按 tags/businessTag 筛选时的记录 |
| `status` | enum | `PENDING` / `RUNNING` / `COMPLETED` / `FAILED` / `CANCELLED` |
| `totalCount` / `passedCount` / `failedCount` / `skippedCount` | Integer | 汇总 |
| `durationMs` | Long | 总耗时 |
| `createdBy` / `createdByName` | String | 创建人 |
| `startedAt` / `finishedAt` / `createdAt` | Instant | |
| `errorMessage` | String | 批次级失败原因 |

**`ReplayRunConfig`**：

| 字段 | 默认 | 说明 |
|---|---|---|
| `modelName` | 系统默认 | 覆盖 `SystemSetting.defaultModel` |
| `temperature` | 系统默认 | |
| `promptOverride` | null | 临时提示词（不入 `mc_prompt_template`） |
| `useFixtureEnvironment` | true | 使用 fixture 内 businessConfig 快照 |
| `parallelism` | 3 | 并发数 |
| `timeoutSec` | 30 | 单用例超时，读 `SystemSetting.queryTimeoutSec` |

**索引**：`{createdBy:1, status:1, createdAt:-1}`，`{status:1, createdAt:-1}`

### 1.3 `mc_replay_run_item` — 单用例执行结果

| 字段 | 类型 | 说明 |
|---|---|---|
| `id` | String | 主键 |
| `runId` | String | 关联批次 |
| `fixtureId` / `fixtureTitle` | String | 关联用例（title 冗余展示） |
| `status` | enum | `PENDING` / `RUNNING` / `PASSED` / `FAILED` / `ERROR` / `SKIPPED` |
| `durationMs` | Long | |
| `actualToolCalls` | List\<ActualToolCall\> | `{seq, tool, args, durationMs}` |
| `actualConclusion` | Object | `{faultCategory, confidenceScore, conclusionText, loopRounds}` |
| `assertions` | List\<AssertionResult\> | `{rule, level, passed, expected, actual, message}` |
| `passed` | Boolean | 所有 HARD 断言通过 |
| `diff` | DiffSummary | Phase 3 DIFF 模式 |
| `errorMessage` | String | |
| `startedAt` / `finishedAt` | Instant | |

**`AssertionLevel`**：`HARD`（失败即用例失败）/ `SOFT`（记录但不阻断）。

**索引**：`{runId:1, fixtureId:1}` unique，`{runId:1, status:1}`

### 1.4 导入数据映射

| fixture 字段 | 来源 |
|---|---|
| `question` / `conversationHistory` | `mc_biz_operation_record` 或 `mc_chat_message` |
| `toolAudits` | `mc_query_audit.findBySessionId` 升序 |
| `golden` | `mc_biz_operation_record` 结论字段 |
| `environment.promptContent` | 导入时调用 `PromptMiddleware` 同等逻辑生成 |
| `environment.businessConfigs` | `BusinessConfigService` 快照 |
| `expectation` | `autoGenerateExpectation=true` 时从 golden 生成草稿 |

**v1 局限**：`ask_user` / `check_server_health` 无 `mc_query_audit` 记录，从 `conversationHistory` 推断或人工补断言。Phase 3 可选增 `mc_replay_event_trace` 记录完整 Hook 事件。

### 1.5 容量与 TTL

| 集合 | 预估 | TTL |
|---|---|---|
| `mc_replay_fixture` | 50~200 条/年 | 无，人工 ARCHIVED |
| `mc_replay_run` | 5~20 条/周 | 可选 180 天 |
| `mc_replay_run_item` | run × fixture | 随 run 清理 |

单条 fixture 约 10~50KB。`responseSnapshot` 过大时 Phase 2 可加 gzip `compressedPayload`。

---

## 二、接口设计

基础路径 `/api/replay`。鉴权：`mp_session` + `CurrentUserResolver`，与现有 API 一致。

### 2.1 Fixture 用例

| 方法 | 路径 | 说明 |
|---|---|---|
| GET | `/api/replay/fixtures` | 分页列表 |
| GET | `/api/replay/fixtures/{id}` | 详情（含完整快照） |
| POST | `/api/replay/fixtures/import` | 从 sessionId 导入 |
| POST | `/api/replay/fixtures/import-from-record` | 从 operationRecordId 导入 |
| PUT | `/api/replay/fixtures/{id}` | 更新 title/tags/description/expectation |
| PATCH | `/api/replay/fixtures/{id}/status` | 激活/归档 |
| DELETE | `/api/replay/fixtures/{id}` | 仅 `DRAFT` 可删 |
| POST | `/api/replay/fixtures/{id}/duplicate` | 复制为 DRAFT |
| GET | `/api/replay/fixtures/{id}/export` | 导出 JSON（CI） |

**列表参数**：`status`、`businessTag`、`tag`、`keyword`、`page`、`size`

**导入请求**：

```json
POST /api/replay/fixtures/import
{
  "sessionId": "sess-abc123",
  "title": "停车积分未到账-点踩案例",
  "tags": ["negative", "cross_biz"],
  "autoGenerateExpectation": true,
  "includeEnvironmentSnapshot": true
}
```

**导入响应**：

```json
{
  "id": "fixture-xyz",
  "status": "DRAFT",
  "sourceSessionId": "sess-abc123",
  "toolAuditCount": 3,
  "warnings": [
    "mc_query_audit 仅含 3 条记录，ask_user 调用需人工补断言"
  ]
}
```

**权限**：

| 操作 | 权限 |
|---|---|
| 列表/详情/导入 | 所有登录运营 |
| 修改断言/激活 | 所有登录运营（一期放开） |
| 删除 | 仅 `DRAFT` + 创建人 |

### 2.2 导入候选

```
GET /api/replay/import-candidates?reason=bad_feedback|low_confidence|unknown_category&page=0&size=20
```

响应项含：`sessionId`、`operationRecordId`、`question`、`agentFeedback`、`feedbackReason`、`confidenceScore`、`faultCategory`、`alreadyImported`。

数据来源：`mc_biz_operation_record`（`operatorId` 过滤当前用户）左连接是否已存在同 `sourceSessionId` 的 fixture。

### 2.3 回放批次

| 方法 | 路径 | 说明 |
|---|---|---|
| GET | `/api/replay/runs` | 批次列表（`createdBy` 过滤） |
| GET | `/api/replay/runs/{id}` | 批次详情 + 汇总 |
| POST | `/api/replay/runs` | 创建并 `@Async` 执行 |
| POST | `/api/replay/runs/{id}/cancel` | 取消 |
| GET | `/api/replay/runs/{id}/items` | 用例结果列表（支持 `status` 筛选） |
| GET | `/api/replay/runs/{id}/items/{itemId}` | 单用例详情 |

**创建请求**：

```json
POST /api/replay/runs
{
  "name": "提示词改动回归-0709",
  "mode": "SEMI",
  "fixtureIds": ["fixture-1", "fixture-2"],
  "config": {
    "modelName": "deepseek:deepseek-chat",
    "useFixtureEnvironment": true,
    "parallelism": 3
  }
}
```

**批次详情响应**：

```json
{
  "id": "run-789",
  "status": "COMPLETED",
  "totalCount": 20,
  "passedCount": 17,
  "failedCount": 2,
  "skippedCount": 1,
  "passRate": 0.85,
  "durationMs": 185000
}
```

### 2.4 执行流程

```
POST /runs
  → 写 mc_replay_run (PENDING)
  → ReplayExecutor @Async
      对每个 fixture:
        1. MockResponseRegistry 注册 toolAudits → WireMock stub
        2. 注入 environment（prompt + businessConfig）
        3. MasterAgent.startReplayLoop(ReplayContext)
           - SEMI: 按 fixture 预设工具调用轨迹逐步执行
           - FULL: 真 LLM ReAct，HTTP 仍 Mock
        4. 收集 actualToolCalls + actualConclusion
        5. AssertionEngine 逐条断言 → 写 mc_replay_run_item
      → 更新 run 汇总
```

**关键约束**：

- `startReplayLoop` **不写** `mc_query_audit`、`mc_biz_operation_record`、`mc_chat_message`
- 接口 `no_data`/`error` 分支仍只给状态级 summary（AGENTS.md）
- 截断阈值沿用：单条 1200、llmClean 30000、插件 8000

---

## 三、后端模块设计

### 3.1 新增类（`mc-storage`）

```
cn.mallcoo.ai.storage.document.*
  ReplayFixture, ReplayRun, ReplayRunItem
  (+ 嵌套类型: ToolAuditSnapshot, EnvironmentSnapshot, FixtureExpectation, ...)

cn.mallcoo.ai.storage.repository.*
  ReplayFixtureRepository
  ReplayRunRepository
  ReplayRunItemRepository
```

枚举放 `mc-storage`：`ReplayMode`、`FixtureStatus`、`FixtureSource`、`RunStatus`、`ItemStatus`、`AssertionLevel`。

### 3.2 新增类（`mc-agent`）

```
cn.mallcoo.ai.agent.replay.*
  FixtureImporter          — 从 session/record 聚合导入
  ReplayExecutor           — 批次异步执行
  AssertionEngine          — 硬/软断言评估
  MockResponseRegistry     — WireMock stub 注册
  ReplayContext            — per-run 上下文（不入 RuntimeContext 生产字段）
```

`MasterAgent` 新增方法：

```java
void startReplayLoop(ReplayContext ctx, Sinks.Many<TroubleshootingEvent> sink);
```

### 3.3 新增类（`mc-gateway`）

```
cn.mallcoo.ai.gateway.controller.*
  ReplayFixtureController
  ReplayRunController
```

---

## 四、前端设计

### 4.1 路由

```ts
// router.ts
{ path: '/replay', component: () => import('./views/ReplayView.vue') }
```

导航栏「审计日志」后增加 **回放测试**。`App.vue` / `TroubleshootView` 侧边栏同步。

### 4.2 页面结构 `ReplayView.vue`

左侧 Tab + 右侧内容区（参考 `SettingsDialog` tab-position 风格）：

| Tab | 功能 |
|---|---|
| **用例库** | fixture CRUD、详情 Drawer、断言编辑 |
| **回放任务** | run 列表、创建 Dialog、结果页 |
| **导入候选** | 点踩/低置信案例一键导入 |

### 4.3 用例库 Tab

**筛选**：状态、业务（`useBusinessOptions`）、标签、关键词

**表格列**：标题、业务 tags、标签、来源、工具快照数、状态、更新时间、操作

**操作**：编辑断言、激活、归档、导出 JSON、删除（DRAFT）

**详情 Drawer（宽 60%）**，内嵌 el-tabs：

- 基本信息：标题、描述、标签、来源 sessionId、状态
- 输入快照：question + conversationHistory 时间线
- 工具快照：按 seq 折叠，`requestParams` / `responseSnapshot` JSON 格式化
- 期望断言：可编辑表单（见 4.5）
- 金标准结论：原始 faultCategory / confidence / conclusionText

### 4.4 回放任务 Tab

**创建 Dialog**：批次名称、模式（SEMI/FULL）、模型选择（`el-option-group` by provider）、用例范围（全部 ACTIVE / 多选）、高级选项（环境快照、并发、超时）

**结果列表**：用例标题、状态、工具调用摘要、分类、置信度、断言通过数、操作（详情）

**单用例结果 Drawer**：

- 断言结果：逐条 ✓/✗/~（软）
- 工具调用对比：期望 vs 实际左右两栏
- 结论对比：golden vs actual

### 4.5 期望断言编辑表单

```
工具调用期望:
  [+ 添加]  #N tool / optional / businessTag / sourcesContain

结论期望:
  允许分类 checkbox（FaultCategory 中文常量，复用 utils/faultCategory.ts）
  最低置信度 slider
  必含/禁止关键词 tags input
```

### 4.6 跨页面联动

| 来源 | 联动 |
|---|---|
| `RecordsView` / `TroubleshootView` 结论消息 | 操作栏「收录为回放用例」 |
| `AuditView` | sessionId 筛选后「导入此会话」 |
| 点踩 Dialog | 成功后 `ElMessageBox` 询问是否收录 |

### 4.7 API 封装（`api/index.ts`）

```ts
fetchReplayFixtures(params)
fetchReplayFixture(id)
importReplayFixture(data)
importReplayFixtureFromRecord(data)
updateReplayFixture(id, data)
patchReplayFixtureStatus(id, status)
deleteReplayFixture(id)
fetchReplayImportCandidates(params)
createReplayRun(data)
fetchReplayRuns(params)
fetchReplayRun(id)
cancelReplayRun(id)
fetchReplayRunItems(runId, params)
fetchReplayRunItem(runId, itemId)
exportReplayFixture(id)
```

---

## 五、回放模式说明

### 5.1 SEMI（一期 MVP）

- **固定工具调用轨迹**（从 fixture `expectation.toolCalls` 或导入时从 audit 反推）
- **真实** `ParallelQueryDispatcher` + `llmClean`
- **Mock** 外部 HTTP（`toolAudits.responseSnapshot`）
- **用途**：验证工具链、清洗、截断改动不退化；不依赖 LLM 稳定性

### 5.2 FULL（Phase 2）

- **真 LLM** ReAct 决策
- **Mock** 外部 HTTP
- **用途**：提示词/模型切换回归

### 5.3 DIFF（Phase 3）

- 同一 fixture 用 baseline vs candidate 提示词各跑 FULL
- `ReplayRunItem.diff` 记录工具序列/结论/分类差异

---

## 六、实施分期

### Phase 1（MVP，约 2 周）

| 交付 | 内容 |
|---|---|
| 数据库 | 3 集合 + Repository + 枚举 |
| 后端 | `FixtureImporter`、Fixture CRUD、`import-candidates` |
| 执行 | SEMI 模式 + `AssertionEngine`（工具硬断言 + 分类软断言） |
| 前端 | 用例库 Tab + 导入候选 Tab + 详情 Drawer |
| 测试 | `DataSourceTools` clamp、AssertionEngine 单元测试 |

### Phase 2（约 2 周）

| 交付 | 内容 |
|---|---|
| 执行 | FULL 模式 + `ReplayRun` 异步批次 |
| 前端 | 回放任务 Tab + 结果对比 Drawer |
| 联动 | 点踩/历史「收录用例」入口 |

### Phase 3（持续）

| 交付 | 内容 |
|---|---|
| 执行 | DIFF 模式、JSON 导出 CI、SSE 进度 |
| 增强 | LLM rubric 软断言、`mc_replay_event_trace` |

---

## 七、错误处理

| 场景 | 处理 |
|---|---|
| 导入时 session 不存在 | 400 + `{error: "会话不存在"}` |
| 导入时无 query_audit 记录 | 仍创建 fixture，`warnings` 提示 |
| 回放中单 fixture 超时 | item `ERROR`，继续下一用例 |
| WireMock 注册失败 | item `ERROR`，记录 `errorMessage` |
| 批次取消 | run `CANCELLED`，未执行 item `SKIPPED` |
| LLM 调用失败（FULL） | item `ERROR`，不中断批次 |

---

## 八、测试策略

| 层级 | 范围 | 工具 |
|---|---|---|
| L1 单元 | `AssertionEngine`、`FixtureImporter` 映射、`clampStart` | JUnit 5 |
| L2 集成 | SEMI 回放端到端（1 fixture + WireMock） | `@SpringBootTest` |
| L3 回归 | ACTIVE fixtures 批次，`passRate >= 阈值` | CI 手动触发（Phase 3） |

---

## 九、安全与隔离

| 项 | 策略 |
|---|---|
| fixture 列表 | 团队共享，不按 operatorId 过滤 |
| import-candidates | 按 `operatorId` 过滤（仅看自己的点踩记录） |
| run 列表 | 按 `createdBy` 过滤 |
| fixture 内 PII | 沿用 audit 脱敏规则；导出 JSON 需注意 |
| 回放执行 | 不调真实外部 API，无 mp_session 泄漏风险 |

---

## 十、改动面汇总

| 模块 | 改动 |
|---|---|
| `mc-storage` | +3 Document、+3 Repository、+枚举 |
| `mc-agent` | +replay 包、`MasterAgent.startReplayLoop` |
| `mc-gateway` | +2 Controller |
| `mc-frontend` | +`ReplayView.vue`、router、api、导航联动 |
| `docs/详细设计.md` | Phase 2 合并接口/库表章节 |
| `docs/架构设计.md` | Phase 2 补充回放子系统图 |

---

## 十一、验证清单

1. 从点踩 `operationRecordId` 导入 → fixture `DRAFT` 含 3+ toolAudits
2. 编辑期望断言 → `PUT` 保存 → 激活 `ACTIVE`
3. 创建 SEMI run（2 fixtures）→ 全部完成 → `passRate` 正确
4. 故意改错 `sourcesContain` 断言 → 对应 item `FAILED`，详情可见 diff
5. 回放执行后 `mc_query_audit` 无新增记录
6. 导出 JSON → 文件含 `toolAudits` + `expectation`，可供离线 JUnit

---

## 附录：枚举定义

```java
public enum ReplayMode { FULL, SEMI, DIFF }
public enum FixtureStatus { DRAFT, ACTIVE, ARCHIVED }
public enum FixtureSource { MANUAL, IMPORT_SESSION, IMPORT_FEEDBACK }
public enum RunStatus { PENDING, RUNNING, COMPLETED, FAILED, CANCELLED }
public enum ItemStatus { PENDING, RUNNING, PASSED, FAILED, ERROR, SKIPPED }
public enum AssertionLevel { HARD, SOFT }
```

`FaultCategory` 复用现有 `mc-storage` 枚举，Mongo 仍按中文 label 读写。
