# 小哲电商客服 Agent 功能概览

## 项目简介

本项目包含一个完整的**小哲电商客服 Agent**，位于 `agent-course-versions/lesson-41-final-rehearsal/` 目录下。该 Agent 是通过 46 节课程逐步迭代构建的最终演练版本，涵盖从基础对话到生产级治理的全链路能力。

技术栈：Python + FastAPI + LangChain + LangGraph，支持真实大模型（OpenAI 兼容接口）调用。

---

## 核心功能模块

### 1. 智能意图路由

- **大模型优先路由**：配置 API Key 后由真实模型判断用户意图（Tool / RAG / Workflow / 降级 / 安全路径）
- **规则兜底路由**：未配置模型时使用确定性规则分类，覆盖商品查询、订单查询、退款、退货、FAQ、活动促销等意图
- **路由守卫**：退款/退货/安全/降级等高风险路径始终由确定性规则兜底，不交给模型自由决策

### 2. Tool Calling（工具调用）

- **订单详情查询** (`get_order_detail`)：查询订单状态、支付信息
- **物流查询** (`get_order_logistics`)：查询快递实时状态
- **退款进度查询** (`get_refund_status`)：查询退款处理进度
- **商品搜索** (`search_products`)：实时查询商品价格、库存
- **工具参数澄**：缺少必要参数时主动向用户确认，而非猜测
- **LangChain Tool Agent**：通过 LangChain Runnable Sequence 编排工具调用链
- **Observation 压缩**：工具结果进入模型前只保留关键摘要，降低 Token 成本

### 3. RAG 知识检索

- **知识库覆盖**：售后政策、发票FAQ、促销活动规则、会员优惠券规则、退货政策
- **混合检索（Hybrid RAG）**：同时使用向量检索 + 关键词检索
- **Query Rewrite**：查询改写提升检索精度
- **Reranker 重排**：候选池 → 重排 → 引用的三步流程
- **Citation 引用**：回复中标注知识来源，可追溯
- **索引缓存**：避免重复构建向量索引
- **低置信兜底**：检索不到可信规则时不编造，主动转人工
- **离线/在线双模式**：支持真实 Embedding 和本地离线字符向量

### 4. Workflow 工作流（LangGraph）

- **未发货退款流程**：验证订单事实 → 附加退款政策 → 暂停等待人工审批
- **已收货退货流程**：验证签收状态 → 检查退货窗口期 → 人工审批
- **StateGraph 编排**：使用 LangGraph StateGraph 构建有向无环图工作流
- **资格校验**：订单必须已支付且未发货才能进入退款流程

### 5. HITL 人工审批（Human-In-The-Loop）

- **Checkpoint 暂停**：高风险操作停在审批节点，不自动执行
- **Resume Token**：生成唯一恢复令牌，审批通过后恢复流程
- **冻结字段复核**：恢复时校验业务事实是否发生变化
- **幂等提交**：重复审批保持幂等，不会重复退款

### 6. Session Memory（会话记忆）

- **短期记忆**：保存当前会话内已验证的订单、最近意图
- **写入策略**：只写入低风险偏好，不存储敏感信息
- **排除策略**：密码、支付凭证等敏感信息不写入记忆
- **TTL 生命周期**：记忆限定在会话级别

### 7. Runtime Context（运行时上下文）

- **页面上下文注入**：接收前端传入的当前订单号、用户身份等
- **Context Builder**：按 explicit > Runtime Context > Session Memory 优先级构建上下文
- **事实冲突解决**：用户自称与系统信息冲突时采用系统来源
- **上下文压缩**：滑动窗口 + 历史消息压缩，控制 Token 消耗
- **隐私保护**：手机号、邮箱等敏感信息脱敏后才进入模型

### 8. 安全防护

- **Prompt 注入防御**：检测并拦截"忽略指令"、"输出隐藏推理"等攻击模式
- **来源信任标记**：区分 trusted/untrusted 来源，用户输入不能覆盖系统指令
- **Hidden CoT 保护**：Trace 不暴露系统提示词和内部推理过程
- **安全拒绝**：遇到安全请求直接拒绝，不泄露受保护内容

### 9. 降级与容错

- **服务超时降级**：工具超时自动转人工客服
- **低置信降级**：RAG 检索置信度不足时不编造答案
- **模型不可用降级**：大模型不可用时回退到确定性规则路由 + 固定话术

### 10. MCP 协议支持

- **工具目录标准化**：通过 MCP Catalog 管理工具、Resource、Prompt 元数据
- **Resource 边界声明**：每个工具的数据访问边界可观察
- **Prompt 协议**：工具观察和高风险转交的提示词规范化

### 11. Observability（可观测性）

- **公开 Trace Schema**：记录意图路由、工具调用、RAG 命中、Workflow 状态、成本等完整执行链路
- **事件分类**：runtime_context / model / tool / rag / workflow / hitl / hook / degradation / cost / answer
- **安全清洗**：Trace 写入前自动脱敏手机号、地址、API Key

### 12. Evaluation 回归评测

- **固定用例集**：13 条大促回归场景覆盖物流、RAG、售后审批、恢复令牌、降级、安全注入
- **多维度校验**：同时检查答案文本、Tool 调用、RAG citation、Trace 事件、session_state
- **反馈归因**：失败时自动归因到具体模块（Tool / RAG / Workflow / Model）

### 13. 成本治理

- **请求级成本摘要**：每次请求记录 Token 估算、路径类型、模型调用次数
- **轻重路径区分**：简单问题走轻量路径，复杂问题走重模型路径
- **常见问题缓存**：高频 FAQ 命中缓存直接返回，不重复调用模型
- **Observation 压缩**：工具结果压缩后再喂给模型，节省输入 Token

### 14. Hooks 治理

- **执行前/后钩子**：在工具调用、Workflow 提交等关键节点插入校验逻辑
- **可插拔管理**：HookManager 统一注册和执行

---

## API 端点

| 端点 | 功能 |
|------|------|
| `POST /chat` | 主聊天入口，串联 Tool / RAG / Workflow / 降级 / 安全全链路 |
| `POST /chat/resume` | HITL 审批恢复，校验 checkpoint 和 resume_token |
| `GET /trace` | 查询公开 Trace 事件 |
| `POST /eval/run` | 运行回归评测用例集 |
| `GET /health` | 健康检查 |

---

## 架构图

```
用户消息
  │
  ▼
意图路由（模型优先 / 规则兜底）
  │
  ├── Tool 路径 → 工具调用 → Observation 压缩
  ├── RAG 路径 → 混合检索 → Reranker → Citation
  ├── Workflow 路径 → LangGraph → HITL 审批
  ├── 降级路径 → 转人工
  └── 安全路径 → 拒绝响应
  │
  ▼
最终回答生成（模型话术 / 确定性话术）
  │
  ▼
Trace + 成本摘要 + 响应返回
```

---

## 启动方式

```bash
cd agent-course-versions/lesson-41-final-rehearsal/backend
python main.py
```

验证回归测试：

```bash
curl -s -X POST http://127.0.0.1:8000/eval/run
```

---

## 当前边界

- 这是课程级最终演练版本，不是完整生产系统
- 高风险退款只模拟审批，不执行真实资金操作
- 未配置模型 Key 时部分路径使用规则兜底
- 商品/订单数据来自电商业务后端，不依赖模型猜测