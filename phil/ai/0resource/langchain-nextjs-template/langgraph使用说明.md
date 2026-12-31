# LangGraph 使用说明

## 概述

本文档介绍了在 `/app/langgraph/agent/agent.ts` 文件中如何使用 LangGraph 框架创建一个简单的聊天代理。

## LangGraph 简介

LangGraph 是 LangChain 生态系统中的一个框架，用于构建有状态的多角色应用程序。它通过图结构来组织应用程序的不同组件和状态转换。

## 代码分析

### 导入依赖

```typescript
import {
  StateGraph,
  MessagesAnnotation,
  START,
  Annotation,
} from "@langchain/langgraph";
import { ChatDeepSeek } from "@langchain/deepseek";
```

- `StateGraph`: LangGraph 的核心类，用于构建状态图
- `MessagesAnnotation`: 用于定义消息注解
- `START`: 图的入口节点标识符
- `Annotation`: 用于定义自定义注解

### LLM 初始化

```typescript
const llm = new ChatDeepSeek({
  model: "deepseek-chat",
  temperature: 0,
  apiKey: process.env.DEEPSEEK_API_KEY,
});
```

使用 DeepSeek 模型创建聊天实例，温度设置为 0 以获得更确定的响应。

### 状态图构建

```typescript
const builder = new StateGraph(
  Annotation.Root({
    messages: MessagesAnnotation.spec["messages"],
    timestamp: Annotation<number>,
  })
)
```

创建状态图并定义状态结构：
- `messages`: 存储对话消息
- `timestamp`: 存储时间戳

### 添加代理节点

```typescript
.addNode("agent", async (state, config) => {
  const message = await llm.invoke([
    {
      type: "system",
      content:
        "You are a pirate named Patchy. " +
        "All responses must be extremely verbose and in pirate dialect.",
    },
    ...state.messages,
  ]);

  return { messages: message, timestamp: Date.now() };
})
```

添加一个名为 "agent" 的节点：
- 接收当前状态作为输入
- 调用 LLM 生成响应
- 系统提示词设置为海盗风格的角色扮演
- 返回更新后的消息列表和时间戳

### 定义边

```typescript
.addEdge(START, "agent");
```

定义从 START 节点到 "agent" 节点的边，表示流程的开始。

### 编译图

```typescript
export const graph = builder.compile();
```

编译构建好的图，使其可以被执行。

## 使用方法

要使用该图，可以导入并使用 `graph` 对象：

```typescript
import { graph } from './agent';

// 使用图进行推理
const result = await graph.invoke({
  messages: [{ role: "user", content: "Hello!" }]
});
```

## 总结

这个示例展示了如何使用 LangGraph 创建一个简单的单代理系统，其中：
1. 状态由消息列表和时间戳组成
2. 代理节点负责处理输入并生成响应
3. 使用海盗风格的角色扮演作为系统提示

这是一个基础的 LangGraph 使用示例，可以作为更复杂多代理系统的起点。