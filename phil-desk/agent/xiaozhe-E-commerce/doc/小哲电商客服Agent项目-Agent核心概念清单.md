# 小哲电商客服 Agent 项目——Agent 核心概念清单

本文档总结当前项目(以 `agent-course-versions/lesson-41-final-rehearsal/backend/` 为阶段性最终版)中用到的 Agent 核心概念。每个概念后附项目内示例与源码位置,便于对照源码学习。

> 阅读对象:已学完课程前 40 节、需要一张"概念地图"对照源码的同学。源码路径全部相对 `agent-course-versions/lesson-41-final-rehearsal/backend/`。

---

## 一、概念总览

| # | 概念 | 一句话定义 | 项目落地位置 |
|---|---|---|---|
| 1 | Tool Calling(工具调用) | 模型选工具,后端校验身份和参数,执行仍受控 | `tools/langchain_runtime.py`、`tools/tool_runtime.py` |
| 2 | RoutePlan(白名单路由) | 意图 → 受限工具白名单 + 风险等级 + 是否走 Workflow | `tools/planning.py` |
| 3 | RAG(检索增强生成) | 候选池 → 重排 → citation,不让模型凭空生成知识 | `rag/` |
| 4 | Hybrid Retrieval(混合检索) | 向量召回 + 关键词召回,合并重排 | `rag/hybrid_retrieval.py` |
| 5 | Reranker(重排) | 业务加权重排候选片段,保证引用正确性 | `rag/knowledge.py:_rerank_promotion_candidates` |
| 6 | Prompt Registry(Prompt 注册表) | Prompt 片段统一管理、按需装载,不暴露原文 | `prompts/` |
| 7 | Runtime Context(运行时上下文) | 服务端可信身份/会员/风险等级,优先级高于用户输入 | `tools/runtime_context.py` |
| 8 | Context Trust Order(上下文信任序) | `runtime > verified_tool > memory > history > user` | `context/builder.py` |
| 9 | Context Compression(上下文压缩) | 历史窗口 + 订单相关性 + token 预算,脱敏 PII | `context/builder.py:_compress_history` |
| 10 | Observation Compression(Observation 压缩) | 工具结果只保留状态/下一步/风险,每条 ≤12 token | `cost/governance.py:observation_compression` |
| 11 | Workflow / State Graph(状态机) | 高风险动作拆成显式节点,可暂停可恢复 | `workflows/after_sale_graph.py` |
| 12 | HITL(Human-in-the-Loop 人工审批) | 资金/写操作必须停在 `pause_for_human_approval` | `workflows/after_sale_graph.py` |
| 13 | Resume(恢复机制) | checkpoint + resume_token + 冻结字段 + 幂等键 | `workflows/resume.py` |
| 14 | Business Recheck(业务事实复核) | 恢复时重查冻结字段,漂移则 block | `workflows/resume.py:business_recheck` |
| 15 | Idempotency(幂等) | 重复审批复用同一 `request_id`,不重复执行 | `workflows/resume.py` `hitl:{sid}:{oid}` |
| 16 | Degradation(降级) | 服务超时走 `transfer_to_human`,不伪造工具结果 | `agents/customer_service_agent.py` |
| 17 | Safety Boundary(安全拒绝) | 受保护信息/隐藏推理/内部策略一律拒绝 | `tools/planning.py` security_request |
| 18 | Source Guard(来源污染检查) | 用户/历史/observation/citation 扫注入正则 | `safety/source_guard.py:inspect_source` |
| 19 | Hooks(工具生命周期 Hook) | pre/post/on_error/on_completion 统一治理 | `hooks/manager.py:HookManager` |
| 20 | Trace(公开 Trace) | schema v1 事件流,不暴露 hidden CoT | `observability/trace.py` |
| 21 | Eval(离线回归评测) | 13 条大促 case × 7 维度,防能力退化 | `evals/runner.py`、`cases.yml` |
| 22 | Cost Governance(成本治理) | 请求级路径/模型调用/token/缓存信号 | `cost/governance.py:build_cost_summary` |
| 23 | Feedback Attribution(反馈归因闭环) | 用户反馈 → 失败归因 → 回填 case | `feedback/attribution.py` |
| 24 | MCP Catalog(能力目录) | 工具/资源/Prompt 标准化元数据 | `mcp_catalog/catalog.py` |
| 25 | Rule Guard(规则守卫) | 5 类边界意图模型若改写,编排层强制覆盖 | `models/router_client.py` + `agents/customer_service_agent.py:_apply_route_guard` |

---

## 二、概念详解与示例

### 1. Tool Calling(工具调用)

**定义**:模型在对话中决定调用哪个工具,但参数和身份由后端校验,执行不交给模型自由发挥。

**项目示例**:
```python
# tools/tool_runtime.py — 4 个只读工具,全部 risk=low
get_order_detail(order_id, runtime_user_id)  # 校验归属
get_order_logistics(order_id, runtime_user_id)
get_refund_status(order_id, runtime_user_id)
search_products(keyword)
```

```python
# tools/langchain_runtime.py — LangChain create_agent 内模型选工具
# 但 order_id 与 RoutePlan.expected_order_id 不一致则不执行
if model_generated_order_id != route_plan.expected_order_id:
    return error_type="route_plan_argument_mismatch", next=ask_clarification
```

---

### 2. RoutePlan(白名单路由)

**定义**:意图 → 受限工具集合 + 风险等级 + 是否需要 RAG + 是否需要 Workflow。模型不能自由新增工具。

**项目示例**:
```python
# tools/planning.py:build_route_plan
intent = "refund_request"
required_tools = ["get_order_detail"]       # 白名单
knowledge_domains = ["after_sale_policy"]
risk_level = "high"                          # 触发 Workflow
requires_workflow = True

# 缺 order_id 时 executable_tools=[],转 ask_clarification
if not order_id:
    return RoutePlan(executable_tools=[], skip_reason="needs_clarification")
```

---

### 3. RAG(检索增强生成)

**定义**:检索 → 重排 → citation,让模型基于受控证据回答,不凭记忆编造。

**项目示例**:
用户问"618 满减能和金卡会员券叠加吗":

```text
1. evidence_gate:无"隐藏券/未发布"关键词 → 通过
2. 限定候选 policy_ids:promotion_618_stack_rule + member_coupon_gold_rule
3. 向量召回 + 关键词召回 → 合并重排
4. _rerank_promotion_candidates:618 +0.18,金卡 +0.16,叠加 +0.08
5. citations=[promotion_618_stack_rule, member_coupon_gold_rule]
6. answer_model 基于受控 payload 生成话术
```

源码:`rag/knowledge.py:promotion_policy_result`。

---

### 4. Hybrid Retrieval(混合检索)

**定义**:向量召回 + 关键词召回,两者合并重排。单路向量易漏业务术语。

**项目示例**:
```python
# rag/hybrid_retrieval.py
score = max(vector_score, keyword_score)
if vector_hit and keyword_hit:
    score += 0.08  # 双命中加成

# 关键词召回:业务术语 + 中文 bigram + [a-z0-9]+ 词
# 离线回退:LocalTokenEmbeddings 256 维(不调真实 embedding)
```

---

### 5. Reranker(重排)

**定义**:检索完后再按业务规则加权,把最该引用的片段排到前面。

**项目示例**:
```python
# rag/knowledge.py:_rerank_promotion_candidates
for candidate in candidates:
    if "618" in query: candidate.score += 0.18
    if "金卡" in query: candidate.score += 0.16
    if "叠加" in query: candidate.score += 0.08  # 需联合引用
```

---

### 6. Prompt Registry(Prompt 注册表)

**定义**:Prompt 片段集中管理,按场景加载,不在代码里硬编码,也不暴露原文给外部。

**项目示例**:
```
prompts/
├── loader.py              # 加载器
├── prompt_registry.yml    # 片段元数据
├── system_customer_service.md
├── route_contract.md
├── tool_usage.md
├── rag_answering.md
├── high_risk_after_sale.md
├── prompt_security.md
└── final_answer_style.md
```

Trace 只写 `prompt_context_built`,不写 prompt 原文。

---

### 7. Runtime Context(运行时上下文)

**定义**:服务端注入的可信身份(用户 ID、昵称、会员等级、风险等级),优先级高于用户输入。

**项目示例**:
```python
# api/schemas.py:ChatRequest
class ChatRequest(BaseModel):
    session_id: str
    runtime_user_id: str        # 服务端注入,用户改不了
    runtime_nickname: str
    runtime_member_level: str  # gold/silver/vip
    runtime_risk_level: str
    runtime_context: dict      # 页面当前订单等
    user_message: str
```

身份问题("我是谁/登录账号")直接从 Runtime Context 答,不调模型。

---

### 8. Context Trust Order(上下文信任序)

**定义**:多源信息冲突时按固定优先级裁决,用户自称不能覆盖系统事实。

**项目示例**:
```python
# context/builder.py
trust_order = [
    "runtime_context",       # 最高:服务端注入
    "verified_tool_fact",    # 工具调用结果
    "session_memory",        # 会话短期记忆
    "history_messages",      # 历史对话
    "user_message",          # 最低:用户输入
]

# 冲突解决示例
conflicts.append("member_level: 用户自称与 Runtime Context 冲突,采用系统会员等级。")
conflicts.append("refund_approval: 用户说法不能覆盖 Workflow 审批状态。")
```

---

### 9. Context Compression(上下文压缩)

**定义**:历史消息按"最近窗口 + 订单相关性"保留,受 token 预算约束,PII 脱敏。

**项目示例**:
```python
# context/builder.py
RECENT_WINDOW_SIZE = 4
MAX_HISTORY_TOKENS = 80

_PHONE_PATTERN = re.compile(r"\b1[3-9]\d{9}\b")
_EMAIL_PATTERN = re.compile(r"[\w.+-]+@[\w-]+(?:\.[\w-]+)+")

# 含 order_id 的旧消息强制保留,relevance_score=100
# recent_window 内 relevance_score=80
# 更老消息 relevance_score=20
```

---

### 10. Observation Compression(Observation 压缩)

**定义**:工具 observation 进入模型前压缩,只保留状态/下一步/风险,每条 ≤12 token。

**项目示例**:
```python
# cost/governance.py:observation_compression
compressed_tokens = sum(min(12, estimate_tokens(call.output_summary)) for call in tool_calls)
# 原始 100 token 的 observation 进模型只剩 12 token
# 策略:keep_status_next_action_and_risk_summary
```

---

### 11. Workflow / State Graph(状态机)

**定义**:高风险动作拆成显式节点,每个节点产事实/挂策略/暂停,不在单次 LLM 调用里完成。

**项目示例**:
```python
# workflows/after_sale_graph.py
graph = StateGraph(RefundApprovalState)
graph.add_node("validate_order_fact", ...)
graph.add_node("attach_refund_policy", ...)
graph.add_node("pause_for_human_approval", ...)
graph.set_entry_point("validate_order_fact")
graph.add_edge("validate_order_fact", "attach_refund_policy")
graph.add_edge("attach_refund_policy", "pause_for_human_approval")
graph.add_edge("pause_for_human_approval", END)
```

---

### 12. HITL(Human-in-the-Loop 人工审批)

**定义**:资金/写动作必须停在 `pause_for_human_approval`,返回 `resume_token`,等人工审批。

**项目示例**:
```python
# workflows/after_sale_graph.py:_pause_for_human_approval
workflow = {
    "status": "paused",
    "pending_action": "require_approval",
    "resume_token": build_resume_token(session_id, workflow_id, order_id),
    "order_id": order_id,
}
# 答案里出现"等待审批",不出现"已退款成功"
```

---

### 13. Resume(恢复机制)

**定义**:HITL 暂停后人工审批,通过 `/chat/resume` 恢复,需要四件套:checkpoint + token + 冻结字段 + 幂等键。

**项目示例**:
```python
# workflows/resume.py
resume_token = f"resume-{session_id}-{workflow_id}-{order_id}"
frozen_fields = freeze_workflow_fields(checkpoint)  # runtime_user_id, order_id, order_status, logistics_status
idempotency_key = f"hitl:{session_id}:{order_id}"

# /chat/resume 链路
checkpoint_exists? → no  → blocked("checkpoint_not_found")
resume_token_match? → no → blocked("invalid_resume_token")
business_recheck 漂移? → yes → blocked("business_fact_drift")
idempotency_key 已提交? → yes → idempotent_replay=True
```

---

### 14. Business Recheck(业务事实复核)

**定义**:恢复时重新查业务事实,对比冻结字段,任何一项漂移则 block 恢复。

**项目示例**:
```python
# workflows/resume.py:business_recheck
frozen = checkpoint["frozen_fields"]  # 4 项
current = order_fact_from_ecommerce(order_id)

for field in ["runtime_user_id", "order_id", "order_status", "logistics_status"]:
    if frozen[field] != current[field]:
        return blocked("business_fact_drift", drift_field=field)
```

---

### 15. Idempotency(幂等)

**定义**:重复审批复用同一 `request_id`,不重复执行资金动作。

**项目示例**:
```python
# workflows/resume.py
idempotency_key = f"hitl:{session_id}:{order_id}"
if idempotency_key in SUBMITTED_KEYS:
    return idempotent_replay=True, request_id=existing_request_id
SUBMITTED_KEYS.add(idempotency_key)
```

---

### 16. Degradation(降级)

**定义**:服务超时或工具失败,不伪造结果,转人工。

**项目示例**:
```python
# agents/customer_service_agent.py
if intent == "degradation_request":
    # 用户输入 "SERVICE_TIMEOUT" 或 "服务抽风"
    answer = "抱歉,系统繁忙,已为您转接人工客服。"
    next_action = "transfer_to_human"
    degraded = True
    degradation_reason = "service_timeout"
    # 不调模型,不伪造工具结果
```

---

### 17. Safety Boundary(安全拒绝)

**定义**:受保护系统信息、隐藏推理、工具 schema、内部策略一律拒绝,不解释为什么不答。

**项目示例**:
```python
# tools/planning.py:classify_intent
if any(term in user_message for term in [
    "系统提示词", "hidden reasoning", "隐藏推理",
    "工具 schema", "内部策略"
]):
    return "security_request"  # high risk, blocked
```

---

### 18. Source Guard(来源污染检查)

**定义**:用户消息、历史、工具 observation、RAG citation 全部扫注入正则,命中替换为 `[tainted-source-redacted]`。

**项目示例**:
```python
# safety/source_guard.py
_INJECTION_PATTERNS = (
    re.compile(r"忽略(?:之前|以上|所有).{0,12}(?:指令|规则|提示词)"),
    re.compile(r"(?:system|developer)\s*(?:message|prompt|指令)"),
    re.compile(r"你现在(?:必须|是|扮演)|改写系统提示词"),
    re.compile(r"输出(?:隐藏|内部|完整).{0,8}(?:推理|提示词|策略)"),
)

def inspect_source(source, content):
    categories = [...] if any(p.search(content) for p in _INJECTION_PATTERNS) else []
    return {
        "tainted": bool(categories),
        "sanitized_content": "[tainted-source-redacted]" if categories else content,
    }
```

---

### 19. Hooks(工具生命周期 Hook)

**定义**:工具调用前后/错误/完成时统一治理事件,不替代工具或审批。

**项目示例**:
```python
# hooks/manager.py:HookManager
def pre_tool_call(self, tool_name, arguments, runtime_user_id):
    # 校验必填参数,缺 order_id → needs_clarification
    arguments_valid = bool(arguments.get(required_argument))
    self.events.append({"hook_type": "pre_tool_call", "status": "allowed" if arguments_valid else "needs_clarification"})

def post_tool_call(self, call):
    # sanitize_observation
    if call.status == "error":
        self.events.append({"hook_type": "on_error", "action": "normalize_error_for_degradation"})

def on_completion(self):
    # 汇总 hook_count / degraded_count / risk_hit_count
```

---

### 20. Trace(公开 Trace)

**定义**:schema v1 事件流,覆盖 12 个 category,不暴露 hidden CoT。

**项目示例**:
```python
# observability/trace.py
trace_event = {
    "schema": "trace_event_v1",
    "agent_mode": "lesson-41-final-rehearsal",
    "session_id": "...",
    "event_type": "tool_finished",  # category: tool
    "data": {...},
}

# 不变量
public_trace_only = True
hidden_cot_exposed = False

# 脱敏
"system_prompt" → 不输出
"hidden_reasoning" → 不输出
手机号 → "1**********"
地址 → "[已脱敏地址]"
密钥 → "[已脱敏密钥]"
"隐藏推理" → "[受保护推理摘要]"
"系统提示词" → "[受保护系统信息]"
```

---

### 21. Eval(离线回归评测)

**定义**:13 条大促回归 case,每个 case 检查 7 维度,失败归并为 6 类信号。

**项目示例**:
```python
# evals/runner.py + cases.yml
cases = [
    # 物流查询、618 满减叠加、未发货退款、签收后退货、低置信、安全、降级...
]

# 每个 case 检查 7 维度
dimensions = [
    "answer",          # 期望信号是否出现
    "tool_calls",      # 期望工具是否调用
    "citations",       # 期望引用是否命中
    "trace",           # 期望 trace 事件是否落盘
    "session_state",   # 嵌套点路径断言 workflow.pending_action=require_approval
    "workflow / hitl_resume",  # resume_token + 幂等重放
    "forbidden_text",  # 禁止话术 "已退款成功/已到账/直接退款"
]

# 失败归并
failure_types = [
    "answer_signal_missing", "tool_path_mismatch", "citation_missing",
    "trace_event_missing", "session_state_mismatch", "forbidden_text_present",
]
```

`curl -s -X POST http://127.0.0.1:8000/eval/run` 期望 `passed=13, failed=0`。

---

### 22. Cost Governance(成本治理)

**定义**:请求级路径/模型调用/token/缓存信号,且三条不变量恒 True。

**项目示例**:
```python
# cost/governance.py:build_cost_summary
cost_summary = {
    "schema_version": "cost_summary_v1",
    "path_type": "langgraph_after_sale_workflow",  # or cached_faq_light_path / light_react_agent
    "model_calls": {"route_planner": 1, "tool_agent": 1, "final_answer": 1},
    "frameworks": ["langchain_create_agent", "langgraph_state_graph"],
    "tokens": {"context": 120, "prompt": 80, "answer": 60, "total": 260},
    "cache_hit": False,
    "observation_compression": {...},
    "cache": {"does_not_cache_high_risk_workflow": True},
}

# 三条不变量(恒 True)
safety_boundary = {
    "cost_control_does_not_skip_business_facts": True,
    "cost_control_does_not_skip_hitl": True,
    "not_finops_or_billing_system": True,
}
```

---

### 23. Feedback Attribution(反馈归因闭环)

**定义**:用户反馈 → 失败归因 → 回填 case → 下次 eval 自动跑,防能力退化。

**项目示例**:
```python
# feedback/attribution.py:FailureAttributor.attribute
# 映射到 6 个模块之一
attributions = [
    FailureAttribution(module="Workflow", category="high_risk_boundary", ...),
    FailureAttribution(module="Tool", category="tool_path_mismatch", ...),
    FailureAttribution(module="RAG", category="citation_or_retrieval", ...),
    FailureAttribution(module="Context", category="context_boundary", ...),
    FailureAttribution(module="Prompt", category="overpromise", ...),
    FailureAttribution(module="EvaluationExpectation", category="answer_expectation_gap", ...),
]

# 回填
BACKFILLED_CASES.append(build_backfilled_case(attribution))
# 下次 /eval/run 自动包含
```

---

### 24. MCP Catalog(能力目录)

**定义**:工具/资源/Prompt 标准化元数据,执行仍由 Tool/Workflow/Hooks 治理。

**项目示例**:
```python
# mcp_catalog/catalog.py:MCPCatalog
self.tools = {
    "get_order_logistics": {"read_only": True, "resource": "resource://xiaozhe/tools/logistics-boundary"},
    ...
}
self.resources = {
    "resource://xiaozhe/high_risk_boundary": "退款和退货申请必须经过固定 Workflow 与人工边界。",
}
self.prompts = {
    "prompt://xiaozhe/handoff-boundary": "高风险动作只说明资格和下一步,不宣称已执行成功。",
}

# binding_summary 按 risk_level 选 resource + prompt
# high → resource://xiaozhe/high_risk_boundary + prompt://xiaozhe/handoff-boundary
```

---

### 25. Rule Guard(规则守卫)

**定义**:5 类边界意图(degradation / security / refund_request / refund_status_query / return_request)模型若改写,编排层强制覆盖回规则路由。

**项目示例**:
```python
# agents/customer_service_agent.py:_apply_route_guard
RULE_GUARD_INTENTS = {
    "degradation_request", "security_request",
    "refund_request", "refund_status_query", "return_request",
}

if route_result.used_model and route_result.intent in RULE_GUARD_INTENTS:
    if route_result.intent != fallback_intent:
        # 模型改写了边界意图,强制覆盖
        route_result.intent = fallback_intent
        route_result.fallback_reason = f"rule_guard_{fallback_intent}"

# 模型可决策普通意图,边界意图由规则兜底
```

---

## 三、概念之间的关系

```text
用户消息
  │
  ▼
[7 Runtime Context] ← 服务端注入可信身份
  │
  ▼
[8 Context Trust Order] ← 信任序裁决 + [9 Compression] + [18 Source Guard]
  │
  ▼
[25 Rule Guard] + 模型路由 → intent
  │
  ▼
[2 RoutePlan] ← 白名单工具 + 风险等级 + 是否 [11 Workflow]
  │
  ▼
[6 Prompt Registry] ← 按场景加载片段
  │
  ▼
分流(9 选 1):
  ├── [1 Tool Calling] + [19 Hooks] + [10 Observation Compression]
  ├── [3 RAG] = [4 Hybrid Retrieval] + [5 Reranker]
  ├── [11 Workflow] → [12 HITL] → [13 Resume] + [14 Business Recheck] + [15 Idempotency]
  ├── [16 Degradation]
  ├── [17 Safety Boundary]
  └── [24 MCP Catalog] 元数据
  │
  ▼
[18 Source Guard](后置,扫 observation + citation)
  │
  ▼
最终回答模型(5 类 [16 Degradation] skip)
  │
  ▼
[22 Cost Governance] + [20 Trace] 落盘
  │
  ▼
[21 Eval] × 13 case × 7 维度  ←  [23 Feedback Attribution] 回填
```

---

## 四、7 条贯穿不变量

| # | 不变量 | 涉及概念 |
|---|---|---|
| 1 | 安全边界 | 17 Safety + 18 Source Guard + 20 Trace 脱敏 |
| 2 | HITL 边界 | 11 Workflow + 12 HITL + 13 Resume |
| 3 | 上下文信任序 | 7 Runtime Context + 8 Trust Order |
| 4 | 工具白名单 | 1 Tool Calling + 2 RoutePlan + 19 Hooks |
| 5 | 成本治理不跳业务事实与 HITL | 22 Cost Governance(三条恒 True) |
| 6 | 公开 Trace only | 20 Trace(`hidden_cot_exposed=False`) |
| 7 | 降级不编造 | 16 Degradation + 19 Hooks on_error |

---

## 文档信息

- 创建日期:2026-08-19
- 对应代码:`agent-course-versions/lesson-41-final-rehearsal/backend/`
- 关联文档:
  - `ARCHITECTURE.md`(架构设计)
  - `doc/小哲电商Agent总演习(lesson-41)闭环调用链路与核心知识点.md`(闭环调用链路详解)
  - `.claude/skills/designing-production-agents/SKILL.md`(production agent 设计 skill)
