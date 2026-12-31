/**
 * Interactive Agent - 交互式代理
 * 
 * 这个示例创建一个可以实时回答用户问题的交互式代理
 */

import { createAgent, tool, HumanMessage } from "langchain";
// import { ChatOpenAI } from "@langchain/openai";
import { ChatDeepSeek } from '@langchain/deepseek'
import { z } from "zod";
import * as readline from "readline";

/**
 * 创建工具
 */
const weatherTool = tool(
  ({ location }: { location: string }) => {
    const weatherData: Record<string, string> = {
      NYC: "Currently 72°F with clear skies",
      Tokyo: "Currently 68°F with light rain",
      Paris: "Currently 59°F with cloudy skies",
      Shanghai: "Currently 75°F with sunny skies", // 添加上海天气
      Beijing: "Currently 65°F with clear skies",   // 添加北京天气
    };
    return (
      weatherData[location] || `Weather data not available for ${location}`
    );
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
  ({ a, b, operation }: { a: number; b: number; operation: string }) => {
    const operations: Record<string, (a: number, b: number) => number> = {
      add: (a, b) => a + b,
      subtract: (a, b) => a - b,
      multiply: (a, b) => a * b,
      divide: (a, b) => a / b,
    };

    const op = operations[operation];
    if (!op) {
      return `Unknown operation: ${operation}`;
    }

    const result = op(a, b);
    return `${a} ${operation} ${b} = ${result}`;
  },
  {
    name: "calculator",
    description: "Perform basic math operations",
    schema: z.object({
      a: z.number().describe("First number"),
      b: z.number().describe("Second number"),
      operation: z
        .enum(["add", "subtract", "multiply", "divide"])
        .describe("Math operation"),
    }),
  }
);

/**
 * 创建交互式代理
 */
const agent = createAgent({
  model: new ChatDeepSeek({
    model: "deepseek-chat",
    temperature: 0.7, // 稍微增加随机性，使回答更自然
    apiKey: 'sk-d1e367c4afa046e39bb3aa7a8e4189a9'
  }),
  tools: [weatherTool, calculateTool],
});

/**
 * 创建交互式命令行界面
 */
const rl = readline.createInterface({
  input: process.stdin,
  output: process.stdout,
});

console.log("🤖 交互式AI代理已启动！");
console.log("💡 可以尝试的问题：");
console.log("  - 上海天气怎么样？");
console.log("  - 计算25乘以4");
console.log("  - 纽约和东京哪个更暖和？");
console.log("  - 输入 'exit' 或 'quit' 退出\n");

const askQuestion = () => {
  rl.question("👤 您: ", async (input) => {
    if (input.toLowerCase() === 'exit' || input.toLowerCase() === 'quit') {
      console.log("👋 再见！");
      rl.close();
      return;
    }

    if (input.trim() === '') {
      askQuestion();
      return;
    }

    try {
      console.log("🤖 代理正在思考...");
      
      // 使用 invoke 而不是 stream，更简单直接
      const response = await agent.invoke({
        messages: [new HumanMessage(input)],
      });

      const lastMessage = response.messages[response.messages.length - 1];
      
      if (lastMessage?.getType() === "ai" && lastMessage.content) {
        console.log(`🤖 代理: ${lastMessage.content}\n`);
      } else {
        console.log("🤖 代理: 抱歉，我没有得到回答。\n");
      }
      
    } catch (error) {
      console.log(`❌ 出错: ${error}\n`);
      console.log("💡 提示：请检查您的OpenAI API密钥是否正确配置");
    }
    
    askQuestion(); // 继续下一个问题
  });
};

// 开始交互
askQuestion();