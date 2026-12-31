# 小哲电商客服 Agent：生产经验评估

本文档对 `lesson-41-final-rehearsal` 这套课程代码做"能不能当生产经验"的诚实评估，区分可直接迁移的设计思想与课程脚手架。

> 用途：简历撰写、技术方案评审、面试准备。原则是——**说"我懂这套工程范式"可以，说"我部署过生产 LLM Agent"不行**。

---

## 一、可以直接迁移到生产的设计思想（真骨架）

这些是从课程里沉淀出来的硬通货，写在简历/技术方案里不会被资深面试官挑刺。

| 模式 | 为什么是生产级 |
|---|---|
| **上下文信任序** `runtime_context > tool_fact > memory > history > user_input` | 用户自称不能覆盖系统事实——所有客服/助手类 Agent 的金科玉律 |
| **HITL + checkpoint + resume_token + 冻结字段复核 + 幂等键** | 资金/退货类高风险动作的工程范式。幂等键复用 request_id、business_recheck 漂移检测，这些细节就是生产里被血泪教训出来的 |
| **RoutePlan 白名单 + 工具执行前参数二次校验** | 不让 LLM 在 create_agent 里偷偷改 order_id——双层守卫是 OpenAI Tool Use 出来后大家踩坑的总结 |
| **5 类边界意图规则守卫覆盖模型路由** | 退款/安全/降级不交给模型决策——合规和权限边界，生产里没人敢让模型自己决定能不能退款 |
| **来源污染检查（prompt injection 防御）** | 不把攻击原文写入 Trace，tainted 替换——这是真实攻击面 |
| **公开 Trace only，不暴露 hidden CoT** | `reasoning_view` 控制返回——这是 Anthropic/OpenAI 推 extended thinking 后的标准做法 |
| **反馈 → 失败归因 → 回填回归 case 闭环** | 用户负反馈沉淀成 case 防退化——比单纯堆 LLM-as-judge 更可追溯 |
| **证据门（evidence_gate）放在 RAG 检索之前** | 用户提"隐藏券"直接 block，不浪费 embedding 调用——成本和正确性双赢 |
| **成本治理三条不变量**（不跳业务事实 / 不跳 HITL / 不是 FinOps 系统） | 把"成本优化不能越权"作为不变量写死，比加几个 token 计数器深刻 |
| **`course_today()` 可覆盖的课程快照日期** | 让回归 case 不随机器日期漂移——生产里对应"时间冻结测试" |

---

## 二、课程脚手架，不能直接说成生产经验

这些在简历或方案评审里如果说"做过"，会被追问穿。

| 课程实现 | 生产对应物 | 差距 |
|---|---|---|
| `SESSION_MEMORIES / WORKFLOW_CHECKPOINTS / COMMON_HIT_CACHE` 全是进程内 dict | Redis + 持久化 workflow engine（Temporal / Conductor / 自研 + Postgres） | 单进程崩了全丢，无法水平扩展 |
| LangGraph 编译图直接 `invoke`，进程内 | 真正的 workflow engine 要支持长任务、补偿、Saga、跨节点恢复 | 课程图是"玩具状态机"，没经过 100w+ workflow 压测 |
| `runtime_user_id` 从请求体直接读 | OAuth2/JWT + RBAC + 服务间 mTLS | 没有真实鉴权链路 |
| 模拟审批 `approved` 直接改 workflow.status | 真实要接审批中心 / 工单系统 / 资金系统回调 | 没有真实资金系统对接 |
| 13 条 cases.yml 静态评测 | 线上要 LLM-as-judge + 在线监控 + A/B + 影子流量 + 告警 | 评测覆盖率远远不够 |
| `trace_store` 是 `list[TraceEvent]` | OpenTelemetry / Jaeger / Loki + 采样率 | 没有真实可观测性栈 |
| Hooks 写死在代码里 | 多租户可配置 hook、热加载、版本化 | 课程是单租户硬编码 |
| `course_seed_mirror` 离线事实镜像 | 灰度发布 / 数据回放 / 流量录制 | 课程只是开关，不是真影子流量 |
| `LocalTokenEmbeddings` 256 维字符向量 | 离线测试用 fixture / golden file | 课程替身在生产没有对应物 |

---

## 三、可以用作"我做过、我懂"的部分

面试或方案评审里**可以这样说**（且站得住）：

> 我在一个客服 Agent 项目里实现了 Tool + RAG + Workflow/HITL 的闭环。其中 Tool 调用做了 RoutePlan 白名单 + 执行前参数二次校验，防止 LLM 在 create_agent 内改写参数；退款这种高风险动作用 LangGraph 状态机 + checkpoint + resume_token + 冻结字段复核 + 幂等键做 HITL；RAG 部分做了向量 + 关键词混合召回 + 轻量 reranker + 证据门（用户提"隐藏券"直接 block 在检索之前）；上下文构建有明确的信任序，用户自称不能覆盖 Runtime Context 或审批状态；Trace 是公开 only schema，不暴露 system_prompt / hidden reasoning；反馈走失败归因 → 回填回归 case 的防退化闭环。

这段话每一条都对应代码，**面试官追问实现细节能答上来**。

---

## 四、不可以说成"生产经验"的部分

- 不要说"我做过生产级 workflow engine" —— 做的是 LangGraph 玩具图
- 不要说"我做过 LLM 可观测性平台" —— 做的是 in-memory trace list
- 不要说"我做过 FinOps 成本系统" —— 课程自己也写了 `not_finops_or_billing_system`
- 不要说"我做过线上评测/监控" —— 13 条静态 case 不算

---

## 五、建议的诚实表达

如果是要写进简历/答辩，建议这样切：

> 在课程项目中**完整实现**了一个客服 Agent 的工程骨架，覆盖 Tool Calling、混合 RAG、LangGraph HITL workflow、Resume/幂等、降级、安全拒绝、公开 Trace、Eval 回归、失败归因闭环、成本治理。**工程骨架**对标生产设计（信任序、RoutePlan 双层守卫、HITL 三件套、证据门、Trace 不暴露 CoT），但状态层用的是进程内实现，不是真实生产部署。

这样既体现了**知道生产应该长什么样**，又不夸大**实际部署规模**。资深面试官会更欣赏这种诚实——比"全栈 LLM Agent 平台"那种简历话术可信得多。

---

## 六、一句话总结

**骨架是真的，肌肉（持久化、可观测、鉴权、压测）是课程的**。

说"我懂这套工程范式"可以，说"我部署过生产 LLM Agent"不行。
