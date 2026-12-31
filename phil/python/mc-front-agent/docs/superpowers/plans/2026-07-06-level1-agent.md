# Level 1 Agent 升级实施计划

> 设计文档:`docs/superpowers/specs/2026-07-06-level1-agent-design.md`
>
> 目标:把 mc-front-agent 从"RAG 增强的一问一答"升级到 Level 1,LLM 可在诊断/对话中调用工具循环迭代。

## 实施顺序总览

```
[Spike] GLM tools API 验证
    │
    ▼ (通过)
[后端] ToolCall 表 ──→ 工具池 ──→ tool_bridge ──→ agent_service ──→ service 改造 ──→ 路由层 ──→ 单测
                                                            │
[插件] background 路由 ←── tool_executor ←─────────────────┘
    │
    ▼
[共享] lib/api.ts SSE 扩展 ──→ popup timeline / chat 卡片
    │
    ▼
[E2E] 真实页面诊断验证
```

## 阶段 0:Spike —— 验证 GLM tools API

**任务**:写一个独立脚本,用 mock 的 tools schema 调 GLM,验证它能在 `tool_calls` 里返回可解析的 JSON。

**文件**:`backend/scripts/test_glm_tools.py`

**验证点**:
- GLM 接受 OpenAI 兼容的 `tools=[...]` 参数
- 返回的 `message.tool_calls` 字段格式正确(`id` / `function.name` / `function.arguments`)
- `arguments` 是合法 JSON 字符串,可被 `json.loads` 解析
- 连续调用 3 次稳定性测试(同一 prompt)

**通过标准**:3 次调用都能返回可解析的 tool_calls。

**未通过的处理**:fallback 到手写 ReAct prompt(JSON 输出 `{"action":"call_tool","tool":"...","args":{...}}`),后端解析。需更新 spec 的"6.1 agent_service"和"3.2 工具 JSON Schema"两节。

**产出**:
- `backend/scripts/test_glm_tools.py`
- 验证记录写到 spec 的"十二、风险与待解"节,标注已验证或 fallback

---

## 阶段 1:后端基础设施

### 1.1 新增 ToolCall 表

**任务**:`backend/db/models.py` 加 `ToolCall` 类,`DiagnosisSession` 加反向关系。

**改动**:
- `db/models.py`:加 `ToolCall` 类(参考 spec 5.1),`DiagnosisSession` 加 `tool_calls` relationship
- `db/engine.py`:`create_tables()` 会自动建表,无需额外迁移

**验证**:`uv run uvicorn main:app --reload` 启动后,数据库出现 `tool_calls` 表。

---

### 1.2 实现工具池

**任务**:`backend/services/tools/` 下 4 个工具。

**文件**:
- `services/tools/__init__.py`:tool registry,导出 `TOOL_SPECS`(给 GLM)、`REMOTE_TOOLS = {"capture_console", "capture_network", "read_dom"}`、`LOCAL_TOOLS = {"replay_request"}`
- `services/tools/capture_console.py`:仅 `SCHEMA` 常量,`run()` 抛 NotImplementedError(执行在插件)
- `services/tools/capture_network.py`:同上
- `services/tools/read_dom.py`:同上
- `services/tools/replay_request.py`:完整实现,含 URL 校验(必须在 `requests_snapshot` URLs 里)、method 校验、httpx 调用(30s 超时)、响应 body 截断 8KB、返回 `{status, headers, body, duration_ms}`

**关键实现点(replay_request)**:
```python
async def run(args: dict, ctx: ToolContext) -> dict:
    url = args["url"]
    method = args["method"].upper()
    # 安全校验:URL 必须在原始请求快照里
    if url not in ctx.request_urls:
        return {"status": "error", "error": "URL not in captured requests"}
    original = ctx.requests_by_url[url]
    if original["method"].upper() != method:
        return {"status": "error", "error": "method mismatch"}
    start = time.monotonic()
    try:
        async with httpx.AsyncClient(timeout=30.0) as client:
            resp = await client.request(method, url, headers=original.get("headers", {}))
        body = resp.text[:8192]
        return {
            "status": "ok",
            "result": {
                "status": resp.status_code,
                "headers": dict(resp.headers),
                "body": body,
                "duration_ms": int((time.monotonic() - start) * 1000),
            }
        }
    except Exception as e:
        return {"status": "error", "error": str(e)}
```

**ToolContext 数据类**:
```python
@dataclass
class ToolContext:
    session_id: uuid.UUID
    request_urls: set[str]              # 原始快照里的所有 URL
    requests_by_url: dict[str, dict]    # URL → {method, headers, body}
```

**验证**:写 `tests/test_replay_request.py`,mock httpx,测 URL 校验、method 校验、响应截断。

---

### 1.3 实现 tool_bridge

**任务**:`backend/services/tool_bridge.py`,管理 session_id+call_id → Future。

**接口**:
- `call_plugin(session_id, tool_call) -> dict`:30s 超时,失败重试 1 次(新 call_id,重新推 `__TOOL_CALL__`),仍失败返回 `{status:"error", error:"tool timeout after retry"}`
- `submit_tool_result(session_id, call_id, result)`:POST `/api/tool_result` 的处理函数调用,解析 Future
- `call_local(tool_name, args, ctx) -> dict`:本地执行 replay_request

**关键实现点**:
- 内存字典 `_pending: dict[tuple[uuid.UUID, str], asyncio.Future]`
- `call_id` 复用 LLM 返回的 `tool_call.id`(保证 messages 里 `tool_call_id` 对得上)
- 重试时用 `f"{call_id}_retry"`,但 messages 列表只 append 一条 tool 消息(用原始 id)
- 重试时需重新推 `__TOOL_CALL__` 事件给前端(通过 `on_event` 回调)

**验证**:写 `tests/test_tool_bridge.py`,mock Future,测超时、重试、submit_tool_result。

---

### 1.4 实现 agent_service

**任务**:`backend/services/agent_service.py`,统一 agent loop。

**接口**:
```python
async def run_agent(
    req: AnalyzeRequest | ChatContext,
    session: AsyncSession,
    mode: Literal["analyze", "chat"],
    on_event: Callable[[str, dict], Awaitable[None]],
) -> AsyncGenerator[str, None]
```

**核心循环**(参考 spec 2.1):
1. `build_initial_messages(req, mode)` 构造初始 messages
2. while `rounds < MAX_ROUNDS`(3):
   - 调 GLM `tools=TOOL_SPECS`, `stream=False`
   - 无 `tool_calls` → 切流式输出最终文本,yield 文本增量,return
   - 有 `tool_calls`:
     - for each tc:
       - `on_event("__TOOL_CALL__", ...)`
       - REMOTE_TOOLS → `tool_bridge.call_plugin`
       - LOCAL_TOOLS → `tool_bridge.call_local`
       - `on_event("__TOOL_RESULT__", ...)`
       - messages.append(tool_message)
       - 落库 ToolCall
     - rounds += 1
3. 超限:追加 `"已达到工具调用上限..."`,流式输出最终文本

**mode 区分**:
- `analyze`:system prompt 强调"诊断前端问题",初始 user message 含 `page_url + requests + description`
- `chat`:system prompt 同当前 `CHAT_SYSTEM_PROMPT`/`CHAT_GENERIC_PROMPT`,初始含历史对话 + 诊断上下文 + RAG 命中(spec 沿用现有 `_retrieve` 逻辑)

**关键实现点**:
- `on_event` 是 async callback,通过队列推给 StreamingResponse
- 流式最终文本时用 `stream=True`,逐 chunk yield
- 工具失败时不中断循环,在 messages 里追加 `{role:"tool", content:"工具调用超时,无结果返回"}`,LLM 继续推理

**验证**:写 `tests/test_agent_service.py`,mock LLM client(第一轮返回 tool_calls,第二轮返回纯文本),测循环逻辑、MAX_ROUNDS 兜底、工具失败 fallback。

---

### 1.5 改造 analysis_service 和 chat_service

**任务**:让两个 service 变薄,主要职责变成"调 agent_service + 落库"。

**analysis_service.py**:
- `run_analysis` 改为 `run_analysis_stream`,返回 AsyncGenerator
- 内部调 `agent_service.run_agent(req, session, mode="analyze", on_event=...)`
- agent 结束后写 `DiagnosisSession`(诊断结论 + tool_calls_count + mode)

**chat_service.py**:
- `stream_chat` 内部调 `agent_service.run_agent(context, session, mode="chat", on_event=...)`
- 写入新的 ChatMessage(user + assistant)
- RAG 检索逻辑(`_retrieve`)移到 agent_service 的 `build_initial_messages(chat)` 里

**注意**:两个 service 都不再直接调 LLM,LLM 调用全部收敛到 agent_service。

---

### 1.6 路由层改造

**任务**:SSE 协议落地 + 新增 `/api/tool_result`。

**改动**:
- `routers/analyze.py`:返回 `StreamingResponse`,移除 `response_model`
- `routers/tool_result.py`(新增):POST `/api/tool_result`,调 `tool_bridge.submit_tool_result`
- `models/tool.py`(新增):`ToolResultRequest {session_id, call_id, result}`

**SSE 事件封装**:
```python
async def sse_stream(generator, on_event_queue):
    async for delta in generator:
        if delta:
            yield f"data: {delta}\n\n"
        # 检查 on_event_queue 里是否有事件
        while not on_event_queue.empty():
            event, data = on_event_queue.get_nowait()
            yield f"data: __{event}__{json.dumps(data, ensure_ascii=False)}\n\n"
    yield "data: [DONE]\n\n"
```

**验证**:`curl -N -X POST http://127.0.0.1:8000/api/analyze -H "Content-Type: application/json" -d '{...}'`,看到 SSE 流。

---

### 1.7 后端单元测试

**任务**:补全单测。

**文件**:
- `tests/test_replay_request.py`:URL 校验、method 校验、响应截断
- `tests/test_tool_bridge.py`:超时、重试、submit_tool_result
- `tests/test_agent_service.py`:循环逻辑、MAX_ROUNDS、工具失败 fallback(mock LLM)
- `tests/test_tool_result_route.py`:`/api/tool_result` 路由

**运行**:`uv run pytest`

---

## 阶段 2:插件改动

### 2.1 background 路由工具调用

**任务**:`extension/src/background/background.ts` 加 `TOOL_CALL` 消息路由。

**改动**:
- 监听 `chrome.runtime.onMessage`,新增 `message.type === 'TOOL_CALL'` 分支
- 派发到 `tool_executor.handleToolCall(message.tool_call, sender.tab?.id)`
- 注意:popup 关闭时 background 仍能收到消息(service worker 不依赖 popup)

**关键点**:工具调用事件从 popup 转发过来(popup 收到 SSE `__TOOL_CALL__` 后,`chrome.runtime.sendMessage` 给 background)。

---

### 2.2 tool_executor 实现

**任务**:`extension/src/background/tool_executor.ts`(新增)。

**接口**:
```typescript
async function handleToolCall(tc: ToolCall, tabId: number): Promise<void> {
  const result = await execute(tc.tool_name, tc.args, tabId)
  await fetch(`${BASE_URL}/api/tool_result`, {
    method: 'POST',
    headers: {'Content-Type': 'application/json'},
    body: JSON.stringify({session_id: tc.session_id, call_id: tc.call_id, result}),
  })
}
```

**3 个工具的实现**:

1. **capture_console(tabId, args)**:
   - 在 background 维护一个 `console_buffer: Map<tabId, Entry[]>`(环形,200 条)
   - content script 注入 hook `console.error/warn`,通过 `chrome.runtime.sendMessage` 实时上报
   - capture_console 调用时从 buffer 读 `args.level` 过滤的最新 N 条
   - **新增 content script**:`extension/src/content/console-capture.ts`,document_start 注入,hook console

2. **capture_network(tabId, args)**:
   - 从 `chrome.storage.local['tab_<id>']` 读已抓到的请求
   - 按 `args.url_filter` 过滤(子串匹配)
   - 返回完整 headers/body(原 storage 已存,只是 popup 截断了显示)

3. **read_dom(tabId, args)**:
   - `chrome.scripting.executeScript` 注入脚本:
     ```javascript
     const el = document.querySelector(args.selector || 'body')
     const html = el?.outerHTML || ''
     return {html: html.slice(0, args.limit || 5000), count: html.length}
     ```
   - 需要 `scripting` 权限(manifest 已有)

**验证**:在浏览器里手动测每个工具,看 `/api/tool_result` 收到的 result 格式正确。

---

### 2.3 lib/api.ts SSE 协议扩展

**任务**:统一 SSE 解析,扩展 `streamAnalyze` 和 `streamChat`。

**改动**:
- 抽 `parseSSEStream(reader, handlers)`:统一处理 `data: <delta>` / `__TOOL_CALL__` / `__TOOL_RESULT__` / `__SOURCES__` / `__ERROR__` / `[DONE]`
- `streamAnalyze` 替代 `analyzeRequests`:
  ```typescript
  export function streamAnalyze(
    pageUrl: string,
    requests: RequestEntry[],
    description: string | undefined,
    handlers: {
      onChunk: (delta: string) => void
      onToolCall?: (tc: ToolCall) => void
      onToolResult?: (tr: ToolResult) => void
      onDone: () => void
      onError?: (err: {code: string, message: string}) => void
    }
  ): () => void
  ```
- `streamChat` 同样扩展 `onToolCall` / `onToolResult`
- 类型定义:`ToolCall`、`ToolResult` 加到 `lib/api.ts` 的 interface 区

**关键点**:
- popup 收到 `onToolCall` 后,立刻 `chrome.runtime.sendMessage({type: 'TOOL_CALL', tool_call: tc, tab_id: lockedTabId})` 给 background
- popup 不直接执行工具,只转发

---

### 2.4 popup timeline UI

**任务**:`extension/src/popup/Popup.tsx` 加 timeline 展示。

**改动**:
- `loading` 状态下,在"分析中..."文字下方加 timeline:
  - 每收到 `onToolCall` 添加一行:`🔧 capture_console · 进行中...`
  - 收到 `onToolResult` 更新该行:`✓ capture_console · 1.2s · 12 条结果`,点击展开结果
- 锁定发起诊断时的 `tabId`(在 `useEffect` 里取一次,存 state),后续工具调用都用这个 id
- 加"放弃"按钮:调 `controller.abort()`,关闭 SSE 流

**关键点**:
- popup 高度有限(默认 400px),timeline 最多显示 3 条(对应 MAX_ROUNDS),超出滚动
- 工具结果默认折叠,点击展开(避免 popup 爆炸)

---

## 阶段 3:前端管理台改动

### 3.1 chat 页工具卡片 UI

**任务**:`frontend/src/features/chat/` 在会话流里以卡片展示工具调用。

**改动**:
- `useStreamChat.ts`:扩展 SSE 解析,加 `onToolCall` / `onToolResult` 状态
- `ChatMessageList.tsx`:工具调用作为独立"卡片"消息插入会话流
  - 卡片样式:左侧色块(进行中橙色/完成绿色/失败红色)+ 工具名 + 简化参数 + 状态 + 耗时
  - 点击展开完整 args 和 result
- 类型:`api/types.ts` 加 `ToolCall` / `ToolResult`,与插件 `lib/api.ts` 对齐

**关键点**:
- 卡片在会话流里按时间顺序与文字消息交错
- 同一个 call_id 的 call 和 result 合并到一张卡片(用 call_id 做关联)

---

## 阶段 4:E2E 测试

**任务**:用真实页面验证完整链路。

**测试场景**:

1. **正常多步诊断**:
   - 准备一个会 500 的页面(后端 mock 一个 `/api/users` 返回 500)
   - 用插件诊断,观察 popup timeline:
     - LLM 调 `capture_console` → 看到 console.error
     - LLM 调 `replay_request` → 看到 500 响应体
     - LLM 输出最终诊断,引用了 replay 的结果
   - 验证 `tool_calls` 表里有 2 条记录,`DiagnosisSession.diagnosis.tool_calls_count === 2`

2. **工具超时 fallback**:
   - 杀掉 background service worker(chrome://extensions 点 reload)
   - 触发诊断,观察 30s + 重试 + 30s 后,LLM 用现有信息输出诊断
   - 验证 popup 显示"超时"状态

3. **chat 模式工具调用**:
   - 在诊断完成后,在 popup 追问"再帮我看看 DOM 结构"
   - 验证 LLM 调 `read_dom`,popup/chat 显示工具卡片
   - 验证 `ChatMessage` 表记录了 assistant 的最终回复

4. **安全校验**:
   - 手动构造一个 `replay_request` 调用,args.url 是个不在快照里的内网地址
   - 验证后端返回 `{status:"error", error:"URL not in captured requests"}`

**通过标准**:4 个场景全部通过。

---

## 阶段 5:文档与收尾

- 更新 `ARCHITECTURE.md`:
  - 第四节"诊断主流程"改为 SSE + 工具调用循环
  - 第五节"对话追问流程"加工具调用说明
  - 加新节"工具调用机制"
- 更新 `AGENT_EVOLUTION.md` 第六节:把 Level 1 标记为"已实现"
- 提交代码(由用户操作,不自动 commit)

---

## 任务依赖关系

| 任务 ID | 任务 | 依赖 |
|---|---|---|
| 17 | Spike GLM tools | - |
| 19 | ToolCall 表 | - |
| 18 | 工具池 | 19 |
| 14 | tool_bridge | 18 |
| 11 | agent_service | 17, 18, 14 |
| 22 | service 改造 | 11 |
| 12 | 路由层 | 22 |
| 21 | 后端单测 | 12 |
| 16 | background 路由 | 12 |
| 20 | tool_executor | 16 |
| 13 | lib/api.ts SSE | 12 |
| 15 | popup timeline | 13 |
| 9 | chat 卡片 UI | 13 |
| 10 | E2E 测试 | 15, 9, 20 |

---

## 风险与应对

- **GLM tools API 不稳定**:Spike 阶段验证,不通过则 fallback 到手写 ReAct prompt
- **chrome.storage.local 容量**:capture_console buffer 200 条,超出丢最早的;不够再接 LongMessage API
- **多 tab 隔离**:popup 锁定发起诊断时的 tabId,后续工具调用都用这个 id
- **诊断耗时**:最坏 90s(3 轮 × 30s),popup 加"放弃"按钮

---

## 不在本次范围

- LangChain / LangGraph 引入(详见 `AGENT_EVOLUTION.md`)
- 多 Agent 协作(Level 3)
- checkpoint / 中断恢复
- 鉴权收紧(`/api/analyze` `/api/chat` `/api/tool_result` 仍无鉴权)
