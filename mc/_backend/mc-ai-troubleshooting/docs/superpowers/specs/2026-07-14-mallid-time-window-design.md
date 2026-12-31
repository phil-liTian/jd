# 排障查询 MallID 与时间窗口修正设计

## 背景

`query_data_sources` 当前存在两类导致查错/查空的问题：

1. **MallID**：`DataSourceTools` / `ParallelQueryDispatcher` 始终使用登录会话 `tc.getMallId()`，系统提示词写明「禁止向用户询问」。运营对话中给出的商场 ID（常写作 `MallID` / `mallId` / `MallId`）无法生效，跨商场排查时查错项目。
2. **时间窗口**：未传时间时默认「当天零点～现在」再按 source 收束；`biz_log` 以 end 为锚收束最近 15 分钟、`trace` 扩到整天。用户描述的故障时刻常被抹平或偏移，日志窗口总是不对。

## 目标

- 查询用 MallID **仅从对话识别**（经 LLM 工具入参），缺失则引导 `ask_user`，不再用登录会话 mallId 代填。
- 标准日志查询 **必须有用户确认的时间**；有时间后对窗口 **两端各扩 15 分钟**。
- 插件查询可不强制时间；`check_server_health` 行为不变。

## 非目标

- 不改动外部接口契约、不改审计/截断阈值（AGENTS.md）。
- 不在 Java 内自动阻塞调用 `ask_user`（由 LLM 收到错误后自行调用）。
- 不改前端 UI；不改会话 Redis 里的 `session.mallId`（仍可用于审计/会话元数据展示）。

## 方案选择

| 方案 | 说明 | 结论 |
|---|---|---|
| **1. 工具入参 + Java 硬校验返回 JSON 错误** | `mallId`/`time*` 为 `@ToolParam`；缺失返回 `missing_*`；有时间则 ±15 分钟扩窗 | **采用** |
| 2. Java 内直接 `askUser()` 阻塞 | 缺失时工具内同步提问 | 拒绝：耦合难测、文案难控 |
| 3. 仅改 description | 靠 LLM 自觉 | 拒绝：不可靠，当前问题会复发 |

## 行为规格

### MallID

| 项 | 规则 |
|---|---|
| 来源 | `query_data_sources` 新增 `@ToolParam mallId`（`String`，可选） |
| 大小写 | 参数名固定 `mallId`；描述注明对话中 `MallID`/`mallId`/`MallId` 等均应抽取至此参数 |
| 解析 | trim 后解析为 `Long`；空串/非数字 → 视为缺失 |
| 缺失 | 不发起查询，返回 `{"error":"missing_mallId","message":"请先调用 ask_user 向运营确认商场 MallID"}` |
| 会话 mallId | **禁止**再作为查询 `ToolRequest.mallId`；`dispatch(..., mallId, ...)` 传入解析后的工具入参 |
| `check_server_health` | 不要求 mallId（与业务无关） |

### 时间窗口

| 项 | 规则 |
|---|---|
| 强制范围 | 当 `sources` 含任一标准日志源（`biz_log` / `trace` / `central_log` / `operate_log`）时，`timeStart` 与 `timeEnd` **至少一侧有效可解析** |
| 不强制 | 仅 `plugin:*` / `dify` 的调用可不传时间 |
| 缺失 | 返回 `{"error":"missing_time","message":"请先调用 ask_user 向运营确认故障发生时间"}` |
| 单端补全 | 只传一端时，另一端取同一时刻 |
| 扩窗 | 解析后的 `[start, end]` **两端各减/加 15 分钟**（例：`10:00–11:00` → `09:45–11:15`） |
| 废除 | 「biz_log 以 end 锚收束最近 15 分钟」「trace 扩到自然日整天」 |
| 安全上限（扩窗后） | `operate_log` 跨度 >90 天则以 end 为锚收束；`biz_log`/`trace`/`central_log` 跨度 ≥2h 则以 end 为锚收束到 2h（下游硬限） |

### 校验顺序

1. `sources` 非空  
2. 解析 `mallId`，失败/缺失 → `missing_mallId`  
3. 若含标准日志源且时间缺失 → `missing_time`  
4. 解析时间 → 单端补全 → ±15 分钟 → 按 source 安全上限收束 start → `dispatch`

## 改动文件

| 文件 | 改动 |
|---|---|
| `mc-agent/.../DataSourceTools.java` | 新增 `mallId` 参数；硬校验；扩窗；传 mallId 给 dispatch；更新 `@Tool` description |
| `mc-agent/.../ParallelQueryDispatcher.java` | 注释改为「mallId 以工具入参为准」（逻辑已接收外部 mallId，无需改签名） |
| `mc-agent/.../prompts/master_system_prompt.txt` | 删除「mallId 禁止询问」；补充 mallId + 时间必填、缺则 `ask_user`、两端扩 15 分钟 |

> 提示词 classpath 变更后，生产需 `POST /api/system/prompt/reset`（或 UI「恢复默认」）才灌入 Mongo（`customized=true` 时不会被启动覆盖）。

## 错误契约（给 LLM）

```json
{"error":"missing_mallId","message":"请先调用 ask_user 向运营确认商场 MallID"}
{"error":"missing_time","message":"请先调用 ask_user 向运营确认故障发生时间"}
```

`ask_user` 描述同步提示：可收集 MallID、故障发生时间，与 userId/mobile/plateNo 一并问清。

## 测试要点

- 对话有 MallID、有时间点：查询窗口为该点 ±15 分钟，`ToolRequest.mallId` 为对话值而非 session
- 对话有时间区间：两端各扩 15 分钟
- 缺 MallID / 缺时间（含标准日志源）：不调外部接口，返回对应 error
- 仅 `plugin:xxx`：可不传时间；仍需 mallId（插件侧同样依赖项目 ID）
- 超长区间：扩窗后仍受 2h / 90 天上限约束

## 决策记录

- MallID 缺失 → **A**：引导 `ask_user`（非回退 session）
- 扩窗策略 → **B**：单点与区间均两端各扩 15 分钟
- 缺时间硬拦截 → **B**：仅标准日志源；插件可不强制时间
- 实现路径 → 方案 1（工具入参 + JSON 硬校验）
