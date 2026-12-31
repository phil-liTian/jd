#!/usr/bin/env node
// JoyCode Anthropic 兼容本地代理
// 让 Claude Code 通过 JoyCode LLM 网关调用模型
//
// 用法:
//   node joycode-anthropic-proxy.mjs                      # 默认监听 8788
//   JOYCODE_PROXY_PORT=9000 node joycode-anthropic-proxy.mjs
//   JOYCODE_MODEL=Claude-Opus-5-hq node joycode-anthropic-proxy.mjs   # 强制模型
//
// 然后启动 Claude Code:
//   ANTHROPIC_BASE_URL=http://localhost:8788 \
//   ANTHROPIC_AUTH_TOKEN=dummy \
//   claude

import { createServer } from 'node:http';
import { spawnSync } from 'node:child_process';
import { homedir } from 'node:os';
import { join } from 'node:path';
import { Transform } from 'node:stream';

const NODE_MAJOR = parseInt(process.versions.node.split('.')[0], 10);
if (NODE_MAJOR < 18) {
  console.error(`需要 Node 18+，当前 ${process.versions.node}`);
  console.error(`建议: /opt/homebrew/bin/node ${process.argv[1]}`);
  process.exit(1);
}

// ---------- 代理环境变量清理 ----------
// 关键坑: 终端若设了 HTTP_PROXY / HTTPS_PROXY / ALL_PROXY(科学上网工具常自动设)，
// Node 的 fetch(undici, Node 24+ 默认读这些变量)会把内网请求 joycode-api-saas.jd.com
// 也丢给公网代理节点。公网代理访问不了内网域名 → timeout / "Closing connection forbidden"，
// 代理客户端切节点时还会表现为"时通时不通"的抖动。
// 这个代理脚本只访问 JoyCode 内网网关，根本不需要走任何代理，
// 启动时直接清掉这些变量，一劳永逸，用户不必每次手动 unset。
const PROXY_ENV_KEYS = [
  'HTTP_PROXY', 'HTTPS_PROXY', 'ALL_PROXY',
  'http_proxy', 'https_proxy', 'all_proxy',
];
{
  const stripped = [];
  for (const k of PROXY_ENV_KEYS) {
    if (process.env[k]) {
      stripped.push(`${k}=${process.env[k]}`);
      delete process.env[k];
    }
  }
  if (stripped.length) {
    console.error(`[joycode-proxy] 已清理代理环境变量(本脚本只访问内网,无需代理): ${stripped.join(', ')}`);
  }
}

const STATE_DB = join(
  homedir(),
  'Library/Application Support/JoyCode/User/globalStorage/state.vscdb'
);
const PORT = parseInt(process.env.JOYCODE_PROXY_PORT || '8788', 10);
const FORCE_MODEL = process.env.JOYCODE_MODEL || '';
const DEFAULT_MODEL = process.env.JOYCODE_DEFAULT_MODEL || 'Claude-Opus-5-hq';

// 429 速率限制退避重试配置
// JoyCode 上游对 Claude-Opus-5-hq 有账号级速率限制,触发后回 429。
// 这种限流多为短时间窗口型,等几秒到十几秒窗口恢复就能继续,所以做带退避的有限重试。
// 用 JOYCODE_429_RETRY=0 可关闭;重试必须有退避间隔,立即重试只会加速耗尽配额。
const ENABLE_429_RETRY = (process.env.JOYCODE_429_RETRY || '1') !== '0';
const MAX_429_RETRIES = parseInt(process.env.JOYCODE_429_MAX_RETRIES || '2', 10);
const MAX_429_WAIT_S = parseInt(process.env.JOYCODE_429_MAX_WAIT || '30', 10);

// Claude Code 发的模型 ID → JoyCode 接受的模型名。
// Claude 4.x/5.x 各种 ID 统一映射到一个目标名；目标名若不准(上游报"模型不存在")，
// 代理会用小请求自动探测 CLAUDE_MODEL_CANDIDATES 里的候选，试通就记住(见 probeClaudeModel)。
// 想固定模型用 JOYCODE_MODEL 环境变量强制覆盖(且确认该模型在你的 JoyCode 账号下可用)。
const MODEL_MAP = {
  // Claude 4.x 系列 (旧版 Claude Code 发的 ID)
  'claude-opus-4-8': 'Claude-Opus-5-hq',
  'claude-opus-4-7': 'Claude-Opus-5-hq',
  'claude-opus-4-6': 'Claude-Opus-5-hq',
  'claude-sonnet-4-6': 'Claude-Opus-5-hq',
  'claude-sonnet-4-5': 'Claude-Opus-5-hq',
  'claude-3-7-sonnet': 'Claude-Opus-5-hq',
  'claude-3-7-sonnet-20250219': 'Claude-Opus-5-hq',
  'claude-haiku-4-5': 'Claude-Opus-5-hq',
  'claude-haiku-4-5-20251001': 'Claude-Opus-5-hq',
  'claude-3-5-haiku': 'Claude-Opus-5-hq',
  'claude-3-5-sonnet': 'Claude-Opus-5-hq',
  // Claude 5.x 系列 (新版 Claude Code 默认发的 ID)
  'claude-opus-5': 'Claude-Opus-5-hq',
  'claude-opus-5-5': 'Claude-Opus-5-hq',
  'claude-sonnet-5': 'Claude-Opus-5-hq',
  'claude-sonnet-5-5': 'Claude-Opus-5-hq',
  'claude-fable-5': 'Claude-Opus-5-hq',
  'claude-fable-5-1': 'Claude-Opus-5-hq',
};

// Claude 5 系列候选模型名。JoyCode 上游模型名格式不固定(旧的叫 Claude-Opus-4.8-hq，
// 带版本号和 -hq 后缀)，用户说的"Claude-Opus-5"未必是上游认的确切写法。
// 当上游报"模型不存在"时，用极小请求逐个探测候选，试通就记住，后续直接用，不必每请求都试。
// 顺序即探测顺序: 实测有效的写法放最前(Claude-Opus-5-hq 已验证可用)。
const CLAUDE_MODEL_CANDIDATES = [
  'Claude-Opus-5-hq',     // 实测上游认这个写法(带 -hq 后缀)
  'Claude-Opus-5',
  'Claude-Opus-5.0-hq',
  'Claude-Opus-5.0',
];

// 本进程试通的有效 Claude 模型名，探测到一次后记住
let verifiedClaudeModel = null;

// 判断上游错误是不是"模型不存在"
function isModelNotFoundError(text) {
  return /模型不存在|model not found|model does not exist|no such model/i.test(text || '');
}

function readLoginInfo() {
  const r = spawnSync(
    'sqlite3',
    [STATE_DB, "SELECT value FROM ItemTable WHERE key = 'JoyCoder.IDE'"],
    { encoding: 'utf8' }
  );
  if (r.status !== 0) {
    throw new Error(`读取 JoyCode state 失败: ${r.stderr || r.error?.message}`);
  }
  const raw = (r.stdout || '').trim();
  if (!raw) {
    throw new Error('JoyCode state 里没有 JoyCoder.IDE，请先在 JoyCode app 登录');
  }
  const obj = JSON.parse(raw);
  const u = obj.joyCoderUser;
  if (!u || !u.ptKey) {
    throw new Error('JoyCode 未登录，请先在 JoyCode app 登录');
  }
  return {
    ptKey: u.ptKey,
    tenant: u.tenant || 'JD',
    orgFullName: u.orgFullName || '',
    userId: u.userId || '',
    loginType: u.loginType || '',
    masterBaseUrl: (u.masterBaseUrl || 'http://joycode-api-saas.jd.com').replace(/\/$/, ''),
    colorBaseUrl: u.colorBaseUrl || 'https://api-ai.jd.com',
    erp: u.erp || '',
    realName: u.realName || '',
  };
}

function mapModel(name) {
  if (FORCE_MODEL) return FORCE_MODEL;
  if (verifiedClaudeModel) return verifiedClaudeModel;
  if (!name) return DEFAULT_MODEL;
  return MODEL_MAP[name] || DEFAULT_MODEL;
}

// ---------- OpenAI 端点 (kimi / glm) ----------
// JoyCode 上游有 Anthropic 端点(Claude 系列)和 OpenAI 端点(glm/kimi)两套。
// kimi/glm 不走 Anthropic 协议，按模型名前缀路由到 OpenAI 端点并做协议转换。
// 实测可用: glm-5.3、Kimi-k3-jcloud (kimi-k2 系列返回"模型不存在")。
const OPENAI_UPSTREAM_PATH = '/api/saas/openai/v1/chat/completions';

// 客户端在 /model 里可能填的各种写法 → 上游真实模型名
const OPENAI_MODEL_MAP = {
  'glm-5.3': 'glm-5.3',
  'glm5.3': 'glm-5.3',
  'glm-5.3-hq': 'glm-5.3',
  'glm-5.3-jcloud': 'glm-5.3',
  'kimi-k3-jcloud': 'Kimi-k3-jcloud',
  'kimi': 'Kimi-k3-jcloud',
  'kimi-k3': 'Kimi-k3-jcloud',
  'kimi-k3-hq': 'Kimi-k3-jcloud',
};

// 是否该走 OpenAI 端点。大小写不敏感。
function isOpenAiModel(name) {
  if (!name) return false;
  const lower = name.toLowerCase();
  return lower.startsWith('kimi') || lower.startsWith('glm');
}

// 规范化到上游真名；未命中但属 kimi/glm 的原样透传，让上游判断。
function mapOpenAiModel(name) {
  if (!name) return name;
  return OPENAI_MODEL_MAP[name] || OPENAI_MODEL_MAP[name.toLowerCase()] || name;
}

// Anthropic content(字符串或 block 数组)拍平成 OpenAI 用的纯文本字符串。
// 只做对话/写代码场景，不做完整 tool_calls 转换：tool_use/tool_result/image 降级成文本标注，避免信息丢失。
function flattenAnthropicContent(content) {
  if (typeof content === 'string') return content;
  if (!Array.isArray(content)) return '';
  const parts = [];
  for (const block of content) {
    if (!block || typeof block !== 'object') continue;
    switch (block.type) {
      case 'text':
        parts.push(block.text || '');
        break;
      case 'tool_use':
        parts.push(`[tool_use name=${block.name} input=${JSON.stringify(block.input || {})}]`);
        break;
      case 'tool_result': {
        const inner = typeof block.content === 'string'
          ? block.content
          : flattenAnthropicContent(block.content);
        parts.push(`[tool_result: ${inner}]`);
        break;
      }
      case 'image':
        parts.push('[image omitted]');
        break;
      default:
        break;
    }
  }
  return parts.join('\n');
}

// Anthropic messages 数组 → OpenAI messages 数组。
// 这是 kimi/glm 不乱码的关键:工具调用必须按协议翻译,不能拍扁成文本。
//  - assistant 的 tool_use block → OpenAI assistant.tool_calls
//  - user 的 tool_result block   → OpenAI role:'tool' 消息(带 tool_call_id)
//  - 一条 Anthropic 消息可能同时含文本和工具 block,要拆成多条 OpenAI 消息。
// 旧实现把 tool_use/tool_result 拍成 "[tool_use name=...]" 文本,kimi/glm 看不懂,
// 历史上下文错乱 → 模型只能瞎猜用户意图(语义错乱的根因)。
function anthropicMessagesToOpenAi(messages) {
  const out = [];
  for (const msg of messages || []) {
    if (!msg) continue;
    const role = msg.role;
    if (typeof msg.content === 'string') {
      out.push({ role, content: msg.content });
      continue;
    }
    if (!Array.isArray(msg.content)) {
      out.push({ role, content: '' });
      continue;
    }

    if (role === 'assistant') {
      const texts = [];
      const toolCalls = [];
      for (const block of msg.content) {
        if (!block || typeof block !== 'object') continue;
        if (block.type === 'text') {
          if (block.text) texts.push(block.text);
        } else if (block.type === 'tool_use') {
          toolCalls.push({
            id: block.id || `call_${Date.now()}_${Math.random().toString(36).slice(2, 8)}`,
            type: 'function',
            function: {
              name: block.name,
              arguments: typeof block.input === 'string'
                ? block.input
                : JSON.stringify(block.input || {}),
            },
          });
        }
      }
      const o = { role: 'assistant' };
      const text = texts.join('\n');
      // OpenAI: assistant 带 tool_calls 时 content 可为 null
      o.content = text || null;
      if (toolCalls.length) o.tool_calls = toolCalls;
      out.push(o);
      continue;
    }

    if (role === 'user') {
      // user 消息可能混着 tool_result 和 text:
      // OpenAI 里每个 tool_result 是独立的 role:'tool' 消息,剩余 text 另起一条 user。
      const texts = [];
      const toolResults = [];
      for (const block of msg.content) {
        if (!block || typeof block !== 'object') continue;
        if (block.type === 'tool_result') {
          const inner = typeof block.content === 'string'
            ? block.content
            : flattenAnthropicContent(block.content);
          toolResults.push({
            tool_call_id: block.tool_use_id,
            content: inner || '',
          });
        } else if (block.type === 'text') {
          if (block.text) texts.push(block.text);
        } else if (block.type === 'image') {
          texts.push('[image omitted]');
        }
      }
      for (const tr of toolResults) {
        out.push({ role: 'tool', tool_call_id: tr.tool_call_id, content: tr.content });
      }
      if (texts.length) out.push({ role: 'user', content: texts.join('\n') });
      if (!toolResults.length && !texts.length) out.push({ role: 'user', content: '' });
      continue;
    }

    // 其他 role 透传(system 一般在 body.system,不走到这)
    out.push({ role, content: flattenAnthropicContent(msg.content) });
  }
  return out;
}

// Anthropic 请求 body → OpenAI /chat/completions body
function anthropicToOpenAiRequest(body, loginInfo) {
  const login_ = loginInfo || login;
  const messages = [];

  // system: 字符串或 block 数组，拼成一条 system 消息
  if (body.system) {
    const sys = typeof body.system === 'string'
      ? body.system
      : flattenAnthropicContent(body.system);
    if (sys) messages.push({ role: 'system', content: sys });
  }

  messages.push(...anthropicMessagesToOpenAi(body.messages));

  const out = {
    model: mapOpenAiModel(body.model),
    messages,
    stream: body.stream === true,
    tenant: login_.tenant,
    orgFullName: login_.orgFullName,
    userId: login_.userId,
  };

  // 工具定义: Anthropic {name, description, input_schema} → OpenAI function 格式。
  // 不转的话模型拿不到工具清单,不知道能调什么 → 只能幻觉(语义错乱根因之一)。
  // 内置工具(web_search 等无 input_schema 的)已被 stripUnsupportedTools 删除。
  if (Array.isArray(body.tools) && body.tools.length) {
    const tools = [];
    for (const t of body.tools) {
      if (!t || !t.input_schema) continue;
      tools.push({
        type: 'function',
        function: {
          name: t.name,
          description: t.description || '',
          parameters: t.input_schema,
        },
      });
    }
    if (tools.length) out.tools = tools;
  }

  // tool_choice 映射: auto / any(→required) / none / tool(指定名)
  if (body.tool_choice && typeof body.tool_choice === 'object') {
    const tc = body.tool_choice;
    if (tc.type === 'auto') out.tool_choice = 'auto';
    else if (tc.type === 'any') out.tool_choice = 'required';
    else if (tc.type === 'none') out.tool_choice = 'none';
    else if (tc.type === 'tool' && tc.name) {
      out.tool_choice = { type: 'function', function: { name: tc.name } };
    }
  }

  if (typeof body.max_tokens === 'number') out.max_tokens = body.max_tokens;
  if (typeof body.temperature === 'number') out.temperature = body.temperature;
  if (typeof body.top_p === 'number') out.top_p = body.top_p;
  if (Array.isArray(body.stop_sequences) && body.stop_sequences.length) {
    out.stop = body.stop_sequences;
  }
  return out;
}

const OPENAI_FINISH_TO_ANTHROPIC = {
  stop: 'end_turn',
  length: 'max_tokens',
  tool_calls: 'tool_use',
  content_filter: 'end_turn',
};

function mapFinishReason(fr) {
  return OPENAI_FINISH_TO_ANTHROPIC[fr] || 'end_turn';
}

// 非流式 OpenAI 响应 → Anthropic message 对象
// 关键: OpenAI 的工具调用(message.tool_calls)必须转成 Anthropic tool_use block,
// 否则 Claude Code 永远收不到工具调用 → 任务卡死、模型继续幻觉。
function openAiToAnthropicResponse(openaiJson, modelName) {
  const choice = (openaiJson.choices && openaiJson.choices[0]) || {};
  const message = choice.message || {};
  const text = message.content || '';
  const usage = openaiJson.usage || {};

  const content = [];
  if (text) content.push({ type: 'text', text });

  // OpenAI tool_calls → Anthropic tool_use blocks
  // arguments 是 JSON 字符串,要 parse 成对象;parse 失败给空对象(比崩溃强)
  if (Array.isArray(message.tool_calls)) {
    for (const tc of message.tool_calls) {
      const fn = tc.function || {};
      let input = {};
      if (fn.arguments) {
        try { input = JSON.parse(fn.arguments); } catch { input = {}; }
      }
      content.push({
        type: 'tool_use',
        id: tc.id || `toolu_${Date.now()}_${Math.random().toString(36).slice(2, 8)}`,
        name: fn.name,
        input,
      });
    }
  }

  // 没文本也没工具调用 → 给个空文本块,避免 content 为空数组
  if (content.length === 0) content.push({ type: 'text', text: '' });

  return {
    id: openaiJson.id || `msg_${Date.now()}`,
    type: 'message',
    role: 'assistant',
    model: modelName,
    content,
    stop_reason: mapFinishReason(choice.finish_reason),
    stop_sequence: null,
    usage: {
      input_tokens: usage.prompt_tokens || 0,
      output_tokens: usage.completion_tokens || 0,
    },
  };
}

// 拼一条 Anthropic SSE 事件块 (event: 行 + data: 行，块间用 \n\n 分隔)
function sseEvent(event, data) {
  return `event: ${event}\ndata: ${JSON.stringify(data)}\n\n`;
}

// 把上游 OpenAI SSE 文本(可能带 JoyCode 双前缀/行尾空格/[DONE])
// 解析成 OpenAI chunk 序列，再转成 Anthropic 事件流。
// 返回完整的 Anthropic SSE 文本。
// 关键: 必须处理 OpenAI 流式 tool_calls 增量(index 逐片拼接),
// 否则 kimi/glm 在流式里发起的工具调用会被全丢 → Claude Code 收不到 → 任务卡死。
function openAiStreamToAnthropicSse(rawText, modelName) {
  const lines = rawText.split(/\r?\n/);
  let msgId = `msg_${Date.now()}`;
  let finishReason = null;

  // OpenAI 流式 tool_calls 是按 index 分片累加的:
  //   {tool_calls:[{index:0, id, function:{name, arguments:'{"'}}]}
  //   {tool_calls:[{index:0, function:{arguments:'path'}}]}
  //   {tool_calls:[{index:0, function:{arguments:'":"x"}'}}]}
  // 要按 index 把 arguments/name/id 累积起来。
  const toolAccum = new Map(); // index → {id, name, args}

  const textDeltas = [];

  for (let line of lines) {
    // 去掉 JoyCode 双前缀 data: data: {...}
    while (line.startsWith('data: data: ')) line = line.slice('data: '.length);
    if (!line.startsWith('data: ')) continue;
    let payload = line.slice('data: '.length).replace(/\s+$/, '');
    if (!payload || payload === '[DONE]') continue;
    let chunk;
    try {
      chunk = JSON.parse(payload);
    } catch {
      continue;
    }
    if (chunk.id) msgId = chunk.id;
    const choice = (chunk.choices && chunk.choices[0]) || {};
    const delta = choice.delta || {};
    if (typeof delta.content === 'string') textDeltas.push(delta.content);
    if (Array.isArray(delta.tool_calls)) {
      for (const tc of delta.tool_calls) {
        const idx = tc.index ?? 0;
        let cur = toolAccum.get(idx);
        if (!cur) { cur = { id: '', name: '', args: '' }; toolAccum.set(idx, cur); }
        if (tc.id) cur.id = tc.id;
        const fn = tc.function || {};
        if (fn.name) cur.name = fn.name;
        if (typeof fn.arguments === 'string') cur.args += fn.arguments;
      }
    }
    if (choice.finish_reason) finishReason = choice.finish_reason;
  }

  // 组装 Anthropic 事件序列
  const out = [];
  out.push(sseEvent('message_start', {
    type: 'message_start',
    message: {
      id: msgId,
      type: 'message',
      role: 'assistant',
      model: modelName,
      content: [],
      stop_reason: null,
      stop_sequence: null,
      usage: { input_tokens: 0, output_tokens: 0 },
    },
  }));

  const fullText = textDeltas.join('');
  // Anthropic content block 按顺序: 先文本(若有),再各 tool_use。
  // content_block 的 index 在 start/stop/delta 事件里必须一致。
  let blockIndex = 0;

  if (fullText) {
    out.push(sseEvent('content_block_start', {
      type: 'content_block_start',
      index: blockIndex,
      content_block: { type: 'text', text: '' },
    }));
    out.push(sseEvent('content_block_delta', {
      type: 'content_block_delta',
      index: blockIndex,
      delta: { type: 'text_delta', text: fullText },
    }));
    out.push(sseEvent('content_block_stop', { type: 'content_block_stop', index: blockIndex }));
    blockIndex++;
  }

  // 工具调用按 index 顺序输出
  const sortedTools = [...toolAccum.entries()].sort((a, b) => a[0] - b[0]);
  for (const [, t] of sortedTools) {
    let input = {};
    if (t.args) {
      try { input = JSON.parse(t.args); } catch { input = {}; }
    }
    const toolUseId = t.id || `toolu_${Date.now()}_${Math.random().toString(36).slice(2, 8)}`;
    out.push(sseEvent('content_block_start', {
      type: 'content_block_start',
      index: blockIndex,
      content_block: { type: 'tool_use', id: toolUseId, name: t.name, input: {} },
    }));
    // input_json_delta: 把累积的 arguments 原样塞进去(已 parse 成对象则重新 stringify 成单块)
    out.push(sseEvent('content_block_delta', {
      type: 'content_block_delta',
      index: blockIndex,
      delta: { type: 'input_json_delta', partial_json: t.args || '' },
    }));
    out.push(sseEvent('content_block_stop', { type: 'content_block_stop', index: blockIndex }));
    blockIndex++;
  }

  out.push(sseEvent('message_delta', {
    type: 'message_delta',
    delta: { stop_reason: mapFinishReason(finishReason), stop_sequence: null },
    usage: { output_tokens: 0 },
  }));
  out.push(sseEvent('message_stop', { type: 'message_stop' }));
  return out.join('');
}

let login = readLoginInfo();
let loginFingerprint = login.ptKey;
console.error(`[joycode-proxy] 登录用户: ${login.realName} (${login.erp})`);
console.error(`[joycode-proxy] tenant=${login.tenant} masterBaseUrl=${login.masterBaseUrl}`);
console.error(`[joycode-proxy] ptKey 指纹: ${login.ptKey.slice(0, 8)}...`);
console.error(`[joycode-proxy] 模型: ${FORCE_MODEL ? `强制 ${FORCE_MODEL}` : `映射 (默认 ${DEFAULT_MODEL})`}`);
console.error(`[joycode-proxy] 注意: Claude 模型名按候选探测(默认 ${DEFAULT_MODEL}，上游不认则自动试 ${CLAUDE_MODEL_CANDIDATES.slice(1).join(' / ')})`);
console.error(`[joycode-proxy] 429 退避重试: ${ENABLE_429_RETRY ? `启用(最多${MAX_429_RETRIES}次,单次≤${MAX_429_WAIT_S}s)` : '已关闭(JOYCODE_429_RETRY=0)'}`);

// 重读 ptKey（仅当数据库里的指纹变化时）
function refreshLogin() {
  try {
    const fresh = readLoginInfo();
    if (fresh.ptKey !== loginFingerprint) {
      console.error(`[joycode-proxy] ptKey 已刷新: ${loginFingerprint.slice(0, 8)}... → ${fresh.ptKey.slice(0, 8)}...`);
      login = fresh;
      loginFingerprint = fresh.ptKey;
      return true;
    }
    return false;
  } catch (e) {
    console.error(`[joycode-proxy] 重读登录信息失败: ${e.message}`);
    return false;
  }
}

// 用极小请求探测哪个候选 Claude 模型名可用。返回可用名字或 null。
// 关键: 只要上游不报"模型不存在"就算名字有效(429限流/超限/成功都说明名字对了)。
// 这样即使用户给的名字不精确，也能自动找到上游认的确切名字。
async function probeClaudeModel() {
  for (const name of CLAUDE_MODEL_CANDIDATES) {
    const probeBody = {
      model: name,
      max_tokens: 1,
      messages: [{ role: 'user', content: 'hi' }],
      stream: false,
      tenant: login.tenant,
      orgFullName: login.orgFullName,
      userId: login.userId,
    };
    let buf;
    try {
      const r = await fetch(login.masterBaseUrl + PATH_MAP['/v1/messages'], {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json; charset=UTF-8',
          ptKey: login.ptKey,
          loginType: login.loginType,
          'source-type': 'joycoder-plugin',
        },
        body: JSON.stringify(probeBody),
      });
      buf = Buffer.from(await r.arrayBuffer());
    } catch (e) {
      console.error(`[joycode-proxy] 模型探测 ${name} 网络错误: ${e.message}`);
      continue;
    }
    const candidate = extractJsonCandidate(buf.toString('utf8'));
    let parsed = null;
    try { parsed = candidate ? JSON.parse(candidate) : null; } catch { parsed = null; }
    if (isJoyCodeErrorEnvelope(parsed) && isModelNotFoundError(extractUpstreamError(parsed).message)) {
      console.error(`[joycode-proxy] 模型探测: ${name} → 不存在`);
      continue;
    }
    // 不是"模型不存在" → 名字有效(可能 429/超限/成功)
    console.error(`[joycode-proxy] 模型探测: ${name} → 名字有效 ✓`);
    return name;
  }
  return null;
}

// ---------- JoyCode 上游错误识别 ----------
// JoyCode 网关的坑: 上游模型报错时它仍然返回 HTTP 200，
// content-type 甚至还是 text/event-stream，但 body 只有一行:
//   data: {"error":{"cause":"...","code":400,"message":"模型服务调用失败"},"requestId":"...","result":null}
// 没有 event: 行 → Claude Code 收到 0 个合法事件 → StreamNoEventsError，
// 接着它做非流式重试，又拿到 200 + 这坨 JSON → "JSON but not a Message"。
// 所以必须主动识别这种包装，翻译成标准 Anthropic error 再回给客户端。

// 判断一个 JSON 对象是不是 JoyCode 的错误包装
function isJoyCodeErrorEnvelope(obj) {
  return !!(obj && typeof obj === 'object' && obj.error && !obj.type && !obj.choices);
}

// JoyCode 还有另一种更朴素的错误格式: {"code":401,"data":null,"msg":"账号未登录"}
// 直接把它原样塞进 message 会让用户看到一坨转义 JSON，这里解成人话。
function prettifyUpstreamMessage(text) {
  const t = (text || '').trim();
  if (!t.startsWith('{')) return t;
  try {
    const o = JSON.parse(t);
    const msg = o.msg || o.message || (o.error && (o.error.message || o.error)) || null;
    if (!msg) return t;
    const code = o.code ?? (o.error && o.error.code);
    const readable = typeof msg === 'string' ? msg : JSON.stringify(msg);
    return code ? `${readable} (code=${code})` : readable;
  } catch {
    return t;
  }
}

// 从 JoyCode 错误包装里抽出人类可读的原因。
// cause 字段常常是被转义的上游 Anthropic 错误 JSON，尽量解开它拿到真实 message。
function extractUpstreamError(obj) {
  const err = obj.error || {};
  let realMessage = err.message || '上游调用失败';
  let realType = 'api_error';
  let statusCode = typeof err.code === 'number' ? err.code : 500;

  if (typeof err.cause === 'string' && err.cause.trim().startsWith('{')) {
    try {
      const inner = JSON.parse(err.cause);
      const innerErr = inner.error || inner;
      if (innerErr && innerErr.message) {
        realMessage = innerErr.message;
        if (innerErr.type) realType = innerErr.type;
      }
    } catch {
      realMessage = `${realMessage}: ${err.cause}`;
    }
  } else if (err.cause) {
    realMessage = `${realMessage}: ${JSON.stringify(err.cause)}`;
  }

  // Anthropic 客户端只认这几种 type，映射一下方便它正确处理(比如 429 退避重试)
  const TYPE_BY_STATUS = {
    400: 'invalid_request_error',
    401: 'authentication_error',
    403: 'permission_error',
    404: 'not_found_error',
    413: 'request_too_large',
    429: 'rate_limit_error',
    500: 'api_error',
    529: 'overloaded_error',
  };
  const anthropicType = TYPE_BY_STATUS[statusCode] || realType || 'api_error';
  if (statusCode < 400 || statusCode > 599) statusCode = 500;

  const requestId = obj.requestId || '';
  return {
    status: statusCode,
    type: anthropicType,
    message: requestId ? `[JoyCode ${requestId}] ${realMessage}` : realMessage,
  };
}

// 以 SSE 形式把错误发给客户端。
// 注意: 必须先发 message_start 之类的正常事件吗? 不需要 —— Anthropic 协议允许流一开始就是 error 事件，
// 客户端会把它当成 APIError 抛出并显示 message，这正是我们想要的(显示真实原因而不是 malformed)。
function writeSseError(res, status, type, message) {
  const payload = sseEvent('error', { type: 'error', error: { type, message } });
  if (!res.headersSent) {
    res.writeHead(200, {
      'Content-Type': 'text/event-stream; charset=utf-8',
      'Cache-Control': 'no-cache',
      Connection: 'keep-alive',
    });
  }
  res.end(payload);
  console.error(`[joycode-proxy] ⚠️ 已将上游错误转为 SSE error 事件 (${status} ${type}): ${message}`);
}

// 以 JSON 形式返回 Anthropic 标准错误
function writeJsonError(res, status, type, message) {
  const buf = Buffer.from(JSON.stringify({ type: 'error', error: { type, message } }), 'utf8');
  if (!res.headersSent) {
    res.writeHead(status, {
      'Content-Type': 'application/json',
      'Content-Length': String(buf.length),
    });
  }
  res.end(buf);
  console.error(`[joycode-proxy] ⚠️ 已将上游错误转为 JSON error (${status} ${type}): ${message}`);
}

// ---------- 请求体清洗 ----------
// JoyCode 上游只支持「自定义工具」(带 input_schema)，
// Anthropic 的服务端内置工具(web_search / code_execution / computer / text_editor / bash 等，
// 特征是带 type: "xxx_2025xxxx" 而没有 input_schema)会让上游直接 400。
// Claude Code 默认就会带 web_search_20250305，这是本次报错最常见的触发点 → 主动剔除。
function stripUnsupportedTools(body) {
  if (!Array.isArray(body.tools) || body.tools.length === 0) return;
  const kept = [];
  const dropped = [];
  for (const tool of body.tools) {
    if (tool && typeof tool === 'object' && tool.input_schema) kept.push(tool);
    else dropped.push((tool && (tool.name || tool.type)) || 'unknown');
  }
  if (dropped.length) {
    console.error(`[joycode-proxy] 剔除上游不支持的内置工具: ${dropped.join(', ')}`);
    if (kept.length) {
      body.tools = kept;
    } else {
      // 工具全被剔除时不能留空数组，上游会报 tools 不能为空
      delete body.tools;
      delete body.tool_choice;
    }
  }
}

// Anthropic 硬限制: 整个请求里最多 4 个带 cache_control 的 block，超了直接 400:
//   "A maximum of 4 blocks with cache_control may be provided. Found 5."
// Claude Code 会在 tools 末尾、system 末尾、以及最近几条 message 上各打一个缓存断点，
// 长会话里很容易凑够 5 个。删掉多余断点只影响缓存命中率，不影响模型输出，所以可以安全裁剪。
const MAX_CACHE_BLOCKS = parseInt(process.env.JOYCODE_MAX_CACHE_BLOCKS || '4', 10);

// 实测 JoyCode 网关会在转发时自己再注入 cache_control 断点(数量随 tools/system 结构浮动)，
// 所以我们这边守着 4 仍可能被上游判成 5。这里记录"本进程实测可用的上限"，
// 一旦被上游打回就调低，后续请求直接按学到的值裁剪，避免每次都白跑一轮。
let effectiveCacheLimit = MAX_CACHE_BLOCKS;

// 收集请求体里所有带 cache_control 的 block 引用。
// 按上游实际拼 prompt 的顺序: tools → system → messages。
function collectCacheControlBlocks(body) {
  const stable = []; // tools / system: 每轮都一样，缓存复用率最高
  const volatile = []; // messages: 每轮都在变

  const scan = (arr, bucket) => {
    if (!Array.isArray(arr)) return;
    for (const item of arr) {
      if (item && typeof item === 'object' && item.cache_control) bucket.push(item);
    }
  };

  scan(body.tools, stable);
  scan(body.system, stable);
  for (const msg of body.messages || []) {
    if (msg && Array.isArray(msg.content)) scan(msg.content, volatile);
  }
  return { stable, volatile };
}

// 把 cache_control 断点裁到上限以内。
// 取舍原则: 优先保住 tools/system 上的稳定断点(跨轮复用)，
// messages 上只保留最靠后的几个(覆盖最长前缀)，丢掉最早的那些。
function clampCacheControl(body, limit = effectiveCacheLimit) {
  const { stable, volatile } = collectCacheControlBlocks(body);
  const total = stable.length + volatile.length;
  if (total <= limit) return 0;

  const drop = [];

  // 稳定断点本身就超限时，只留最后 limit 个
  let keptStable = stable;
  if (stable.length > limit) {
    keptStable = stable.slice(stable.length - limit);
    drop.push(...stable.slice(0, stable.length - limit));
  }

  // 剩余名额留给最新的 message 断点
  const slots = Math.max(0, limit - keptStable.length);
  if (volatile.length > slots) {
    drop.push(...volatile.slice(0, volatile.length - slots));
  }

  for (const block of drop) delete block.cache_control;
  console.error(
    `[joycode-proxy] cache_control 断点 ${total} 个超过上限 ${limit}，已移除最早的 ${drop.length} 个`
  );
  return drop.length;
}

// 兜底: 彻底移除所有 cache_control(仅在上游仍然抱怨时使用)
function stripAllCacheControl(body) {
  let n = 0;
  const scan = (arr) => {
    if (!Array.isArray(arr)) return;
    for (const item of arr) {
      if (item && typeof item === 'object' && item.cache_control) {
        delete item.cache_control;
        n++;
      }
    }
  };
  scan(body.tools);
  scan(body.system);
  for (const msg of body.messages || []) {
    if (msg && Array.isArray(msg.content)) scan(msg.content);
  }
  return n;
}

// 判断一条上游错误是不是在抱怨 cache_control 超限
function isCacheControlError(text) {
  return /cache_control/i.test(text || '') && /maximum|exceed|too many/i.test(text || '');
}

// 从 "A maximum of 4 blocks with cache_control may be provided. Found 5."
// 里解析出上游认定的上限和实际数量，用来推算我们这边该收紧到多少。
function parseCacheControlError(text) {
  if (!isCacheControlError(text)) return null;
  const max = /maximum of (\d+)/i.exec(text || '');
  const found = /found (\d+)/i.exec(text || '');
  return {
    max: max ? parseInt(max[1], 10) : null,
    found: found ? parseInt(found[1], 10) : null,
  };
}

// ===== 请求体清洗：上游不支持的顶层字段 =====
// JoyCode 网关基于较老的 Anthropic 协议子集，对未知顶层字段一律 400
// ("Extra inputs are not permitted")。Claude Code 每升级一版都可能新增这类字段，
// 这里集中维护黑名单。收录标准: 纯优化/控制型字段，删掉不影响对话内容。
const UNSUPPORTED_TOP_FIELDS = (
  process.env.JOYCODE_STRIP_FIELDS || 'thinking,context_management,output_config'
)
  .split(',')
  .map((s) => s.trim())
  .filter(Boolean);

function stripUnsupportedFields(body) {
  if (!body || typeof body !== 'object') return [];
  const dropped = [];
  for (const key of UNSUPPORTED_TOP_FIELDS) {
    if (body[key] !== undefined) {
      dropped.push(key);
      delete body[key];
    }
  }
  if (dropped.length) {
    console.error(`[joycode-proxy] 删除上游不支持的字段: ${dropped.join(', ')}`);
  }
  return dropped;
}

// 从上游错误里识别"某个字段不被接受"，用于提示需要补进黑名单
function parseUnsupportedFieldError(text) {
  const m = /([A-Za-z_][\w.]*): Extra inputs are not permitted/.exec(text || '');
  return m ? m[1].split('.')[0] : null;
}

// 从一段上游响应体里尽力抠出 JSON 候选。
// 上游错误可能是: 裸 JSON / "data: {...}" / 被套了双前缀的 "data: data: {...}"，
// 还可能前后混着空行。这里逐行剥 data: 前缀，取第一段能解析成对象的内容。
function extractJsonCandidate(rawText) {
  const probe = (rawText || '').trim();
  if (!probe) return null;
  if (probe.startsWith('{')) return probe;
  // 有合法事件流就不当错误处理
  if (/^event:/m.test(probe)) return null;

  for (const line of probe.split('\n')) {
    let s = line.trim();
    if (!s) continue;
    while (s.startsWith('data:')) s = s.slice('data:'.length).trim();
    if (s.startsWith('{')) return s;
  }
  return null;
}

const SKIP_RESP_HEADERS = new Set([
  'content-encoding',
  'transfer-encoding',
  'content-length',
  'connection',
  'keep-alive',
]);

const PATH_MAP = {
  '/v1/messages': '/api/saas/anthropic/v1/messages',
  '/v1/messages/count_tokens': '/api/saas/anthropic/v1/messages/count_tokens',
  '/v1/messages/batches': '/api/saas/anthropic/v1/messages/batches',
};

// Node 的 fetch 失败时只抛一个无信息的 "fetch failed"，真实原因藏在 cause 链里
// (常见: ENOTFOUND=DNS解析不了/没连内网, ECONNREFUSED=端口没开, ETIMEDOUT/UND_ERR_CONNECT_TIMEOUT=超时,
//  ECONNRESET/UND_ERR_SOCKET=代理工具切节点断流)。不展开 cause，用户只看到 "fetch failed" 无法定位。
// 这里把 cause 链展开，并对常见 errno 给一句中文判断，直接指向该查 VPN 还是代理。
function describeFetchError(e) {
  const parts = [`fetch failed: ${e.message || String(e)}`];
  let cur = e.cause;
  let depth = 0;
  let code = null;
  while (cur && depth < 4) {
    code = cur.code || code;
    const bit = cur.code
      ? `${cur.code}${cur.message ? ' — ' + cur.message : ''}`.trim()
      : (cur.message || cur.name || '');
    if (bit) parts.push(`  cause: ${bit}`);
    if (cur.code) break;
    cur = cur.cause;
    depth++;
  }
  const HINT = {
    ENOTFOUND: '→ DNS 解析失败。多半没连京东内网/VPN，或全局代理(TUN/增强模式)劫持了 DNS。先确认能 ping 通 joycode-api-saas.jd.com',
    ECONNREFUSED: '→ 端口拒绝。域名解析到了但服务没开，确认内网可达',
    ECONNRESET: '→ 连接被重置。常见于代理工具在中间断流，试试关掉全局代理',
    ETIMEDOUT: '→ 连接超时。网络不通或被代理拦截',
    UND_ERR_CONNECT_TIMEOUT: '→ 连接超时。网络不通或被代理拦截',
    UND_ERR_SOCKET: '→ socket 错误。常见于代理工具切节点',
    CERT_HAS_EXPIRED: '→ 证书过期。检查系统时间是否准',
  };
  if (code && HINT[code]) parts.push(HINT[code]);
  else if (code) parts.push(`(errno=${code})`);
  return parts.join('\n');
}

// ---------- 429 退避重试辅助 ----------
function sleep(ms) {
  return new Promise((resolve) => setTimeout(resolve, ms));
}

// 解析 Retry-After 头(秒)。只认数字形式,HTTP-date 形式忽略。
function parseRetryAfterS(headers) {
  const ra = headers && headers.get('retry-after');
  if (!ra) return null;
  const n = parseInt(ra, 10);
  return Number.isFinite(n) && n > 0 ? n : null;
}

// 线性退避: 第1次 5s, 第2次 15s, 第3次 25s...
function backoffS(attempt) {
  return Math.min(5 * (2 * attempt + 1), MAX_429_WAIT_S);
}

// 429 提示语。modelName 传上游实际命中的模型名(已映射),让建议精确到具体模型。
function rateLimitHint(modelName) {
  return `[joycode-proxy] 💡 上游速率限制(429): 当前账号 ${modelName} 配额被打满。建议: ①等 1-2 分钟让限流窗口恢复; ②Claude Code 里 /clear 清空会话减小上下文; ③/model 临时换走另一端点的模型(Claude 走 Anthropic 端点 / kimi·glm 走 OpenAI 端点,两者限流策略独立)`;
}

// 判断一段上游响应体是不是 429 错误包装
function is429Envelope(bodyBuf) {
  const candidate = extractJsonCandidate(bodyBuf.toString('utf8'));
  if (!candidate) return false;
  try {
    const parsed = JSON.parse(candidate);
    return isJoyCodeErrorEnvelope(parsed) && extractUpstreamError(parsed).status === 429;
  } catch {
    return false;
  }
}

// 发一次 OpenAI 端点请求。返回 fetch Response。
async function sendOpenAiUpstream(openaiBody) {
  const headers = {
    'Content-Type': 'application/json; charset=UTF-8',
    ptKey: login.ptKey,
    loginType: login.loginType,
    'source-type': 'joycoder-plugin',
  };
  if (openaiBody.stream) headers['Accept'] = 'text/event-stream';
  return fetch(login.masterBaseUrl + OPENAI_UPSTREAM_PATH, {
    method: 'POST',
    headers,
    body: JSON.stringify(openaiBody),
  });
}

// kimi/glm 分支：Anthropic 请求 → OpenAI 上游 → 转回 Anthropic 响应
async function handleOpenAiBranch(res, anthropicBody) {
  const modelForClient = anthropicBody.model; // 回给客户端时保留其请求的名字
  const isStream = anthropicBody.stream === true;
  const openaiBody = anthropicToOpenAiRequest(anthropicBody, login);

  console.error(
    `[joycode-proxy] → [openai] /v1/messages model=${anthropicBody.model}→${openaiBody.model} stream=${isStream}`
  );

  let resp;
  try {
    resp = await sendOpenAiUpstream(openaiBody);
    if ((resp.status === 401 || resp.status === 406) && refreshLogin()) {
      console.error(`[joycode-proxy] [openai] 上游 ${resp.status}，已刷新 ptKey，重试`);
      // 刷新后 login 变了，重建带新 ptKey 的扩展字段
      openaiBody.tenant = login.tenant;
      openaiBody.orgFullName = login.orgFullName;
      openaiBody.userId = login.userId;
      resp = await sendOpenAiUpstream(openaiBody);
    }
  } catch (e) {
    const desc = describeFetchError(e);
    console.error(`[joycode-proxy] [openai] 上游网络错误:\n${desc}`);
    res.writeHead(502, { 'Content-Type': 'application/json' });
    res.end(JSON.stringify({
      error: { type: 'upstream_error', message: `无法连接 ${login.masterBaseUrl}: ${desc}` },
    }));
    return;
  }

  let raw = Buffer.from(await resp.arrayBuffer());
  let ct = resp.headers.get('content-type') || '';

  // 429 退避重试(kimi/glm 也可能触发)
  if (ENABLE_429_RETRY) {
    for (let attempt = 0; attempt < MAX_429_RETRIES; attempt++) {
      if (!is429Envelope(raw)) break;
      const waitS = Math.min(parseRetryAfterS(resp.headers) ?? backoffS(attempt), MAX_429_WAIT_S);
      console.error(
        `[joycode-proxy] [openai] 上游 429 速率限制,退避 ${waitS}s 后重试 (${attempt + 1}/${MAX_429_RETRIES})`
      );
      await sleep(waitS * 1000);
      try {
        resp = await sendOpenAiUpstream(openaiBody);
      } catch (e) {
        console.error(`[joycode-proxy] [openai] 429 重试网络错误:\n${describeFetchError(e)}`);
        res.writeHead(502, { 'Content-Type': 'application/json' });
        res.end(JSON.stringify({
          error: { type: 'upstream_error', message: `重试失败: ${describeFetchError(e)}` },
        }));
        return;
      }
      raw = Buffer.from(await resp.arrayBuffer());
      ct = resp.headers.get('content-type') || '';
    }
  }
  console.error(`[joycode-proxy] ← [openai] ${resp.status} ct=${ct} bytes=${raw.length}`);

  // 调试 kimi/glm 乱码: 把上游回来的原始字节 dump 出来定位编码。
  // 看前几字节 hex 即可判断: 1f 8b=gzip(没被解压) / ef bb bf=UTF-8 BOM /
  // 7b 22="{" 正常JSON开头 / 中文段 e4 bd a0..=正确UTF-8 / 中文段 c4 e3..=GBK /
  // 中文段 c3 83 c2..=UTF-8 被当 Latin-1 双重编码。
  // 开 JOYCODE_DEBUG_OPENAI=1 才输出,平时无影响。
  if (process.env.JOYCODE_DEBUG_OPENAI) {
    const hex = (raw.slice(0, 64).toString('hex').match(/.{1,2}/g) || []).join(' ');
    const preview = raw.slice(0, 400).toString('utf8').replace(/[\r\n]+/g, '\\n');
    console.error(`[joycode-proxy] [debug-openai] content-encoding=${resp.headers.get('content-encoding')}`);
    console.error(`[joycode-proxy] [debug-openai] 前64字节hex: ${hex}`);
    console.error(`[joycode-proxy] [debug-openai] 前400字(utf8解码): ${preview}`);
  }

  // 上游报错 → 转成客户端能识别的 Anthropic error
  if (resp.status !== 200) {
    const info = { status: resp.status, type: 'api_error', message: prettifyUpstreamMessage(raw.toString('utf8').slice(0, 800)) };
    if (isStream) writeSseError(res, info.status, info.type, info.message);
    else writeJsonError(res, info.status, info.type, info.message);
    return;
  }

  // HTTP 200 但 body 是 JoyCode 错误包装 → 同样必须转成 error，不能透传
  {
    const candidate = extractJsonCandidate(raw.toString('utf8'));
    if (candidate) {
      let parsed = null;
      try {
        parsed = JSON.parse(candidate);
      } catch {
        parsed = null;
      }
      if (isJoyCodeErrorEnvelope(parsed)) {
        const info = extractUpstreamError(parsed);
        if (info.status === 429) {
          console.error(rateLimitHint(openaiBody.model));
        }
        if (isStream) writeSseError(res, info.status, info.type, info.message);
        else writeJsonError(res, info.status, info.type, info.message);
        return;
      }
    }
  }

  if (isStream && ct.includes('event-stream')) {
    const sse = openAiStreamToAnthropicSse(raw.toString('utf8'), modelForClient);
    res.writeHead(200, {
      'Content-Type': 'text/event-stream; charset=utf-8',
      'Cache-Control': 'no-cache',
      Connection: 'keep-alive',
    });
    res.end(sse);
    console.error(`[joycode-proxy] [openai] SSE 转换完成 ${sse.length} bytes`);
    return;
  }

  // 非流式（或流式但上游没给 event-stream）：按 JSON 解析转 Anthropic message
  let openaiJson;
  try {
    openaiJson = JSON.parse(raw.toString('utf8'));
  } catch {
    const msg = `上游返回非 JSON: ${raw.toString('utf8').slice(0, 300)}`;
    if (isStream) writeSseError(res, 502, 'api_error', msg);
    else writeJsonError(res, 502, 'api_error', msg);
    return;
  }
  if (openaiJson.error) {
    const msg = typeof openaiJson.error === 'string'
      ? openaiJson.error
      : openaiJson.error.message || JSON.stringify(openaiJson.error);
    if (isStream) writeSseError(res, 502, 'api_error', msg);
    else writeJsonError(res, 502, 'api_error', msg);
    return;
  }

  const anthropicResp = openAiToAnthropicResponse(openaiJson, modelForClient);

  // 客户端要的是流，但上游给了整包 JSON → 合成 SSE，别让客户端收到 0 事件
  if (isStream) {
    const text = (anthropicResp.content[0] && anthropicResp.content[0].text) || '';
    const out = [
      sseEvent('message_start', {
        type: 'message_start',
        message: { ...anthropicResp, content: [], stop_reason: null },
      }),
      sseEvent('content_block_start', {
        type: 'content_block_start',
        index: 0,
        content_block: { type: 'text', text: '' },
      }),
    ];
    if (text) {
      out.push(sseEvent('content_block_delta', {
        type: 'content_block_delta',
        index: 0,
        delta: { type: 'text_delta', text },
      }));
    }
    out.push(sseEvent('content_block_stop', { type: 'content_block_stop', index: 0 }));
    out.push(sseEvent('message_delta', {
      type: 'message_delta',
      delta: { stop_reason: anthropicResp.stop_reason, stop_sequence: null },
      usage: { output_tokens: anthropicResp.usage.output_tokens },
    }));
    out.push(sseEvent('message_stop', { type: 'message_stop' }));
    res.writeHead(200, {
      'Content-Type': 'text/event-stream; charset=utf-8',
      'Cache-Control': 'no-cache',
      Connection: 'keep-alive',
    });
    res.end(out.join(''));
    console.error('[joycode-proxy] [openai] 上游非流式，已合成 SSE');
    return;
  }

  const outBuf = Buffer.from(JSON.stringify(anthropicResp), 'utf8');
  res.writeHead(200, {
    'Content-Type': 'application/json',
    'Content-Length': String(outBuf.length),
  });
  res.end(outBuf);
}

// 启动时探测一次上游连通性。"fetch failed" 的真实原因藏在 cause 里，
// 在这里一次性打出来，免得用户启动 Claude Code 后才看到无信息的报错再来回排查。
// 用 GET / 即可: 哪怕回 404 也说明网络层通了；只有 fetch 抛错才说明连不上。
// 同时顺便探测一下 Claude 模型名是否可用(启动就发现"模型不存在"，不用等第一个请求)。
(async function probeUpstream() {
  const ctrl = new AbortController();
  const timer = setTimeout(() => ctrl.abort(), 8000);
  try {
    const r = await fetch(login.masterBaseUrl + '/', { method: 'GET', signal: ctrl.signal });
    console.error(`[joycode-proxy] 启动探测上游: HTTP ${r.status} ✓ 网络层可达`);
  } catch (e) {
    console.error(`[joycode-proxy] ⚠️ 启动探测: 连不上上游 ${login.masterBaseUrl}`);
    console.error(describeFetchError(e));
    console.error('[joycode-proxy] 请按上面提示检查: ①是否连了京东内网/VPN ②全局代理(Clash/Surge TUN模式)是否劫持了内网域名');
    return;
  } finally {
    clearTimeout(timer);
  }
  // 顺便探测 Claude 模型名是否可用。启动就发现比第一个请求才报错体验好得多。
  if (!FORCE_MODEL) {
    const found = await probeClaudeModel();
    if (found) {
      verifiedClaudeModel = found;
      console.error(`[joycode-proxy] 已锁定可用 Claude 模型名: ${found}`);
    } else {
      console.error(`[joycode-proxy] ⚠️ 所有候选 Claude 模型名都报"模型不存在"，请确认 JoyCode 账号下可用的 Claude 模型`);
    }
  }
})();

const server = createServer(async (req, res) => {
  const url = new URL(req.url, `http://${req.headers.host}`);
  const path = url.pathname;

  if (req.method === 'GET' && (path === '/' || path === '/health')) {
    res.writeHead(200, { 'Content-Type': 'application/json' });
    res.end(JSON.stringify({
      ok: true,
      user: login.erp,
      tenant: login.tenant,
      model: FORCE_MODEL || `(mapped, default=${DEFAULT_MODEL})`,
    }));
    return;
  }

  if (req.method !== 'POST') {
    res.writeHead(405, { 'Content-Type': 'application/json' });
    res.end(JSON.stringify({ error: { message: 'Method Not Allowed' } }));
    return;
  }

  const upstreamPath = PATH_MAP[path];
  if (!upstreamPath) {
    res.writeHead(404, { 'Content-Type': 'application/json' });
    res.end(JSON.stringify({ error: { message: `Not Found: ${path}` } }));
    return;
  }

  const chunks = [];
  for await (const c of req) chunks.push(c);
  const bodyBuf = Buffer.concat(chunks);

  let bodyJson;
  try {
    bodyJson = JSON.parse(bodyBuf.toString('utf8'));
  } catch {
    res.writeHead(400, { 'Content-Type': 'application/json' });
    res.end(JSON.stringify({ error: { message: 'Invalid JSON body' } }));
    return;
  }

  // kimi/glm 不走 Anthropic 协议：转成 OpenAI 协议发上游 OpenAI 端点，再转回 Anthropic 返回。
  // 仅 /v1/messages 做转换(对话/写代码走这个)；count_tokens / batches 保持原路。
  if (path === '/v1/messages' && isOpenAiModel(bodyJson.model)) {
    stripUnsupportedFields(bodyJson);
    stripUnsupportedTools(bodyJson);
    await handleOpenAiBranch(res, bodyJson);
    return;
  }

  // 注入 JoyCode 扩展字段 + 映射模型
  bodyJson.tenant = login.tenant;
  bodyJson.orgFullName = login.orgFullName;
  bodyJson.userId = login.userId;
  bodyJson.model = mapModel(bodyJson.model);

  // JoyCode 上游只认 Anthropic 的一个较老子集，Claude Code 新版本带的字段会被它直接 400：
  //   thinking          → "***.enabled is not supported for this model"（adaptive/effort 它也不认，只能整删）
  //   context_management → "context_management: Extra inputs are not permitted"
  // 这些都是纯优化型字段，删掉不影响对话结果，所以统一黑名单处理。
  stripUnsupportedFields(bodyJson);

  // 剔除上游不支持的 Anthropic 内置服务端工具(web_search 等)，否则上游 400
  stripUnsupportedTools(bodyJson);

  // 裁剪超限的 cache_control 断点(Anthropic 最多 4 个)，否则上游 400
  clampCacheControl(bodyJson);

  const isStream = bodyJson.stream === true;
  const upstreamPathResolved = PATH_MAP[path];

  console.error(
    `[joycode-proxy] → ${path} model=${bodyJson.model} stream=${isStream} bytes=${bodyBuf.length}`
  );
  // 超大请求极易触发限流/被网关拒。2MB+ 的请求(通常是上下文塞太多)几乎必然出问题，
  // 提醒用户 /clear。这跟模型名无关，但常和"模型不存在"等错误同时出现，容易误导排查方向。
  if (bodyBuf.length > 500 * 1024) {
    console.error(`[joycode-proxy] ⚠️ 请求体 ${Math.round(bodyBuf.length / 1024)}KB 超大，极易触发限流/网关拒绝。建议 Claude Code 里 /clear 清空会话`);
  }

  // 单次上游请求。返回 { status, headers, body } 或抛错。
  // needRetry=true 表示该响应当前已消耗 body，调用方可根据 status 决定是否重试。
  async function sendUpstream() {
    const upstreamUrl = login.masterBaseUrl + upstreamPathResolved;
    const headers = {
      'Content-Type': 'application/json; charset=UTF-8',
      ptKey: login.ptKey,
      loginType: login.loginType,
      'source-type': 'joycoder-plugin',
    };
    if (isStream) headers['Accept'] = 'text/event-stream';

    const r = await fetch(upstreamUrl, {
      method: 'POST',
      headers,
      body: JSON.stringify(bodyJson),
    });
    const buf = Buffer.from(await r.arrayBuffer());
    return { status: r.status, headers: r.headers, body: buf };
  }

  let result;
  try {
    result = await sendUpstream();
  } catch (e) {
    const desc = describeFetchError(e);
    console.error(`[joycode-proxy] 上游网络错误:\n${desc}`);
    res.writeHead(502, { 'Content-Type': 'application/json' });
    res.end(JSON.stringify({
      error: { type: 'upstream_error', message: `无法连接 ${login.masterBaseUrl}: ${desc}` },
    }));
    return;
  }

  // 401 / 406 (账号未登录) → 重读 ptKey 重试一次
  if ((result.status === 401 || result.status === 406) && refreshLogin()) {
    console.error(`[joycode-proxy] 上游 ${result.status}，已刷新 ptKey，重试`);
    try {
      result = await sendUpstream();
    } catch (e) {
      const desc = describeFetchError(e);
      console.error(`[joycode-proxy] 重试上游网络错误:\n${desc}`);
      res.writeHead(502, { 'Content-Type': 'application/json' });
      res.end(JSON.stringify({
        error: { type: 'upstream_error', message: `重试失败: ${desc}` },
      }));
      return;
    }
  }

  // 模型不存在 → 用小请求探测候选模型名，试通后用新名字重发。
  // 用户给的名字(如 Claude-Opus-5)可能不是上游认的确切写法(旧的叫 Claude-Opus-4.8-hq)，
  // 这里自动探测 CLAUDE_MODEL_CANDIDATES。只在第一次(还没记住有效名)时探测，避免每请求都试。
  if (!verifiedClaudeModel && isModelNotFoundError(result.body.toString('utf8'))) {
    console.error('[joycode-proxy] 上游报"模型不存在"，用小请求探测候选模型名...');
    const found = await probeClaudeModel();
    if (found) {
      verifiedClaudeModel = found;
      bodyJson.model = found;
      console.error(`[joycode-proxy] 探测到可用模型名: ${found}，用新名字重发请求`);
      try {
        result = await sendUpstream();
      } catch (e) {
        const desc = describeFetchError(e);
        console.error(`[joycode-proxy] 模型重发网络错误:\n${desc}`);
        writeJsonError(res, 502, 'api_error', `模型重发失败: ${desc}`);
        return;
      }
    } else {
      console.error('[joycode-proxy] 所有候选模型名都报"模型不存在"，请在 JoyCode 确认可用的 Claude 模型名');
    }
  }

  // 上游抱怨某个顶层字段不被接受 → 动态删掉并重试。
  // 这样 Claude Code 升级引入新字段时代理能自愈，不必等人改黑名单。
  for (let attempt = 0; attempt < 3; attempt++) {
    const field = parseUnsupportedFieldError(result.body.toString('utf8'));
    if (!field || bodyJson[field] === undefined) break;

    delete bodyJson[field];
    if (!UNSUPPORTED_TOP_FIELDS.includes(field)) UNSUPPORTED_TOP_FIELDS.push(field);
    console.error(`[joycode-proxy] 上游拒绝字段 "${field}"，已删除并记入黑名单，重试中`);
    try {
      result = await sendUpstream();
    } catch (e) {
      console.error(`[joycode-proxy] 字段重试网络错误:\n${describeFetchError(e)}`);
      writeJsonError(res, 502, 'api_error', `重试失败: ${describeFetchError(e)}`);
      return;
    }
  }

  // 上游仍抱怨 cache_control 超限(它自己也会注入断点，实际可用名额比 4 少)
  // → 按它回报的数字逐级收紧重试，最后才全删。只损失缓存命中率，不影响模型输出。
  for (let attempt = 0; attempt < 3; attempt++) {
    const errInfo = parseCacheControlError(result.body.toString('utf8'));
    if (!errInfo) break;

    // 上游说 max=4 found=5 → 说明它额外注入了 (found - 我们发的数量) 个，
    // 保守起见直接把本地上限压到 max - 1，再不行继续往下压。
    const { stable, volatile } = collectCacheControlBlocks(bodyJson);
    const sentCount = stable.length + volatile.length;
    const upstreamMax = errInfo.max ?? effectiveCacheLimit;
    const injected = errInfo.found != null ? Math.max(0, errInfo.found - sentCount) : 1;
    const nextLimit = Math.max(0, Math.min(upstreamMax - injected, sentCount - 1));

    if (nextLimit < effectiveCacheLimit) {
      effectiveCacheLimit = nextLimit;
      console.error(`[joycode-proxy] 上游实际可用 cache_control 名额为 ${nextLimit}，已记住该上限`);
    }

    const removed = nextLimit === 0
      ? stripAllCacheControl(bodyJson)
      : clampCacheControl(bodyJson, nextLimit);
    if (removed <= 0) break;

    console.error(`[joycode-proxy] cache_control 超限重试 #${attempt + 1}（剩余 ${sentCount - removed} 个断点）`);
    try {
      result = await sendUpstream();
    } catch (e) {
      console.error(`[joycode-proxy] cache_control 重试网络错误:\n${describeFetchError(e)}`);
      writeJsonError(res, 502, 'api_error', `重试失败: ${describeFetchError(e)}`);
      return;
    }
  }

  // 429 速率限制: 退避后重试。短窗口型限流等几秒通常就恢复,读上游 Retry-After 更精准。
  // 只重试 429;其它错误不重试。重试用尽仍 429 时,由后面的错误检测把可读错误回给客户端。
  if (ENABLE_429_RETRY) {
    for (let attempt = 0; attempt < MAX_429_RETRIES; attempt++) {
      if (!is429Envelope(result.body)) break;
      const waitS = Math.min(parseRetryAfterS(result.headers) ?? backoffS(attempt), MAX_429_WAIT_S);
      console.error(
        `[joycode-proxy] 上游 429 速率限制,退避 ${waitS}s 后重试 (${attempt + 1}/${MAX_429_RETRIES})`
      );
      await sleep(waitS * 1000);
      try {
        result = await sendUpstream();
      } catch (e) {
        console.error(`[joycode-proxy] 429 重试网络错误:\n${describeFetchError(e)}`);
        writeJsonError(res, 502, 'api_error', `重试失败: ${describeFetchError(e)}`);
        return;
      }
    }
  }

  const ct = result.headers.get('content-type') || '';
  console.error(`[joycode-proxy] ← ${result.status} ct=${ct}`);

  // ---- 关键防线 ----
  // JoyCode 不管成功失败都可能回 HTTP 200，错误信息藏在 body 里。
  // 在做任何 SSE 清洗之前先拦一道，把错误翻译成客户端能读懂的形式，
  // 否则客户端只会看到 "empty or malformed response / 0 stream events"。
  {
    const rawText = result.body.toString('utf8');
    // 两种形态: 裸 JSON(非流式) 或 "data: {...}" / "data: data: {...}"(流式但其实是错误)
    const candidate = extractJsonCandidate(rawText);
    if (candidate) {
      let parsed = null;
      try {
        parsed = JSON.parse(candidate);
      } catch {
        parsed = null;
      }
      if (isJoyCodeErrorEnvelope(parsed)) {
        const info = extractUpstreamError(parsed);
        if (info.status === 429) {
          console.error(rateLimitHint(bodyJson.model));
        }
        if (isStream) writeSseError(res, info.status, info.type, info.message);
        else writeJsonError(res, info.status, info.type, info.message);
        return;
      }
      // 上游返回了 200 + JSON，但既不是错误包装也不是 Anthropic Message → 同样不能透传
      if (parsed && parsed.type !== 'message' && !isStream && result.status === 200) {
        writeJsonError(
          res,
          502,
          'api_error',
          `上游返回了非 Message 的 JSON: ${candidate.slice(0, 500)}`
        );
        return;
      }
    }
  }

  // JoyCode 的 SSE 每行都被套了双 data: 前缀 (违反规范)，Claude Code 解析不动。
  // data: event: message_start  →  event: message_start
  // data: data: {...}            →  data: {...}
  // 另外 JoyCode 在流末尾加了 OpenAI 风格的 "data: [DONE]"，Anthropic 协议不用，
  // Claude Code SDK 会尝试 JSON.parse("[DONE]") 失败 → "malformed response"。删掉。
  // 同时 JoyCode 在每个 data: 行末尾会多塞一个空格，也清掉。
  // SSE 规范要求每个事件以空行分隔，JoyCode 有时只给单 \n，补成 \n\n。
  let bodyOut = result.body;
  if (isStream && ct.includes('event-stream')) {
    let text = result.body.toString('utf8');
    // JoyCode 上游 SSE 实际格式 (每行间都有空行):
    //   data: event: message_start\n\ndata: data: {...}\n\ndata: event: content_block_start\n\n...
    // 问题:
    // 1. 双前缀: "data: event: foo" / "data: data: {...}"
    // 2. event: 和 data: 之间有空行，不能把空行当事件分隔符
    // 3. 末尾 "data: [DONE]" (OpenAI 风格，Anthropic 不要)
    // 策略: 按 event: 行作为事件起点，data: 行附加到当前事件，遇到新 event: 才结束上一个事件
    const lines = text.split(/\r?\n/);
    const events = [];
    let cur = null;
    for (let line of lines) {
      let kind = null, val = null;
      if (line.startsWith('data: event: ')) {
        kind = 'event'; val = line.slice('data: event: '.length);
      } else if (line.startsWith('data: data: ')) {
        kind = 'data'; val = line.slice('data: data: '.length);
      } else if (line.startsWith('data: [DONE]')) {
        continue; // 跳过 OpenAI 风格的结束标记
      } else if (line.startsWith('event: ')) {
        kind = 'event'; val = line.slice('event: '.length);
      } else if (line.startsWith('data: ')) {
        kind = 'data'; val = line.slice('data: '.length);
      } else if (line === 'data:') {
        kind = 'data'; val = '';
      } else {
        // 空行和其他行都跳过，不作为事件分隔符
        // (上游用空行分隔 event: 和 data:，不能在这里 push)
        continue;
      }
      // 遇到新 event: 时，先结束上一个事件
      if (kind === 'event' && cur && cur.event !== null) {
        events.push(cur);
        cur = null;
      }
      // JoyCode 在 data: 行末尾多塞空格，会导致 JSON.parse 失败，trim 掉
      if (typeof val === 'string') val = val.replace(/\s+$/, '');
      if (!cur) cur = { event: null, data: null };
      if (kind === 'event') cur.event = val;
      else if (kind === 'data') {
        // SSE 规范: 多行 data 用 \n 连接
        if (cur.data === null) cur.data = val;
        else cur.data += '\n' + val;
      }
    }
    if (cur) events.push(cur);

     if (events.length === 0) {
      console.error('[joycode-proxy] ⚠️ SSE 清洗后 events 为空，原始响应前 500 字:');
      console.error(text.slice(0, 500));
      // 绝不能回一个空流: 客户端会报 StreamNoEventsError 然后非流式重试，
      // 最终显示成含糊的 "empty or malformed response"。直接给出可读错误。
      writeSseError(
        res,
        502,
        'api_error',
        `上游返回的 SSE 中没有任何合法事件。原始响应: ${text.slice(0, 500) || '(空)'}`
      );
      return;
    }

    // SSE 规范: 一个事件内的 event: 和 data: 行之间用单 \n 连接，事件之间用 \n\n 分隔
    // 之前 bug: 每行后都加 \n，导致 event: message_start\n\ndata:... 被空行截断，
    // SDK 把 event: 当成独立事件 (data 为空)，data: 当成另一个无 event 的事件 → JSON.parse 失败
    // 正确写法: event: 和 data: 在同一块（单 \n 分隔），块之间用 \n\n
    const blocks = [];
    for (const ev of events) {
      const lines = [];
      if (ev.event) lines.push(`event: ${ev.event}`);
      if (ev.data !== null) lines.push(`data: ${ev.data}`);
      blocks.push(lines.join('\n'));
    }
    text = blocks.join('\n\n') + '\n\n';
    bodyOut = Buffer.from(text, 'utf8');
    console.error(`[joycode-proxy] SSE 清洗: ${events.length} events, ${bodyOut.length} bytes [新格式]`);
  } else if (isStream) {
    // 流式但 content-type 不是 event-stream。此时绝不能把 JSON 套上
    // transfer-encoding: chunked 原样丢给客户端(那正是 "0 stream events" 的成因)。
    const text = result.body.toString('utf8');
    console.error('[joycode-proxy] ⚠️ stream=true 但 content-type=' + ct + '，前 500 字:');
    console.error(text.slice(0, 500));

    let parsed = null;
    try {
      parsed = JSON.parse(text);
    } catch {
      parsed = null;
    }

    // 上游其实给了一个完整的 Anthropic Message(非流式) → 就地合成一段合法 SSE，
    // 这样客户端依然能正常收到内容，不必失败。
    if (parsed && parsed.type === 'message' && Array.isArray(parsed.content)) {
      const fullText = parsed.content
        .filter((b) => b && b.type === 'text')
        .map((b) => b.text || '')
        .join('');
      const out = [
        sseEvent('message_start', {
          type: 'message_start',
          message: {
            id: parsed.id || `msg_${Date.now()}`,
            type: 'message',
            role: 'assistant',
            model: parsed.model || bodyJson.model,
            content: [],
            stop_reason: null,
            stop_sequence: null,
            usage: parsed.usage || { input_tokens: 0, output_tokens: 0 },
          },
        }),
        sseEvent('content_block_start', {
          type: 'content_block_start',
          index: 0,
          content_block: { type: 'text', text: '' },
        }),
      ];
      if (fullText) {
        out.push(
          sseEvent('content_block_delta', {
            type: 'content_block_delta',
            index: 0,
            delta: { type: 'text_delta', text: fullText },
          })
        );
      }
      out.push(sseEvent('content_block_stop', { type: 'content_block_stop', index: 0 }));
      out.push(
        sseEvent('message_delta', {
          type: 'message_delta',
          delta: {
            stop_reason: parsed.stop_reason || 'end_turn',
            stop_sequence: parsed.stop_sequence ?? null,
          },
          usage: { output_tokens: (parsed.usage && parsed.usage.output_tokens) || 0 },
        })
      );
      out.push(sseEvent('message_stop', { type: 'message_stop' }));

      const sseBuf = Buffer.from(out.join(''), 'utf8');
      res.writeHead(200, {
        'Content-Type': 'text/event-stream; charset=utf-8',
        'Cache-Control': 'no-cache',
        Connection: 'keep-alive',
      });
      res.end(sseBuf);
      console.error(`[joycode-proxy] 上游返回非流式 Message，已合成 SSE (${sseBuf.length} bytes)`);
      return;
    }

    // 其余情况一律转成 SSE error，让客户端显示真实原因
    const msg = parsed
      ? `上游以 ${ct || '未知类型'} 返回了非 Message 内容: ${JSON.stringify(parsed).slice(0, 500)}`
      : `上游以 ${ct || '未知类型'} 返回了非 SSE 内容: ${text.slice(0, 500) || '(空响应)'}`;
    writeSseError(res, result.status === 200 ? 502 : result.status, 'api_error', msg);
    return;
  }

  const respHeaders = {};
  result.headers.forEach((v, k) => {
    if (!SKIP_RESP_HEADERS.has(k.toLowerCase())) respHeaders[k] = v;
  });
  // 流式响应必须用 chunked，不能让 client 误判 content-length
  if (isStream) {
    delete respHeaders['content-length'];
    respHeaders['transfer-encoding'] = 'chunked';
    // SSE 不缓存
    respHeaders['cache-control'] = 'no-cache';
  }
  res.writeHead(result.status, respHeaders);
  res.end(bodyOut);

  if (result.status === 401 || result.status === 406) {
    console.error(`[joycode-proxy] ⚠️  ${result.status} - ptKey 仍无效，请在 JoyCode app 重新登录`);
  }
});

server.listen(PORT, '127.0.0.1', () => {
  console.error(`[joycode-proxy] 监听 http://127.0.0.1:${PORT}`);
  console.error(`[joycode-proxy] Claude Code 启动命令:`);
  const envLines = [
    `  ANTHROPIC_BASE_URL=http://localhost:${PORT}`,
    `  ANTHROPIC_AUTH_TOKEN=dummy`,
  ];
  if (!FORCE_MODEL) {
    envLines.push(`  ANTHROPIC_MODEL=${DEFAULT_MODEL}`);
    envLines.push(`  ANTHROPIC_DEFAULT_OPUS_MODEL=${DEFAULT_MODEL}`);
    envLines.push(`  ANTHROPIC_DEFAULT_SONNET_MODEL=${DEFAULT_MODEL}`);
    envLines.push(`  ANTHROPIC_DEFAULT_HAIKU_MODEL=${DEFAULT_MODEL}`);
  }
  console.error(envLines.join(' \\\n') + ' \\');
  console.error('  claude');
  console.error('');
  console.error('[joycode-proxy] kimi/glm: 在 Claude Code 里 /model 填 glm-5.3 或 Kimi-k3-jcloud');
  console.error('[joycode-proxy]   (自动转 OpenAI 协议走上游，claude-* 仍走 Anthropic 直连)');
  if (FORCE_MODEL) {
    console.error(`[joycode-proxy] 所有请求强制使用模型: ${FORCE_MODEL}`);
  }
});

process.on('SIGINT', () => {
  console.error('\n[joycode-proxy] 退出');
  process.exit(0);
});
