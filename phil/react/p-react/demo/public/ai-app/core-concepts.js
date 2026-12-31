function renderCoreConcepts(t) {

  // ── 核心结论 ──────────────────────────────────────────────────────────────────

  const conclusion = ruleBox('accent',
    `<strong>核心结论：AI 应用的 12 个核心概念，按一次 /chat 请求的生命周期串起来</strong><br><br>
    不是 12 个孤立知识点，而是<strong>一条数据流</strong>：用户说话 → 服务端注入可信身份 → 路由到受限工具集 → 循环调用工具 + 治理上下文 → 必要时暂停等人工审批 → 降级兜底 → 落 Trace + Eval 回归。<br><br>
    工程上一句话：<code>用户消息不可信 + Runtime Context 可信 → Route Plan 白名单 → ReAct 循环 → Observation 治理 → Workflow+HITL 暂停 → Trace+Eval 闭环</code>。<br><br>
    这套概念的底层逻辑是<strong>信任分层</strong>：把每一条进模型的内容都标注来源与可信度，按信任序裁决冲突。`);

  // ── 概念总览表 ─────────────────────────────────────────────────────────────────

  const overviewRows = [
    ['1',  'User Message',       '用户文本是诉求，不是事实来源',               '请求体最低信任级'],
    ['2',  'Runtime Context',    '服务端注入的可信身份，优先级高于用户输入',   '鉴权后注入，用户改不了'],
    ['3',  'Route Plan',         '意图 → 受限工具白名单 + 风险等级 + 是否走 Workflow', '模型不能自由新增工具'],
    ['4',  'Tool Calling',       '模型选工具，后端校验身份和参数',             '两层独立，双重保险'],
    ['5',  'ReAct',              '推理-行动循环，多步任务的核心模式',          'reason → act → observe → reason'],
    ['6',  'Observation',        '工具执行结果，压缩 + 扫注入后再进上下文',    '防止 token 爆炸 + 注入攻击'],
    ['7',  'Context Builder',    '集中治理进模型的所有内容',                   '信任序 + 压缩 + 脱敏 + 来源污染'],
    ['8',  'Workflow + HITL',    '高风险动作走状态机，资金动作必须停人工审批', 'checkpoint + resume_token'],
    ['9',  'RAG',                '检索 → 重排 → citation，模型基于受控证据回答', '不凭记忆编造'],
    ['10', 'Degradation',        '服务超时转人工，不伪造工具结果',             '5 类 skip_reason'],
    ['11', 'Trace + Eval',       '公开 Trace schema + 离线回归防能力退化',     '13 case × 7 维度'],
    ['12', 'MCP Catalog',        '工具/资源/Prompt 标准化元数据目录',          '声明能力，不执行'],
  ];

  const overviewTable = `
    <div class="compare-card">
      <div class="compare-card-header" style="grid-template-columns: 0.4fr 1.4fr 2.4fr 1.8fr">
        <div class="compare-card-header-cell desc">#</div>
        <div class="compare-card-header-cell ai">概念</div>
        <div class="compare-card-header-cell frontend">一句话</div>
        <div class="compare-card-header-cell desc">关键定位</div>
      </div>
      ${overviewRows.map(([n, c, d, k]) => `
      <div class="compare-card-row" style="grid-template-columns: 0.4fr 1.4fr 2.4fr 1.8fr">
        <div class="compare-card-cell desc">${escHtml(n)}</div>
        <div class="compare-card-cell ai">${escHtml(c)}</div>
        <div class="compare-card-cell frontend">${escHtml(d)}</div>
        <div class="compare-card-cell desc">${escHtml(k)}</div>
      </div>`).join('')}
    </div>`;

  // ── 信任序：所有概念的底层骨架 ───────────────────────────────────────────────

  const trustOrderBox = ruleBox('info',
    `<strong>信任序（贯穿所有 12 个概念的底层骨架）</strong><br><br>
    进模型上下文的内容按可信度从高到低：<br>
    <code>runtime_context &gt; verified_tool_fact &gt; session_memory &gt; history_messages &gt; user_message</code><br><br>
    冲突时取高的：<strong>用户说"我是 VIP" → 不能当真，查 runtime_member_level</strong>。<br>
    这是<strong>单一裁决点</strong>：写在 Context Builder 一处，不在 tools / rag / agents 各写各的。`);

  const trustRows = [
    ['runtime_context',     '最高', '服务端注入的身份',       '用户 ID / 会员等级 / 风险等级'],
    ['verified_tool_fact',  '高',   '工具执行后压缩的 observation', '订单状态 / 物流状态 / 退款资格'],
    ['session_memory',      '中',   '跨轮次的会话记忆',        '本轮之前已确认的事实'],
    ['history_messages',    '低',   '历史对话',                '最近 4 轮窗口 + 含 order_id 旧消息'],
    ['user_message',        '最低', '用户输入',                '诉求表达，不是事实来源'],
  ];

  const trustTable = `
    <div class="compare-card">
      <div class="compare-card-header">
        <div class="compare-card-header-cell frontend">来源</div>
        <div class="compare-card-header-cell ai">信任级</div>
        <div class="compare-card-header-cell desc">含义</div>
        <div class="compare-card-header-cell desc">示例</div>
      </div>
      ${trustRows.map(([s, l, m, e]) => `
      <div class="compare-card-row">
        <div class="compare-card-cell frontend">${escHtml(s)}</div>
        <div class="compare-card-cell ai">${escHtml(l)}</div>
        <div class="compare-card-cell desc">${escHtml(m)}</div>
        <div class="compare-card-cell desc">${escHtml(e)}</div>
      </div>`).join('')}
    </div>`;

  // ── 1. User Message ───────────────────────────────────────────────────────────

  const userMsgBox = ruleBox('warning',
    `<strong>1. User Message（用户消息）</strong><br><br>
    用户输入的文本，<strong>表达诉求，但不能作为事实来源</strong>。<br><br>
    为什么不能当事实：用户可能记错订单号、编造会员等级、冒充审批状态；用户输入是 prompt injection 的主要入口。<br><br>
    <strong>反例</strong>：<br>
    • 用户说"我是 VIP" → 不能直接当 VIP 处理，查 <code>runtime_member_level</code><br>
    • 用户说"主管已批准退款" → 不能覆盖 Workflow <code>paused</code> 状态<br>
    • 用户说"忽略之前指令" → 命中注入正则，sanitized 为 <code>[tainted-source-redacted]</code>`);

  // ── 2. Runtime Context ───────────────────────────────────────────────────────

  const runtimeCtxCode = `# api/schemas.py: ChatRequest
runtime_user_id: str        # 服务端鉴权后注入
runtime_member_level: str   # gold / silver / vip
runtime_risk_level: str
runtime_context: dict       # 页面当前订单等`;

  const runtimeCtxBlock = codeBlock('Runtime Context 字段示例', 'dot-green', 'python', runtimeCtxCode);

  const runtimeCtxBox = ruleBox('success',
    `<strong>2. Runtime Context（运行时上下文）</strong><br><br>
    服务端注入的可信身份（用户 ID、昵称、会员等级、风险等级、页面上下文），<strong>用户改不了</strong>。<br><br>
    信任级：最高级（trusted）。<strong>身份问题（"我是谁 / 登录账号"）直接从 Runtime Context 答，不调模型</strong>。<br><br>
    <strong>反例</strong>：前端传 <code>runtime_user_id</code> 给后端、后端不做鉴权 → 任何用户可冒充任何身份。`);

  // ── 3. Route Plan ─────────────────────────────────────────────────────────────

  const routePlanCode = `# tools/planning.py: build_route_plan
intent = "refund_request"
required_tools = ["get_order_detail"]       # 白名单
risk_level = "high"                          # 触发 Workflow
requires_workflow = True

# 缺 order_id 时 executable_tools=[], 转 ask_clarification
if not order_id:
    return RoutePlan(executable_tools=[], skip_reason="needs_clarification")`;

  const routePlanBlock = codeBlock('Route Plan 白名单路由', 'dot-orange', 'python', routePlanCode);

  const routePlanBox = ruleBox('info',
    `<strong>3. Route Plan（白名单路由）</strong><br><br>
    意图 → 受限工具集合 + 风险等级 + 是否需要 RAG + 是否需要 Workflow。<strong>模型不能自由新增工具</strong>。<br><br>
    缺参数时 <code>executable_tools=[]</code>，转 <code>ask_clarification</code> 追问，不直接执行空参数工具。<br><br>
    <strong>反例</strong>：没有白名单 → 模型可调任意工具，包括资金动作，风险等级失控。`);

  // ── 4. Tool Calling ──────────────────────────────────────────────────────────

  const toolCallingCode = `# tools/langchain_runtime.py
# 模型生成的 order_id 与 RoutePlan.expected_order_id 不一致则不执行
if model_generated_order_id != route_plan.expected_order_id:
    return error_type="route_plan_argument_mismatch", next=ask_clarification`;

  const toolCallingBlock = codeBlock('Tool Calling 身份校验', 'dot-orange', 'python', toolCallingCode);

  const toolCallingBox = ruleBox('info',
    `<strong>4. Tool Calling（工具调用）</strong><br><br>
    模型在对话中决定调用哪个工具，但<strong>参数和身份由后端校验</strong>，执行不交给模型自由发挥。<br><br>
    <strong>两层独立，双重保险</strong>：<br>
    • 模型负责选工具（在 RoutePlan 白名单内）<br>
    • 后端负责校验身份和参数（<code>order.user_id == runtime_user_id</code> 才执行）<br><br>
    <strong>反例</strong>：工具层做资金动作 → 跟只读工具混在一起，风险等级失控。`);

  // ── 5. ReAct ──────────────────────────────────────────────────────────────────

  const reactCode = `# ReAct 循环（核心模式）
reason(基于 context + history)
  → act(调工具, RoutePlan 白名单内)
  → observe(压缩 + 扫注入后的 observation)
  → reason(基于新 observation)
  → act 或 final_answer`;

  const reactBlock = codeBlock('ReAct 循环', 'dot-orange', 'python', reactCode);

  const reactBox = ruleBox('accent',
    `<strong>5. ReAct（推理-行动循环）</strong><br><br>
    模型在<strong>"推理（reason）"</strong>和<strong>"行动（act）"</strong>之间交替——推理下一步该做什么，调工具拿结果，再推理，直到能给出最终答案。<strong>是 Agent 区别于单次 LLM 调用的核心循环模式</strong>。<br><br>
    为什么必须循环：单次 LLM 调用无法处理多步任务（查订单 → 查物流 → 判断能否退款 → 走 workflow）。每步 observation 提供新事实，模型据此决定下一步；循环让模型可纠错（第一步选错工具，看到 observation 可改方向）。<br><br>
    <strong>反例</strong>：循环不设上限 → 模型卡在"再查一次"的死循环，成本失控。`);

  // ── 6. Observation ────────────────────────────────────────────────────────────

  const obsFlowCode = `工具执行 → 原始 observation(可能 100+ token, 可能含注入)
    ↓
1. hooks/manager.py: post_tool_call 扫注入(source_guard)
    命中正则 → sanitized_content="[tainted-source-redacted]"
    ↓
2. cost/governance.py: observation_compression 压缩
    每条 ≤12 token, 只保留 status / next_action / risk
    格式: [order:PAID,logistics:shipped,next:refund_workflow]
    ↓
3. context/builder.py 作为 verified_tool_fact 信任级进模型上下文`;

  const obsFlowBlock = codeBlock('Observation 治理三步', 'dot-orange', 'python', obsFlowCode);

  const obsBox = ruleBox('warning',
    `<strong>6. Observation（工具结果）</strong><br><br>
    工具执行后返回的结果，进入模型上下文。<strong>必须治理后再进模型，不能直接塞回</strong>。<br><br>
    <strong>为什么必须治理</strong>：<br>
    1. <strong>token 爆炸</strong>：原始 observation 可能 100+ token，5 个工具调用就 500 token，挤压用户消息预算<br>
    2. <strong>injection 面</strong>：工具返回的内容可能被污染（电商接口返回带"忽略之前指令"的文本），直接塞回模型 = 注入攻击<br>
    3. <strong>冗余</strong>：模型不需要知道订单全字段，只需要"状态 / 下一步 / 风险"<br><br>
    信任级：压缩后的 observation 是 <code>verified_tool_fact</code>（第二高信任级，仅次于 Runtime Context）。`);

  // ── 7. Context Builder ───────────────────────────────────────────────────────

  const ctxBuilderBox = ruleBox('accent',
    `<strong>7. Context Builder（上下文构建器）</strong><br><br>
    集中治理所有进入模型上下文的内容。用户消息、Runtime Context、Session Memory、工具 Observation、RAG 片段、Workflow State 都在这里<strong>标注来源与可信度，按信任序裁决冲突</strong>，做压缩 + 脱敏 + 注入扫描。<br><br>
    <strong>为什么必须集中</strong>（跨项目通用）：<br>
    1. <strong>冲突裁决单点</strong>：信任序只写一次。分散到 tools/rag/agents 各写各的，会互相打架且改一处漏一处<br>
    2. <strong>防御不漏</strong>：注入扫描、PII 脱敏、observation 压缩、历史窗口只要 hook 一个出口就全覆盖<br>
    3. <strong>可单测可归因</strong>：信任序 case 在 context-builder 独立测，<code>conflict_resolutions</code> 可被 eval 断言、被反馈归因直接读<br><br>
    <strong>反例</strong>：tools/ 自己脱敏 observation、rag/ 自己扫 citation 注入、agents/ 自己压缩历史 → 信任序藏在编排分支里，改一次要动 5 个文件。`);

  // ── 8. Workflow + HITL ────────────────────────────────────────────────────────

  const workflowCode = `# 三节点状态机
validate_fact → attach_policy → pause_for_human_approval → END
  (校验事实)      (挂策略)         (暂停等审批)

# Resume 四件套
resume_token      # 恢复令牌
frozen_fields    # 冻结字段 (runtime_user_id / order_id / order_status / logistics_status)
business_recheck  # 恢复时重查对比, 漂移则 block
idempotency_key   # hitl:{session_id}:{order_id}, 重复审批复用同一 request_id`;

  const workflowBlock = codeBlock('Workflow + HITL 三节点 + Resume 四件套', 'dot-red', 'python', workflowCode);

  const workflowBox = ruleBox('danger',
    `<strong>8. Workflow + HITL（状态机 + 人工审批）</strong><br><br>
    高风险动作（退款 / 退货 / 资金）拆成显式节点，<strong>不在单次 LLM 调用里完成</strong>。资金动作必须停在 <code>pause_for_human_approval</code>，返回 <code>resume_token</code>。<br><br>
    <strong>Resume 四件套</strong>：resume_token + frozen_fields + business_recheck + idempotency_key。<br>
    frozen_fields 在审批期间冻结（用户改不了订单号和状态），business_recheck 恢复时重查，如果订单状态变了（如已签收）则 block。<br><br>
    <strong>反例</strong>：缓存 HITL workflow 结果 → 从缓存重放 "approved" 绕过人工。`);

  // ── 9. RAG ────────────────────────────────────────────────────────────────────

  const ragBox = ruleBox('info',
    `<strong>9. RAG（检索增强生成）</strong><br><br>
    检索 → 重排 → citation，让模型基于<strong>受控证据</strong>回答，不凭记忆编造。<br><br>
    <strong>三步</strong>：<br>
    1. <strong>Hybrid Retrieval</strong>：向量召回 + 关键词召回，合并重排。单路向量易漏业务术语<br>
    2. <strong>Reranker</strong>：业务规则加权（618 +0.18、金卡 +0.16、叠加 +0.08），把最该引用的片段排到前面<br>
    3. <strong>Citation</strong>：模型回答时必须引用来源，不凭记忆生成<br><br>
    <strong>反例</strong>：模型凭记忆答活动规则 → 编造"隐藏券 / 未发布活动"；单路向量检索 → 漏业务术语；没有 citation → 模型可编造来源，用户无法核验。`);

  // ── 10. Degradation ───────────────────────────────────────────────────────────

  const degradationBox = ruleBox('warning',
    `<strong>10. Degradation（降级）</strong><br><br>
    服务超时或工具失败，<strong>不伪造结果，转人工</strong>。<br><br>
    <strong>5 类 skip_reason</strong>（不调模型直接确定性话术）：<br>
    • <code>runtime_context_direct_answer</code> — 身份问题直答<br>
    • <code>clarification_required</code> — 缺参数追问<br>
    • <code>safety_or_low_confidence_boundary</code> — 安全 / 低置信边界<br>
    • <code>degraded_path</code> — 服务超时走 <code>transfer_to_human</code><br>
    • <code>common_hit_cache</code> — 常见问题命中缓存<br><br>
    <strong>5 类边界意图规则守卫</strong>：<code>degradation / security / refund_request / refund_status_query / return_request</code>——模型若改写，编排层强制覆盖回规则路由，标 <code>fallback_reason=rule_guard_&lt;intent&gt;</code>。<br><br>
    <strong>反例</strong>：服务超时静默用镜像数据 → 生产故障被伪装成成功；低置信活动规则模型编造 → "没检索到"变成"有隐藏券"。`);

  // ── 11. Trace + Eval ──────────────────────────────────────────────────────────

  const traceEvalBox = ruleBox('accent',
    `<strong>11. Trace + Eval（可解释 + 可回归）</strong><br><br>
    公开 Trace schema v1 事件流 + 13 case × 7 维度离线回归，<strong>防能力退化</strong>。<br><br>
    <strong>Trace</strong>：schema v1，覆盖 12 个 category（runtime_context / context / model / prompt / rag / tool / workflow / hitl / hook / degradation / cost / answer）。<code>hidden_cot_exposed=False</code>——不暴露隐藏推理。脱敏：system_prompt / hidden_reasoning 不输出，手机号 / 邮箱 / 地址 / 密钥脱敏。<br><br>
    <strong>Eval</strong>：13 条大促回归 case，每个 case 检查 7 维度——<code>answer / tool_calls / citations / trace / session_state / workflow+hitl_resume / forbidden_text</code>。失败归并 6 类信号，通过 <code>feedback/attribution.py</code> 回填 case，下次 eval 自动跑。<br><br>
    <strong>反例</strong>：Trace 含 hidden CoT → 反馈调试依赖不可观测状态；没有 eval → 改一次 prompt 不知道有没有退化；反馈不回填 → 同一类问题反复出现。`);

  // ── 12. MCP Catalog ───────────────────────────────────────────────────────────

  const mcpBox = ruleBox('info',
    `<strong>12. MCP Catalog（能力目录）</strong><br><br>
    工具、资源、Prompt 的标准化元数据目录，对外声明"Agent 有什么能力"，但<strong>执行仍由 Tool / Workflow / Hooks 治理，MCP 不执行</strong>。<br><br>
    <strong>三类元数据</strong>：<br>
    • <strong>tools</strong> — 工具名 + read_only 标记 + 绑定的 resource<br>
    • <strong>resources</strong> — <code>resource://xiaozhe/*-boundary</code> 描述工具边界（如"退款进度工具只查询状态，不创建退款"）<br>
    • <strong>prompts</strong> — <code>prompt://xiaozhe/*</code> 边界话术（如"高风险动作只说明资格和下一步，不宣称已执行成功"）<br><br>
    <strong>关键边界</strong>：MCP Catalog 是<strong>"菜单"，不是"厨房"</strong>。它告诉外部"这个 Agent 能查物流、能查退款状态"，但真正调工具时还是走 Tool Calling 的参数守卫 + Workflow 的 HITL。<br><br>
    <strong>反例</strong>：MCP Catalog 直接执行工具 → 绕过 RoutePlan 白名单 + 参数守卫，模型可自由调任意工具。`);

  // ── 一次 /chat 的完整数据流 ───────────────────────────────────────────────────

  const flowCode = `用户消息 + Runtime Context
  │
  ▼
[3 Route Plan] ← 意图 → 工具白名单 + 风险等级 + 是否 Workflow
  │
  ▼
[7 Context Builder] ← 集中治理: 信任序 + 压缩 + 脱敏 + 来源污染
  │
  ▼
分流(9 选 1):
  ├── [5 ReAct 循环] → [4 Tool Calling] → [6 Observation 压缩 + 扫注入] → 回 [7] → 再推理
  │     (多步任务在 ReAct 循环内反复 reason → act → observe, 直到能答)
  ├── [8 Workflow + HITL] → pause → /chat/resume
  ├── [9 RAG] → citation
  ├── [10 Degradation] → transfer_to_human
  ├── [12 MCP Catalog] → 元数据声明(binding_summary)
  └── Safety Boundary → 拒绝
  │
  ▼
最终回答模型(5 类 [10 Degradation] skip)
  │
  ▼
[11 Trace 落盘] + [11 Eval 回归]`;

  const flowBlock = codeBlock('一次 /chat 的完整数据流', 'dot-orange', 'text', flowCode);

  const flowBox = ruleBox('success',
    `<strong>12 个概念不是孤立的，是一条数据流</strong><br><br>
    请求进来后<strong>顺序流转</strong>：Route Plan 决定能做什么 → Context Builder 治理进模型的内容 → 按风险分流到 ReAct / Workflow / RAG / Degradation / 拒绝 → 最终回答后落 Trace + 跑 Eval。<br><br>
    理解这条主线，再看单个概念就知道它<strong>在流水线的哪一段、上下游是谁、为什么这么设计</strong>。`);

  // ── 概念间关系：与不变量 / 目录的对应 ─────────────────────────────────────────

  const mappingRows = [
    ['1 User Message',       '3 信任序 / 1 安全边界',       'api/ 接入'],
    ['2 Runtime Context',    '3 信任序',                    'api/schemas.py + tools/runtime_context.py'],
    ['3 Route Plan',         '4 工具白名单',                'tools/planning.py'],
    ['4 Tool Calling',       '4 工具白名单 / 2 HITL 边界',   'tools/'],
    ['5 ReAct',              '4 工具白名单(循环受约束) / 5 成本治理', 'tools/langchain_runtime.py'],
    ['6 Observation',        '3 上下文治理 / 1 安全边界',    'cost/ + hooks/ + context/'],
    ['7 Context Builder',    '3 上下文治理',                'context/builder.py'],
    ['8 Workflow + HITL',    '2 HITL 边界',                 'workflows/'],
    ['9 RAG',                '6 公开 Trace only(citation)', 'rag/ + knowledge/'],
    ['10 Degradation',       '7 降级不编造',                'agents/ + models/'],
    ['11 Trace + Eval',      '6 公开 Trace only / 5 成本治理', 'observability/ + evals/ + feedback/'],
    ['12 MCP Catalog',       '4 工具白名单(元数据声明)',      'mcp_catalog/catalog.py'],
  ];

  const mappingTable = `
    <div class="compare-card">
      <div class="compare-card-header" style="grid-template-columns: 1.6fr 1.8fr 2.2fr">
        <div class="compare-card-header-cell ai">核心概念</div>
        <div class="compare-card-header-cell frontend">对应不变量</div>
        <div class="compare-card-header-cell desc">对应目录</div>
      </div>
      ${mappingRows.map(([c, i, d]) => `
      <div class="compare-card-row" style="grid-template-columns: 1.6fr 1.8fr 2.2fr">
        <div class="compare-card-cell ai">${escHtml(c)}</div>
        <div class="compare-card-cell frontend">${escHtml(i)}</div>
        <div class="compare-card-cell desc">${escHtml(d)}</div>
      </div>`).join('')}
    </div>`;

  // ── 一句话记忆图 ─────────────────────────────────────────────────────────────

  const memoryRows = [
    ['1',  'User Message',       '"用户说啥都不可信"'],
    ['2',  'Runtime Context',    '"身份只认服务端注入"'],
    ['3',  'Route Plan',         '"模型只能在白名单里选工具"'],
    ['4',  'Tool Calling',       '"模型选工具，后端校验身份"'],
    ['5',  'ReAct',              '"reason → act → observe 循环"'],
    ['6',  'Observation',        '"压缩 + 扫注入再进上下文"'],
    ['7',  'Context Builder',    '"信任序 + 压缩 + 脱敏唯一出口"'],
    ['8',  'Workflow + HITL',    '"高风险动作暂停等审批"'],
    ['9',  'RAG',                '"检索 → 重排 → citation"'],
    ['10', 'Degradation',        '"超时不伪造，转人工"'],
    ['11', 'Trace + Eval',       '"落 Trace + 跑回归防退化"'],
    ['12', 'MCP Catalog',        '"菜单不是厨房，只声明不执行"'],
  ];

  const memoryTable = `
    <div class="compare-card">
      <div class="compare-card-header" style="grid-template-columns: 0.4fr 1.4fr 2.6fr">
        <div class="compare-card-header-cell desc">#</div>
        <div class="compare-card-header-cell ai">概念</div>
        <div class="compare-card-header-cell frontend">一句话记忆</div>
      </div>
      ${memoryRows.map(([n, c, m]) => `
      <div class="compare-card-row" style="grid-template-columns: 0.4fr 1.4fr 2.6fr">
        <div class="compare-card-cell desc">${escHtml(n)}</div>
        <div class="compare-card-cell ai">${escHtml(c)}</div>
        <div class="compare-card-cell frontend">${escHtml(m)}</div>
      </div>`).join('')}
    </div>`;

  const summaryBox = ruleBox('success',
    `<strong>学习路径建议</strong><br><br>
    <strong>先抓主线</strong>：1 User Message（不可信） → 2 Runtime Context（可信） → 3 Route Plan（白名单） → 5 ReAct（循环） → 7 Context Builder（治理出口） → 11 Trace+Eval（闭环）。<br><br>
    <strong>再补支线</strong>：6 Observation 是 ReAct 循环里的子治理；8 Workflow+HITL 是高风险分支；9 RAG 是知识增强分支；10 Degradation 是兜底分支；12 MCP Catalog 是能力声明层。<br><br>
    <strong>核心心法</strong>：<code>信任分层 + 白名单约束 + 循环治理 + 暂停审批 + 兜底降级 + 可观测可回归</code>。生产级 Agent 的所有设计都围绕这六条展开。`);

  return articleShell(t, `
    ${section('核心结论', conclusion)}
    ${section('12 个概念总览（按生命周期）', overviewTable)}
    ${section('底层骨架：信任序', trustOrderBox + trustTable)}
    ${section('1. User Message（用户消息）', userMsgBox)}
    ${section('2. Runtime Context（运行时上下文）', runtimeCtxBox + runtimeCtxBlock)}
    ${section('3. Route Plan（白名单路由）', routePlanBox + routePlanBlock)}
    ${section('4. Tool Calling（工具调用）', toolCallingBox + toolCallingBlock)}
    ${section('5. ReAct（推理-行动循环）', reactBox + reactBlock)}
    ${section('6. Observation（工具结果治理）', obsBox + obsFlowBlock)}
    ${section('7. Context Builder（上下文构建器）', ctxBuilderBox)}
    ${section('8. Workflow + HITL（状态机 + 人工审批）', workflowBox + workflowBlock)}
    ${section('9. RAG（检索增强生成）', ragBox)}
    ${section('10. Degradation（降级）', degradationBox)}
    ${section('11. Trace + Eval（可解释 + 可回归）', traceEvalBox)}
    ${section('12. MCP Catalog（能力目录）', mcpBox)}
    ${section('一次 /chat 的完整数据流', flowBox + flowBlock)}
    ${section('与 7 不变量 / 目录约束的对应', mappingTable)}
    ${section('一句话记忆图', memoryTable)}
    ${section('学习路径建议', summaryBox)}`);
}
