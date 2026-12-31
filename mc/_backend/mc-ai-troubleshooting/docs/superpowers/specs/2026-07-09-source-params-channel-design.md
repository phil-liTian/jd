# sourceParams 通道设计

- 日期：2026-07-09
- 状态：已确认，待出实现计划
- 关联文件：`DataSourceTools.java` / `ParallelQueryDispatcher.java` / `ToolRequest.java` / `TraceSearchTool.java` / `PluginCallTool.java` / `PromptMiddleware.java`

## 背景

当前 `query_data_sources` 这个聚合 @Tool 屏蔽了内部各实际工具的异构参数：

- **标准源**（biz_log/trace/central_log/operate_log）走固定 `@ToolParam`（userId/mobile/plateNo/tableName/bzRefID/timeStart/timeEnd），某个标准源特有的参数（如 trace 的 `searchReq` 模糊检索词）没有对应 @ToolParam，LLM 无法传入。当前 `TraceSearchTool.buildRequestBody` 在工具层把 userId+mobile+mallId 空格硬拼成 searchReq，既不精确（mallId 是 session 注入、不是 LLM 传的，塞进模糊检索属于"随意拼接"）也剥夺了 LLM 的控制权。
- **定制插件**（plugin:xxx）当前用泛化 `pluginParams` @ToolParam（Object）当通道，`PromptMiddleware` 把每个插件的 `ParamSpec` 动态注入系统提示词，LLM 据此构造 JSON。这套机制本身可行，但 `pluginParams` 是**扁平共享**的：一次调多个 `plugin:xxx` 时，所有插件收到同一份参数，无法隔离。
- 标准源没有类似 pluginParams 的泛化通道，特有参数完全被屏蔽。

## 目标

引入一个**按源隔离的泛化参数通道 `sourceParams`**，统一解决：

1. 标准源特有参数（trace `searchReq`）能从 LLM 透传到对应工具
2. 多插件/多源同调时参数按源隔离，不再共享
3. 统一替代现有 `pluginParams`，一套机制管所有源，不再双轨

## 非目标

- 不改顶层 @ToolParam（userId/mobile/plateNo/tableName/bzRefID/timeStart/timeEnd）——这些跨源共享，不属于某源专属
- 不改时间窗口收束、熔断、LLM 清洗、审计等链路
- 不改 `mc_business_plugin` 配置结构（ParamSpec schema 不变，只改提示词指向的通道名）
- 第一批只接通 `trace.searchReq`；dify 检索词等 dify 接通后再纳入（YAGNI）

## 设计

### @Tool 签名变更（`DataSourceTools.queryDataSources`）

**新增**：

```java
@ToolParam(
    name = "sourceParams",
    required = false,
    description = "按源隔离的专属参数。key 为 source 名（trace/central_log/operate_log/dify）"
                + "或 plugin:<pluginCode>；value 为该源专属参数 JSON 对象。"
                + "trace 可传 {\"searchReq\":\"模糊检索词\"}；"
                + "plugin 参数名见系统提示词各插件描述。"
)
Object sourceParamsRaw
```

**删除**：现有 `pluginParams` @ToolParam。

`sourceParamsRaw` 用 `Object` 而非 `Map`，与原 `pluginParamsRaw` 一致——AgentScope 可能将 LLM 传的 JSON 对象映射为 Map，也可能是 JSON 字符串，DataSourceTools 内部统一解析。

### key 命名规则

- 标准源：source 名（`trace` / `central_log` / `operate_log` / `dify` / `biz_log`）
- 插件：`plugin:<pluginCode>`（与 `ParallelQueryDispatcher.sourceLabel`/`specLabel` 一致，多插件可区分）

### 数据流转

1. **DataSourceTools**：解析 `sourceParamsRaw`（Map 或 JSON 字符串，复用现有 pluginParams 解析逻辑）→ 得到 `Map<String, Map<String,Object>>` → 按 source 拆，每个 QuerySpec 只拿自己那份扁平参数。拆分时用原始 `source` 字符串作为 paramKey：标准源（如 `"trace"`）直接匹配，`plugin:xxx` 用完整 `"plugin:<code>"` 匹配（与 `specLabel`/`sourceLabel` 规则一致）。
2. **QuerySpec**：`pluginParams` 字段 → 改名 `sourceParams`，类型 `Map<String,Object>`（扁平，只装该 source 的参数）。
3. **Dispatcher.buildRequest**：把 `QuerySpec.sourceParams` 塞进 `ToolRequest.sourceParams`（新字段）。`extraFilters` 不再放 `pluginParams`，仍放 `plugin` 实例 + `pluginCode`（dispatcher 注入的非 LLM 参数）。
4. **ToolRequest**：新增 `private Map<String, Object> sourceParams;` 字段。
5. 各工具按需读 `req.getSourceParams()`：
   - `TraceSearchTool`：`buildRequestBody` 取 `sourceParams.get("searchReq")`，**去掉 userId+mobile+mallId 硬拼**。searchReq 为空则不传该字段，trace 按全量查（systemId + 时间窗 + plateNo）。
   - `PluginCallTool`：把 `sourceParams` 当原 `pluginParams` 用——`validateRequiredParams` / `renderTemplate` / `buildFormData` / `executeHttp` 全处改签名，从 `req.getSourceParams()` 取，不再从 `extraFilters.get("pluginParams")`。
   - `BizLogQueryTool` / `CentralLogQueryTool` / `OperateLogQueryTool`：暂不读 sourceParams，通道预留。

### 提示词变更

- `PromptMiddleware` 插件段（当前 L104 `"需通过 pluginParams 传入: ..."`）→ 改为 `"需通过 sourceParams[\"plugin:<pluginCode>\"] 传入: ..."`。
- `query_data_sources` @Tool description：在 sourceParams 段静态写明标准源专属参数（当前只有 `trace.searchReq`）。标准源参数是小集合、静态已知，写死在 @Tool description；插件参数继续由 PromptMiddleware 动态注入 ParamSpec（已有机制，只改指向的通道名）。

### DataSourceTools 按 source 拆分逻辑

构建 QuerySpec 时（当前 L152-168 的 `sources.stream().map(...)`），为每个 source 计算其专属参数：

```
String paramKey = source.startsWith("plugin:")
    ? source                  // "plugin:vehicle-binding"
    : resolvedSource;         // "trace" / "central_log" ...
Map<String,Object> perSource = sourceParams != null ? sourceParams.get(paramKey) : null;
```

把 `perSource` 作为 QuerySpec.sourceParams 传入。

## 影响面

| 文件 | 改动 |
|---|---|
| `DataSourceTools.java` | @ToolParam 替换 pluginParams→sourceParams；解析+按 source 拆分逻辑；@Tool description 同步 |
| `ParallelQueryDispatcher.java` | QuerySpec 字段改名 pluginParams→sourceParams；buildRequest 透传到 ToolRequest.sourceParams（extraFilters 不再放 pluginParams） |
| `ToolRequest.java` | 新增 `sourceParams` 字段 |
| `TraceSearchTool.java` | buildRequestBody 用 `sourceParams.get("searchReq")`，去 userId+mobile+mallId 硬拼；方法注释同步 |
| `PluginCallTool.java` | 全处 pluginParams→sourceParams（从 req.getSourceParams() 取） |
| `PromptMiddleware.java` | 提示词 pluginParams→sourceParams[plugin:code] |

## 兼容性

- `pluginParams` 直接废弃，无过渡期。LLM 提示词全量替换，不存在旧调用残留。
- `mc_business_plugin` 配置不动：ParamSpec schema 不变，只是提示词里指向的通道名从 pluginParams 改为 sourceParams[plugin:code]。
- 顶层 @ToolParam 不变，现有调用方（LLM）对这些参数的使用习惯不受影响。

## 测试要点

- trace：LLM 传 `sourceParams={"trace":{"searchReq":"abc123"}}` → TraceSearchTool 请求体含 `searchReq=abc123`，不再硬拼 userId/mobile/mallId
- trace：LLM 不传 sourceParams → trace 请求体不含 searchReq，按全量查，不报错
- plugin：LLM 传 `sourceParams={"plugin:A":{"message":"x"},"plugin:B":{"user":"y"}}` + sources=["plugin:A","plugin:B"] → A 收到 {message:x}，B 收到 {user:y}，隔离正确
- plugin 必填参数缺失 → 仍走 blocked 提示 ask_user（validateRequiredParams 逻辑不变，只是数据来源从 extraFilters 改 req.getSourceParams()）
- sourceParams 传 JSON 字符串（非 Map）→ DataSourceTools 解析成功（复用现有 pluginParams 字符串解析逻辑）
