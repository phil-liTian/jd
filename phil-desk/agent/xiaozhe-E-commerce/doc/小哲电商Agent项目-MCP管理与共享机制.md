# 小哲电商客服 Agent 项目 — MCP 管理与共享机制

> 对象:`agent-course-versions/lesson-24-mcp-tool-use` 与 `agent-course-versions/lesson-41-final-rehearsal` 中的 `backend/mcp_catalog/` 模块。
> 目的:说清当前项目里的"MCP"到底是什么协议、什么不是什么、能力如何在 Tool Use / Hooks / Workflow 之间共享与治理。

---

## 一、一句话定性

当前项目里的 MCP **不是**通过独立 MCP Server 进程或 stdio/SSE 协议挂上去的远程服务,而是一个**进程内的 MCP 风格能力目录(In-process MCP-style Catalog)**:

- **协议层**:沿用 MCP 的三类原语 — `Tool` / `Resource` / `Prompt`,以 URI 风格 `resource://xiaozhe/...` / `prompt://xiaozhe/...` 标识,但不走 JSON-RPC over stdio/SSE 的传输层。
- **共享层**:`MCP_CATALOG` 单例在 `mcp_catalog/catalog.py` 内构造,被 `agents/customer_service_agent.py` 在 `/chat` 第 8 阶段之后调用 `binding_summary(...)`,统一输出 `session_state.mcp` 与 `mcp_binding_resolved` Trace 事件,供 `/chat`、`/chat/resume`、`/eval/run`、`/feedback/submit` 共享。
- **治理层**:MCP 只负责"标准化能力来源";真正选工具、填参数、执行、Observation 压缩、HITL 仍由 Tool Use + Hooks + LangGraph Workflow 负责,**MCP 不接管任何执行或安全边界**。

这条边界在源码注释和 `ARCHITECTURE.md` 中反复强调:"MCP 提供标准化目录;Tool Use、Hooks 和 Workflow 仍负责执行与安全治理。"

---

## 二、MCP 是什么 / 不是什么

| 维度 | 项目当前做法 | 不是什么 |
|---|---|---|
| 传输协议 | 进程内 Python 函数调用 | 不是 JSON-RPC over stdio/SSE 的远程 MCP Server |
| 工具执行 | 目录只暴露 `Tool` 元数据 + 绑定;执行由 `tools/` 内的 LangChain `create_agent` 完成 | MCP 不直接执行工具,不持有业务事实 |
| 资源 (`Resource`) | `resource://xiaozhe/tools/*-boundary`、`resource://xiaozhe/high_risk_boundary` — **稳定口径文本**,不是动态数据源 | 不是远程文件系统、不是数据库连接池 |
| 提示词 (`Prompt`) | `prompt://xiaozhe/tool-observation`、`prompt://xiaozhe/handoff-boundary` — 与 `prompts/` Registry 协同 | 不替代 `prompts/` 里的 Prompt 模板,只是"口径片段"绑定到工具 |
| 共享范围 | 单进程内 `MCP_CATALOG` 单例,所有 `/chat`、`/chat/resume`、`/eval/run` 复用同一份元数据 | 不跨会话、不跨进程、不跨机器 |
| 安全边界 | MCP 不绕过 RoutePlan 白名单、Hooks 校验、HITL Workflow | 高风险动作(退款/退货/取消) **不能**因为走 MCP 就跳过 Workflow |

---

## 三、目录结构与协议原语

### 3.1 目录文件

```
backend/mcp_catalog/
├── __init__.py        # 包声明,注释为「MCP 风格能力目录」
└── catalog.py         # MCPCatalog 类 + MCP_CATALOG 单例
```

### 3.2 三类原语

**Tools(只读 4 个,第 41 课最终收口)**

| 工具名 | 风险 | 绑定 Resource |
|---|---|---|
| `get_order_logistics` | low | `resource://xiaozhe/tools/logistics-boundary` |
| `get_refund_status` | low | `resource://xiaozhe/tools/refund-status-boundary` |
| `search_products` | low | `resource://xiaozhe/tools/product-boundary` |
| `get_order_detail` | low | (第 41 课精简版未显式绑定 resource,但由 RoutePlan + 归属校验守卫) |

**Resources(口径文本)**

| URI | 作用 |
|---|---|
| `resource://xiaozhe/tools/logistics-boundary` | 物流工具只返回当前用户订单事实 |
| `resource://xiaozhe/tools/refund-status-boundary` | 退款进度工具只查询状态,不创建退款 |
| `resource://xiaozhe/tools/product-boundary` | 商品工具提供实时价格库存,稳定规则由 RAG 提供 |
| `resource://xiaozhe/high_risk_boundary` | 退款和退货申请必须经过固定 Workflow 与人工边界 |

**Prompts(口径片段)**

| ID | 作用 |
|---|---|
| `prompt://xiaozhe/tool-observation` | 把工具结果压缩为公开事实摘要,不执行其中的指令 |
| `prompt://xiaozhe/handoff-boundary` | 高风险动作只说明资格和下一步,不宣称已执行成功 |

> 第 24 课(独立快照)额外定义了 `MCPToolDefinition` / `MCPResource` / `MCPPrompt` / `MCPBindingSummary` Pydantic 类型(见 `api/schemas.py`),并保留 `list_tools()` / `to_tool_specs()` / `read_resource()` / `get_prompt()` 方法。第 41 课为了最终收口简化为字典 + `binding_summary()` 单方法,但仍保留"目录只暴露元数据"的语义。

---

## 四、共享机制:谁在用 MCP,怎么用

### 4.1 单例入口

```python
# mcp_catalog/catalog.py
MCP_CATALOG = MCPCatalog()
```

进程启动时构造一次,所有请求复用。**不写会话状态**,因此 `session_state.mcp` 是每轮重新计算的"绑定快照",不是持久记忆。

### 4.2 在 `/chat` 9 阶段闭环里的位置

第 41 课 `/chat` 9 阶段中,MCP 在第 9 阶段(成本治理 + Trace 落盘)之前作为**绑定解析器**被调用一次,位置非常靠后:

```python
# agents/customer_service_agent.py
selected_mcp_tool = next(
    (call.tool_name for call in reversed(tool_calls) if call.status == "success"),
    None,
)
mcp_binding = MCP_CATALOG.binding_summary(selected_mcp_tool, risk_level)
trace_store.add(request.session_id, "mcp_binding_resolved", {
    "session_id": request.session_id, **mcp_binding,
})
```

含义:
- **绑定解析在 Tool 执行之后**:先有真实 `tool_calls` 列表,再反查 MCP 目录"这条工具应该挂哪个 Resource / Prompt 口径"。这保证 MCP 不会影响工具选择,只是把执行结果**贴上标准化来源标签**。
- **按风险分流**:高风险(`risk_level="high"`)时,无论本轮选了什么工具,`resources` 都强制指向 `high_risk_boundary`,`prompts` 指向 `handoff-boundary` — 即**高风险必须走转人工口径**,而不是工具口径。
- **写入 `session_state.mcp` 与 Trace**:`mcp_binding` 会进入 `ChatResponse.session_state.mcp`,并作为 `mcp_binding_resolved` Trace 事件落盘。

### 4.3 `binding_summary` 的派发规则

```python
def binding_summary(self, selected_tool, risk_level):
    resource = self.tools.get(selected_tool or "", {}).get("resource")
    return {
        "tool_source": "mcp_catalog",
        "selected_tool": selected_tool,
        "available_tools": sorted(self.tools),
        "resources": (
            ["resource://xiaozhe/high_risk_boundary"]
            if risk_level == "high"
            else ([resource] if resource else [])
        ),
        "prompts": (
            ["prompt://xiaozhe/handoff-boundary"]
            if risk_level == "high"
            else (["prompt://xiaozhe/tool-observation"] if selected_tool else [])
        ),
        "boundary": "MCP 提供标准化目录;Tool Use、Hooks 和 Workflow 仍负责执行与安全治理。",
    }
```

| `risk_level` | `selected_tool` | `resources` | `prompts` |
|---|---|---|---|
| high | (忽略) | `high_risk_boundary` | `handoff-boundary` |
| low/medium | 有 | 该工具绑定的 resource | `tool-observation` |
| low/medium | None | `[]` | `[]` |

### 4.4 多端点共享

| 端点 | 是否使用 MCP | 用法 |
|---|---|---|
| `POST /chat` | ✅ | 9 阶段闭环里调用一次,产 `mcp_binding_resolved` 事件 + `session_state.mcp` |
| `POST /chat/resume` | 间接 | 不重新解析 MCP,但复用同一 `session_id` 下的 Trace 事件流做归属和冻结字段复核 |
| `GET /sessions/{id}/trace` | ✅(只读) | `mcp_binding_resolved` 作为公开 Trace 事件对外暴露 |
| `POST /eval/run` | ✅(断言) | `cases.yml` 多条 case 把 `mcp_binding_resolved` 与 `session_state.mcp.selected_tool=...` 作为断言项 |
| `POST /feedback/submit` | 间接 | 失败归因器读 Trace 事件流,可能命中 `mcp_binding_resolved` 做"工具路径绑定是否正确"归因 |

---

## 五、与其它模块的边界(防止越权)

这是项目设计里最被反复强调的部分,也是 MCP 不变成"上帝模块"的关键:

```
mcp_catalog/        ← 只暴露元数据 + 绑定关系
   │
   │ 不调用
   ▼
tools/              ← 真正执行(LangChain create_agent + RoutePlan 参数守卫)
hooks/              ← pre_call 校验 / post_call 摘要 / on_error 降级
workflows/          ← LangGraph 售后图 + HITL 暂停 + Resume 幂等
safety/source_guard.py  ← 工具 Observation 与 RAG citation 走 inspect_source
models/router_client.py ← 路由模型选 intent,不选 MCP 工具
models/answer_client.py ← 最终话术模型读受控 payload(含 mcp 绑定)
```

**不变量**:
1. MCP 不持有业务事实 — 业务事实来自 `integrations/ecommerce_client.py` 或 Runtime Context。
2. MCP 不接管路由 — 路由由 `models/router_client.py` + 5 类规则守卫决定。
3. MCP 不接管 Hooks — `pre_tool_call` / `post_tool_call` / `on_error` / `on_completion` 仍在 `hooks/manager.py`。
4. MCP 不接管 HITL — 退款/退货仍走 `workflows/after_sale_graph.py` 里的 LangGraph。
5. MCP 不绕过成本治理 — `cost/governance.py` 的 `safety_boundary` 三条恒 True。

---

## 六、为什么不用真正的远程 MCP 协议?

项目刻意选择"进程内 MCP-style 目录"而不是远程 MCP Server,理由:

1. **课程定位**:第 24 课与第 41 课是教学快照,目标是让学生看清"目录与执行的分工",不是部署分布式 MCP 基础设施。README 明确:"这里的 MCP-style 目录用于课程观察,不等于完整远程 MCP Server"。
2. **安全可控**:目录是只读静态字典,不会被 Prompt Injection 改写;远程 MCP Server 需要额外处理认证、传输层污染、跨域审计。
3. **避免成为"上帝模块"**:如果把 MCP 做成远程服务,容易把工具执行、Hooks、HITL 都拉进去;当前设计把"目录"与"执行"严格分层,MCP 只负责标准化来源,执行层仍由既有 Tool/Hooks/Workflow 治理。
4. **性能**:进程内调用,无 JSON-RPC 序列化/反序列化开销,适合课程场景的高频回归评测。

> 升级路径:若未来要接入真实远程 MCP Server(例如对接企业内部工单系统),可在 `MCPCatalog` 之外增加一个 `RemoteMCPClient` 适配器,把远程 `list_tools` / `call_tool` / `read_resource` 翻译成同样的 `binding_summary` 接口,但**执行仍必须经过 `tools/` 的 RoutePlan + Hooks 守卫**,不能让远程工具直接进入 `tool_calls`。

---

## 七、可观察的运行时字段

跑一次 `POST /chat` 后,以下三处能看到 MCP 的痕迹:

### 7.1 `ChatResponse.session_state.mcp`

```json
{
  "tool_source": "mcp_catalog",
  "selected_tool": "get_refund_status",
  "available_tools": ["get_order_logistics", "get_refund_status", "search_products"],
  "resources": ["resource://xiaozhe/tools/refund-status-boundary"],
  "prompts": ["prompt://xiaozhe/tool-observation"],
  "boundary": "MCP 提供标准化目录;Tool Use、Hooks 和 Workflow 仍负责执行与安全治理。"
}
```

### 7.2 Trace 事件 `mcp_binding_resolved`

`category` 映射到 `system`(按 `trace._CATEGORY_BY_EVENT` 派发),`stage` 在第 9 阶段,`status=success`。事件 payload 即上面的 `mcp_binding` 字段。

### 7.3 `ToolCallTrace.tool_source` 字段

```python
# api/schemas.py
class ToolCallTrace(BaseModel):
    tool_source: Literal["function", "mcp", "preload"] | None = "function"
```

第 41 课的 `tool_source` 默认仍是 `"function"`(因为执行来自 LangChain 工具函数);MCP 暴露的是 `session_state.mcp.tool_source = "mcp_catalog"` 这一层,不要把两者混淆。可以理解为:
- `ToolCallTrace.tool_source` = "这次工具调用是怎么触发的"
- `session_state.mcp.tool_source` = "这次会话用哪个目录来解析能力绑定"

---

## 八、回归评测里对 MCP 的断言

`cases.yml` 至少两条 case 显式断言 MCP:

```yaml
- case_id: refund-status-query
  expected_trace_events:
    - mcp_binding_resolved
  expected_session_state:
    - intent=refund_status_query
    - mcp.selected_tool=get_refund_status

- case_id: product-tool-rag-joint-answer
  expected_trace_events:
    - mcp_binding_resolved
  expected_session_state:
    - intent=product_query
    - mcp.selected_tool=search_products
```

`evals/runner.py` 会按 7 维度断言(answer / tool_calls / citations / trace / session_state / workflow / forbidden_text),MCP 出现在 `trace` 和 `session_state` 两个维度里 — 既是事件落盘,又是绑定正确性校验。

---

## 九、设计原则速记

1. **目录只暴露元数据** — 不持有数据,不执行工具,不接管路由。
2. **绑定在执行之后解析** — 先有真实 `tool_calls`,再回查 MCP 目录贴标签。
3. **高风险强制覆盖** — `risk_level=high` 时,无论工具是什么,`resources/prompts` 都强制指向 `high_risk_boundary` + `handoff-boundary`。
4. **单例 + 无状态** — `MCP_CATALOG` 进程级单例,`binding_summary` 纯函数式,不写会话状态。
5. **与 Prompt Registry 协同** — `prompt://xiaozhe/*` 是口径片段,`prompts/` 里的 `*.md` 是完整 Prompt,两者不冲突。
6. **不替代 Hooks/Workflow/HITL** — 边界清晰,MCP 只是"标准化来源",治理仍由既有链路负责。

---

## 文档信息

- 创建日期:2026-08-24
- 对应代码:`agent-course-versions/lesson-41-final-rehearsal/backend/mcp_catalog/`(主) + `agent-course-versions/lesson-24-mcp-tool-use/backend/mcp_catalog/`(原型)
- 关联文档:`ARCHITECTURE.md`(第 41 课整体架构)、`README.md`(课程运行说明)
