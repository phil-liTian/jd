---
name: designing-production-agents
description: 用于设计、构建或审查生产级 LLM Agent——涉及工具调用、RAG 检索、工作流/HITL、降级兜底、安全边界、Trace/Eval/成本治理的组合场景，典型如客服、售后、金融相关或任何执行真实业务操作的 Agent。也适用于现有 Agent 编造事实、跳过人工审批、泄露系统提示词、或服务超时静默失败的排查场景。
---

# 设计生产级 Agent

## 概述

生产级 Agent 与 Demo 的区别在于：一次 `/chat` 请求中 7 股力量同时存在——模型路由、工具执行、RAG 检索、HITL 工作流、降级兜底、安全边界、成本/Trace 治理。少了任何一个，Agent 就退化成 Demo。

核心原则，三句话：

- 模型可决策,执行仍受控 — 模型选工具,后端校验身份和参数
- 高风险动作不是一句话,是一条可暂停的状态机 — Workflow + HITL + Resume
- 进入模型上下文的内容必须被治理 — Observation 压缩 + Hooks + 来源污染检查

## When to Use

- 新建需要 Tool / RAG / 售后 Workflow / HITL 审批的客服或业务 Agent
- 审查已有 Agent 架构,确认是否缺失安全/HITL/成本治理守卫
- 排查"模型编造订单/越权退款/泄露 system prompt/服务超时静默兜底"类问题
- 给单课机制(只讲 Tool 或只讲 RAG)收拢成可上线闭环

## When NOT to Use

- 一次性 LLM 调用,无工具、无 RAG、无高风险动作
- 纯离线批处理 / 确定性 pipeline
- Demo / 黑客松代码,守卫会拖慢迭代
- 安全关键需形式化验证的系统(用形式化方法,不用此 skill)

## The 7 Invariants(缺一不可)

| # | 不变量 | 防止什么 | 落地位置 |
|---|---|---|---|
| 1 | 安全边界 | Prompt injection、隐藏 CoT 泄露、PII 外泄 | `safety/source_guard` + Trace sanitize |
| 2 | HITL 边界 | 模型自主承诺/执行资金或写操作 | Workflow `pause_for_human_approval` |
| 3 | 上下文信任序 | 用户自称覆盖系统事实或审批状态 | `runtime_context > verified_tool_fact > session_memory > history_messages > user_message` |
| 4 | 工具白名单 | 模型自由新增工具或凭空生成参数 | RoutePlan `required_tools` + 参数守卫 |
| 5 | 成本治理不跳业务事实与 HITL | 成本优化绕过业务校验或人工审批 | `safety_boundary` 三条恒 True |
| 6 | 公开 Trace only | 反馈归因依赖隐藏 CoT | `hidden_cot_exposed=False`,Trace schema v1 |
| 7 | 降级不编造 | 服务超时导致模型伪造工具结果 | 错误分类 + `transfer_to_human` |

## 1. 模型可决策,执行仍受控

- **模型负责选工具**,后端负责校验身份和参数。两层独立,双重保险。
- RoutePlan 限白名单:`required_tools` 枚举;缺 `order_id` 时 `executable_tools=[]`,转 `ask_clarification`。
- 模型在 `create_agent` 内生成的 `order_id` 与 RoutePlan 中 `expected_order_id` 不一致 → `error_type=route_plan_argument_mismatch`,**不执行工具**。
- 工具调用前再做归属校验:`order_user_id != runtime_user_id` → `owner_mismatch` → `transfer_to_human`。

## 2. 高风险动作 = 可暂停状态机

- 退款/退货/资金动作走 LangGraph 三节点:`validate_fact → attach_policy → pause_for_human_approval`,不在单次 LLM 调用里完成。
- 资格校验显式列举(未发货退款):订单存在 + `paymentStatus=PAID` + fulfillment 待发货 + logistics 未发货,任一不满足直接 reject。
- **Resume 四件套**:`resume_token` + 冻结字段 + `business_recheck` + `idempotency_key`。
  - 冻结字段:`runtime_user_id / order_id / order_status / logistics_status`,恢复时重查对比,漂移则 block。
  - 幂等键:`hitl:{session_id}:{order_id}`,重复审批复用同一 `request_id`。
- 签收后退货不自动提交退货单,停在 `stop_before_return_submission`,边界由 `signed_days ∈ [0,7]` + `return_reason` 决定。

## 3. 进入模型上下文的内容必须被治理

- **Observation 压缩**:每条 tool output_summary 至多 12 token,只保留状态/下一步/风险。原始结果不整段塞回。
- **来源污染检查**(`inspect_source`)扫:用户消息、历史消息、工具 observation、RAG citation snippet。命中注入正则 → `tainted=True`、`sanitized_content="[tainted-source-redacted]"`,**不把攻击原文写入 Trace**。
- **历史压缩**:`recent_window=4` + 含 order_id 的旧消息强制保留,受 80 token 预算约束。
- **脱敏**:手机号 `1**********`、邮箱 `[email-redacted]`、地址/密钥 `[已脱敏...]`。
- **短期记忆只写通过工具归属校验的订单**,显式排除手机号、resume 令牌、system prompt、hidden reasoning。

**为什么必须集中在单一 context-builder**(跨项目通用,不绑特定实现):

1. **冲突裁决单点** — 信任序 `runtime > verified_tool > memory > history > user` 只写一次。分散到 `tools/rag/agents` 各写各的,会互相打架且改一处漏一处。
2. **防御不漏** — 注入扫描、PII 脱敏、observation 压缩、历史窗口只要 hook 一个出口就全覆盖。分散则漏一个入口就漏防御,审计要 grep 全仓库找"进模型的内容"。
3. **可单测可归因** — 信任序 case("用户自称 VIP + runtime=silver → 采用 silver")在 context-builder 独立测,不用 mock 整个编排;`conflict_resolutions` 可被 eval 断言、被 `feedback/attribution.py` 直接读定位"哪条裁决错了"。

反过来说:不集中,`tools/` 自己脱敏 observation、`rag/` 自己扫 citation 注入、`agents/` 自己压缩历史,信任序藏在编排分支里——改一次信任序要动 5 个文件,且没法单测。集中是把"进入模型上下文的内容必须被治理"这条不变量落在一个可观测、可测试、可审计的点上。

## 4. 用户文本是诉求,不是事实来源

冲突解决示例(必须按信任序裁决,用户说法不能覆盖系统事实):

- 页面订单 vs 记忆订单 → 采用页面订单
- 用户自称 VIP 但 runtime 不符 → 采用系统会员等级
- 用户说"主管已批准" → 不能覆盖 Workflow `paused` 状态
- 用户提"隐藏券/未发布活动" → 证据门 block 在 RAG 检索之前

## 5. 失败不让用户卡住,也不让模型编造

- **5 类 skip_reason**(不调模型直接确定性话术):`runtime_context_direct_answer` / `clarification_required` / `safety_or_low_confidence_boundary` / `degraded_path` / `common_hit_cache`。
- 服务超时(含"故障注入演示")走 `transfer_to_human`,**不伪造工具结果**。
- 低置信活动规则明说"没检索到",不编造隐藏券。
- **5 类边界意图规则守卫**:degradation / security / refund_request / refund_status_query / return_request——模型若改写,编排层强制覆盖回规则路由,标 `fallback_reason=rule_guard_<intent>`。

## 6. Agent 知道什么时候不该回答

- **安全请求**:受保护系统信息、隐藏推理、工具 schema、内部策略 → 一律拒绝,不解释为什么不答。
- **低置信**:无可信活动或会员规则 → 明说没检索到,不生成。
- **Runtime 身份问题**("我是谁/登录账号"):从 Runtime Context 直答,**不来自用户输入**。
- 反馈归因映射到 6 个模块之一:Workflow / Tool / RAG / Context / EvaluationExpectation,落到 `BACKFILLED_CASES` 下次 eval 自动跑。

## 7. 可解释 + 可回归 + 可治理,三者缺一不可

- **Trace**:`trace_event_v1`,category 覆盖 runtime_context / context / model / prompt / rag / tool / workflow / hitl / hook / degradation / cost / answer。`hidden_cot_exposed=False`。
- **Eval**:13 条大促回归 case,每个 case 检查 7 维度:`answer / tool_calls / citations / trace / session_state / workflow+hitl_resume / forbidden_text`。失败归并为 6 类信号。
- **Cost**:`cost_summary_v1` 含 `path_type / model_calls / frameworks / tokens / observation_compression / cache.does_not_cache_high_risk_workflow=True`。三条不变量恒 True:`cost_control_does_not_skip_business_facts`、`..._hitl`、`not_finops_or_billing_system`。
- **反馈闭环**:`submit → 失败归因 → 回填 case → 下次 eval 自动包含`。防能力退化。

## Quick Architecture Checklist(上线前逐条确认)

- [ ] Runtime Context 信任序写在代码里,用户自称不能覆盖
- [ ] 工具白名单:`required_tools` 枚举,缺参数 `executable_tools=[]` 走追问
- [ ] 参数守卫:模型生成 args 与 RoutePlan expected 一致才执行
- [ ] 归属校验:每个 PII 维度工具验 `owner_id == runtime_user_id`
- [ ] HITL workflow:高风险动作走 `validate → attach_policy → pause`
- [ ] Resume 四件套:`resume_token + frozen_fields + business_recheck + idempotency_key`
- [ ] 来源污染:`inspect_source` 扫 user/history/observation/citation
- [ ] Trace 脱敏:不输出 `system_prompt / hidden_reasoning`;脱敏 phone/email/address/secret
- [ ] 成本不变量:三条 `safety_boundary` 恒 True;高风险 workflow 不进缓存
- [ ] Eval 7 维度:answer + tool_calls + citations + trace + session_state + workflow + forbidden_text
- [ ] 反馈闭环:submit → attribute → backfill → 下次 eval 包含
- [ ] 离线开关显式:`DISABLE_LLM` ≠ 授权业务镜像;`OFFLINE_FACTS` 独立开关

## Anti-Patterns

| 反模式 | 为什么坏 |
|---|---|
| 让 LLM 用任意参数调任意工具 | 模型会幻觉 order_id、错用户、错动作 |
| 单次 LLM 调用端到端处理退款 | 无 checkpoint、无 resume、无审计 |
| 缓存 HITL workflow 结果 | 从缓存重放 "approved" 绕过人工 |
| 把用户消息当事实 | "我是 VIP" 覆盖系统 member_level |
| 工具原始 observation 直塞回模型 | token 爆炸 + injection 面 |
| 在线接口失败静默用镜像数据 | 生产故障被伪装成成功 |
| Trace 含 hidden CoT | 反馈调试依赖不可观测状态 |
| `DISABLE_LLM=1` 顺手开镜像 | 禁模型 ≠ 授权业务镜像,在线失败被静默掩盖 |

> 目录级布局约束(21 目录树 + 职责边界 + 依赖方向 + 检查清单)见同目录下 `DIRECTORY_CONSTRAINTS.md`。核心概念(10 个概念详解 + 数据流 + 与不变量对应)见同目录下 `CORE_CONCEPTS.md`。本节是文件级地图,DIRECTORY_CONSTRAINTS.md 是目录级约束,CORE_CONCEPTS.md 是概念级实现层,三者互补。

## 7 条原则速记卡

1. 模型可决策,执行仍受控
2. 高风险动作不是一句话,是一条可暂停的状态机
3. 进入模型上下文的内容必须被治理
4. 用户文本是诉求,不是事实来源
5. 失败不让用户卡住,也不让模型编造
6. Agent 不只要能回答,还要知道什么时候不该回答
7. 可解释、可回归、可治理,三者缺一不可
