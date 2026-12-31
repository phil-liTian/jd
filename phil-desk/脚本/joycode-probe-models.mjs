#!/usr/bin/env node
// JoyCode 模型名诊断脚本
// 逐个试一批 Claude 模型名，分别走 Anthropic 端点和 OpenAI 端点，
// 打印每个的 HTTP 状态 + 响应体前 400 字，一眼看出上游到底认哪个名字、走哪个端点。
//
// 用法: node joycode-probe-models.mjs

import { spawnSync } from 'node:child_process';
import { homedir } from 'node:os';
import { join } from 'node:path';

// 清理代理环境变量(同主脚本，避免内网请求被丢给公网代理)
for (const k of ['HTTP_PROXY','HTTPS_PROXY','ALL_PROXY','http_proxy','https_proxy','all_proxy']) {
  delete process.env[k];
}

const STATE_DB = join(
  homedir(),
  'Library/Application Support/JoyCode/User/globalStorage/state.vscdb'
);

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
  if (!raw) throw new Error('JoyCode state 里没有 JoyCoder.IDE，请先在 JoyCode app 登录');
  const obj = JSON.parse(raw);
  const u = obj.joyCoderUser;
  if (!u || !u.ptKey) throw new Error('JoyCode 未登录，请先在 JoyCode app 登录');
  return {
    ptKey: u.ptKey,
    tenant: u.tenant || 'JD',
    orgFullName: u.orgFullName || '',
    userId: u.userId || '',
    loginType: u.loginType || '',
    masterBaseUrl: (u.masterBaseUrl || 'http://joycode-api-saas.jd.com').replace(/\/$/, ''),
  };
}

const login = readLoginInfo();
console.log(`登录: tenant=${login.tenant} baseUrl=${login.masterBaseUrl} ptKey=${login.ptKey.slice(0,8)}...`);
console.log('='.repeat(80));

// 候选模型名 —— 把能想到的写法都列上，让上游自己判断
const CANDIDATES = [
  'Claude-Opus-5',
  'Claude-Opus-5.0-hq',
  'Claude-Opus-5-hq',
  'Claude-Opus-5.0',
  'Claude-opus-5',
  'claude-opus-5',
  'Claude-Opus-5.5-hq',
  'Claude-Opus-5.5',
  // 旧的，对照看是不是真下架了
  'Claude-Opus-4.8-hq',
];

const ANTHROPIC_PATH = '/api/saas/anthropic/v1/messages';
const OPENAI_PATH = '/api/saas/openai/v1/chat/completions';

function baseHeaders() {
  return {
    'Content-Type': 'application/json; charset=UTF-8',
    ptKey: login.ptKey,
    loginType: login.loginType,
    'source-type': 'joycoder-plugin',
  };
}

// 试 Anthropic 端点(小请求)
async function tryAnthropic(model) {
  const body = {
    model,
    max_tokens: 1,
    messages: [{ role: 'user', content: 'hi' }],
    stream: false,
    tenant: login.tenant,
    orgFullName: login.orgFullName,
    userId: login.userId,
  };
  try {
    const r = await fetch(login.masterBaseUrl + ANTHROPIC_PATH, {
      method: 'POST',
      headers: baseHeaders(),
      body: JSON.stringify(body),
    });
    const buf = Buffer.from(await r.arrayBuffer());
    return { status: r.status, ct: r.headers.get('content-type') || '', body: buf.toString('utf8') };
  } catch (e) {
    return { status: 'NET_ERR', ct: '', body: e.message + (e.cause ? ' / ' + (e.cause.code || e.cause.message) : '') };
  }
}

// 试 OpenAI 端点(小请求)
async function tryOpenAi(model) {
  const body = {
    model,
    max_tokens: 1,
    messages: [{ role: 'user', content: 'hi' }],
    stream: false,
    tenant: login.tenant,
    orgFullName: login.orgFullName,
    userId: login.userId,
  };
  try {
    const r = await fetch(login.masterBaseUrl + OPENAI_PATH, {
      method: 'POST',
      headers: baseHeaders(),
      body: JSON.stringify(body),
    });
    const buf = Buffer.from(await r.arrayBuffer());
    return { status: r.status, ct: r.headers.get('content-type') || '', body: buf.toString('utf8') };
  } catch (e) {
    return { status: 'NET_ERR', ct: '', body: e.message + (e.cause ? ' / ' + (e.cause.code || e.cause.message) : '') };
  }
}

function verdict(resp) {
  const t = resp.body || '';
  // 含正常内容/成功标志 → 可用
  if (resp.status === 200 && !/模型不存在|model not found|not exist|error/i.test(t.slice(0, 200))) {
    return '✓ 似乎可用';
  }
  if (/模型不存在|model not found|model does not exist|no such model/i.test(t)) return '✗ 模型不存在';
  if (/429|too many requests|rate limit/i.test(t)) return '⚠ 限流(但名字有效!)';
  if (/账号未登录|401|unauthorized/i.test(t)) return '⚠ 未登录(ptKey问题)';
  if (resp.status === 'NET_ERR') return '✗ 网络错误';
  return `? 未知 HTTP ${resp.status}`;
}

(async () => {
  for (const model of CANDIDATES) {
    console.log(`\n【${model}】`);
    const a = await tryAnthropic(model);
    console.log(`  Anthropic端点: ${verdict(a)}  HTTP ${a.status} ct=${a.ct}`);
    console.log(`    body: ${a.body.slice(0, 400).replace(/\n/g, ' ')}`);
    const o = await tryOpenAi(model);
    console.log(`  OpenAI端点:    ${verdict(o)}  HTTP ${o.status} ct=${o.ct}`);
    console.log(`    body: ${o.body.slice(0, 400).replace(/\n/g, ' ')}`);
  }
  console.log('\n' + '='.repeat(80));
  console.log('诊断完毕。看上面哪个组合是 ✓ 或 ⚠限流(名字有效)，那就是上游认的。');
})();
