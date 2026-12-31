# AGENTS.md

本文档面向所有 AI 编码 agent（Claude Code / Cursor / Copilot 等），收录**改动时必须遵守的行为规则与阈值**。全量项目指令（语种规范、编码规范、架构、会话持久化、认证等）以 [`CLAUDE.md`](./CLAUDE.md) 为权威，本文件不重复，仅补充易踩坑、易回退的关键约束。

> 阅读顺序：先 `CLAUDE.md`，再本文件。

---

## 数据清洗与截断链路（2026-07-07 放宽，禁止回退到旧阈值）

工具层到主 LLM 之间有 7 层处理，截断阈值是**反复调优的结果**，不要因为"看起来太长"就收紧：

| 环节 | 阈值 | 策略 | 说明 |
|---|---|---|---|
| `AbstractFunctionTool.truncate(text)` | **1200** | 前 800 + 后 400 | 日志类工具用，兼顾首尾上下文（错误堆栈首尾均有价值） |
| `AbstractFunctionTool.truncate(text, maxLen)` | 调用方指定（插件 **8000**） | 前 N 截断 | 插件/结构化 JSON 用，尾部是闭合括号，前 N 保留开头字段完整 |
| `ParallelQueryDispatcher.llmClean` rawData 总量 | **30000** | 超长前缀截断 + `...[truncated]` | 单条已放宽，这里收束总量，约 3-5 条插件记录或数十条日志 |
| `MAX_ENTRIES` | 50 | — | 一级降噪上限，不变 |
| 审计 `requestParams`/`responseSnapshot` | 2000 | — | 审计留存，**不影响喂 LLM**，不变 |

**清洗 prompt 关键约束**（`ParallelQueryDispatcher.llmClean`）：保留所有有诊断价值条目，**不过度合并**——ERROR/WARN 全留、关键 INFO（含状态码/金额/时间/ID/错误描述）作上下文保留、仅高度重复才合并并在 desc 注明合并条数、summary 只给一句话总览**不下结论**。

**禁止**：单条 desc 截回 400、llmClean 总量截回 8000、清洗 prompt 改回"合并相似条目"。这些是 2026-07-07 前的旧值，已被反馈"数据太少了"证伪。

## 交叉验证：插件必须按 pluginCode 区分

`QueryResult` 有 `source` 和 `pluginCode` 两字段。**所有插件 source 都是字符串 `"plugin"`**，若用 `r.source()` 分组/展示，多个插件会合并成同一标签无法区分。

**必须用** `ParallelQueryDispatcher.sourceLabel(QueryResult r)` / `specLabel(QuerySpec s)`：
- `plugin` 且 pluginCode 非空 → 返回 `"plugin:<pluginCode>"`
- 其余 → 返回 source 原名

使用点：`crossVerify` 冲突检测、PLAN 事件推送、结果序列化给主 LLM。两者均为 `public static`，新增调用点直接用，不要再手写 `r.source()`。

## 接口报错信息禁止给大模型

`ParallelQueryDispatcher.toQueryResult` 的 `no_data` / `error` / `blocked` / `timeout` 分支**只给状态级 summary**，不把外部接口返回的错误 message 喂给 LLM 分析。这是 CLAUDE.md 硬要求，即便 LLM 清洗后"信息不足"也不放开——报错 message 含内部路径/堆栈，泄漏给 LLM 有安全与幻觉风险。审计侧（`mc_query_audit.errorMessage`/`rawResponse`）仍完整留存供人工回溯。

## 运行时配置只在 MongoDB（K8s 约束）

容器文件系统是临时的，重新打包部署后本地文件改动会还原。**所有运行时可变配置必须存 MongoDB**（`mc_business_config` / `mc_system_setting` / `mc_prompt_template` / `mc_user_preference` / `mc_business_plugin`），不要写进 `application.properties` 或提示词文件后以为生产生效。

提示词是 classpath 模板，改 `master_system_prompt.txt` 后**生产/K8s 不会自动生效**，需在系统设置点「恢复默认」（`POST /api/system/prompt/reset`）重灌到 `mc_prompt_template`。

## 提交红线

- 排除本地真实值文件：`dev.properties` / `.env.development` / `product.properties`（含本地 mp_session / api-key / base-url，误纳会泄漏）。
- 语种：全文输出统一**简体中文**，仅代码/报错原生英文保留，禁用韩文/日文。
- 编码规范见 CLAUDE.md「编码规范」节（禁止全限定类名、消灭魔法值、单方法 ≤80 行、参数 ≤5 个、重要逻辑中文注释）。
