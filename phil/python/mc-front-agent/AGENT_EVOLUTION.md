# 何时成为 Agent：LangChain / LangGraph 引入判断

> 针对当前 mc-front-agent 项目的现状评估,明确"什么才算 Agent"、当前在哪一级、什么时候才该引入 LangChain / LangGraph。
> 结论先行:**当前已升级到 Level 1**(LLM 可调 4 个工具、按需补抓 console/网络/DOM、重放请求),尚未到引入 LangChain / LangGraph 的阈值。

## 一、当前编排方式

`backend/services/agent_service.py` 的 `_loop` 是手写的 ReAct 主循环,统一服务 `run_agent_analyze` 和 `run_agent_chat`:

```
rounds=1..MAX_ROUNDS=3:
  构造 prompt (含工具描述) → LLM stream=True
  → 若 LLM 调工具:本地工具同步执行 / 远程工具走 tool_bridge
  → 工具结果拼回 messages → 下一轮
  → 若 LLM 没调工具 → 流结束
```

LLM 调用直接用 `AsyncOpenAI` 的 `tools` API,embedding/rerank 直接 httpx 调 ollama,向量检索直接 `qdrant_client.query_points`,工具桥接用一个 `(session_id, call_id) → Future` 字典 + 30s 超时 + 1 次重试。**没有任何抽象层**,每一行都能追溯到需求。

## 二、什么时候才该引入 LangChain

LangChain 的价值是**抽象与可替换性**,当前项目恰恰不需要可替换性:

| 信号 | 当前 | 引入 LangChain 才划算的阈值 |
|---|---|---|
| 多 LLM 提供商切换 | 只用 GLM | 要在 GLM / Claude / OpenAI 间热切,且 prompt 模板需要分别适配 |
| 多向量库切换 | 只用 Qdrant 本地 | 要从 Qdrant 迁到 Milvus/PGVector,且不重写检索逻辑 |
| 文档 loader 多样 | 手写 PDF/DOCX/MD/TXT 四种 | 要接入 Confluence、Notion、飞书、网页、GitHub Issue 等十几种数据源 |
| 复杂 retriever | 单路向量 + rerank | 需要 multi-query retriever / parent document retriever / 自查询检索器等现成模式 |
| 文档切分 | 手写 Markdown 标题切分 | 切分策略要按文档类型动态切换(代码用 AST,Markdown 用标题,PDF 用版面分析) |

**当前手写更划算的原因**:`document_service.chunk_text()` 里有围栏代码块整体保留、标题路径前缀这些业务定制,换成 `RecursiveCharacterTextSplitter` 反而要重新实现一遍。

## 三、什么时候才该引入 LangGraph

LangGraph 的价值是**状态图 + 循环 + checkpoint**。当前两条主流程都没有循环、没有分支、没有需要中断恢复的长任务。引入时机分以下几种信号:

### 信号 1:诊断从"一问一答"升级为"多步推理"

现在 `run_analysis` 是单轮:发一次 prompt 拿 JSON 就结束。如果要做:

```
诊断 → 自己怀疑 X → 调 /api/logs 查日志验证 → 不够 → 让前端补抓 console.error → 再推理 → 给结论
```

这里出现了**循环和条件分支**("够不够 → 再查"),手写 `while` 容易乱,LangGraph 的 `StateGraph` + conditional edges 才划算。

### 信号 2:让 LLM 自己决定调什么工具(Agent 模式)

当前 RAG 是**写死的检索流程**:永远 embed(query) → qdrant.search → rerank。如果未来想让 LLM 决定:

- "这个问题我应该去查知识库"
- "这个问题我应该去看用户上传的 React 文档"
- "这个问题我应该调接口 `/api/network-trace` 重新抓请求"

这就是 tool-calling Agent。LangGraph 的 `create_react_agent` 或手写 ReAct loop 都行,但**一旦有 ≥3 个工具且选择逻辑由 LLM 决定**,就该上 LangGraph。

### 信号 3:多 Agent 协作

如果诊断拆成"前端专家 Agent + 后端专家 Agent + QA Agent",互相传递中间结果,有显式的对话/交接。当前没有这个需求。

### 信号 4:长任务需要 checkpoint / 中断恢复

当前 SSE 流断了就断了,用户重发即可。如果未来诊断要跑 5 分钟(多轮工具调用 + 验证),中途服务重启要能从中断点恢复,这时候 LangGraph 的 checkpointer 才有用。

### 信号 5:复杂的对话状态机

当前 `chat_service` 的状态就是 `messages[]`,简单到不需要图。如果对话变成:

```
闲聊态 → 诊断态 → 修复态 → 验证态
```

各态切换有条件、有副作用、有记忆,这时手写 if/else 会失控。

## 四、什么才叫 Agent

Agent 的核心就三件事,缺一不可:

1. **LLM 自己决定下一步做什么**(不是写死的 if/else 流程)
2. **能调用工具改变外部状态或获取新信息**(不是只读固定上下文)
3. **能根据工具结果循环迭代**(不是一次性输出就结束)

第 1 条是分水岭。当前项目所有"下一步"都是代码写死的,LLM 只负责填空。

## 五、当前项目对照

看 `agent_service.py` 的 `_loop`:

```
构造 prompt → LLM stream
  ├── LLM 输出文本 → 累积 delta → 流回前端
  └── LLM 调工具 → tool_bridge.call_plugin → 工具结果拼回 → 下一轮
       ↑ LLM 决定调什么工具、调几次、什么时候停
```

LLM 在循环里**有真正的决定权**:调不调工具、调哪个、调几次、什么时候收手,都是 LLM 在运行时根据工具结果决定的。Python 代码只负责跑循环、收工具结果、塞回 messages。

工具池(4 个):

| 工具 | 类型 | 执行端 | 用途 |
|---|---|---|---|
| `capture_console` | remote | 插件 | 抓 console.error/warn |
| `capture_network` | remote | 插件 | 补抓某 URL 请求详情 |
| `read_dom` | remote | 插件 | 读页面 DOM |
| `replay_request` | local | 后端 | 重放快照里的请求验证后端 |

类比:

| 形态 | 类比 |
|---|---|
| Level 0(过去) | 流水线工人:工长(Python 代码)规定每步动作,LLM 负责其中一道工序 |
| Level 1(当前) | 实习生:你给个目标 + 4 个工具,他自己决定先用哪个、要不要再补一个、什么时候交付 |

## 六、演化路径(用同一个项目讲)

### Level 0 —— 已过去:RAG 问答

```
用户:这页面 500 了,请求快照在这
系统: [写死] RAG 检索 → [写死] 拼 prompt → LLM 一次输出 → 结束
LLM 角色: 翻译机(把请求快照翻成诊断结论)
```

这是升级前的状态。`analysis_service.run_analysis` 和 `chat_service.stream_chat` 都是写死的线性流程,LLM 只被调用一次。

### Level 1 —— 当前:固定循环 + LLM 选工具

```
用户:这页面 500 了,请求快照在这
LLM: [决定 1] 我看 response 像后端报错,需要看 console
系统: SSE 推 __TOOL_CALL__ → 插件 capture_console → POST /api/tool_result
LLM: [决定 2] 看到是 axios 报错,够了,我可以下结论
系统: 输出诊断 → 结束
```

这里 LLM 已经能**决定要不要调工具、调几次**。但工具池只有 4 个,循环上限 3 轮,流程还是"分析-补抓-再分析"的单循环。这一级开始有 agent 味道了,但很轻。手写 `_loop` 30 行就够,LangGraph 的 `StateGraph` 反而是负担。

### Level 2 —— 真正的 ReAct Agent:工具池 ≥ 6、有条件分支

未来要扩的工具:

```
tools = [
  search_knowledge,        # 查知识库
  search_documents,        # 查上传文档
  capture_console,         # 让插件补抓 console
  capture_network,         # 让插件补抓某个 URL 的请求
  replay_request,          # 用 curl 重放某个请求看后端响应
  query_backend_logs,      # 查后端日志(如果有接口)
  read_page_dom,           # 读页面 DOM
  search_github_issues,    # 查组件库 issue
]
```

一次诊断的对话可能是这样:

```
用户:商品详情页加载慢
LLM: [决定] 先看网络请求 → 调 capture_network
工具结果: 17 个请求,3 个 > 2s,/api/recommend 最慢(4.8s)
LLM: [决定] 这个接口可疑,重放看看 → 调 replay_request(/api/recommend)
工具结果: 200 OK,响应 8MB
LLM: [决定] 响应太大,查一下文档里有没有 recommend 的优化方案 → 调 search_documents
工具结果: 命中《接口优化指南》第 3 节
LLM: [决定] 够了,综合输出诊断
系统: 输出诊断 + 引用 + 建议方案 → 结束
```

**关键差别**:
- 工具调用顺序、调用几次、什么时候停,**完全由 LLM 在运行时决定**
- Python 代码不再写 `step1 → step2 → step3`,而是写"工具池 + 循环 + 让 LLM 选"
- LLM 可以根据工具结果改主意(本来想查知识库,看到日志后改去查文档)

这一级才叫完整的 agent。当前项目离这级差**扩工具池**和**条件分支**两件事。当工具池 ≥ 6、或者出现"先做 A,如果 A 失败再做 B,否则做 C"这种分支,手写 `_loop` 会开始吃力,这时候 LangGraph 才划算。

### Level 3 —— 多 Agent 协作

```
协调 Agent 收到问题 → 拆分:前端部分给前端 Agent,后端部分给后端 Agent
前端 Agent 用自己的工具池(DOM、console、performance) → 给出前端诊断
后端 Agent 用自己的工具池(日志、SQL、APM) → 给出后端诊断
协调 Agent 合并 → 输出
```

当前项目离这级还很远,而且**多数场景用不到**。Level 2 能解决 90% 的"成为 agent"诉求。

## 七、要到 Level 2 的触发线

具体到代码,什么时候值得动手:

1. **诊断结论经常因为"信息不够"被用户追问**——说明单次 LLM 不够用,需要循环补抓。看 `DiagnosisSession` 表,如果 `/api/chat` 路由的追问里高频出现"你能不能帮我看一下 console / 网络面板",就是信号。(Level 1 已部分解决)

2. **你想加 ≥3 个让 LLM 自己选的外部动作**——比如补抓 console、补抓网络、重放请求、查后端日志。少于 3 个工具时手写 if/else 比 LangGraph 简单,≥3 个时工具选择逻辑交给 LLM 更划算。(Level 1 当前 4 个工具,已过线)

3. **不同问题的诊断路径差异很大**——比如"500 错误"该查后端日志,"白屏"该查 console,"样式错乱"该查 DOM。如果路径差异大到写 if/else 会很啰嗦,就该让 LLM 自己选。

4. **循环里需要条件分支**——比如"先查日志,如果日志里没线索就改查 DOM,DOM 也没线索就重放请求"。手写 `if tool_result.is_empty: branch_b else: branch_c` 在 Level 1 还能维护,分支 ≥ 3 层就该上 LangGraph 的 `conditional_edges`。

5. **需要 checkpoint / 中断恢复**——诊断要跑 5 分钟(多轮工具调用 + 验证),中途服务重启要能从中断点恢复,这时候 LangGraph 的 checkpointer 才有用。

满足任意一条,可以开始评估 Level 2;满足两条以上,直接上 LangGraph。在此之前,加 LangGraph 只是给自己找事——`StateGraph` + `checkpointer` 的复杂度,在当前 30 行手写循环里完全用不上。

## 八、当前给项目的建议

**仍然不引入** LangChain / LangGraph。理由:

1. Level 1 的手写 `_loop` 只有 30 行,LangGraph 的 `StateGraph` 抽象至少要 100 行模板代码,反而不可控。
2. 项目用的是 GLM(tools API 已验证稳定),套一层 `ChatOpenAI` / `ChatModel` 抽象没收益。
3. RAG 的检索-重排-拼 prompt 是 50 行手写代码,换 LangChain 的 `RetrievalQA.from_chain_type(...)` 反而不可控(无法做 `_filter_requests` 这种业务过滤)。
4. LangGraph 的 checkpoint 需要 checkpoint 库(Postgres/Redis),当前没这个基建。
5. 当前 `tool_bridge` 的 `(session_id, call_id) → Future` + 30s 超时已经覆盖了"等插件回传"这个核心需求,不需要 LangGraph 的中断恢复。

**值得警惕的反信号**:不要因为"看起来是个 Agent 项目"就上 LangGraph。当前 Level 1 的"前端纠错"实际是"单循环 ReAct",不是需要状态图的多分支场景。

## 九、一句话总结

当前项目已是 Level 1 agent:LLM 在 4 个工具里自己选、循环 ≤ 3 轮、按需补抓。区分线是:**LLM 有没有"下一步做什么"的决定权**——已经有了。当工具池 ≥ 6、出现条件分支、或需要 checkpoint 时,才该考虑 LangGraph;在此之前手写循环最划算。
