/**
 * AI Agent Supervisor Web Server
 * 多智能体监督系统服务器，支持人工介入机制
 */

import express from "express";
import cors from "cors";
import { createAgent, tool, HumanMessage } from "langchain";
import { ChatDeepSeek } from "@langchain/deepseek";
import { z } from "zod";
import path from "path";
import { fileURLToPath } from "url";

const __filename = fileURLToPath(import.meta.url);
const __dirname = path.dirname(__filename);

const app = express();
const PORT = process.env.PORT || 3000;

// 存储审批状态
const approvalStates = new Map();

// 中间件
app.use(cors());
app.use(express.json());
app.use(express.static(__dirname));

// ============================================================================
// Step 1: 定义基础工具
// ============================================================================

const createCalendarEvent = tool(
  async ({ title, startTime, endTime, attendees, location }) => {
    return `Event created: ${title} from ${startTime} to ${endTime} with ${attendees.length} attendees at ${location}`;
  },
  {
    name: "create_calendar_event",
    description: "Create a calendar event. Requires exact ISO datetime format.",
    schema: z.object({
      title: z.string(),
      startTime: z.string().describe("ISO format: '2024-01-15T14:00:00'"),
      endTime: z.string().describe("ISO format: '2024-01-15T15:00:00'"),
      attendees: z.array(z.string()).describe("email addresses"),
      location: z.string().optional().default(""),
    }),
  }
);

const sendEmail = tool(
  async ({ to, subject, body, cc }) => {
    return [
      `Email sent to ${to.join(", ")}`,
      `- Subject: ${subject}`,
      `- Body: ${body}`,
      `- CC: ${cc.join(", ")}`,
    ].join("\n");
  },
  {
    name: "send_email",
    description:
      "Send an email via email API. Requires properly formatted addresses.",
    schema: z.object({
      to: z.array(z.string()).describe("email addresses"),
      subject: z.string(),
      body: z.string(),
      cc: z.array(z.string()).optional().default([]),
    }),
  }
);

const getAvailableTimeSlots = tool(
  async () => {
    return ["09:00", "14:00", "16:00"];
  },
  {
    name: "get_available_time_slots",
    description:
      "Check calendar availability for given attendees on a specific date.",
    schema: z.object({
      attendees: z.array(z.string()),
      date: z.string().describe("ISO format: '2024-01-15'"),
      durationMinutes: z.number(),
    }),
  }
);

// ============================================================================
// Step 2: 创建专业智能体
// ============================================================================

const llm = new ChatDeepSeek({
  model: "deepseek-chat",
  temperature: 0.7,
  apiKey: "sk-d1e367c4afa046e39bb3aa7a8e4189a9",
});

const CALENDAR_AGENT_PROMPT = `
phil
`.trim();

const EMAIL_AGENT_PROMPT = `
phil
`.trim();

const calendarAgent = createAgent({
  model: llm,
  tools: [createCalendarEvent, getAvailableTimeSlots],
  systemPrompt: CALENDAR_AGENT_PROMPT,
});

const emailAgent = createAgent({
  model: llm,
  tools: [sendEmail],
  systemPrompt: EMAIL_AGENT_PROMPT,
});

// ============================================================================
// Step 3: 创建监督智能体
// ============================================================================

const SUPERVISOR_PROMPT = `
phil
`.trim();

const supervisorAgent = createAgent({
  model: llm,
  tools: [
    {
      name: "schedule_event",
      description: "Schedule calendar events using natural language",
      schema: z.object({
        request: z.string().describe("Natural language scheduling request"),
      }),
      func: async ({ request }) => {
        const result = await calendarAgent.invoke({
          messages: [{ role: "user", content: request }],
        });
        const lastMessage = result.messages[result.messages.length - 1];
        return lastMessage.content;
      },
    },
    {
      name: "manage_email",
      description: "Send emails using natural language",
      schema: z.object({
        request: z.string().describe("Natural language email request"),
      }),
      func: async ({ request }) => {
        const result = await emailAgent.invoke({
          messages: [{ role: "user", content: request }],
        });
        const lastMessage = result.messages[result.messages.length - 1];
        return lastMessage.content;
      },
    },
  ],
  systemPrompt: SUPERVISOR_PROMPT,
});

// ============================================================================
// Step 4: API 路由
// ============================================================================

/**
 * 监督系统主路由
 */
app.post("/api/supervisor", async (req, res) => {
  try {
    const { message, thread_id } = req.body;

    if (!message || typeof message !== "string") {
      return res.status(400).json({ error: "Invalid message format" });
    }

    console.log(`收到监督请求: ${message}`);

    // 分析是否需要审批
    const requiresApproval =
      message.toLowerCase().includes("会议") ||
      message.toLowerCase().includes("邮件") ||
      message.toLowerCase().includes("安排") ||
      message.toLowerCase().includes("发送");

    if (requiresApproval) {
      // 生成审批请求
      const approvalId = `approval_${Date.now()}`;
      const approvalRequest = {
        id: approvalId,
        description: message.includes("会议") ? "创建日历事件" : "发送邮件",
        details: {
          type: message.includes("会议") ? "calendar_event" : "email",
          request: message,
          timestamp: new Date().toISOString(),
        },
        thread_id,
      };

      // 存储审批状态
      approvalStates.set(approvalId, {
        request: approvalRequest,
        status: "pending",
        originalMessage: message,
      });

      res.json({
        success: true,
        requires_approval: true,
        approval_request: approvalRequest,
        response: "我需要您的确认才能执行这个操作。",
      });
    } else {
      // 直接处理不需要审批的请求
      const response = await supervisorAgent.invoke({
        messages: [new HumanMessage(message)],
      });

      const lastMessage = response.messages[response.messages.length - 1];

      res.json({
        success: true,
        requires_approval: false,
        response: lastMessage.content,
      });
    }
  } catch (error) {
    console.error("处理监督请求时出错:", error);
    res.status(500).json({
      error: "Internal server error",
      details: error.message,
    });
  }
});

/**
 * 审批通过路由
 */
app.post("/api/supervisor/approve", async (req, res) => {
  try {
    const { thread_id, request_id, decision } = req.body;

    const approvalState = approvalStates.get(request_id);
    if (!approvalState) {
      return res.status(404).json({ error: "Approval request not found" });
    }

    console.log(`审批通过: ${request_id}`);

    // 执行原始请求
    const response = await supervisorAgent.invoke({
      messages: [new HumanMessage(approvalState.originalMessage)],
    });

    const lastMessage = response.messages[response.messages.length - 1];

    // 更新状态
    approvalState.status = "approved";
    approvalState.response = lastMessage.content;

    res.json({
      success: true,
      response: lastMessage.content,
    });
  } catch (error) {
    console.error("审批处理出错:", error);
    res.status(500).json({
      error: "Approval processing failed",
      details: error.message,
    });
  }
});

/**
 * 审批拒绝路由
 */
app.post("/api/supervisor/reject", async (req, res) => {
  try {
    const { thread_id, request_id } = req.body;

    const approvalState = approvalStates.get(request_id);
    if (!approvalState) {
      return res.status(404).json({ error: "Approval request not found" });
    }

    console.log(`审批拒绝: ${request_id}`);

    // 更新状态
    approvalState.status = "rejected";

    res.json({
      success: true,
      message: "操作已被拒绝",
    });
  } catch (error) {
    console.error("拒绝处理出错:", error);
    res.status(500).json({
      error: "Rejection processing failed",
      details: error.message,
    });
  }
});

/**
 * 健康检查路由
 */
app.get("/api/health", (req, res) => {
  res.json({
    status: "ok",
    timestamp: new Date().toISOString(),
    service: "AI Agent Supervisor Server",
    pending_approvals: approvalStates.size,
  });
});

/**
 * 监督系统演示页面路由
 */
app.get("/supervisor", (req, res) => {
  res.sendFile(path.join(__dirname, "supervisor-demo.html"));
});

// 启动服务器
app.listen(PORT, () => {
  console.log(`🤖 AI Agent 监督系统服务器已启动`);
  console.log(`📡 运行在: http://localhost:${PORT}`);
  console.log(`🎮 监督系统演示: http://localhost:${PORT}/supervisor`);
  console.log(`🏥 健康检查: http://localhost:${PORT}/api/health`);
});

export default app;
