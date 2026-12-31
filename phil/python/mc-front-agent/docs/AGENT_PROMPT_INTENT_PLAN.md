# Agent Prompt / 意图 / RAG 增强规划

> mc-front-agent 在 prompt 工程、意图识别、结构化输出、RAG 引用、查询改写五个方向上的下一步规划。
>
> 状态:规划中 · 2026-08-05 · 不含实现细节,待逐项设计

## 一、背景

当前项目已是 Level 1 agent(详见 `AGENT_EVOLUTION.md`):

- `agent_service._loop` 跑 LLM tool-calling 循环,4 个工具,3 轮上限
- RAG 检索走 Dify 知识库(`services/dify_knowledge.search`)
- chat 模式有 `__SOURCES__` 事件,analyze 模式没有
- system prompt 在 `agent_service.py` 里硬编码,没有项目边界声明

待补 5 项:

1. system prompt 约定项目边界
2. 意图识别
3. 结构化输出
4. RAG Citations
5. 查询改写

## 二、五项规划

### 2.1 system prompt 约定项目边界

**目标**:让 LLM 明确"前端问题诊断助手"的能力边界,拒答超范围请求,约束工具使用条件。

**现状**:
- `ANALYZE_SYSTEM_PROMPT` / `CHAT_SYSTEM_PROMPT` / `CHAT_GENERIC_PROMPT` 三段硬编码在 `agent_service.py:34-73`
- 工作流程描述笼统("先看请求快照是否足够"),没有"什么该答/什么不该答"的边界
- LLM 可能接受"帮我修改后端代码""写个测试用例"等超范围请求

**初步方向**:
- prompt 里加【项目边界】段:本系统只处理前端问题诊断(页面报错、网络请求异常、样式错乱、白屏、性能问题),不处理后端业务逻辑、不写测试、不改后端代码
- 加【工具使用条件】段:每种工具的触发条件(如"500 类问题优先 `replay_request`","白屏/JS 报错优先 `capture_console`")
- 加【输出规范】段:诊断结论用 Markdown,工具调用前先用一句话说明意图

**未决问题**:
- 边界是"软拒答"(提示超范围后仍尽力答)还是"硬拒答"(直接拒绝)?
- 是否需要在 prompt 里加入项目业务上下文(如"这是一个电商前端")?
- 三段 prompt(analyze / chat / generic)是否要合并成一个带变量的模板?

### 2.2 意图识别

**目标**:用户消息进来先分类,分流到不同处理路径,降低单 prompt 的复杂度。

**现状**:
- chat 模式只根据"是否有诊断上下文"分两路(`CHAT_SYSTEM_PROMPT` vs `CHAT_GENERIC_PROMPT`,见 `agent_service.py:217`)
- 没有区分"诊断追问" vs "通用前端问答" vs "闲聊"
- 通用问答也会触发工具调用,有时不必要(用户问"React useEffect 怎么用"不需要 `capture_console`)

**初步方向**:
- 在 `_loop` 之前加一步意图分类:LLM 单次调用返回 `{intent: "diagnosis_followup" | "general_fe" | "chitchat" | "out_of_scope"}`
- `diagnosis_followup`:走当前 chat 流程(可调工具)
- `general_fe`:不调工具,纯 RAG + LLM 答
- `chitchat`:简短回复,不走 RAG
- `out_of_scope`:返回边界提示(呼应 2.1)

**未决问题**:
- 意图分类用单独 LLM 调用(多一次往返)还是用 tool_calling 让 LLM 自己判断?
- 分类粒度多细?(只分 4 类?还是再加 React / Vite / 网络 / 样式 等子类?)
- 误判时如何回退?(用户说"这个 React 项目"被识别成 `general_fe` 但其实想诊断)
- `analyze` 模式是否也要意图识别?(它是入口,默认就是诊断,可能不需要)

### 2.3 结构化输出

**目标**:诊断结论从纯文本升级为结构化 JSON,前端可分段渲染(问题 / 原因 / 建议 / 下一步)。

**现状**:
- `analyze` 模式 `diag_session.diagnosis` JSON 字段里只存 `{diagnosis: "纯文本", suggestions: [], tool_calls_count, mode, status}`(见 `agent_service.py:188-194`)
- 前端 `ChatMessageList.tsx` 只渲染纯文本 + 工具调用卡片 + 引用来源卡片,没有"问题 / 原因 / 建议"分段
- LLM 输出靠 prompt 里"用 1. 2. 3. 分点"约束,不稳定

**初步方向**:
- 定义 `DiagnosisReport` schema:`{problem: str, root_cause: str, suggestions: [{title, detail}], next_step: str, severity: "low"|"medium"|"high"}`
- prompt 要求 LLM 输出 JSON,或用 tool_calling 强制 schema
- 前端按 schema 分段渲染,每段独立样式

**未决问题**:
- 用 JSON mode(GLM 是否支持?)还是 tool_calling 强制 schema?
- 旧诊断数据如何兼容?(`diagnosis` 字段从 str 升级为 object,前端容错?)
- chat 模式追问是否也要结构化?(可能过度,追问保持纯文本?)
- 结构化输出与工具调用的关系:LLM 是否在调完工具后再结构化输出?

### 2.4 RAG Citations

**目标**:LLM 回答中明确标注引用来源,前端渲染可点击的引用标记(如 `[1][2]`)。

**现状**:
- chat 模式有 `__SOURCES__` 事件,但只是把检索到的 chunks 列出来,LLM 回答里没有 inline 引用
- 前端 `SourcesCard`(`ChatMessageList.tsx:137-168`)单独展示来源列表,与正文无关联
- analyze 模式没有 `__SOURCES__` 事件(`agent_service.py:188` 末尾没 emit)

**初步方向**:
- 检索后给每个 chunk 编号 `[1] [2] [3]`
- prompt 里把 chunks 用 `[1] xxx [2] xxx` 形式喂给 LLM
- 要求 LLM 在回答中引用时用 `[1][2]` 标记
- 前端正则提取 `[n]` → 高亮 + hover 展示对应 chunk
- analyze 模式也补 `__SOURCES__` 事件

**未决问题**:
- 引用编号是 LLM 自己生成还是后端正则替换?
- 引用是否要可点击跳转到原文?(需 chunk 持久化 URL?Dify 知识库是否暴露?)
- 严格度:LLM 没标注引用时是否要求重写?
- 与 2.3 结构化输出冲突时优先级?(结构化 JSON 里嵌入 `[1]` 标记?)

### 2.5 查询改写

**目标**:用户追问经常是"那个怎么修?"这种指代不清的句子,改写成完整查询再走 RAG,提升检索召回。

**现状**:
- chat 模式 `_retrieve_for_chat(message)`(`agent_service.py:99-105`)直接用原始 message 检索
- 用户问"那个接口呢"时,检索拿不到有用结果
- 多轮对话中"它""这个"等代词没有消解

**初步方向**:
- 在 `_retrieve_for_chat` 之前加一步查询改写:LLM 看对话历史 + 当前问题,输出改写后的查询(完整、含关键词)
- 改写后查询用于 RAG 检索,但 LLM 看到的仍是原始 message(避免上下文污染)
- 可选:把改写后的查询展示给用户("已搜索: xxx")

**未决问题**:
- 每次 chat 都改写?还是只在检索召回 0 条时改写?(成本 vs 召回)
- 改写用单独 LLM 调用还是和意图识别合并?(省一次往返)
- 是否需要多查询融合(multi-query:生成 3 个改写,检索后合并去重)?
- 改写失败时(如 LLM 输出乱码)如何回退?

## 三、依赖与优先级

```
1 (prompt 边界) ──┐
                 ├──→ 2 (意图识别) ──→ 3 (结构化输出)
4 (Citations) ───┘                    ↑
                                      │
5 (查询改写) ──────────────────────────┘
```

- 1 是基础,影响所有后续(没有边界声明,意图识别分类标准也不可靠)
- 2 依赖 1(意图分类要和 prompt 边界一致)
- 3 相对独立,可单做(但与 4 在渲染层有交叉)
- 4 相对独立,可单做
- 5 依赖 2(改写前要先判断是否需要 RAG,避免闲聊也改写)

**建议顺序**:`1 → 4 → 5 → 2 → 3`

| 顺序 | 项 | 改动范围 | 风险 |
|---|---|---|---|
| 1 | prompt 边界 | `agent_service.py` 三段 prompt + 可能抽到独立文件 | 低,纯文本改动 |
| 2 | RAG Citations | `agent_service._build_kb_context` + prompt + 前端 `ChatMessageList` | 中,涉及前后端联动 |
| 3 | 查询改写 | `agent_service._retrieve_for_chat` 前加一步 | 中,多一次 LLM 调用 |
| 4 | 意图识别 | `agent_service.run_agent_chat` 入口分流 | 中高,改变主流程 |
| 5 | 结构化输出 | `agent_service` 输出层 + 数据库 schema + 前端渲染 | 高,涉及数据兼容 |

## 四、未决问题汇总

需要在逐项设计阶段拍板的:

1. **边界严格度**(2.1):软拒答 vs 硬拒答?
2. **业务上下文**(2.1):是否在 prompt 里加入项目业务上下文?
3. **意图分类粒度**(2.2):4 类够用?还是要细分技术栈?
4. **意图识别实现**(2.2):单独 LLM 调用 vs tool_calling 自判?
5. **结构化 schema 形态**(2.3):JSON mode vs tool_calling?旧数据兼容策略?
6. **结构化范围**(2.3):chat 追问是否也结构化?
7. **引用编号生成方**(2.4):LLM 自标 vs 后端正则?
8. **引用严格度**(2.4):LLM 没标注时是否重写?
9. **改写触发**(2.5):每次都改写 vs 按需?
10. **改写与意图合并**(2.5):能否省一次 LLM 往返?
11. **multi-query**(2.5):是否需要多查询融合?
12. **范围与节奏**:5 项一起做?还是分批?每批边界?

## 五、与已有文档的关系

- `AGENT_EVOLUTION.md`:Level 1 → Level 2 的工具池扩充路径。本规划的 5 项不扩工具池,但在 prompt / 检索层把 Level 1 的能力榨干,是 Level 2 之前的"横向加深"。
- `ARCHITECTURE.md` 第六节:RAG 检索现状。本规划 2.4 / 2.5 直接影响该节描述。
- `GAPS.md`:列了"未挂鉴权""CORS 太松"等生产缺口,与本规划无重叠。
- `docs/superpowers/specs/2026-07-06-level1-agent-design.md`:Level 1 升级的设计 spec,本规划是它的下一轮迭代输入。

## 六、下一步

逐项进入 brainstorming → spec → plan → 实现。建议从 2.1(prompt 边界)开始,它最轻、影响最广。
