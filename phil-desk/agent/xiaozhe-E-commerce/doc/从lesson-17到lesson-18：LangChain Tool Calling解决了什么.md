# 从 lesson-17 到 lesson-18：LangChain Tool Calling 解决了什么

## 一、两课的根本差异

### lesson-17：手写编排，模型不参与决策

`agents/customer_service_agent.py` 的 `chat()` 用 if/elif 分支决定"查什么事实"：

- `tools/planning.py::detect_business_fact_need()` 用关键字匹配（"物流"/"退款"/"库存"）决定 `kind`
- `tools/planning.py::extract_order_id()` 用正则 `re.search(r"\b(?:SO[A-Za-z0-9_-]{6,}|...")` 抽参数
- 直接调 `services/business_facts.py::BusinessFactService.lookup()` 拿结果
- 模型只在最后 `compose_grounded_answer` 阶段参与组织话术，**不参与"决定查什么、传什么参数"**

### lesson-18：LangChain 接管编排，模型成为决策者

`agents/customer_service_agent.py:69` 一行 `create_agent(model, tools, system_prompt)` 构建 agent，`invoke()` 自动跑：

```text
AIMessage(tool_calls) → StructuredTool → ToolMessage(observation) → 最终 AIMessage
```

模型读 `TOOL_SPECS` 里的 `description` 自己决定调哪个工具、抽什么参数。

## 二、LangChain 具体解决的问题

### 1. 工具选择：从规则匹配 → 模型语义决策

**lesson-17 痛点**：`tools/planning.py:42-74` 用 `if "物流" in message` / `if "退款进度" in message` 这类关键字分支决定 `kind`。用户说"我的包裹到哪了"漏掉"物流"二字就要漏判。

**lesson-18 解决**：把"选哪个工具"交给模型读 `description`（如"查询当前登录用户某个订单的物流状态"），换种说法也能匹配上。加新工具只要加一条 `ToolSpec`，不用动编排代码。

### 2. 参数提取：从手写正则 → 模型生成

**lesson-17 痛点**：`tools/planning.py:27` 的正则是脆弱的——订单号格式稍变就要改正则。

**lesson-18 解决**：让模型从自然语言里直接抽 `order_id` 填进 `tool_call.args`，正则只剩"缺订单号时提前提示"这一个回退用途（`customer_service_agent.py:184`）。

### 3. 编排循环：从手写 if/elif → 框架内置

**lesson-17 痛点**：`chat()` 里手写"是否实时 → 查事实 → 组话术"的线性流程，多轮工具调用、工具间依赖要自己实现。

**lesson-18 解决**：`create_agent` + `recursion_limit=4`（`customer_service_agent.py:81`），框架自动处理"用户消息→tool_call→observation→再tool_call→最终回答"的多步循环。

### 4. Action/Observation 标准化

**lesson-17 痛点**：`BusinessFactResult` 是课程自定义结构，没有统一动作/观察抽象，调试和审计要自己造。

**lesson-18 解决**：`AIMessage.tool_calls` + `ToolMessage` 是 LangChain 原生协议，`customer_service_agent.py:108-143` 只是把它们配对成 `ToolCallRecord` 给前端观察台——这层是适配，不是必需。生产链路可以直接把 LangChain messages 喂给 LangSmith/Trace。

### 5. 工具契约集中化 + 自动暴露给模型

**lesson-17 痛点**：参数和分支耦合在 `BusinessFactService.lookup()` 里，模型看不到工具长什么样。

**lesson-18 解决**：`tools/contracts.py:8-27` 集中声明 `name/description/required/parameters_schema`，`StructuredTool.from_function` 自动转成 OpenAI function-calling schema 喂给模型。

## 三、LangChain 的优势

| 维度 | 说明 |
|------|------|
| 解耦决策与执行 | 模型决定"做什么"（tool_call），后端 `tools/tool_runtime.py::execute_tool_action` 决定"怎么做"（校验身份、查电商后端）。LangChain 不绕过后端校验层，`runtime_user_id` 仍是可信身份边界 |
| 扩展成本下降 | 加一个工具从"改规则匹配 + 改正则 + 改编排分支"降到"加一个 `ToolSpec` + 一个包装函数" |
| 鲁棒性提升 | 语义匹配替代关键字匹配，用户换说法也能命中正确工具 |
| 协议标准化 | 原生 tool_calls/ToolMessage 协议，为后续 LangGraph（lesson-27）、Trace（lesson-37）、HITL（lesson-30）打好基础——这些后续课程都建立在标准化的消息流上 |
| 观察性 | Action/Observation 天然可观测，`session_state.tool_calling` 直接展示本轮工具候选、动作、observation |

## 四、课程特意保留的设计

lesson-18 没把"安全边界"也交给模型——`tools/langchain_tools.py:38-48` 里每个 `StructuredTool` 内部仍调 `execute_tool_action`，订单归属校验、参数校验都还在后端代码里。

LangChain 只接管"选工具+填参数"，不接管"授权和执行"。这是课程刻意保留的设计：

> 模型可决策，执行仍受控。

## 五、核心链路对照

### lesson-17 链路

```text
/chat
  -> classify_intent(user_message)
  -> detect_business_fact_need(ChatRequest)   # 关键字匹配
  -> 实时事实：BusinessFactService.lookup(need, ChatRequest)
  -> 可信实时事实：compose_grounded_answer(facts)
  -> 稳定知识：Hybrid RAG + index cache -> generate_stable_rag_answer()
  -> ChatResponse
```

### lesson-18 链路

```text
/chat
  -> classify_intent(user_message)
  -> stable knowledge? Hybrid RAG + citations
  -> realtime fact? create_agent(model, StructuredTool[])
  -> LangChain AIMessage(tool_calls)
  -> StructuredTool -> validate_tool_action(action)
  -> execute_tool_action(action, ChatRequest)
  -> LangChain ToolMessage(observation)
  -> ChatResponse(citations or tool_calls)
```

## 六、文件结构对照

### lesson-17 新增/重点文件

- `services/business_facts.py`：实时业务事实服务，直接调电商后端
- `tools/planning.py`：关键字意图识别 + 正则参数提取
- `tools/runtime_context.py`：当前用户上下文
- `integrations/ecommerce_client.py`：电商后端只读接口封装

### lesson-18 新增/重点文件

- `tools/contracts.py`：工具契约（name/description/required/parameters_schema）
- `tools/langchain_tools.py`：把课程工具契约包装成 LangChain `StructuredTool`
- `tools/tool_runtime.py`：工具执行层，带身份校验
- `models/llm_client.py`：新增 `create_tool_calling_model()` 创建 LangChain `ChatModel`
- `agents/customer_service_agent.py`：用 LangChain `create_agent` 编排工具调用闭环

## 七、一句话总结

lesson-17 建立了"实时事实接入层 + 身份边界"，但工具选择和参数提取仍是手写规则的脆弱实现。lesson-18 用 LangChain `create_agent` 把"选工具、填参数、跑循环"交给模型和框架，让 Agent 真正具备 Tool Calling 能力，同时把"授权和执行"牢牢留在后端代码里。
