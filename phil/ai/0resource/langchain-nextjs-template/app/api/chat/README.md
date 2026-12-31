# Chat API 目录结构说明

本目录包含多个聊天 API 端点，每个文件夹实现不同的 AI 功能模式。

## 目录结构

```
app/api/chat/
├── route.ts              # 根路由 - 基础聊天端点
├── agents/               # Agent 模式
├── retrieval/            # 检索增强生成 (RAG)
├── retrieval_agents/     # 检索 Agent
└── structured_output/    # 结构化输出
```

## 各文件夹功能说明

### 1. agents - Agent 模式

**作用**: 使用 LangGraph 预置的 ReAct Agent，集成外部工具来增强 AI 能力。

**核心技术**:
- `createReactAgent` - LangGraph 预置的 ReAct Agent
- `SerpAPI` - 搜索引擎工具，用于获取实时信息
- `Calculator` - 计算器工具，用于数学运算
- `ChatDeepSeek` - DeepSeek 模型

**特点**:
- Agent 可以自主决定何时调用工具
- 模拟一只会说话的鹦鹉 "Polly" 的角色
- 支持中间步骤展示

**适用场景**: 需要调用外部工具（搜索、计算）的复杂问答

---

### 2. retrieval - 检索增强生成 (RAG)

**作用**: 基于向量数据库的检索增强生成，从文档中获取上下文回答问题。

**核心技术**:
- `SupabaseVectorStore` - Supabase 向量数据库
- `OpenAIEmbeddings` - 文本向量化
- `RunnableSequence` - LangChain 表达式语言组合链
- 两阶段处理：问题重写 + 答案生成

**特点**:
- 模拟一只叫 "Dana" 的快乐小狗角色
- 使用逗趣的语言风格和双关语
- 支持对话历史上下文
- 将文档内容作为上下文提供给模型

**适用场景**: 基于私有文档/知识库的问答系统

---

### 3. retrieval_agents - 检索 Agent

**作用**: 结合 Agent 和检索功能，让 Agent 可以主动使用检索工具获取信息。

**核心技术**:
- `createReactAgent` - ReAct Agent
- `createRetrieverTool` - 将检索器包装为工具
- `SupabaseVectorStore` - 向量数据库
- `DeepSeekEmbeddings` - DeepSeek 嵌入模型

**特点**:
- 模拟一个典型的机器人 "Robbie" 角色
- 使用 "BEEP" 和 "BOOP" 等机器人音效
- Agent 可以自主决定何时需要检索知识库
- 当问题涉及 LangChain 时会特别使用工具检索

**适用场景**: 需要动态决定何时检索知识库的复杂问答

---

### 4. structured_output - 结构化输出

**作用**: 让 AI 模型返回结构化的 JSON 数据，而非自由文本。

**核心技术**:
- `model.withStructuredOutput(schema)` - 绑定输出 schema
- `zod` - 定义输出数据格式
- `PromptTemplate` - 提示词模板

**特点**:
- 使用 Zod 定义输出 schema
- 自动将模型输出转换为结构化 JSON
- 支持函数调用工具

**输出字段示例**:
```typescript
{
  tone: "positive" | "negative" | "neutral",  // 语气
  entity: string,                               // 实体
  word_count: number,                           // 词数
  chat_response: string,                        // 回复内容
  final_punctuation?: string                    // 结尾标点
}
```

**适用场景**: 需要提取特定字段、数据分类、格式转换等场景

---

## 技术栈

- **运行时**: Edge Runtime (边缘计算)
- **模型**: DeepSeek (deepseek-chat)
- **框架**: LangChain, LangGraph, Vercel AI SDK
- **向量数据库**: Supabase
- **验证**: Zod

## 路由对应关系

| 路径 | 功能 |
|------|------|
| `/api/chat` | 基础聊天 |
| `/api/chat/agents` | Agent 工具调用 |
| `/api/chat/retrieval` | RAG 检索问答 |
| `/api/chat/retrieval_agents` | 检索 Agent |
| `/api/chat/structured_output` | 结构化输出 |