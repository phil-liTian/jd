# 常规 AI 应用流程文档

> 适用范围：`backend/` 的 agent 子系统。梳理一个用户输入从进来到产出最终答案，应当经历哪些环节，以及当前 backend 的落地情况。
>
> 文档定位：
> - [`backend/ARCHITECTURE.md`](../backend/ARCHITECTURE.md) = HTTP 请求分层链路（routers / services / models / db）
> - [`docs/agent-design-methodology.md`](./agent-design-methodology.md) = 关键设计点的 Why & When
> - **本文档** = 完整 AI 应用流程 + 现状对照

---

## 流程总览

```
用户输入
  │
  ① 意图识别 ─→ RoutePlan(顶层规划)
  │
  ② Clarification 追问 ── 信息不全时反问用户,不自行猜测
  │
  ③ Task-Decomposition 任务拆解 ── 多子任务串/并行
  │
  ④ 路由分支
  │     ├─ 低风险 → ReAct 自由循环
  │     └─ 高风险 → Workflow 固定工作流
  │
  ⑤ LLM 思考 ─→ build_actions 动作解析 ─→ 调用业务工具
  │
  ⑥ Observation 结果 → 写入 Working Memory(State)
  │
  ⑦ Reflexion 自省校验故障结论 + Guardrail 护栏风险检查
  │
  ⑧ 循环退出判断
  │     ├─ 任务完成 → 输出最终答案
  │     ├─ 触发降级策略 → 话术兜底
  │     └─ HITL 人工介入 → 暂停等审批
```

---

## 环节详述（每环节：是什么 / 当前落地 / 代码位置 / 差距）

### ① 意图识别 → RoutePlan

**是什么**：入口规划器读用户输入，产出可校验的路由计划 `RoutePlan(intent, required_tools, knowledge_domains, risk_level, requires_workflow)`，并据此收窄候选工具白名单。

**当前落地**：❌ 未实现。两种入口（`analyze` / `chat`）共用一套统一 system prompt，工具目录全量塞给 LLM 自由选择。

**代码位置**：
- 入口：[`backend/services/agent_service.py:87`](../backend/services/agent_service.py) `run_agent_analyze`
- 入口：[`backend/services/agent_service.py:144`](../backend/services/agent_service.py) `run_agent_chat`
- Prompt：[`backend/prompts/analyze.py`](../backend/prompts/analyze.py)、[`backend/prompts/chat.py`](../backend/prompts/chat.py)

**差距**：
- 没有 `intent` 分类，无法按意图分流（诊断 vs 知识问答 vs 调用溯源）
- 没有 `required_tools` 白名单，4 个工具全量暴露给 LLM
- 没有 `risk_level` 字段，无法驱动后续路由分支

---

### ② Clarification 追问

**是什么**：信息不全（缺必填参数 / 多候选歧义）时，Agent 产出 `ClarificationPlan(intent, tool_name, known_arguments, missing_required)`，后端校验后生成澄清请求反问用户，而非让模型猜测填充。

**当前落地**：❌ 未实现。LLM 直接根据用户输入调用工具，缺参时由模型自行编造或退化为文本追问，没有结构化的反问通道。

**代码位置**：无

**差距**：
- `replay_request` 工具要求 `url` 参数，若用户没提供，当前由模型猜测 URL（潜在安全风险）
- 没有"反问用户"的 SSE 事件类型，只有 `text` / `__TOOL_CALL__` / `__TOOL_RESULT__` / `__ERROR__` / `__SESSION__`

---

### ③ Task-Decomposition 任务拆解

**是什么**：将多意图请求拆成多个子任务（串行 / 并行），每个子任务独立调用工具与 LLM，最后汇总。

**当前落地**：❌ 未实现。当前是单轮 ReAct 循环，没有"拆解 → 子任务调度 → 汇总"层。

**代码位置**：无

**差距**：
- 复合请求（如"看一下控制台报错 + 重放 /api/order 请求"）由 LLM 在单条 messages 链里自行编排，无法做并行工具调用结果合并

---

### ④ 路由分支：ReAct 自由循环 vs Workflow 固定工作流

**是什么**：按 `RoutePlan.risk_level` 分流。低风险走 ReAct 自由循环（LLM 决策下一步），高风险走 Workflow 固定工作流（StateGraph 固定节点顺序，LLM 不能跳过节点）。

**当前落地**：⚠️ 只有 ReAct 自由循环，没有 Workflow 分支。

**代码位置**：
- ReAct 循环：[`backend/services/agent_graph.py:104`](../backend/services/agent_graph.py) `build_graph`
  - `agent` 节点：调 LLM 决策
  - `tools` 节点：执行 tool_calls
  - `should_continue` 条件边：`round <= max_rounds 且有 tool_calls` → 继续，否则 END
- 分流层：无

**差距**：
- 没有 `risk_level` 评估，所有请求都走自由循环
- 高风险动作（如 `replay_request` 重放涉及写操作的请求）和低风险动作（如 `capture_console` 只读）走同一条路径
- 没有 Workflow 节点固定的场景

---

### ⑤ LLM 思考 → build_actions → 调用业务工具

**是什么**：LLM 读 Working Memory 思考下一步，产出 `build_actions`（结构化动作解析）→ 后端按动作类型分发到业务工具。

**当前落地**：✅ 已落地，走 GLM 原生 function calling。

**代码位置**：
- LLM 工厂：[`backend/services/agent_llm.py`](../backend/services/agent_llm.py) `build_llm`（ChatOpenAI + GLM）
- LLM 思考：[`backend/services/agent_graph.py:30`](../backend/services/agent_graph.py) `agent_node` 调 `deps.llm.ainvoke(msgs, tools=TOOL_SPECS, tool_choice="auto")`
- 工具目录：[`backend/services/tools/__init__.py:25`](../backend/services/tools/__init__.py) `TOOL_SPECS`
  - `capture_console` / `capture_network` / `read_dom`（REMOTE_TOOLS，走插件 Future）
  - `replay_request`（LOCAL_TOOLS，本地执行）
- 桥接执行：[`backend/services/tool_bridge.py`](../backend/services/tool_bridge.py)
  - `call_plugin`：注册 `(session_id, call_id) → Future`，等插件 POST `/api/tool_result` 回填，30s 超时 + 重试 1 次
  - `call_local`：直接 `await run_local(tool_name, args, ctx)`

**已实现细节**：
- `agent_node` 在 `round >= max_rounds` 时去掉 tools 强制最终答案（`tool_choice=None`）
- 工具结果通过 `on_event("__TOOL_RESULT__", {...})` 推 SSE，含 `duration_ms`

**差距**：
- `build_actions` 没有显式动作类型（仅 tool_call），无法区分"调用工具 vs 调用 LLM 内部推理 vs 输出最终答案"

---

### ⑥ Observation → Working Memory(State)

**是什么**：工具返回原始 payload 后压缩成安全 Observation（摘要 + 关键 facts + omitted_fields + next_action），写入 Working Memory 供下一轮 LLM 使用。

**当前落地**：⚠️ Working Memory 已有，Observation 压缩未做。

**代码位置**：
- Working Memory：[`backend/services/agent_graph.py:19`](../backend/services/agent_graph.py) `AgentState` TypedDict
  - `messages: Annotated[list[BaseMessage], add_messages]`（消息链）
  - `tool_call_seq: int`（工具调用计数）
  - `round: int`（轮次计数）
- Observation 写入：[`backend/services/agent_graph.py:83`](../backend/services/agent_graph.py) `tool_node` 把 `result` JSON 序列化塞进 `ToolMessage.content`

**差距**：
- 工具返回的完整 payload 直接 `json.dumps(result)` 进 `ToolMessage`，没有摘要/脱敏/字段裁剪
- token 用量无控制，长响应直接顶满 context
- 敏感字段（如完整请求体、地址）可能被 LLM 引用进回答

---

### ⑦ Reflexion 自省 + Guardrail 护栏

**是什么**：
- **Reflexion**：每轮结束后 LLM 自省，校验"当前结论是否支撑、是否需要补抓信息、是否陷入死循环"
- **Guardrail**：护栏检查（动作风险等级、参数合法性、是否超出工具白名单、是否触发敏感词）

**当前落地**：⚠️ 护栏部分实现（仅 `replay_request`），Reflexion 未实现。

**代码位置**：
- Guardrail（URL 白名单）：[`backend/services/agent_service.py:50`](../backend/services/agent_service.py) `_build_tool_context`
  - `request_urls: set[str]`：只允许重放原始快照里出现过的 URL
  - `requests_by_url: dict`：按 URL 取原始请求快照（method/headers/body）
- Reflexion：无

**差距**：
- Reflexion 未实现，靠 `max_rounds=3` 硬截断防止无限循环
- Guardrail 只覆盖 `replay_request`，对 `capture_console` / `capture_network` / `read_dom` 没有护栏
- 没有"高风险动作二次确认"机制

---

### ⑧ 循环退出 / 降级 / HITL

**是什么**：三种退出路径
- **任务完成**：LLM 不再产 tool_calls → END，输出最终答案
- **降级策略**：工具超时 / 模型不可用 / 数据不存在 → 走话术兜底，不让用户卡住
- **HITL 人工介入**：高风险动作资格通过后创建 `ApprovalRequest(status=pending)`，工作流暂停等审批

**当前落地**：✅ 任务完成 + ⚠️ 部分降级 + ❌ HITL 未实现。

**代码位置**：
- 任务完成判断：[`backend/services/agent_graph.py:91`](../backend/services/agent_graph.py) `should_continue`
- 降级（工具超时）：[`backend/services/tool_bridge.py:18`](../backend/services/tool_bridge.py) `_TIMEOUT=30s` + 重试 1 次
- 降级（agent 异常）：[`backend/services/agent_service.py:82`](../backend/services/agent_service.py) `_stream_graph` 捕获异常推 `__ERROR__` 事件
- HITL：无

**差距**：
- 降级只有工具超时一类，没有"模型不可用兜底话术"、"数据不存在提示"
- HITL 完全未实现，高风险动作目前直接执行
- 没有 `ApprovalRequest` 表，没有"暂停-恢复"状态机

---

## 现状全景对照表

| 环节 | 状态 | 关键代码 |
|---|---|---|
| ① 意图识别 / RoutePlan | ❌ 未实现 | `agent_service.py` 入口直接走统一 prompt |
| ② Clarification 追问 | ❌ 未实现 | 无 |
| ③ Task-Decomposition | ❌ 未实现 | 无 |
| ④ ReAct 循环 | ✅ 已实现 | `agent_graph.py:build_graph` |
| ④ Workflow 固定工作流 | ❌ 未实现 | 无 |
| ⑤ LLM 思考 + 工具调用 | ✅ 已实现 | `agent_graph.py:agent_node` + `tool_bridge.py` |
| ⑥ Working Memory | ✅ 已实现 | `agent_graph.py:AgentState` |
| ⑥ Observation 压缩 | ❌ 未实现 | `agent_graph.py:tool_node` 直接塞 raw payload |
| ⑦ Reflexion 自省 | ❌ 未实现 | 仅 `max_rounds=3` 硬截断 |
| ⑦ Guardrail 护栏 | ⚠️ 仅 `replay_request` URL 白名单 | `agent_service.py:_build_tool_context` |
| ⑧ 任务完成退出 | ✅ 已实现 | `agent_graph.py:should_continue` |
| ⑧ 工具超时降级 | ✅ 已实现 | `tool_bridge.py:30s + 重试 1 次` |
| ⑧ 模型异常降级 | ⚠️ 仅推 `__ERROR__` 事件 | `agent_service.py:_stream_graph` |
| ⑧ HITL 人工介入 | ❌ 未实现 | 无 |

---

## 当前实际执行链路（已落地的子集）

```
HTTP POST /api/analyze 或 /api/chat
  │
  ① routers/{analyze,chat}.py
     - Pydantic 校验请求
     - Depends(get_mallcoo_user_id) 取用户身份
     - StreamingResponse(media_type="text/event-stream")
  │
  ② services/agent_service.py:run_agent_{analyze,chat}
     - chat 路径:加载历史 ChatMessage → 拼 initial_messages
     - analyze 路径:RAG 检索 Dify 知识库 → 拼 kb_context
     - _build_tool_context(session_id, requests_snapshot) 构造护栏白名单
     - 创建 Session 落库 → 推 __SESSION__ 事件
     - build_llm() + 构造 AgentDeps(max_rounds=3)
     - build_graph() 编译 LangGraph
  │
  ③ services/agent_service.py:_stream_graph
     - compiled.astream_events(version="v2")
     - 过滤 on_chat_model_stream → yield chunk.content(文本增量)
  │
  ④ services/agent_graph.py:agent_node(每轮)
     - round >= max_rounds 时去掉 tools 强制最终答案
     - llm.ainvoke(msgs, tools=TOOL_SPECS, tool_choice="auto")
     - 返回 {"messages":[resp], "round": round+1}
  │
  ⑤ services/agent_graph.py:should_continue(条件边)
     - AIMessage 且有 tool_calls 且 round <= max_rounds → "tools"
     - 否则 → END
  │
  ⑥ services/agent_graph.py:tool_node
     - 遍历 last_msg.tool_calls
     - REMOTE_TOOLS → tool_bridge.call_plugin(注册 Future, 推 __TOOL_CALL__ 事件)
     - LOCAL_TOOLS → tool_bridge.call_local(直接执行, replay_request 走 ToolContext 白名单校验)
     - 推 __TOOL_RESULT__ 事件(含 duration_ms)
     - 把 result json.dumps 塞进 ToolMessage
  │
  ⑦ services/tool_bridge.py(仅 REMOTE_TOOLS)
     - _call_once 注册 (session_id, call_id) → Future
     - 推 __TOOL_CALL__ 给前端 → 前端转发给插件 → 插件 POST /api/tool_result
     - 30s 超时 → 重试 1 次(新 call_id = f"{call_id}_retry")
     - 重试仍失败 → {"status":"error", "error":"tool timeout after retry"}
  │
  ⑧ routers/tool_result.py:submit_tool_result
     - 收到插件回传 → tool_bridge.submit_tool_result → set_result 唤醒 Future
     - 无 pending Future → 409
  │
  ⑨ 循环 ④ → ⑥ 直到 should_continue 返回 END
  │
  ⑩ routers/{analyze,chat}.py:_merged_stream
     - 主循环从 queue 读 (event, data)
     - text → "data: {delta}\n\n"
     - __DONE__ → "data: [DONE]\n\n" + break
     - __TOOL_CALL__ / __TOOL_RESULT__ / __ERROR__ / __SESSION__ → "data: {event}{json}\n\n"
  │
HTTP 响应(SSE 流式)
```

---

## 演进路线建议

按依赖顺序，从最小投入撬动最大收益开始：

1. **Observation 压缩**（环节 ⑥）
   - 改动最小：只在 `tool_node` 加一层"原始 result → 压缩 Observation"映射
   - 收益最大：直接降 token、防敏感字段泄漏

2. **Reflexion 自省**（环节 ⑦）
   - 在 `should_continue` 前加一个 `reflect_node`，让 LLM 评估当前结论是否充分
   - 替换 `max_rounds` 硬截断为软退出条件

3. **RoutePlan + 意图识别**（环节 ①）
   - 入口加一层小模型/规则路由，产出 `RoutePlan`
   - 按 `required_tools` 收窄 `TOOL_SPECS` 子集喂给 `agent_node`

4. **Clarification 通道**（环节 ②）
   - 新增 SSE 事件 `__CLARIFY__`，Agent 产出 `ClarificationPlan` 时暂停循环
   - 前端展示反问表单，用户回填后继续循环

5. **Workflow 分支 + HITL**（环节 ④ ⑧）
   - 高风险场景另起 StateGraph，固定节点顺序
   - 新增 `ApprovalRequest` 表，工作流暂停点 yield `__WAIT_APPROVAL__` 事件
   - 审批通过后恢复工作流

---

## 与已有文档的关系

- [`backend/ARCHITECTURE.md`](../backend/ARCHITECTURE.md)：HTTP 分层链路（router/service/model/db 视角），本文档是 agent 内部流程视角
- [`docs/agent-design-methodology.md`](./agent-design-methodology.md)：15 个关键设计点的 Why & When，本文档是流程串联视角，可对照方法论中的「设计点演进路线」
- [`docs/AGENT_PROMPT_INTENT_PLAN.md`](./AGENT_PROMPT_INTENT_PLAN.md)：若已规划意图识别与 RoutePlan，可与本文档环节 ① 对照合并

---

## 文档信息

- 创建日期：2026-08-17
- 适用范围：`backend/` 的 agent 子系统
- 现状基线：commit `a8a6ff1`（refactor(chat): 更改 session_id 类型为 str 并添加文件头注释）
