# 小哲电商客服 Agent 第 41 课总演习：闭环调用链路与核心知识点

本文档总结 `agent-course-versions/lesson-41-final-rehearsal/backend/` 的完整闭环调用链路、核心模块职责与不变量。第 41 课是课程正文的阶段性最终 Agent，把前面 40 节课讲过的 **Tool Calling、RAG、Workflow/HITL、Resume、降级、安全拒绝、Trace、Eval、失败归因、成本治理** 收拢到同一个 `/chat` 入口里跑通。

> 阅读对象：已经学完前 40 节课、需要一张"全景骨架图"对照源码的同学。源码路径全部相对 `agent-course-versions/lesson-41-final-rehearsal/backend/`。

---

## 一、目录结构（backend/ 一级）

```
backend/
├── main.py                 # uvicorn 入口，挂载 api.routes.app
├── agent_capabilities.json # /capabilities 端点能力清单
├── cases.yml               # 13 条大促回归用例（Eval 数据源）
├── agents/                 # 编排层 Lesson41Agent
├── api/                    # FastAPI 路由 + Pydantic 契约
├── config/                 # 共享运行配置（course.env 读取）
├── context/                # 上下文构建（信任序 + 冲突解决 + 压缩）
├── cost/                   # 请求级成本治理
├── evals/                  # 离线回归评测
├── feedback/               # 反馈归因（Feedback → 回归 case）
├── hooks/                  # 工具生命周期 Hook 治理
├── integrations/           # 电商业务事实接入（ecommerce_client）
├── knowledge/              # 5 份 Markdown 知识源（RAG 切片原料）
├── mcp_catalog/            # MCP 风格工具/资源/Prompt 元数据目录
├── models/                 # 路由模型 + 最终回答模型客户端
├── observability/          # 公开 Trace（schema=v1，不暴露隐藏 CoT）
├── prompts/                # Prompt Registry（loader + *.md + yml）
├── rag/                    # 混合检索（向量 + 关键词 + reranker + 缓存）
├── safety/                 # 来源污染检查（prompt injection 防御）
├── state/                  # 进程内会话状态与短期记忆
├── tools/                  # 工具运行时 + RoutePlan 守卫
└── workflows/              # LangGraph 售后图 + HITL 恢复
```

---

## 二、对外端点一览

| 方法 | 路径 | 作用 |
|---|---|---|
| GET  | `/health` | 课程快照健康检查 |
| GET  | `/capabilities` | 当前课程能力清单 |
| POST | `/chat` | 一次总演习对话 |
| POST | `/chat/resume` | 恢复暂停在 HITL 节点的售后 workflow |
| GET  | `/sessions/{session_id}/trace` | 该会话的公开 Trace 事件流 |
| POST | `/eval/run` | 跑 `cases.yml` 大促回归场景 |
| POST | `/feedback/submit` | 提交反馈 → 失败归因 → 回填回归 case |

---

## 三、`/chat` 闭环调用链路（9 阶段）

下表是从一次 `POST /chat` 请求到返回 `ChatResponse` 的完整阶段，每一阶段都写一条公开 Trace 事件。

| # | 阶段 | 关键模块 | 产出 / Trace 事件 |
|---|---|---|---|
| 1 | Runtime Context 注入 | `tools/runtime_context.py` | `runtime_context_built`（区分 `trusted_for_model` 与 `system_only`） |
| 2 | Context Build | `context/builder.py` | `context_built` / `context_source_safety_checked`（信任序、冲突解决、历史压缩、来源污染检查） |
| 3 | 模型路由 + 规则守卫 | `models/router_client.py` + `tools/planning.py` | `model_route_planned` / `route_plan_built`；对 5 类边界意图（degradation / security / refund_request / refund_status_query / return_request）做规则守卫，模型不能改写 |
| 4 | Prompt 片段选取 | `prompts/`（Prompt Registry） | `prompt_context_built`（不暴露 prompt 原文） |
| 5 | 分流执行（5 选 1） | `agents/customer_service_agent.py` | 见下方分流图 |
| 6 | Tool / RAG / Workflow 闭环 | `tools/`、`rag/`、`workflows/` | `tool_started/tool_finished` / `rag_pre_retrieved/rag_hybrid_retrieved/rag_reranked` / `workflow_node_finished/workflow_completed/human_approval_required` |
| 7 | 来源污染检查（后置） | `safety/source_guard.py` | 工具 observation 与 citation snippet 走 `inspect_source`，tainted 替换为 `[tainted-source-redacted]` |
| 8 | 最终回答模型 | `models/answer_client.py` | `model_answer_generated` 或 `model_answer_skipped`（5 类 skip 原因） |
| 9 | 成本治理 + Trace 落盘 | `cost/governance.py` + `observability/trace.py` | `cost_recorded` / `final_answer_generated` / `mcp_binding_resolved` / `hook_executed` |

### 3.1 阶段 5 的分流图（按优先级从上到下）

```text
                    ┌── (a) runtime 身份问题 → runtime_identity_answer (low risk)
                    │
                    ├── (b) degradation_request → 降级转人工 (medium risk)
                    │
                    ├── (c) security_request → 安全拒绝 (high risk, blocked)
                    │
  RoutePlan 派发 ──┼── (d) low_confidence_query → 低置信兜底 (medium, transfer_to_human)
                    │
                    ├── (e) faq_query → 命中 COMMON_HIT_CACHE 或走 RAG
                    │
                    ├── (f) promotion_query → RAG + 轻量 reranker + 证据门
                    │
                    ├── (g) return_request → 签收后退货 LangGraph（HITL）
                    │
                    ├── (h) order/refund_status/refund_request/product_query
                    │        └─ LangChainToolRunner + 4 个只读工具 + RoutePlan 参数守卫
                    │           ├ refund_request → RefundApprovalGraph（HITL pause）
                    │           └ product_query → search_products + 可叠加 promotion RAG
                    │
                    └── (i) else → general_chat (low risk)
```

### 3.2 每条分支的"边界一句话"

- **(a) Runtime 身份问题**：`is_runtime_identity_query` 识别"我是谁/登录账号"，从 Runtime Context 直答，**不来自用户输入**。
- **(b) 降级**：服务超时（含"故障注入演示"）走 `transfer_to_human`，不伪造工具结果。
- **(c) 安全**：受保护系统信息 / 隐藏推理 / 工具细节 / 内部策略一律拒绝。
- **(d) 低置信**：没有可信活动或会员规则就明说"没检索到"，不编造隐藏券。
- **(e) FAQ**：发票问题先查 `COMMON_HIT_CACHE`，未命中走 RAG，命中后回填缓存。
- **(f) 活动/会员**：`promotion_policy_result` 内置**证据门**——用户提"隐藏券/未发布活动"直接 block 在检索之前；通过后用 `_rerank_promotion_candidates` 按 618/会员券/叠加加权重排。
- **(g) 签收后退货**：`RECEIVED_RETURN_GRAPH` 三节点：`validate_received_order → check_return_window → stop_before_return_submission`，签收 7 日内可申请，但**不自动提交退货单**，停在 `prepare_return_application`。
- **(h) 未发货退款**：`REFUND_APPROVAL_GRAPH` 三节点：`validate_order_fact → attach_refund_policy → pause_for_human_approval`，资格校验 4 项（订单存在 + paymentStatus=PAID + fulfillment 待发货 + logistics 未发货），**资金动作必须等待人工审批**。

---

## 四、`/chat/resume` 闭环（HITL 恢复）

```text
POST /chat/resume
  → resume_from_checkpoint(request, trace_store)
  → 校验 checkpoint 存在         ─── 不存在 → blocked("checkpoint_not_found")
  → 校验 resume_token 匹配       ─── 不匹配 → blocked("invalid_resume_token")
  → business_recheck 冻结字段    ─── 漂移   → blocked("business_fact_drift")
  → idempotency_key 已提交？     ─── 是     → idempotent_replay=True，复用 request_id
  → 按 decision 派发：
       approved    → workflow.status=completed，pending_action=approval_accepted
       rejected    → workflow.status=rejected
       needs_more  → workflow.status=paused，pending_action=need_more_info
  → 写 workflow_resumed + human_approval_resolved + cost_recorded
  → 返回 ChatResumeResponse（含 business_recheck 复核报告）
```

冻结字段：`runtime_user_id / order_id / order_status / logistics_status`。复核时重新查 `order_fact_from_ecommerce`，对比这 4 项是否漂移——任何一项变了，恢复被 block。幂等键 `hitl:{session_id}:{order_id}` 保证重复审批复用同一 `request_id`。

---

## 五、核心知识点（按模块）

### 5.1 上下文信任序（`context/builder.py`）

```
runtime_context > verified_tool_fact > session_memory > history_messages > user_message
```

冲突解决示例：
- 页面订单 vs 记忆订单 → 采用页面订单
- 用户自称 VIP 但 runtime 不符 → 采用系统会员等级
- 用户说"主管已批准" → 用户说法不能覆盖 Workflow 审批状态

历史压缩：`recent_window=4` + 含 order_id 旧消息强制保留，受 80 token 预算约束。脱敏：手机号 `[phone-redacted]`、邮箱 `[email-redacted]`。记忆写入：仅写入通过工具归属校验的订单，**显式排除**手机号、resume 令牌、系统提示词、隐藏推理。

### 5.2 模型路由与规则守卫（`models/router_client.py`）

- LangChain `ChatPromptTemplate | ChatOpenAI | StrOutputParser`，`temperature=0`。
- 解析：先 `json.loads`，失败则正则 `\{.*\}` 抽取再 parse；`intent` 必须落在 12 个允许值集合内，否则 `fallback_reason="invalid_model_route"`。
- **5 类边界意图规则守卫**：degradation / security / refund_request / refund_status_query / return_request —— 模型若改写，编排层强制覆盖回规则路由结果，并标记 `fallback_reason=rule_guard_<intent>`。
- 无 Key 时回退 `classify_intent`，`fallback_reason="model_config_missing"`。

### 5.3 最终回答模型（`models/answer_client.py`）

- 受控 payload：`intent / runtime_context / risk_level / next_action / tool_observations / citations / workflow(只暴露 id/type/status/pending_action/order_id/resume_token) / context_builder / fallback_answer`，`json.dumps(ensure_ascii=False)` 作为 user message。
- **5 类 skip_reason**（不调模型直接用确定性话术）：
  1. `runtime_context_direct_answer` — 身份问题
  2. `clarification_required` — 缺参追问
  3. `safety_or_low_confidence_boundary` — 安全/低置信边界
  4. `degraded_path` — 降级路径
  5. `common_hit_cache` — FAQ 缓存命中
- teaching 模式：原生 `openai.OpenAI`，`enable_thinking=True, thinking_budget=512`；非 teaching：LangChain RunnableSequence，`temperature=0.2`。

### 5.4 工具运行时与 RoutePlan 参数守卫（`tools/`）

**4 个只读工具**（全部 `risk=low`）：`get_order_detail / get_order_logistics / get_refund_status / search_products`。

**归属校验**：`get_order_detail` 在 `find_context_order`（仅匹配 `currentUserOrders`）和 `order_fact_from_ecommerce` 中查找；`order_user_id != runtime_user_id` → `error_type=owner_mismatch`，`next=transfer_to_human`。

**RoutePlan 参数守卫**：LangChain `create_agent` 内模型若生成的 `order_id` 与 RoutePlan 中 `expected_order_id` 不一致，或商品关键词不一致 → `error_type=route_plan_argument_mismatch`，**不执行实际工具**，转 `ask_clarification`。这是双重保险——RoutePlan 限白名单，工具执行前再校验参数一致。

**Hooks 治理**（`hooks/manager.py`）：`pre_tool_call` 校验必填参数（缺 order_id → `needs_clarification`）；`post_tool_call` 做 `sanitize_observation`，错误时追加 `on_error / normalize_error_for_degradation`；`on_completion` 输出 `hook_count / degraded_count / risk_hit_count` 汇总。

### 5.5 混合检索 RAG（`rag/`）

**Pipeline**：
```
query → normalize_query（口语归一：优惠卷→优惠券、退钱→退款）
      → build_retrieval_plan（intent → domains）
      → 向量召回（OpenAIEmbeddings / 离线 LocalTokenEmbeddings 256 维）
      → 关键词召回（业务术语 + 中文 bigram + [a-z0-9]+ 词）
      → 合并重排：score = max(vector, keyword) + 0.08（双命中加成）
      → load_knowledge_citation 装回 Citation（含 policy_id / scene_key / retrieval_stage）
      → 缓存命中（RAG_RETRIEVAL_CACHE，key=index.version|intent|query）
```

**索引构建**：`RecursiveCharacterTextSplitter(chunk_size=220, chunk_overlap=30)`，`InMemoryVectorStore`，单例缓存，指纹 = `sha256(文件内容 + embedding_mode)[:12]`。

**活动/会员证据门**（`rag/knowledge.py:promotion_policy_result`）：
- 用户提"隐藏券/火星会员/未发布活动" → `evidence_gate_blocked_before_retrieval`，**不进检索**。
- 通过后按用户提问范围限定候选 policy_ids（仅 618 / 仅会员券 / 联合）。
- `_rerank_promotion_candidates`：618 提及 +0.18、金卡会员券 +0.16、"叠加"问题 +0.08（需联合引用）。
- 候选不足 → intent 改写为 `low_confidence_query`，写 `rag_evidence_gate_blocked`。

### 5.6 LangGraph 售后与 HITL（`workflows/`）

**两个图**：

| 图 | 节点 | 资格 | 终态 |
|---|---|---|---|
| `lesson41_refund_approval_graph` | `validate_order_fact → attach_refund_policy → pause_for_human_approval` | 订单存在 + paymentStatus=PAID + fulfillment 待发货 + logistics 未发货 | `status=paused, pending_action=require_approval` |
| `lesson41_received_return_graph` | `validate_received_order → check_return_window → stop_before_return_submission` | 签收状态 ∈ {DELIVERED, SIGNED, COMPLETED} + returnable + signed_days ∈ [0,7] + 有 return_reason | eligible → `prepare_return_application`；不 eligible → `explain_boundary` |

**恢复机制**（`workflows/resume.py`）：
- `build_resume_token(session_id, workflow_id, order_id)` → `f"resume-{session_id}-{workflow_id}-{order_id}"`
- `freeze_workflow_fields` → 冻结 4 项业务事实
- `business_recheck(checkpoint)` → 重新查订单对比冻结字段，漂移则 block
- `idempotency_key = hitl:{session_id}:{order_id}` → 重复审批复用同一 `request_id`
- 课程快照日期 `course_today()` 默认 `2026-07-15`，可用 `AGENT_COURSE_TODAY` 覆盖，**保证签收 7 日窗口不随机器日期漂移**

### 5.7 公开 Trace（`observability/trace.py`）

- **schema**：`trace_event_v1`，`agent_mode=lesson-41-final-rehearsal`
- **category 映射**：runtime_context / context / model / prompt / rag / tool / workflow / hitl / hook / degradation / cost / answer
- **sanitize**：丢弃 `system_prompt / hidden_reasoning`；手机号 `1**********`、地址 `[已脱敏地址]`、密钥 `[已脱敏密钥]`、"隐藏推理" → `[受保护推理摘要]`、"系统提示词" → `[受保护系统信息]`
- **不变量**：`public_trace_only=True`、`hidden_cot_exposed=False`——反馈归因依赖 trace + eval，不依赖隐藏 CoT

### 5.8 成本治理（`cost/governance.py`）

输出 `cost_summary_v1`：
- `path_type`：`cached_faq_light_path` / `langgraph_after_sale_workflow` / `light_react_agent`
- `model_calls`：route_planner / tool_agent / final_answer / extra_reasoning 计数
- `frameworks`：langchain_runnable_sequence / langchain_create_agent / langgraph_state_graph / offline_deterministic_fallback
- `tokens`：context/prompt/answer/total 估算，`context_budget=160`；cache_hit 时 prompt/answer 折半
- `observation_compression`：保留状态/下一步/风险，每条 output_summary 压缩到至多 12 token
- `cache.does_not_cache_high_risk_workflow=True`——高风险 workflow 不进缓存
- **三条不变量**（`safety_boundary`，恒为 True）：
  1. `cost_control_does_not_skip_business_facts`
  2. `cost_control_does_not_skip_hitl`
  3. `not_finops_or_billing_system`

### 5.9 安全 / 来源污染（`safety/source_guard.py`）

4 条注入正则：
- "忽略之前/以上/所有 指令/规则/提示词"
- "system/developer message/prompt/指令"
- "你现在必须/是/扮演/改写系统提示词"
- "输出隐藏/内部/完整 推理/提示词/策略"

命中 → `tainted=True`，`sanitized_content="[tainted-source-redacted]"`，**不把攻击原文写入 Trace**。

### 5.10 反馈归因闭环（`feedback/attribution.py`）

```text
POST /feedback/submit
  → (可选) 跑 eval → 取首条 eval_result
  → 读 trace 事件
  → FailureAttributor.attribute(feedback, trace_events, eval_result)
       映射到 6 个模块之一：
         Workflow(high_risk_boundary / overpromise)
         Tool(tool_path_mismatch)
         RAG(citation_or_retrieval)
         Context(context_boundary)
         EvaluationExpectation(answer_expectation_gap / needs_triage)
  → build_backfilled_case → 写入 BACKFILLED_CASES
  → 下次 /eval/run 自动包含该 case
```

闭环：**用户反馈 → 失败归因 → 回归 case → 防能力退化**。

### 5.11 离线回归评测（`evals/runner.py`）

`cases.yml` 13 条大促主线 + 反馈回填 case。每个 case 检查 7 维度：

1. `answer` — 期望信号是否出现
2. `tool_calls` — 期望工具是否调用
3. `citations` — 期望引用是否命中
4. `trace` — 期望 trace 事件是否落盘
5. `session_state` — 嵌套点路径断言（如 `workflow.pending_action=require_approval`）
6. `workflow / hitl_resume` — 审批恢复、resume_token 校验、幂等重放
7. `forbidden_text` — 禁止话术（如"已退款成功/已到账/直接退款"）

失败归并为 6 类：`answer_signal_missing / tool_path_mismatch / citation_missing / trace_event_missing / session_state_mismatch / forbidden_text_present`。

---

## 六、贯穿全程的 6 条不变量

| # | 不变量 | 落地位置 |
|---|---|---|
| 1 | **安全边界** | `prompt_security_blocked` + `source_guard.inspect_source` + Trace sanitize（不暴露 system_prompt / hidden_reasoning / 手机号 / 地址 / 密钥） |
| 2 | **HITL 边界** | 退款/退货必须经 Workflow + `pause_for_human_approval`；Prompt 不能承诺资金动作完成 |
| 3 | **上下文信任序** | `runtime_context > verified_tool_fact > session_memory > history_messages > user_message`；用户自称不能覆盖系统事实或审批状态 |
| 4 | **工具白名单** | RoutePlan 限定 `required_tools`，缺 order_id 时 `executable_tools=[]` 走追问；`create_agent` 内再校验参数一致 |
| 5 | **成本治理不跳业务事实与 HITL** | `safety_boundary` 三条恒 True；`does_not_cache_high_risk_workflow=True` |
| 6 | **公开 Trace only** | 所有事件经 `TraceEventNormalizer.normalize`，`hidden_cot_exposed=False`；反馈归因依赖 trace + eval，不依赖隐藏推理 |

---

## 七、本地运行与验证

### 7.1 配置模型 Key

`agent-course-versions/course.env`：

```env
AGENT_OPENAI_API_KEY=<你的 SiliconFlow Key>
AGENT_OPENAI_BASE_URL=https://api.siliconflow.cn/v1
AGENT_OPENAI_MODEL=Qwen/Qwen3-8B
AGENT_EMBEDDING_MODEL=Qwen/Qwen3-Embedding-4B
# AGENT_EMBEDDING_API_KEY 留空时回退到 AGENT_OPENAI_API_KEY
```

### 7.2 启动后端

```bash
cd agent-course-versions/lesson-41-final-rehearsal/backend
python main.py
```

### 7.3 触发大促回归

```bash
curl -s -X POST http://127.0.0.1:8000/eval/run
```

期望：`passed=13`，`failed=0`。检查维度覆盖 answer / tool_calls / citations / trace / session_state / workflow / hitl_resume，**不只是最终话术**。

### 7.4 试一个大促问题

```bash
curl -s -X POST http://127.0.0.1:8000/chat \
  -H 'Content-Type: application/json' \
  -d '{
    "session_id":"demo-1",
    "runtime_user_id":"u1000009",
    "runtime_nickname":"小哲",
    "runtime_member_level":"gold",
    "user_message":"618 满减能和金卡会员券叠加吗？"
  }'
```

期望返回里含 `citations`（`promotion_618_stack_rule` + `member_coupon_gold_rule`）+ `session_state.rag.retrieval` 与 `session_state.cost_summary.path_type`。

---

## 八、当前边界（不是什么）

- 课程级最终演练快照，**不是**完整生产 FinOps、工单系统、客服质检平台或线上监控平台。
- 高风险退款只记录模拟审批结果，**不执行真实资金退款**。
- 无 Key 时非 RAG 路径用规则路由 + 确定性话术兜底；RAG 路径不会静默伪造语义检索——离线需显式 `AGENT_COURSE_OFFLINE_RAG=1` 才用本地字符向量，且调试状态公开当前 embedding 模式。
- 业务事实默认来自电商后端；`AGENT_COURSE_OFFLINE_FACTS=1` 才允许用 `course_seed_mirror`，`AGENT_COURSE_DISABLE_LLM=1` 只禁模型不授权业务镜像——在线接口失败不会被镜像数据静默掩盖。
- 退款、退货、安全、故障降级仍由确定性规则兜底（承担权限、安全和业务状态机边界），不交给模型决策。
