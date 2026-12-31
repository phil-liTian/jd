# FrontAgent 项目功能总结

## 项目概览

**FrontAgent** 是一个面向前端工程的企业级 AI Agent 系统，通过 SDD（Specification Driven Development）约束和 MCP（Model Context Protocol）协议实现可控的感知与执行。版本 `1.0.3`，采用 MIT 许可证。

---

## 核心架构

### 两阶段架构（Planner + Executor）

| 阶段 | 职责 | 技术 |
|------|------|------|
| **Stage 1: Planner** | 生成结构化执行计划（仅描述，不含代码） | `generateObject` + Zod Schema |
| **Stage 2: Executor** | 逐步执行计划，动态生成代码 | `generateText` + MCP 工具调用 |

**优势**：彻底避免 JSON 中包含大量代码导致的解析错误，支持大型项目的无限步骤执行。

---

## 功能模块

### 1. 规划系统（@frontagent/core - Planner）

- **LLM 驱动规划**：使用两阶段生成（大纲 → 展开），避免单次输出过大
- **规则回退**：LLM 失败时回退到基于规则的计划生成
- **Phase 分组**：步骤按阶段组织（分析 → 创建 → 安装 → 验证 → 启动 → 浏览器验证 → 仓库管理）
- **Planner Skills 层**：可注册自定义 task/phase skill，覆盖或扩展内置规划逻辑
- **项目预扫描**：规划前自动扫描项目文件结构，提供准确路径上下文
- **开发服务器端口检测**：自动从 vite.config / package.json 检测端口

### 2. 执行系统（@frontagent/core - Executor）

- **Phase DAG 调度**：基于阶段依赖的拓扑排序执行
- **Tool Error Feedback Loop**：工具执行失败时 LLM 自动分析错误并生成修复步骤
- **阶段内错误恢复**：最多 N 次恢复尝试（可配置）
- **动态代码生成**：遇到 `needsCodeGeneration: true` 的步骤时，使用 LLM 流式生成代码
- **Executor Action Skills**：可注册自定义 action skill 控制参数生成和错误跳过策略
- **LangGraph 引擎（可选）**：通过 `StateGraph` 实现图执行流，支持 checkpoint

### 3. SDD 约束层（@frontagent/sdd）

- **项目规范定义**：技术栈、目录结构、命名规范、代码质量、模块边界
- **硬约束执行**：禁止的包、受保护文件、需审批的路径模式
- **Prompt 生成**：将 SDD 配置转为 LLM 系统提示词
- **验证器**：校验 Agent 操作是否违反 SDD 规则

### 4. MCP 工具层

#### @frontagent/mcp-file（文件操作）
- `read_file` - 读取文件
- `create_file` - 创建文件（两阶段：描述 → 代码生成）
- `apply_patch` - 应用补丁（两阶段：描述 → 修改生成）
- `list_directory` - 列出目录（支持递归）
- `search_code` - 代码搜索（支持 glob 模式）
- `get_ast` - AST 分析
- `rollback` - 基于快照的文件回滚

#### @frontagent/mcp-web（浏览器感知）
- `browser_navigate` - 页面导航
- `get_page_structure` - DOM 结构获取
- `get_accessibility_tree` - 无障碍树
- `get_interactive_elements` - 可交互元素
- `browser_click` / `browser_type` / `browser_scroll` - 页面交互
- `browser_screenshot` - 页面截图
- `browser_wait_for_selector` - 等待元素

#### @frontagent/mcp-shell（终端命令）
- `run_command` - 命令执行（带安全分析和审批流程）
- 危险命令硬拦截（sudo、rm -rf 等）
- 结构化命令安全分析（无 shell 操作符时可信任执行）

#### @frontagent/mcp-memory（知识库 RAG）
- 远程 Git 仓库索引
- BM25 关键词检索 + Embedding 语义检索
- LLM 查询重写优化
- Cross-encoder 重排序（Jina/Cohere 兼容）
- 支持 Weaviate 向量存储

### 5. 幻觉防控（@frontagent/hallucination-guard）

四层检查机制：
1. **文件存在性检查** - 验证引用的文件是否真实存在
2. **Import 有效性检查** - 验证导入路径是否可解析
3. **语法有效性检查** - 验证生成代码的语法正确性
4. **SDD 合规性检查** - 验证是否符合项目规范

### 6. 安全管理器（SecurityManager）

- **三级安全模式**：balanced / strict / developer
- **确定性策略引擎**：基于工具名、参数、路径的 allow / ask / deny 决策
- **硬边界**：敏感文件（.env、密钥文件）永远拒绝写入
- **SDD 集成**：受保护路径和审批规则从 SDD 配置加载
- **审计追踪**：每个安全决策都带有 provenance（来源追溯）

### 7. 上下文管理（ContextManager）

- **ProjectFacts 系统**：结构化的项目状态追踪（文件系统、依赖、模块图、项目状态）
- **模块依赖图**：自动解析 import/export 关系，检测缺失依赖
- **事实版本化**：revision 号用于跨 Agent 合并冲突检测
- **A2A 协议**：Agent-to-Agent 结构化通信（用于 SubAgent 代码质量评估）

### 8. 跨会话记忆系统（Memory）

四阶段记忆架构：
1. **Startup Preload** - 任务开始前加载持久化记忆
2. **Runtime Recall** - 代码生成时按文件/action 动态召回
3. **Post-Task Persistence** - 任务结束后提取并持久化学习成果
4. **Compaction** - 预留的记忆压缩（未来实现）

存储格式：人类可读 Markdown + JSON 快照

### 9. SubAgent 系统

- **代码质量评估 SubAgent**：阶段结束后自动审查生成代码
- **进程隔离模式**：可选在独立进程中运行 SubAgent（真正上下文隔离）
- **LLM 评估 + 规则回退**：LLM 评估失败时回退到静态规则检查
- **A2A 总线通信**：通过内存总线进行结构化请求/响应

### 10. Skill 系统

#### Planner Skills
- 内置 task skills：`task.create`、`task.modify`、`task.query`、`task.debug`、`task.refactor`、`task.test`
- 内置 phase skill：`phase.repository-management`（自动 git/gh 工作流）
- 支持运行时注册自定义 skill

#### Executor Action Skills
- 控制工具参数生成逻辑
- 自定义错误跳过策略
- 动态代码生成行为覆盖

#### Content Skills（Skill Lab）
- 可复用的规划内容技能（位于 `skills/` 目录）
- 支持 scaffold / benchmark / improve / promote 生命周期
- Trigger evals + Behavior evals 双轨评估

---

## 客户端应用

### CLI（`fa` 命令）

| 命令 | 功能 |
|------|------|
| `fa init` | 初始化项目 SDD 配置 |
| `fa run <task>` | 执行 AI 任务 |
| `fa validate` | 验证 SDD 文件 |
| `fa prompt` | 生成 SDD 约束提示词 |
| `fa rag export/import` | RAG 缓存导入/导出 |
| `fa skill list/scaffold/benchmark/improve/promote` | Skill Lab 工作流 |
| `fa mcp serve` | 启动 MCP Server（stdio） |
| `fa info` | 显示系统信息 |

### VS Code 扩展

- 侧边栏聊天界面（Copilot 风格）
- 支持附加当前文件/选区/浏览器 URL 作为上下文
- 实时展示 Phase/Step 进度
- 敏感操作内联审批
- SDD 初始化/验证
- 运行日志查看

### MCP Server 模式

- 暴露 6 个高层工具（status / run_task / plan_task / validate_sdd / list_skills / init_sdd）
- 支持 Claude Desktop、Cursor、Codex 等 MCP 宿主
- LLM 后端自动选择：MCP Sampling → 直连回退
- 安全边界保持：外部宿主无法直接调用内部工具

---

## 技术栈

| 类别 | 技术 |
|------|------|
| 语言 | TypeScript |
| 运行时 | Node.js 20+ |
| 包管理 | pnpm (monorepo) |
| 构建 | Turbo + esbuild |
| LLM SDK | Vercel AI SDK (@ai-sdk/openai, @ai-sdk/anthropic) |
| MCP SDK | @modelcontextprotocol/sdk |
| 浏览器自动化 | Playwright |
| AST 分析 | ts-morph |
| Schema 验证 | Zod |
| 图执行引擎 | @langchain/langgraph |
| 测试 | Vitest |

---

## 项目结构

```
frontagent/
├── packages/
│   ├── shared/              # 共享类型和工具函数
│   ├── sdd/                 # SDD 约束层（解析、验证、Prompt 生成）
│   ├── core/                # Agent 核心（Planner + Executor + Memory + A2A）
│   ├── mcp-file/            # 文件操作 MCP Server
│   ├── mcp-web/             # 浏览器感知 MCP Server
│   ├── mcp-shell/           # Shell 命令 MCP Client
│   ├── mcp-memory/          # RAG 知识库（BM25 + Embedding + Reranker）
│   ├── hallucination-guard/ # 幻觉防控（四层检查）
│   └── runtime-node/        # Node.js 运行时（组装所有模块）
├── apps/
│   ├── cli/                 # CLI 应用（Commander + Ink React TUI）
│   └── vscode/              # VS Code 扩展
├── skills/                  # 内置内容技能
│   ├── requirement-interviewer/
│   ├── skill-lifecycle/
│   ├── frontend-reviewer/
│   └── frontend-design/
└── docs/                    # 文档
```

---

## 关键设计决策

1. **计划与执行分离**：避免 JSON 中嵌入代码导致的解析错误
2. **Facts 而非 Logs**：用结构化事实代替冗余日志作为上下文
3. **渐进式探索协议**：写入前必须先观察确认路径
4. **确定性安全策略**：不依赖 LLM 做安全决策
5. **模块依赖追踪**：运行时解析 import/export 防止路径幻觉
6. **Phase DAG 调度**：基于语义优先级和依赖关系的阶段排序
7. **Distilled Planner Model**：规划能力蒸馏为 7B 小模型（LoRA 适配）

---

## 支持的 LLM 提供商

- **OpenAI**（及兼容接口）
- **Anthropic**（Claude 系列）
- 支持自定义 `LLMBackend` 接口（MCP Sampling 等）

---

## 版本信息

- **当前版本**：1.0.3
- **Node.js 要求**：>= 20.0.0
- **仓库地址**：https://github.com/ceilf6/FrontAgent
- **npm 包**：[frontagent](https://www.npmjs.com/package/frontagent)
- **蒸馏模型**：[frontagent-planner-7B-lora](https://huggingface.co/ceilf6/frontagent-planner-7B-lora)
