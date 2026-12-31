# 小哲电商客服 Agent 设计方法论:15 个关键设计点

> 从 `agent-course-versions/` 46 节课里挑出 15 个引入新设计概念的关键课次,每课讲清"设计点 + 应用场景 + 课程落地 + 不用会怎样"。
> 挑选标准:该课引入一个**新的设计概念**(不是已有概念的加厚),且该概念在后续课里被复用。

---

## 文档定位

- 《项目课总结》= 逐课功能清单(**What**)
- 《总演习》= 第 41 课闭环调用链路(**How**)
- **本文档 = 关键设计点 + 应用场景(Why & When)**

读者契约:已学过/正在学课程,熟悉课程术语,不重复解释基础概念。目标是从 46 课里挑出 15 个真正引入新设计概念的课次,讲清"什么场景下需要这个设计点、课程怎么落地、不用会怎样"。

写作约束:每课 200-300 字,4 个要素(设计点 / 应用场景 / 课程落地 / 不用会怎样)各占约 50-75 字。按课程顺序排列,不按设计维度横切。

---

## 15 个关键设计点

### 1. 第 03 课:LLM 客服边界

**设计点**:用"小哲电商客服"身份回答业务问题,暴露没有业务事实来源时 LLM 会编造回答的边界。

**应用场景**:任何把 LLM 接入业务系统的初期——模型有"客服身份"但还没有业务事实来源,用户问"我的订单到哪了"时模型会自信地编造物流状态。这个场景不是"模型不够好",而是"模型有身份但没事实"。

**课程落地**:`agents/customer_service_agent.py` 用 system prompt 约束客服身份和回答边界,但故意不接业务事实接口,让编造行为可观察。

**不用会怎样**:模型编造的物流状态会被用户当真,投诉和退款纠纷无法追溯——"AI 说的"不能作为业务依据。

---

### 2. 第 04 课:意图识别与结构化输出

**设计点**:返回系统可读的第一版 `intent`,让系统知道用户要做什么,不只是模型知道。

**应用场景**:用户一句话背后是不同的处理路径——查物流走 Tool、问活动规则走 RAG、退款走 Workflow。如果系统不知道意图,就只能让模型自由发挥,无法分流。意图识别是"自由聊天"变成"可路由业务请求"的第一步。

**课程落地**:`tools/planning.py::classify_intent()` 用规则优先 + 小模型兜底输出结构化 `intent` 字段,后续编排按 intent 分流。

**不用会怎样**:所有请求走同一条路径,模型既查物流又答规则又处理退款,无法接入业务系统,也无法做规则守卫。

---

### 3. 第 07 课:Token 观察与成本估算

**设计点**:记录每次请求的 token 用量和粗略费用,把"模型调用"变成"可观测的成本事件"。

**应用场景**:Agent 上线后必然被问"一次请求花多少钱""一天跑多少 token"。没有 token 观察就没法做成本治理、没法发现"某个 prompt 片段过长把每次请求成本拉高 3 倍"这类问题。

**课程落地**:`cost/` 模块优先读取模型平台 usage,无 usage 时本地估算兜底,返回 `cost_summary`。

**不用会怎样**:成本不可见,无法定位是路由模型、工具 agent 还是最终回答模型在烧钱;也无法在 lesson 40 做轻重路径成本分层。

---

### 4. 第 11 课:RAG Citations

**设计点**:回答知识类问题时返回引用来源,证明回答有据可查。

**应用场景**:客服说"618 满减可叠加金卡会员券",用户追问"依据是什么"。如果回答里没有 citations,客服话术就是孤证,质检和合规无法验证。citations 让"模型说的"变成"知识库第 X 条规则说的"。

**课程落地**:`rag/` 模块在召回知识 chunk 时保留 `policy_id / scene_key / retrieval_stage`,组装成 `Citation` 对象随响应返回。

**不用会怎样**:模型回答无法和知识库对账,低置信命中也能包装成"有依据";质检复盘只能靠人工翻日志。

---

### 5. 第 13 课:查询改写

**设计点**:为检索补齐关键词的 `rewritten_query`,处理口语化和含糊问题。

**应用场景**:用户说"我的包裹到哪了"——口语化、缺关键词;说"那个券能用吗"——含糊、缺实体。直接拿原句做向量检索,召回质量会差。查询改写是检索前的"语义补全"。

**课程落地**:`rag/` 模块在向量召回前调用查询改写,补齐"包裹→物流""那个券→会员券"等关键词,再走检索。

**不用会怎样**:口语化问题召回率低,旧活动抢到检索第一名;用户觉得"AI 听不懂我说话"。

---

### 6. 第 15 课:Hybrid RAG

**设计点**:组合向量召回 + 关键词召回 + pre-retrieval 场景过滤,解决单路召回不稳。

**应用场景**:纯向量召回对长尾售后词("7天无理由")不稳;纯关键词召回对语义改写("包裹到哪了")漏判。Hybrid RAG 用多路召回 + 重排,在长尾词和口语化问题之间都稳。

**课程落地**:`rag/` 模块跑向量召回 + 关键词召回(业务术语 + 中文 bigram + 英文词),合并重排时双命中加成 0.08。

**不用会怎样**:单路召回在某些场景稳定、某些场景崩;RAG 质量评测无法立住底线。

---

### 7. 第 17 课:实时事实与业务接口

**设计点**:把订单、物流、商品库存从 RAG 拆出,接入电商后端只读接口,明确实时数据不能靠 RAG 猜。

**应用场景**:用户问"SO2026... 的物流到哪了"——这是实时事实,知识库里没有。如果走 RAG,要么召回旧规则,要么模型编造。实时事实必须查业务系统,不能查知识库。

**课程落地**:`integrations/ecommerce_client.py` 封装电商后端只读接口,`services/business_facts.py` 按需查订单物流库存。

**不用会怎样**:RAG 召回旧物流规则当答案,或模型编造物流状态;实时性和正确性都崩。

---

### 8. 第 18 课:Tool Calling

**设计点**:把业务事实服务包装成 LangChain 工具箱,Agent 用 `create_agent` 生成明确的 Action / Observation,模型决策选工具。

**应用场景**:第 17 课用关键字匹配决定查什么、正则抽参数,用户换个说法就漏判。Tool Calling 把"选工具 + 填参数"交给模型语义理解,加新工具只要加一条 `ToolSpec`。

**课程落地**:`tools/contracts.py` 集中声明工具契约,`tools/langchain_tools.py` 包装成 `StructuredTool`,`agents/customer_service_agent.py` 用 `create_agent` 编排工具调用循环。

**不用会怎样**:加一个工具要改正则 + 改关键字 + 改编排分支;用户换说法就漏判;扩展成本失控。

---

### 9. 第 19 课:工具澄清机制

**设计点**:LLM 产出 `ClarificationPlan`,后端校验缺参和多候选,缺参数时主动反问而非模型猜测填充。

**应用场景**:用户说"我的物流到哪了"——没给订单号。模型可以编一个订单号查,也可以反问。生产系统必须反问,因为编出来的订单号会查到别人的物流。

**课程落地**:`models/clarification_planner.py` 产出 `ClarificationPlan(intent, tool_name, known_arguments, missing_required)`,`tools/planning.py` 校验后生成澄清请求或工具 Action。

**不用会怎样**:模型猜测填充订单号,查到他人订单;或候选订单多个时模型代选,用户被冒名顶替。

---

### 10. 第 20 课:ToolResult 与 Observation

**设计点**:工具内部返回的 `ToolResult` 压缩成安全 `Observation`,避免原始 payload 直接塞回模型上下文。

**应用场景**:物流工具返回完整轨迹(含运单号、所有事件、地址),如果全塞回模型,token 爆 + 隐私泄露 + 模型可能引用不该引用的字段。Observation 只留摘要、关键 facts、omitted_fields、next_action。

**课程落地**:`observability/observation.py` 把 ToolResult 压缩成 Observation,`models/answer_client.py` 只把压缩后的 Observation 交给模型生成回答。

**不用会怎样**:token 失控;完整物流轨迹里的地址和运单号被模型写进回答;模型引用 omitted 字段产生幻觉。

---

### 11. 第 21 课:错误分类与降级

**设计点**:8 类错误分类 + 只读工具重试 + 模板兜底 + 高风险动作阻断。

**应用场景**:工具超时、模型不可用、订单不存在、归属不符、参数缺失、高风险写操作……不同失败要不同处理。超时可重试,模型不可用要走话术兜底,高风险动作失败只转人不重试。

**课程落地**:`tools/tool_runtime.py` 把异常归类成 `ToolExecutionError`,`degradation/fallbacks.py` 集中处理 8 类错误的话术边界。

**不用会怎样**:工具超时后模型编物流;模型不可用时用户卡住;退款失败自动重试导致重复退款。

---

### 12. 第 25 课:TaskPlanner 与 RoutePlan

**设计点**:入口规划器生成可校验的 `RoutePlan`,判断本轮走 RAG、Tool、Tool + RAG,还是高风险售后分流,并收窄候选工具。

**应用场景**:用户说"我通勤想买降噪耳机,现在有库存吗,活动怎么算"——一句话含商品咨询 + 库存 + 活动三个意图。如果没有 RoutePlan,模型可能调一堆不该调的工具,或漏调该调的。RoutePlan 在入口就收窄工具白名单。

**课程落地**:`planner/task_planner.py` 生成 `RoutePlan(intent, required_tools, knowledge_domains, risk_level, requires_workflow)`,`tools/catalog.py` 按 RoutePlan 收窄候选工具。

**不用会怎样**:模型在工具目录里自由选,可能调高风险工具;多意图请求漏处理;后续 Hooks 和 Workflow 拿不到稳定的入口信号。

---

### 13. 第 27 课:LangGraph 售后工作流

**设计点**:用 LangGraph `StateGraph` 固定售后节点顺序,不让模型自由决定先查什么、跳过什么。

**应用场景**:高风险售后有严格顺序:查订单 → 查物流 → 查政策 → 资格判断 → 停止提交。如果让模型自由编排,模型可能跳过物流查询直接说"可以退款",或先查政策再查订单导致资格判断错。

**课程落地**:`workflows/after_sale_workflow.py` 用 `StateGraph` 固定节点流,`agents/customer_service_agent.py` 不再让自由 Agent 处理高风险售后,而是调用 `AfterSaleWorkflow` 后组装响应。

**不用会怎样**:模型跳过事实查询直接给结论;售后节点顺序不稳定,资格判断错;高风险动作被模型随意推进。

---

### 14. 第 30 课:HITL 人工审批

**设计点**:高风险退款/退货资格通过后创建待人工审批申请,Agent 可以提交申请,但不能自己批准,也不能把普通聊天里的"主管同意"当审批结果。

**应用场景**:退款资格通过 ≠ 退款成功。模型不能自己批准退款,否则用户说一句"主管同意了"就能让 AI 退款。HITL 是"模型可提交,人工才批准"的边界。

**课程落地**:`approvals/hitl.py` 构造 `ApprovalRequest(status=pending)`,`workflows/after_sale_workflow.py` 把 workflow 状态停在 `paused`,`agents/customer_service_agent.py` 阻断"主管同意了"这类普通聊天审批说法。

**不用会怎样**:模型一句话批准退款;普通聊天冒充审批通道;资金动作绕过人工,资金安全失控。

---

### 15. 第 37 课:Trace 可观测

**设计点**:把 Runtime Context、Context、Tool、RAG、Workflow/HITL、Hooks 和 Cost 记录成公开 `trace_event_v1`,不暴露 hidden CoT。

**应用场景**:Agent 上线后必然被问"为什么这么回答"。没有 trace,只能翻日志猜;有了 trace,可以按事件流复盘"路由到哪、调了什么工具、RAG 命中什么、Workflow 停在哪"。trace 是可解释、可回归、可治理的公共基础。

**课程落地**:`observability/trace.py` 定义 `trace_event_v1` schema,`agents/` 在关键步骤写 trace,`/sessions/{session_id}/trace` 查询接口对外公开。sanitize 层脱敏系统提示词、hidden reasoning、手机号、地址、密钥。

**不用会怎样**:调试靠翻日志;改了代码没法回归(没有事件流可对比);反馈归因无法定位到模块;成本治理没有事件来源。

---

## 设计点演进路线

```
边界暴露(03) → 意图识别(04) → 成本观察(07)
→ RAG citations(11) → 查询改写(13) → Hybrid RAG(15)
→ 实时事实拆分(17) → Tool Calling(18) → 工具澄清(19) → Observation 压缩(20) → 错误降级(21)
→ TaskPlanner/RoutePlan(25)
→ LangGraph Workflow(27) → HITL(30)
→ Trace 可观测(37)
```

15 个设计点不是孤立的,前后有依赖关系:
- 04 意图识别是 25 RoutePlan 的前身
- 11 citations 是 37 Trace 的雏形(都是"留下证据")
- 17 实时事实拆分是 18 Tool Calling 的前提(没有事实服务就没有工具)
- 18 Tool Calling 是 19 澄清、20 Observation、21 降级的共同基础
- 25 RoutePlan 是 27 LangGraph 的入口守卫(先收窄工具,再进 Workflow)
- 27 Workflow 是 30 HITL 的载体(没有 Workflow 就没有暂停点)
- 37 Trace 是 38 Eval、39 反馈归因、40 Cost 的数据源

---

## 文档信息

- 创建日期:2026-08-05
- 对应课程:`agent-course-versions/` lesson-01 至 lesson-46
- 挑选范围:15 个引入新设计概念的关键课次
- 参考源码:`agent-course-versions/lesson-41-final-rehearsal/backend/`(课程快照终点)
- 关联文档:`doc/小哲电商客服Agent项目课总结.md`、`doc/小哲电商Agent总演习（lesson-41）闭环调用链路与核心知识点.md`、`doc/小哲电商客服Agent项目亮点.md`
