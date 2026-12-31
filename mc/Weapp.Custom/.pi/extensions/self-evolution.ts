/**
 * Self-Evolution Extension for pi
 *
 * 自动捕获构建失败和用户纠正信号，fire-and-forget 写学习卡到 .joycode/memory/pending/。
 * 全程不阻塞对话：handler 立即返回，捕获在后台 async 执行。
 *
 * 挂载事件：
 *   - tool_result:  bash 报错 → 自动写 build_failure 学习卡
 *   - message_end:  用户纠正信号（"不对"/"错了"等）→ 自动写 user_correction 学习卡
 *   - agent_settled: 本次会话有捕获时 notify 提示
 *
 * 放置：.pi/extensions/self-evolution.ts（项目级，自动发现）
 */

import type { ExtensionAPI } from "@earendil-works/pi-coding-agent";
import { writeFileSync, existsSync, mkdirSync } from "node:fs";
import { join } from "node:path";

// ============================================================
// 信号配置
// ============================================================

/** 用户纠正信号词（中英文） */
const CORRECTION_SIGNALS = [
	"不对", "不是这样", "应该是", "错了", "别这样", "不要这样",
	"又犯了", "上次说过", "之前说过", "不是说", "不是让你",
	"回滚", "撤销", "revert", "搞错了", "不对吧",
	"缺少", "漏了", "忘了", "没加", "没写",
	"wrong", "should be", "not like that", "incorrect",
	"missing", "forgot to",
];

/** 构建报错信号词 */
const BUILD_ERROR_SIGNALS = [
	"eslint", "Error: ", "TypeError", "SyntaxError",
	"exit 1", "✖", "failed", "audit", "typecheck",
];

/** 成功信号（出现这些则不算报错） */
const SUCCESS_SIGNALS = [
	"no errors", "0 errors", "passed", "success", "✓", "done", "完成", "成功",
];

// ============================================================
// 辅助函数
// ============================================================

/** 从 content 字段提取纯文本，适配字符串和数组两种格式 */
function extractText(content: unknown): string {
	if (typeof content === "string") return content;
	if (Array.isArray(content)) {
		return content
			.map((c: unknown) => {
				if (typeof c === "string") return c;
				if (typeof c === "object" && c !== null) {
					const obj = c as Record<string, unknown>;
					return (obj.text as string) || (obj.input_text as string) || "";
				}
				return "";
			})
			.filter(Boolean)
			.join("\n");
	}
	return "";
}

/** 检查文本是否包含信号词，返回匹配的信号列表 */
function findSignals(text: string, signals: string[]): string[] {
	const lower = text.toLowerCase();
	return signals.filter((s) => lower.includes(s.toLowerCase()));
}

/** 检查是否含成功信号（用于排除误报） */
function hasSuccessSignal(text: string): boolean {
	const lower = text.toLowerCase();
	return SUCCESS_SIGNALS.some((s) => lower.includes(s.toLowerCase()));
}

/** 当前日期 YYYY-MM-DD */
function dateStr(): string {
	return new Date().toISOString().slice(0, 10);
}

/** ISO 时间戳 */
function isoNow(): string {
	return new Date().toISOString();
}

/** 确保 pending 目录存在，返回路径 */
function ensurePendingDir(cwd: string): string {
	const dir = join(cwd, ".joycode", "memory", "pending");
	if (!existsSync(dir)) {
		mkdirSync(dir, { recursive: true });
	}
	return dir;
}

/** 写学习卡，自动避免重名 */
function writeCard(cwd: string, filename: string, content: string): string {
	const dir = ensurePendingDir(cwd);
	let filepath = join(dir, filename);
	if (existsSync(filepath)) {
		const ext = ".md";
		const base = filepath.slice(0, -ext.length);
		let i = 2;
		while (existsSync(`${base}-${i}${ext}`)) i++;
		filepath = `${base}-${i}${ext}`;
	}
	writeFileSync(filepath, content, "utf-8");
	return filepath;
}

/** 清理关键词用于文件名 */
function sanitizeKey(s: string): string {
	return s.replace(/[^a-zA-Z0-9\u4e00-\u9fff]/g, "").slice(0, 20) || "error";
}

// ============================================================
// 学习卡模板
// ============================================================

function buildErrorCard(toolName: string, signals: string[], output: string): string {
	const signalStr = signals.join(", ");
	const truncated = output.slice(0, 800);
	return `---
timestamp: ${isoNow()}
trigger: build_failure
confidence: medium
status: pending
agent: pi
source: pi-extension-auto-capture
---

# 构建失败自动捕获：${signalStr}

## 上下文

由 pi extension 在 \`${toolName}\` 工具执行失败时自动捕获。

## 错误

工具：${toolName}
错误信号：${signalStr}

输出内容（截断）：

\`\`\`
${truncated}
\`\`\`

## 正确做法

（待人工补充——请分析错误原因并填写正确做法）

## 归属判断

proposed_target: rules/ (构建相关通常归 rules) 或 memory/ (特定组件/接口)
reasoning: 需 consolidate-knowledge 判断具体归属

## 备注

此卡由 pi extension 自动捕获，需人工审核确认。
`;
}

function correctionCard(signals: string[], userText: string): string {
	const signalStr = signals.join(", ");
	const truncated = userText.slice(0, 500);
	return `---
timestamp: ${isoNow()}
trigger: user_correction
confidence: medium
status: pending
agent: pi
source: pi-extension-auto-capture
---

# 用户纠正自动捕获：${signalStr}

## 上下文

由 pi extension 在检测到用户消息含纠正信号时自动捕获。

## 用户消息（截断）

${truncated}

## 错误

（待人工补充——请根据上下文分析 agent 做错了什么）

## 正确做法

（待人工补充——请根据用户纠正填写正确做法）

## 归属判断

proposed_target: memory/ 或 rules/ (需 consolidate-knowledge 判断)
reasoning: 待人工分析

## 备注

此卡由 pi extension 自动捕获，需人工审核确认。
`;
}

// ============================================================
// 主扩展
// ============================================================

export default function (pi: ExtensionAPI) {
	/** 本次 agent 运行期间捕获的学习卡数量 */
	let captureCount = 0;

	/** 去重集合：同一会话内相同信号只记一次 */
	const recentCaptures = new Set<string>();

	// -------------------------------------------------------
	// 1. 构建失败自动捕获（fire-and-forget，不阻塞）
	// -------------------------------------------------------
	pi.on("tool_result", async (event, ctx) => {
		if (!event.isError) return;
		if (event.toolName !== "bash") return;

		const output = extractText(event.content);
		if (!output) return;

		// 排除成功信号
		if (hasSuccessSignal(output)) return;

		const signals = findSignals(output, BUILD_ERROR_SIGNALS);
		if (signals.length === 0) return;

		// 去重：同一会话相同错误信号只记一次
		const dedupKey = `build:${signals.sort().join(",")}`;
		if (recentCaptures.has(dedupKey)) return;
		recentCaptures.add(dedupKey);

		// fire-and-forget：handler 立即返回，写文件在后台 async 执行
		void (async () => {
			try {
				const card = buildErrorCard(event.toolName, signals, output);
				const keyPart = sanitizeKey(signals[0]);
				const filename = `${dateStr()}-auto-builderror-${keyPart}.md`;
				writeCard(ctx.cwd, filename, card);
				captureCount++;
			} catch {
				// 静默失败，绝不影响对话
			}
		})();

		// 不 return 任何修改 → tool result 原样传给 LLM
	});

	// -------------------------------------------------------
	// 2. 用户纠正自动捕获（fire-and-forget，不阻塞）
	// -------------------------------------------------------
	pi.on("message_end", async (event, ctx) => {
		const msg = event.message;
		if (msg.role !== "user") return;

		const text = extractText(msg.content);
		if (!text) return;

		// 跳过命令、环境上下文、bash 快捷输入
		if (text.startsWith("/") || text.startsWith("<") || text.startsWith("!")) return;

		const signals = findSignals(text, CORRECTION_SIGNALS);
		if (signals.length === 0) return;

		// 去重
		const dedupKey = `correction:${signals.sort().join(",")}:${text.slice(0, 60)}`;
		if (recentCaptures.has(dedupKey)) return;
		recentCaptures.add(dedupKey);

		// fire-and-forget
		void (async () => {
			try {
				const card = correctionCard(signals, text);
				const keyPart = sanitizeKey(signals[0]);
				const filename = `${dateStr()}-auto-correction-${keyPart}.md`;
				writeCard(ctx.cwd, filename, card);
				captureCount++;
			} catch {
				// 静默失败
			}
		})();
	});

	// -------------------------------------------------------
	// 3. agent 结束后提示（不阻塞下一轮对话）
	// -------------------------------------------------------
	pi.on("agent_settled", async (_event, ctx) => {
		if (captureCount > 0 && ctx.hasUI) {
			ctx.ui.notify(
				`自进化：已自动捕获 ${captureCount} 条学习卡到 pending/，可运行 /skill:consolidate-knowledge 审核`,
				"info",
			);
			captureCount = 0;
			// 防止去重集合无限增长
			if (recentCaptures.size > 100) {
				recentCaptures.clear();
			}
		}
	});
}
