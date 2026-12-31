/**
 * Simple AI Agent Web Server - 简化版本
 * 将 interactive.ts 的代理能力与可视化界面结合
 */

import express from 'express';
import cors from 'cors';
import { createAgent, tool, HumanMessage } from "langchain";
import { ChatDeepSeek } from '@langchain/deepseek';
import { z } from "zod";
import path from 'path';
import { fileURLToPath } from 'url';

const __filename = fileURLToPath(import.meta.url);
const __dirname = path.dirname(__filename);

const app = express();
const PORT = process.env.PORT || 3000;

// 中间件
app.use(cors());
app.use(express.json());
app.use(express.static(__dirname));

/**
 * 创建工具
 */
const weatherTool = tool(
  ({ location }) => {
    const weatherData = {
      NYC: "Currently 72°F with clear skies",
      Tokyo: "Currently 68°F with light rain", 
      Paris: "Currently 59°F with cloudy skies",
      Shanghai: "Currently 75°F with sunny skies",
      Beijing: "Currently 65°F with clear skies",
      上海: "Currently 75°F with sunny skies",
      北京: "Currently 65°F with clear skies",
      纽约: "Currently 72°F with clear skies",
      东京: "Currently 68°F with light rain",
      巴黎: "Currently 59°F with cloudy skies",
    };
    return weatherData[location] || `Weather data not available for ${location}`;
  },
  {
    name: "get_weather",
    description: "Get current weather for a specific location",
    schema: z.object({
      location: z.string().describe("The city to get weather for"),
    }),
  }
);

const calculateTool = tool(
  ({ a, b, operation }) => {
    const operations = {
      add: (a, b) => a + b,
      subtract: (a, b) => a - b,
      multiply: (a, b) => a * b,
      divide: (a, b) => a / b,
    };

    const op = operations[operation];
    if (!op) return `Unknown operation: ${operation}`;

    const result = op(a, b);
    return `${a} ${operation} ${b} = ${result}`;
  },
  {
    name: "calculator",
    description: "Perform basic math operations",
    schema: z.object({
      a: z.number().describe("First number"),
      b: z.number().describe("Second number"),
      operation: z.enum(["add", "subtract", "multiply", "divide"]).describe("Math operation"),
    }),
  }
);

/**
 * 创建代理
 */
const agent = createAgent({
  model: new ChatDeepSeek({
    model: "deepseek-chat",
    temperature: 0.7,
    apiKey: 'sk-d1e367c4afa046e39bb3aa7a8e4189a9'
  }),
  tools: [weatherTool, calculateTool],
});

/**
 * API 路由 - 处理消息
 */
app.post('/api/chat', async (req, res) => {
  try {
    const { message } = req.body;
    
    if (!message || typeof message !== 'string') {
      return res.status(400).json({ error: 'Invalid message format' });
    }

    console.log(`收到消息: ${message}`);

    // 使用代理处理消息
    const response = await agent.invoke({
      messages: [new HumanMessage(message)],
    });

    const lastMessage = response.messages[response.messages.length - 1];
    
    if (lastMessage?.getType() === "ai" && lastMessage.content) {
      res.json({ response: lastMessage.content, success: true });
    } else {
      res.json({ response: "抱歉，我没有得到回答。", success: false });
    }
    
  } catch (error) {
    console.error('处理消息时出错:', error);
    res.status(500).json({ 
      error: 'Internal server error',
      details: error.message 
    });
  }
});

/**
 * 健康检查路由
 */
app.get('/api/health', (req, res) => {
  res.json({ 
    status: 'ok',
    timestamp: new Date().toISOString(),
    service: 'Simple AI Agent Server'
  });
});

/**
 * 主页路由 - 提供 HTML 文件
 */
app.get('/', (req, res) => {
  res.sendFile(path.join(__dirname, 'index.html'));
});

// 启动服务器
app.listen(PORT, () => {
  console.log(`🤖 AI Agent 服务器已启动`);
  console.log(`📡 运行在: http://localhost:${PORT}`);
  console.log(`💡 API 端点: http://localhost:${PORT}/api/chat`);
  console.log(`🏥 健康检查: http://localhost:${PORT}/api/health`);
});

export default app;