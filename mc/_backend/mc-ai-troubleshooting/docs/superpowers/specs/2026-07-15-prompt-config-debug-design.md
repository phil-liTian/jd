# 提示词统一与调试台设计（2026-07-15）

## 背景

工具层 `@Tool(description=...)` 是编译期常量，其中嵌入了大量策略性提示（场景选择表、时间策略、dify 引导、跨业务策略），与 MongoDB 可运行时编辑的 `master_system_prompt` 双份维护，已出现三处实际冲突：

1. **dify 策略矛盾**：主提示词明确「Dify 由系统自动兜底，LLM 无需主动选择」；工具描述仍教 LLM「日志均正常时调 dify（最后一步）」。
2. **插件参数名错误**：主提示词让 LLM 把插件参数放 `pluginParams`，工具实际参数名是 `sourceParams`。
3. **时间收束规则单边**：2h/90 天收束只写在工具描述里，主提示词教「昨天→全天窗口」，Java `clampStart` 却收束到 end 锚 2 小时，可能整段漏查故障时段。

另有隐藏缺陷：全链路未注入当前日期时间，「今天/昨天」等相对时间解析无可靠参照。

## 需求 1（方案 A）：工具描述瘦身 + 策略提示词入库可配

**内容分工原则**：

| 位置 | 内容 | 可配置性 |
|---|---|---|
| `@Tool` / `@ToolParam` 描述 | 纯机械契约：一句话功能 + 参数格式/结构，指向系统提示词 | 编译期，不再含策略 |
| `mc_prompt_template` key=`master_system_default` | 策略：角色/安全/分类/参数收集/时间解析/场景选择/终止/结论 | 页面可编辑（现有） |
| `mc_prompt_template` key=`tools_guide_default`（新增） | 工具使用说明书：sources 取值、sourceParams 结构与示例、时间窗口系统行为（15min 扩窗 + 2h/90d 收束）、跨业务分步、dify 自动兜底声明 | 页面可编辑（新增） |

**改动点**：

1. 新增 classpath 种子 `mc-agent/src/main/resources/prompts/tools_guide_prompt.txt`。
2. `PromptTemplate` 增加模板 key 常量；`PromptTemplateInitializer` 泛化为多模板同步（同样三分支逻辑）。
3. `PromptTemplateController` 支持 `?key=` 参数（默认 `master_system_default`，向后兼容），key→classpath 资源映射表驱动 reset。
4. `PromptMiddleware` 重构出可复用的 `assemble()`：基础提示词（{prompt_suffix} 替换）→ 追加 tools_guide → 注入当前上海时间节 → 启用源清单 → 插件清单。businessTags 为空时仍追加 tools_guide 与当前时间。
5. `DataSourceTools` 三个 `@Tool` 描述瘦身为机械契约。
6. `master_system_prompt.txt` 修订：`pluginParams`→`sourceParams`；补 2h/90d 收束与分段查询指引；相对时间解析改为参照注入的【当前时间】节。
7. 主模板 `customized=true` 时启动不覆盖——生产需在设置页点「恢复默认」才能拿到本次 classpath 修订（沿用现有机制）。

## 需求 2：提示词调试台（分段预览 + 真实试跑）

**后端**：新增 `GET /api/system/prompt/preview?businessTags=a,b`（gateway 新 controller），复用 `PromptMiddleware.assemble()` 分段返回：

```json
{
  "master": {"content": "...", "customized": true},
  "toolsGuide": {"content": "...", "customized": false},
  "currentTimeSection": "...",
  "businesses": [{"businessCode","businessName","systemPromptSuffix","businessRulesMd","enabledSources":[],"disabledSources":[],"plugins":[{"pluginCode","pluginName","description"}]}],
  "finalPrompt": "合成后的完整系统提示词",
  "finalChars": 12345, "suffixOverBudget": false
}
```

业务规则文档（`businessRulesMd`）注入的是用户消息记忆层（`MasterAgent.loadMemoryContext`），预览中单独分段展示原文，不混入 finalPrompt。

**前端**：新页面 `PromptDebugView.vue`（路由 `/prompt-debug`，导航「提示词调试」）：

- 顶部：业务多选（`useBusinessOptions`）+ 刷新预览
- 左侧编辑区（el-tabs）：基础提示词 / 工具策略提示词 / 业务配置（按业务切换：systemPromptSuffix + businessRulesMd）——分别保存到 `PUT /api/system/prompt?key=…` 与 `PUT /api/config/business/{code}`
- 右侧：合成预览（只读、字数统计、超预算告警）/ 试跑面板
- 试跑：直接改正式配置后走现有 `/start` + SSE 真实排障链路，简化时间线展示（轮次/思考/工具调用/结论），新会话即感知最新提示词

**编辑生效范围**：所有编辑即改正式配置（用户已确认，无草稿态）。

## 不做的事

- 不动 AgentScope 工具注册机制（方案 B 已否）。
- `SettingsDialog` 保持只编辑基础提示词，工具策略提示词入口在调试页（避免双入口重复）。
- 审计沿用 `mc_setting_audit`（prompt scope，key 区分模板）。
