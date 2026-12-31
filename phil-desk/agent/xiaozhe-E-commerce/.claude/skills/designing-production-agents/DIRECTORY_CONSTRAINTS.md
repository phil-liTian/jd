# 目录约束(Directory Constraints)

本文件是 `designing-production-agents` skill 的目录布局硬约束。新建生产级 Agent 项目时,目录划分必须对齐本文件;审查已有 Agent 时,目录越界即标记为风险。

> 与 SKILL.md 的分工:SKILL.md 讲"7 条不变量 + 9 阶段闭环"(功能层),本文件讲"目录怎么摆 + 谁能调谁"(结构层)。两者互补。

---

## 一、目录树(21 个目录 / 3 个根文件)

```text
backend/
├── main.py                          # FastAPI 入口,只做 app 装配
├── cases.yml                        # eval 回归 case 数据
├── agent_capabilities.json          # 能力声明(对外)
│
├── api/                             # HTTP 层:路由 + schema
│   ├── routes.py
│   └── schemas.py
├── agents/                          # 编排层:9 阶段 /chat 闭环
│   └── customer_service_agent.py
├── config/                          # 配置项 + 开关
│   └── settings.py
├── context/                         # 上下文治理:信任序 + 压缩 + 脱敏
│   └── builder.py
├── cost/                            # 成本治理:cost_summary_v1 + 3 条不变量
│   └── governance.py
├── evals/                           # 离线回归:13 case × 7 维度
│   └── runner.py
├── feedback/                        # 反馈归因:失败 → 模块 → 回填 case
│   └── attribution.py
├── hooks/                           # 工具生命周期:pre/post/on_error/on_completion
│   └── manager.py
├── integrations/                    # 外部服务客户端:电商/物流/支付
│   └── ecommerce_client.py
├── knowledge/                       # RAG 知识源(md 文件)
├── mcp_catalog/                     # 能力目录:工具/资源/Prompt 元数据
│   └── catalog.py
├── models/                          # LLM 客户端:router + answer
│   ├── router_client.py
│   └── answer_client.py
├── observability/                   # Trace:schema v1 + 脱敏
│   └── trace.py
├── prompts/                         # Prompt 注册表:loader + 片段
│   ├── loader.py
│   ├── prompt_registry.yml
│   └── *.md
├── rag/                             # 检索增强:hybrid + rerank + citation
│   ├── hybrid_retrieval.py
│   ├── knowledge.py
│   └── documents.py
├── safety/                          # 安全边界:注入正则 + sanitized content
│   └── source_guard.py
├── state/                           # 会话状态:短期记忆
│   └── session_state.py
├── tools/                           # 工具层:只读工具 + 参数守卫 + 归属校验
│   ├── langchain_runtime.py
│   ├── planning.py
│   ├── runtime_context.py
│   └── tool_runtime.py
└── workflows/                       # 高风险动作状态机:HITL + resume + 幂等
    ├── after_sale_graph.py
    └── resume.py
```

---

## 二、每个目录的职责(必须放 / 禁止放)

| 目录 | 必须放 | 禁止放 | 越界信号 |
|---|---|---|---|
| `api/` | HTTP 路由、请求/响应 schema、鉴权 | 业务逻辑、工具调用、模型调用 | routes.py 里出现 LLM 调用或工具执行 |
| `agents/` | 多阶段编排、skip_reason 分流、rule_guard | 工具实现、RAG 检索细节、Prompt 原文 | customer_service_agent.py 里硬编码 Prompt 字符串 |
| `config/` | 配置项、开关、环境变量 | 业务逻辑、模型调用 | settings.py 里出现 if-else 业务分支 |
| `context/` | 信任序裁决、历史压缩、PII 脱敏 | 工具调用、模型调用、业务校验 | builder.py 里调 ecommerce_client |
| `cost/` | cost_summary_v1、observation 压缩、3 条不变量 | 业务校验、HITL 决策 | governance.py 里决定是否走 Workflow |
| `evals/` | 回归 case、7 维度检查、失败归并 | 生产代码、运行时逻辑 | runner.py 被 agents/ import |
| `feedback/` | 失败归因、case 回填 | 在线推理、Trace 落盘 | attribution.py 里调模型 |
| `hooks/` | pre/post/on_error/on_completion 事件 | 替代工具、替代审批、业务决策 | manager.py 里直接执行退款 |
| `integrations/` | 外部 API 客户端、超时/重试 | 业务校验、模型调用 | ecommerce_client.py 里做归属校验 |
| `knowledge/` | RAG 知识源 md 文件 | 代码、Prompt | knowledge/ 下出现 .py 文件 |
| `mcp_catalog/` | 工具/资源/Prompt 元数据 | 工具执行、Prompt 原文 | catalog.py 里加载 prompt md 内容 |
| `models/` | LLM 客户端、路由/回答模型调用 | 业务校验、工具执行、HITL | router_client.py 里做 order_id 归属校验 |
| `observability/` | Trace schema、脱敏、事件流 | 业务逻辑、模型调用 | trace.py 里决定 next_action |
| `prompts/` | Prompt 片段、loader、registry | 业务逻辑、工具调用 | prompt md 里出现 Python 代码 |
| `rag/` | 检索、重排、citation 生成 | 模型生成、HITL | knowledge.py 里调 answer_client |
| `safety/` | 注入正则、sanitized content | 模型调用、业务校验 | source_guard.py 里调 LLM 判断 |
| `state/` | 会话状态、短期记忆读写 | 模型调用、工具执行 | session_state.py 里调 tools |
| `tools/` | 只读工具、参数守卫、归属校验 | 资金动作、写操作(走 workflows) | tool_runtime.py 里出现退款执行 |
| `workflows/` | 状态机节点、HITL pause、resume、幂等 | 模型自由决策、单次 LLM 完成退款 | after_sale_graph.py 里一节点调 3 次 LLM |

---

## 三、依赖方向(单向,禁止反向)

```text
api/  ──►  agents/  ──►  { context, models, tools, workflows, rag, safety, hooks, cost, observability, state, mcp_catalog, feedback }
                                              │
                                              ▼
                                         integrations/   (最底层,被 tools/workflows 调用)
```

**依赖规则**:

- `api/` 只调 `agents/`,不直接调 `tools/` 或 `models/`。
- `agents/` 是唯一编排者,可调 `context / models / tools / workflows / rag / safety / hooks / cost / observability / state`。
- `tools/` 调 `integrations/`(查电商数据),不调 `agents/` 或 `models/`。
- `workflows/` 调 `integrations/`(查订单事实做 business_recheck),不调 `models/`。
- `context/` 只读 `state/`,不调任何执行层。
- `safety/` 纯函数,不调任何外部依赖。
- `observability/` 只写不读,不被业务依赖。
- `evals/` 独立于生产代码,通过 `api/` 黑盒调用,不 import `agents/` 内部。

**禁止反向依赖**(出现即重构):

| 反向依赖 | 为什么坏 | 正确做法 |
|---|---|---|
| `tools/` → `agents/` | 工具反向控制编排,循环依赖 | 工具结果回 agents,由 agents 决定下一步 |
| `safety/` → `models/` | 守卫依赖被守卫对象,失去独立性 | safety 纯正则/规则,不调 LLM |
| `models/` 做业务校验 | 模型层混入业务逻辑,无法单测 | 业务校验放 `tools/` 或 `workflows/` |
| `workflows/` → `models/answer_client` | 状态机节点直接调回答模型,绕过编排 | 回答模型由 `agents/` 在 workflow 结束后调 |
| `context/` → `tools/` | 上下文组装触发工具执行,职责混乱 | context 只组装,执行由 agents 触发 |
| `observability/` 含业务逻辑 | Trace 层决定业务走向,观测污染执行 | observability 只记录,不决策 |
| `hooks/` 替代审批 | Hook 越权执行资金动作 | Hook 只发事件,审批走 `workflows/` |

---

## 四、上线前目录检查清单

与 SKILL.md 的 `Quick Architecture Checklist`(功能层)互补,本清单聚焦目录层面:

- [ ] 每个 PII 维度工具在 `tools/` 下,不在 `agents/` 或 `api/` 内联
- [ ] 资金/写动作在 `workflows/` 下,`tools/` 全部 `risk=low` 且只读
- [ ] Prompt 原文在 `prompts/*.md`,代码里不硬编码 Prompt 字符串
- [ ] 业务校验在 `tools/` 或 `workflows/`,`models/` 只调模型不做校验
- [ ] Trace 落盘在 `observability/`,不含 `system_prompt / hidden_reasoning`
- [ ] 注入正则在 `safety/source_guard.py`,不在 `agents/` 内联
- [ ] 外部 API 调用在 `integrations/`,`tools/` 通过它访问电商/物流
- [ ] RAG 知识源 md 在 `knowledge/`,检索代码在 `rag/`,两者分离
- [ ] `evals/` 通过 `api/` 黑盒调用,不 import `agents/` 内部函数
- [ ] `feedback/` 只做归因和回填,不参与在线推理

---

## 五、与 7 条不变量的对应

| 不变量 | 目录约束落点 |
|---|---|
| 1 安全边界 | `safety/` 独立 + `observability/` 脱敏 + `prompts/` 不暴露原文 |
| 2 HITL 边界 | `workflows/` 独立于 `tools/`,资金动作不进 `tools/` |
| 3 上下文信任序 | `context/` 不调执行层,只组装 |
| 4 工具白名单 | `tools/` 全只读 + `tools/planning.py` 管 RoutePlan |
| 5 成本不跳业务 | `cost/` 不做业务决策,只观测 |
| 6 公开 Trace only | `observability/` 不含 hidden CoT |
| 7 降级不编造 | `agents/` 编排降级,`tools/` 不伪造结果 |

---

## 文档信息

- 创建日期:2026-08-21
- 参考实现:`agent-course-versions/lesson-41-final-rehearsal/backend/`
- 关联 skill:`.claude/skills/designing-production-agents/SKILL.md`
