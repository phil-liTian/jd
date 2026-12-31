# 多业务排障知识通道（方案 A）设计

## 背景

运营已有（或将有）各业务的 Markdown 排障材料：主流程、经验事例、FAQ/「设计如此」规则。目标是让车场、用户中心、券中心、MA 等业务在**同一套排障骨架**下更高效（少绕弯 + 更准），且知识按业务隔离。

现有系统已具备按 `businessTag` 注入知识的三通道，无需新建结构化知识集合即可落地。

## 目标

- 统一排障流程不变：`start → SSE → MEMORY → ReAct 查证 → 结论 → IDLE 可追问`
- 各业务知识**分库分配置**：互不串入全局 Master Prompt
- 文档按类型拆入现有三通道 + 历史案例沉淀，提升轮次效率与分类准确度
- 一期以**配置与内容运营为主**，尽量零改代码（或仅做非阻断的告警/文档）

## 非目标

- 不新建 `mc_business_knowledge` 结构化集合（方案 B，二期可选）
- 不做按业务独立的编排 Agent / 工作流引擎
- 不把长文整份塞进 `systemPromptSuffix`
- 不修改工具层截断阈值、不回退 AGENTS.md 已定清洗策略

## 方案选择

| 方案 | 说明 | 结论 |
|---|---|---|
| **A. 现有三通道** | `systemPromptSuffix` + `businessRulesMd` + 每业务 `difyDatasetId`；`FaultHistory` 继续自动沉淀 | **本期采用** |
| B. 结构化知识库 | Mongo 存 PLAYBOOK/CASE/FAQ，按 tag 召回 | 二期可选；本期不做 |
| C. 业务专用 Agent | 每业务独立编排 | 拒绝：破坏统一骨架、维护成本高 |

## 统一排障骨架（不变）

```text
POST /start → GET /events(SSE)
  → MEMORY_LOAD（按 businessTags 注入背景知识）
  → ReAct：THOUGHT → query_data_sources / ask_user / check_server_health → OBSERVATION
  → CONCLUSION（FaultCategory + 置信度）→ 可选 Dify 低置信兜底
  → IDLE（可 POST /answer 追问，带 conversationHistory）
```

差异只在：**按 `businessTag` 注入的提示词后缀、规则、知识库、插件列表**。

## 知识通道映射

| 原文类型 | 写入位置 | 规模建议 | 注入时机 |
|---|---|---|---|
| 怎么查（路径/参数/数据源优先级/插件顺序） | `mc_business_config.promptOverrides.systemPromptSuffix` | 单业务约 800～1500 汉字；多业务并行合计尽量 ≤2500～3000 | **每轮**系统提示词（`PromptMiddleware`） |
| 规则/状态机要点/错误码摘要 | `mc_business_config.businessRulesMd` | ≤2000 字，用 `##` 分节 | **首轮** MEMORY Layer1（超长按 section 粗裁） |
| 长流程全文、经验事例、FAQ/设计如此 | 该业务独立 Dify Dataset → `difyDatasetId` | 原文可长；切成 300～800 字段入库 | MEMORY Layer2 + 低置信兜底（单段≤1000，合计≤3000） |
| 线上高置信结论 | `mc_fault_history`（系统自动） | Top3 摘要 | MEMORY Layer3 |
| 业务专有接口 | `mc_business_plugin` | 描述清晰、参数完整 | 提示词追加 `plugin:xxx` |

### 与代码预算对齐

| 常量 / 行为 | 位置 | 值 |
|---|---|---|
| `BUSINESS_RULES_MAX_CHARS` | `MasterAgent` | 2000 |
| `DIFY_CHUNK_MAX_CHARS` / `DIFY_TOTAL_MAX_CHARS` | `MasterAgent` | 1000 / 3000 |
| `FAULT_CASE_MAX_CHARS` | `MasterAgent` | 500 |
| `systemPromptSuffix` | `PromptMiddleware` | 当前无硬截断 → 靠内容规范约束 |

## 多业务隔离规则

1. **一个 `businessCode` 一份配置**：`park` / `user_center` / `coupon` / MA 对应 code 等各自独立
2. **一个业务一个 Dify 知识库**（或明确空）：禁止多业务共用同一 `difyDatasetId` 导致串库
3. **禁止**把业务专属剧本写进全局 `master_system_prompt` / `mc_prompt_template`（全局模板只保留跨业务规则）
4. 会话 `businessTags` 命中多个时：suffix / rules / Dify 按 tag **拼接**，更需遵守单业务短剧本上限
5. 插件按 `businessTag` 查询注入；标准源启用状态以配置页为准

## 文档拆分作业规范（运营侧）

对任意业务的原始 Markdown：

1. 抽出「决策树 / 先查什么 / 缺什么参数 / 调哪个 plugin」→ 压成短剧本 → `systemPromptSuffix`
2. 抽出「状态含义、关键错误码、边界规则摘要」→ `businessRulesMd`（`##` 分节，标题含可检索关键词）
3. 剩余长流程、完整事例、FAQ → 按场景切段上传该业务 Dify；配置 `difyDatasetId`
4. 确认该业务 `mc_business_plugin` 描述与必填参数齐全（否则 LLM 仍会空转 ask_user）
5. 用 5～10 个真实问法回归：轮次、是否乱调未启用源、分类是否合理

### 车场优先试点，再复制到其他业务

试点顺序建议：`park` → `user_center` → `coupon` → MA（以实际 `businessCode` 为准）。

## 改动面（一期）

| 层级 | 改动 | 说明 |
|---|---|---|
| 代码 | **原则上无强制改动** | 通道已存在 |
| Mongo | 各业务配置字段填全 | `promptOverrides` / `businessRulesMd` / `difyDatasetId` |
| Dify | 每业务建库 + 切段上传 | 运营/技术协作 |
| 插件 | 补全描述与参数 | `mc_business_plugin` |
| 文档 | 本 spec + 可选拆分 checklist | 便于多业务复制 |
| 可选小改 | suffix 长度日志告警 | 非阻断；多业务合计超阈值打 warn |

### 明确不做（一期）

- 新集合、新管理页、新召回服务
- 废弃 `businessRulesMd` 或强制关掉 Dify
- 修改 `ParallelQueryDispatcher` / 工具截断阈值

## 验收标准

- 车场（及后续业务）问题：同类场景平均 ReAct 轮次相对「无业务专属 suffix」有可感知下降（少无效源、少重复 ask_user）
- 「设计如此」类问题能命中 Dify 片段或 rules，低置信兜底可触发且不污染审计安全约束
- 切换业务 tag 后，提示词/MEMORY 中**不出现**其他业务专属长文
- K8s 约束：内容均在 Mongo / Dify，不依赖容器本地文件

## 二期（方案 B 触发条件）

出现以下情况再评估结构化库：

- `businessRulesMd` 经常超 2000 且裁剪不准
- 运营需要版本、启停、按症状检索、批量导入 UI
- Dify 不可用或检索质量不足，需自建召回

## 风险与约束

- suffix 无硬截断：多业务并行时上下文膨胀 → 靠规范 + 可选告警
- Dify 未配置时 MEMORY Layer2 / 兜底静默跳过，不能替代短剧本
- 提示词「恢复默认」只重灌全局模板，**不会**清空各业务 suffix/rules
- 接口报错 message 仍禁止喂 LLM（AGENTS.md）
