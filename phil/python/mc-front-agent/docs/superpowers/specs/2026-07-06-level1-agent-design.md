# Level 1 Agent 升级设计

> 把 mc-front-agent 从"RAG 增强的一问一答"升级到 Level 1:LLM 可在诊断/对话中调用工具循环迭代,工具池含 capture_console / capture_network / read_dom / replay_request。
>
> 状态:设计中 · 2026-07-06

## 一、目标与范围

### 1.1 目标

让 LLM 在诊断与对话中具备"信息不够 → 调工具补抓 → 再推理"的能力。判定标准(参见根目录 `AGENT_EVOLUTION.md`):

1. LLM 自己决定下一步做什么(选工具 / 直接给结论)
2. 能调用工具改变外部状态或获取新信息
3. 能根据工具结果循环迭代

### 1.2 范围

- **改 `/api/analyze`**:从 JSON 响应改为 SSE 流式,支持工具调用循环
- **改 `/api/chat`**:在已有 SSE 流上加工具调用循环能力
- **加 4 个工具**:`capture_console` / `capture_network` / `read_dom` / `replay_request`
- **插件改**:popup 进度展示 + background 工具执行器 + lib/api.ts SSE 协议扩展
- **数据库加 `ToolCall` 表**

### 1.3 非目标

- 不引入 LangChain / LangGraph(详见 `AGENT_EVOLUTION.md` 第七节)
- 不做多 Agent 协作(Level 3)
- 不加 checkpointer / 中断恢复(Level 1 不需要)
- 不改鉴权:`/api/analyze` 和 `/api/chat` 仍是无鉴权接口

## 二、总体架构

```
extension/                       backend/
├── background/                  ├── services/
│   ├── background.ts            │   ├── agent_service.py    ← 新增,统一 agent loop
│   │   (onMessage: 路由 SSE     │   ├── tool_bridge.py      ← 新增,session_id→Future
│   │    tool_call 到执行器)     │   ├── tools/              ← 新增,4 个工具实现
│   └── tool_executor.ts  ← 新增 │   │   ├── __init__.py     (tool registry + schemas)
│       (console/network/dom     │   │   ├── capture_console.py
│        执行)                   │   │   ├── capture_network.py
│                                │   │   ├── read_dom.py
└── lib/api.ts  ← 改             │   │   └── replay_request.py
    (SSE 解析加 __TOOL_CALL__    │   ├── analysis_service.py  ← 改,变薄,调 agent_service
     / __TOOL_RESULT__ 处理)     │   └── chat_service.py      ← 改,变薄,调 agent_service
                                 │
                                 ├── routers/
                                 │   ├── analyze.py     ← 改,SSE
                                 │   ├── chat.py        ← 不变(SSE 已有)
                                 │   └── tool_result.py ← 新增,POST /api/tool_result
                                 │
                                 └── db/models.py       ← 加 ToolCall 表
```

### 2.1 核心循环

```python
async def run(req, session, mode, on_event):
    messages = build_initial_messages(req, mode)   # mode: "analyze" | "chat"
    rounds = 0
    while rounds < MAX_ROUNDS:
        resp = await llm.chat.completions.create(
            model=GLM, tools=TOOL_SPECS, messages=messages, stream=False
        )
        msg = resp.choices[0].message
        if not msg.tool_calls:
            # 普通文本:切换到流式输出
            async for delta in stream_final_text(messages, on_event):
                yield delta
            return
        # 有工具调用
        for tc in msg.tool_calls:
            await on_event("__TOOL_CALL__", tc.dict())
            if tc.name in REMOTE_TOOLS:                # capture_*:走插件
                result = await tool_bridge.call_plugin(session_id, tc)
            else:                                      # replay_request:本地执行
                result = await tools[tc.name].run(tc.args, ctx)
            await on_event("__TOOL_RESULT__", result)
            messages.append(tool_message(tc, result))
            await persist_tool_call(session_id, tc, result)
        rounds += 1
    # 超过最大轮数,强制让 LLM 给最终答案
    messages.append({"role": "user", "content": "已达到工具调用上限,请基于现有信息给出最终诊断。"})
    async for delta in stream_final_text(messages, on_event):
        yield delta
```

### 2.2 关键设计决策

1. **mode 区分两条流**:`analyze` 模式的 system prompt 强调"诊断前端问题",初始 user message 含请求快照;`chat` 模式初始含历史对话 + 诊断上下文。其余循环逻辑完全一致。
2. **流式策略**:工具调用轮用 `stream=False`(轮数有限,等结果),最后一轮(无 tool_calls 或超限)用 `stream=True` 输出文本。这样中间不会让用户等太久才看到第一个字,工具调用事件又能及时推送。
3. **`agent_service` 不直接执行任何工具**:它只发 `__TOOL_CALL__` 事件给前端/插件,等 `tool_bridge` 把结果回填。`replay_request` 也在 `tool_bridge` 里走"本地执行"分支,统一接口。
4. **MAX_ROUNDS = 3**:覆盖"查 console → 查 DOM → 重放请求"3 步场景,避免无限循环。

## 三、工具规格

### 3.1 工具表

| 工具 | 执行方 | 输入 | 输出 | 安全限制 |
|---|---|---|---|---|
| `capture_console` | 插件 | `{tab_id, level?: "error"\|"warn"\|"all", limit?: int}` | `{entries: [{level, text, url, line}]}` | 只读页面 console,无副作用 |
| `capture_network` | 插件 | `{tab_id, url_filter?: str, limit?: int}` | `{entries: [{url, method, status, headers, body}]}` | 只读已抓到的快照,不重新发请求 |
| `read_dom` | 插件 | `{tab_id, selector?: str, limit?: int}` | `{html: str, count: int}` | 只读,selector 限定深度 ≤ 3 |
| `replay_request` | 后端 | `{url, method, body?}` | `{status, headers, body, duration_ms}` | URL 必须在 `requests_snapshot` 里;method 必须与原快照一致 |

### 3.2 工具 JSON Schema(传给 GLM tools API)

```json
[
  {
    "name": "capture_console",
    "description": "抓取页面 console 日志。当诊断涉及 JS 报错、白屏、渲染异常时使用。",
    "parameters": {
      "type": "object",
      "properties": {
        "level": {"type": "string", "enum": ["error", "warn", "all"], "default": "error"},
        "limit": {"type": "integer", "default": 50}
      }
    }
  },
  {
    "name": "capture_network",
    "description": "按 URL 过滤补抓网络请求(更完整的 headers/body)。当前快照只存 200 字符,需更多时使用。",
    "parameters": {
      "type": "object",
      "properties": {
        "url_filter": {"type": "string", "description": "URL 子串匹配"},
        "limit": {"type": "integer", "default": 10}
      }
    }
  },
  {
    "name": "read_dom",
    "description": "读取页面 DOM 片段。当涉及样式错乱、结构问题时使用。",
    "parameters": {
      "type": "object",
      "properties": {
        "selector": {"type": "string", "default": "body"},
        "limit": {"type": "integer", "default": 5000, "description": "返回 HTML 最大字符数"}
      }
    }
  },
  {
    "name": "replay_request",
    "description": "重放某个原始请求快照里的请求,获取后端真实响应。当怀疑后端 500 / 数据错误时使用。",
    "parameters": {
      "type": "object",
      "properties": {
        "url": {"type": "string"},
        "method": {"type": "string"}
      },
      "required": ["url", "method"]
    }
  }
]
```

### 3.3 工具调用执行流程

```
LLM 返回 tool_calls
  │
  ▼
agent_service 识别 tool_name
  │
  ├── REMOTE_TOOLS (capture_console / capture_network / read_dom)
  │     │
  │     ▼
  │   tool_bridge.call_plugin(session_id, tc)
  │     │
  │     ▼
  │   注册 session_id+call_id → Future,30s 超时 + 重试 1 次
  │     │
  │     ▼
  │   SSE 推送 __TOOL_CALL__ 事件给前端
  │     │
  │     ▼
  │   前端(popup)收到事件 → chrome.runtime.sendMessage 给 background
  │     │
  │     ▼
  │   background 在指定 tab 执行 capture_*,拿结果
  │     │
  │     ▼
  │   POST /api/tool_result {session_id, call_id, result}
  │     │
  │     ▼
  │   tool_bridge 解析 → Future.set_result(result)
  │
  └── LOCAL_TOOLS (replay_request)
        │
        ▼
      tools/replay_request.run(args, ctx)
        │
        ▼
      校验 url ∈ requests_snapshot.URLs && method 一致
        │
        ▼
      httpx.AsyncClient 发请求,30s 超时
        │
        ▼
      返回 {status, headers, body(截断 8KB), duration_ms}
```

## 四、SSE 协议扩展

### 4.1 事件类型

| 事件 | 数据格式 | 说明 |
|---|---|---|
| `data: <delta>` | 文本增量 | LLM 流式输出文本(原 `/api/chat` 已有,`/api/analyze` 新增) |
| `data: __TOOL_CALL__<json>` | `{call_id, tool_name, args}` | LLM 决定调用工具 |
| `data: __TOOL_RESULT__<json>` | `{call_id, status: "ok"\|"error", result, duration_ms}` | 工具执行完成 |
| `data: __SOURCES__<json>` | `[{type, source, content, score, rerank_score}]` | chat 模式 RAG 引用(原已有,不变) |
| `data: __ERROR__<json>` | `{code, message}` | 工具超时/失败但已 fallback |
| `data: [DONE]` | 无 | 流结束 |

### 4.2 一次完整诊断的 SSE 流示例

```
data: __TOOL_CALL__{"call_id":"c1","tool_name":"capture_console","args":{"level":"error","limit":30}}

data: __TOOL_RESULT__{"call_id":"c1","status":"ok","result":{"entries":[{"level":"error","text":"Uncaught TypeError: ..."}]},"duration_ms":1200}

data: 我看到 console 里有一个 TypeError,指向 axios 的 response 拦截器。这通常是后端返回了非预期格式,我重放一下 /api/users 看看真实响应。

data: __TOOL_CALL__{"call_id":"c2","tool_name":"replay_request","args":{"url":"https://api.example.com/api/users","method":"GET"}}

data: __TOOL_RESULT__{"call_id":"c2","status":"ok","result":{"status":500,"headers":{"content-type":"application/json"},"body":"{\"error\":\"db timeout\"}","duration_ms":820}}

data: [DONE]
```

### 4.3 前端 SSE 解析规则

`extension/lib/api.ts` 和 `frontend/features/chat/useStreamChat.ts` 都需更新:

```typescript
if (data === '[DONE]') { onDone(); return }
if (data.startsWith('__TOOL_CALL__')) {
  onToolCall(JSON.parse(data.slice('__TOOL_CALL__'.length)))
  return
}
if (data.startsWith('__TOOL_RESULT__')) {
  onToolResult(JSON.parse(data.slice('__TOOL_RESULT__'.length)))
  return
}
if (data.startsWith('__SOURCES__')) {
  onSources(JSON.parse(data.slice('__SOURCES__'.length)))
  return
}
if (data.startsWith('__ERROR__')) {
  onError(JSON.parse(data.slice('__ERROR__'.length)))
  return
}
onChunk(data)  // 普通文本增量
```

## 五、数据模型

### 5.1 新增 ToolCall 表

```python
class ToolCall(Base):
    __tablename__ = "tool_calls"

    id: Mapped[uuid.UUID] = mapped_column(UUID(as_uuid=True), primary_key=True, default=uuid.uuid4)
    session_id: Mapped[uuid.UUID] = mapped_column(
        UUID(as_uuid=True),
        ForeignKey("diagnosis_sessions.id", ondelete="CASCADE"),
        nullable=False, index=True
    )
    seq: Mapped[int] = mapped_column(Integer, nullable=False)  # 同一 session 内序号
    tool_name: Mapped[str] = mapped_column(String(50), nullable=False)
    args: Mapped[dict] = mapped_column(JSON, default=dict)
    result: Mapped[dict | None] = mapped_column(JSON, nullable=True)
    status: Mapped[str] = mapped_column(String(20), default="pending")  # pending/ok/error/timeout
    duration_ms: Mapped[int | None] = mapped_column(Integer, nullable=True)
    error: Mapped[str | None] = mapped_column(Text, nullable=True)
    created_at: Mapped[datetime] = mapped_column(DateTime, default=datetime.utcnow)

    session: Mapped["DiagnosisSession"] = relationship("DiagnosisSession", back_populates="tool_calls")
```

`DiagnosisSession` 加反向关系:

```python
tool_calls: Mapped[list["ToolCall"]] = relationship(
    "ToolCall", back_populates="session",
    cascade="all, delete-orphan",
    order_by="ToolCall.seq"
)
```

### 5.2 DiagnosisSession.diagnosis 字段扩展

`diagnosis` JSON 在原 `{diagnosis, suggestions}` 基础上加 `tool_calls_count` 字段:

```json
{
  "diagnosis": "...",
  "suggestions": ["..."],
  "tool_calls_count": 2,
  "mode": "analyze"
}
```

## 六、后端服务层设计

### 6.1 services/agent_service.py(新增)

```python
# 接口签名
async def run_agent(
    req: AnalyzeRequest | ChatContext,
    session: AsyncSession,
    mode: Literal["analyze", "chat"],
    on_event: Callable[[str, dict], Awaitable[None]],
) -> AsyncGenerator[str, None]:
    """统一 agent 入口。yield 文本增量,通过 on_event 推送工具调用事件。"""
```

职责:
- 构造初始 messages(analyze / chat 各一套 prompt 模板)
- 维护 messages 列表(含 tool_calls / tool 角色消息)
- 调用 GLM tools API,解析 tool_calls
- 通过 tool_bridge 执行工具
- 落库 ToolCall
- 控制最大轮数

### 6.2 services/tool_bridge.py(新增)

```python
# 内存中的 session_id+call_id → Future 映射
_pending: dict[tuple[uuid.UUID, str], asyncio.Future] = {}

async def call_plugin(session_id: uuid.UUID, tool_call) -> dict:
    """等插件回传结果。30s 超时,失败重试 1 次。

    call_id 复用 LLM 返回的 tool_call.id,保证 messages 里 tool_call_id 对得上。
    """
    call_id = tool_call.id  # 复用 LLM 的 id,不自己生成
    fut = asyncio.get_event_loop().create_future()
    _pending[(session_id, call_id)] = fut
    # on_event 已经把 __TOOL_CALL__ 推给前端,这里只等结果
    try:
        return await asyncio.wait_for(fut, timeout=30)
    except asyncio.TimeoutError:
        _pending.pop((session_id, call_id), None)
        # 重试:用新 call_id(因为旧 call_id 的 Future 已结束),重新推 __TOOL_CALL__
        retry_call_id = f"{call_id}_retry"
        fut2 = asyncio.get_event_loop().create_future()
        _pending[(session_id, retry_call_id)] = fut2
        await self._re_emit_tool_call(session_id, tool_call, retry_call_id)
        try:
            return await asyncio.wait_for(fut2, timeout=30)
        except asyncio.TimeoutError:
            return {"status": "error", "error": "tool timeout after retry"}

async def submit_tool_result(session_id: uuid.UUID, call_id: str, result: dict):
    """POST /api/tool_result 的处理函数调用。"""
    fut = _pending.get((session_id, call_id))
    if fut and not fut.done():
        fut.set_result(result)

async def call_local(tool_name: str, args: dict, ctx) -> dict:
    """本地执行 replay_request。"""
    return await tools[tool_name].run(args, ctx)
```

注:重试时换新 call_id 是因为旧 Future 已 done,不能复用;但 messages 列表里仍只 append 一条 tool 消息(用原始 tool_call.id),重试只是传输层补救,LLM 不感知。

### 6.3 services/tools/(新增)

每个工具一个文件,统一接口:

```python
class Tool(Protocol):
    name: str
    schema: dict  # GLM tools API 用的 JSON schema
    async def run(self, args: dict, ctx: ToolContext) -> dict: ...
```

- `tools/__init__.py`:tool registry,导出 `TOOL_SPECS` 和 `get_tool(name)`
- `tools/capture_console.py`:仅声明 schema,执行在插件,后端不实现 run(抛 NotImplementedError)
- `tools/capture_network.py`:同上
- `tools/read_dom.py`:同上
- `tools/replay_request.py`:完整实现 run,含 URL 校验、httpx 调用、响应截断

### 6.4 services/analysis_service.py(改)

变薄,主要职责:
- 调用 `agent_service.run_agent(req, session, mode="analyze", on_event=...)`
- 处理 SSE 事件转发
- 在 agent 结束后写 `DiagnosisSession` 记录(诊断结论 + tool_calls_count)

### 6.5 services/chat_service.py(改)

变薄,主要职责:
- 载入 DiagnosisSession + 历史 ChatMessage
- 调用 `agent_service.run_agent(context, session, mode="chat", on_event=...)`
- 写入新的 ChatMessage

## 七、后端路由层设计

### 7.1 routers/analyze.py(改)

```python
@router.post("/analyze")
async def analyze(req: AnalyzeRequest, session: AsyncSession = Depends(get_session)):
    async def on_event(event: str, data: dict):
        # 通过队列推送给 StreamingResponse
        ...

    return StreamingResponse(
        analysis_service.run_analysis_stream(req, session, on_event),
        media_type="text/event-stream",
        headers={"Cache-Control": "no-cache", "X-Accel-Buffering": "no"},
    )
```

**注意**:response_model 不再适用(SSE 没有 JSON 响应模型)。前端类型从 `lib/api.ts` 手动维护。

### 7.2 routers/chat.py(改)

无大改,继续返回 StreamingResponse,内部 `stream_chat` 改为调 `agent_service`。

### 7.3 routers/tool_result.py(新增)

```python
@router.post("/tool_result")
async def submit_tool_result(
    req: ToolResultRequest,  # {session_id, call_id, result}
    session: AsyncSession = Depends(get_session),
):
    await tool_bridge.submit_tool_result(req.session_id, req.call_id, req.result)
    return {"ok": True}
```

## 八、插件改动

### 8.1 background/background.ts

新增消息类型 `TOOL_CALL`:

```typescript
chrome.runtime.onMessage.addListener((message, sender) => {
  if (message.type === 'REQUEST_CAPTURED') { ... }      // 原有
  if (message.type === 'TOOL_CALL') {                    // 新增
    handleToolCall(message.tool_call, sender.tab?.id)
  }
})
```

`handleToolCall` 根据 `tool_name` 派发到 `tool_executor` 执行,完成后 POST `/api/tool_result`。

### 8.2 background/tool_executor.ts(新增)

```typescript
async function handleToolCall(tc: ToolCall, tabId: number) {
  const result = await execute(tc.tool_name, tc.args, tabId)
  await fetch(`${BASE_URL}/api/tool_result`, {
    method: 'POST',
    headers: {'Content-Type': 'application/json'},
    body: JSON.stringify({
      session_id: tc.session_id,
      call_id: tc.call_id,
      result,
    }),
  })
}

async function execute(name: string, args: any, tabId: number): Promise<ToolResult> {
  switch (name) {
    case 'capture_console': return captureConsole(tabId, args)
    case 'capture_network': return captureNetwork(tabId, args)
    case 'read_dom': return readDom(tabId, args)
    default: return {status: 'error', error: `unknown tool: ${name}`}
  }
}
```

实现细节:

- **capture_console**:在页面注入脚本,劫持 `console.error/warn` 收集日志。或在 background 维护一个环形 buffer,通过 content script 实时上报。推荐后者(不污染页面 JS 环境)。
- **capture_network**:从 `chrome.storage.local['tab_<id>']` 读取已抓到的请求,按 `url_filter` 过滤,返回完整 headers/body(原 storage 已存,只是 popup 截断了显示)。
- **read_dom**:`chrome.scripting.executeScript` 注入脚本读 `document.querySelector(selector).outerHTML`,截断到 `limit` 字符。

### 8.3 lib/api.ts(改)

`streamAnalyze` 替代 `analyzeRequests`:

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
  },
): () => void
```

`streamChat` 同样扩展 `onToolCall` / `onToolResult`。

SSE 解析逻辑统一抽到 `parseSSEStream`。

### 8.4 popup/Popup.tsx(改)

popup 状态机加一个 `tool` 状态,显示工具调用进度:

```
idle → loading(分析中) → 
  ┌─ 显示"正在补抓 console..."(基于 __TOOL_CALL__ 事件)
  └─ 显示工具结果摘要(基于 __TOOL_RESULT__ 事件)
→ done(诊断报告) → chat
```

UI 元素:
- 在 loading 状态下,把工具调用事件以 timeline 形式展示
- 每个工具调用显示:工具名 + 简化参数 + 状态(进行中/完成/失败)+ 耗时
- 工具结果默认折叠,点击展开

## 九、错误处理

### 9.1 工具调用超时

- 30s 超时,重试 1 次,仍失败则:
  - SSE 推送 `__ERROR__{code:"tool_timeout", message:"capture_console 超时"}`
  - 在 messages 里追加 `{role: "tool", content: "工具调用超时,无结果返回"}`
  - LLM 继续下一轮推理(可选择不再调该工具)

### 9.2 插件未响应(popup 关闭 / tab 跳走)

- `chrome.runtime.sendMessage` 在 popup 关闭时仍能到 background(service worker 不依赖 popup),所以 background 是真正的执行入口
- 如果 tab 已关闭或跳走,`chrome.scripting.executeScript` 抛错 → tool_executor 捕获 → POST `tool_result` 带 `{status: "error", error: "tab not available"}`

### 9.3 GLM tools API 返回异常

- LLM 返回的 tool_calls 格式不对(如缺失 call_id):记日志,SSE 推 `__ERROR__`,在 messages 里追加 `{role: "assistant", content: "[工具调用格式错误,已忽略]"}`
- LLM 返回不存在的 tool_name:同上

### 9.4 replay_request 安全校验失败

- URL 不在 `requests_snapshot` 里 → 直接返回 `{status: "error", error: "URL not in captured requests"}`
- method 与原快照不一致 → 同上

### 9.5 流式中断

- 用户关闭 popup → SSE 连接断 → 后端 `asyncio.CancelledError` → 不需要特殊处理(pending 的 tool Future 会被 GC,30s 后自然超时清理)
- 后端服务重启 → pending Future 丢失,前端 SSE 也断,用户重发即可

## 十、测试策略

### 10.1 单元测试

- `tools/replay_request.py`:mock httpx,测 URL 校验、method 校验、响应截断
- `tool_bridge.py`:mock Future,测超时、重试、submit_tool_result
- `agent_service.py`:mock LLM client(让它在第一轮返回 tool_calls,第二轮返回纯文本),测循环逻辑、MAX_ROUNDS 兜底

### 10.2 集成测试

- `/api/analyze` SSE:mock LLM + mock tool_bridge,验证完整 SSE 流(含 __TOOL_CALL__ / __TOOL_RESULT__ / 文本 / [DONE])
- `/api/tool_result`:mock tool_bridge.submit_tool_result,验证 Future 解析

### 10.3 端到端测试(手动)

- 用插件诊断一个真实 500 页面:验证 popup 显示工具调用 timeline,最终诊断引用了 console 或 replay 的结果
- 测超时:杀掉 background,验证 30s + 重试 + fallback 诊断

## 十一、迁移与兼容

### 11.1 数据库迁移

- 新增 `tool_calls` 表(由 `create_tables()` 自动建)
- `DiagnosisSession.diagnosis` JSON 字段加 `tool_calls_count` 和 `mode`,旧数据无这两个字段时前端容错(默认 0 / "analyze")

### 11.2 前端兼容

- 旧前端不解析 `__TOOL_CALL__` / `__TOOL_RESULT__` 事件时,这些 SSE 行被忽略,文本增量仍能正常显示
- 旧插件调用 `/api/analyze` 时,新的 SSE 响应会让 `analyzeRequests` 的 `res.json()` 报错 → 必须同步升级插件

### 11.3 部署顺序

1. 后端部署(新增 `/api/tool_result`,改 `/api/analyze`)
2. 插件升级(用户重新加载插件)
3. 前端可选升级(管理台对话页加工具调用展示)

## 十二、风险与待解

- **GLM tools API 稳定性**:GLM 是否稳定支持 OpenAI 兼容的 tools 参数需实测。如果不稳定,fallback 到手写 ReAct prompt(JSON 输出)。需要先做一个 spike 验证。
- **chrome.storage.local 容量**:capture_console 的环形 buffer 多大合适?默认建议 200 条,超出丢最早的。如果不够,后续接 LongMessage API。
- **多 tab 隔离**:工具调用需绑定 tab_id。如果用户在诊断过程中切 tab,工具可能抓到错误页面的数据。建议在 popup 里锁定发起诊断时的 tab_id,后续工具调用都用这个 id,即使切 tab 也不变。
- **诊断耗时**:3 轮工具调用 + 每轮 30s 超时,最坏 90s。前端需有进度提示和"放弃"按钮。

## 十三、未来扩展(不在本次范围)

- Level 2:工具池扩充到查后端日志、查 APM、跑测试
- Level 3:多 Agent 协作(前端专家 + 后端专家 + 协调 Agent)
- checkpoint:长任务中断恢复(届时引入 LangGraph)
