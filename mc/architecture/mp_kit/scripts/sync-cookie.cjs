#!/usr/bin/env node
/**
 * 从 mp-t.mallcoo.cn 同步 mp_session cookie 到 localhost。
 * 依赖：Chrome 以 --remote-debugging-port=9222 启动，且已登录 mp-t.mallcoo.cn。
 */

const http = require('http')

const CDP_PORT = 9222
const SOURCE_URL = 'https://mp-t.mallcoo.cn'
const TARGET_DOMAIN = 'localhost'
const COOKIE_NAME = 'mp_session'

function cdpRequest(path) {
  return new Promise((resolve, reject) => {
    http.get(`http://localhost:${CDP_PORT}${path}`, (res) => {
      let data = ''
      res.on('data', (d) => (data += d))
      res.on('end', () => resolve(JSON.parse(data)))
    }).on('error', reject)
  })
}

function cdpWs(wsUrl, commands) {
  return new Promise((resolve, reject) => {
    // Lazy-require ws so the script can emit a clear error if it's missing
    let WebSocket
    const candidates = [
      'ws',
      `${process.env.HOME}/.claude/skills/browser/browser/node_modules/ws`,
    ]
    for (const p of candidates) {
      try { WebSocket = require(p); break } catch {}
    }
    if (!WebSocket) {
      reject(new Error('缺少依赖 ws，请先运行: npm install ws --save-dev'))
      return
    }

    const ws = new WebSocket(wsUrl)
    const results = {}
    let cmdIndex = 0

    ws.on('error', reject)
    ws.on('open', () => sendNext())

    ws.on('message', (msg) => {
      const data = JSON.parse(msg)
      const cmd = commands.find((c) => c.id === data.id)
      if (!cmd) return
      if (data.error) {
        ws.close()
        reject(new Error(`CDP error on ${cmd.method}: ${data.error.message}`))
        return
      }
      results[cmd.id] = data.result
      cmdIndex++
      if (cmdIndex < commands.length) {
        sendNext()
      } else {
        ws.close()
        resolve(results)
      }
    })

    function sendNext() {
      ws.send(JSON.stringify(commands[cmdIndex]))
    }
  })
}

async function main() {
  // 1. 找到 mp-t.mallcoo.cn 的 tab
  let tabs
  try {
    tabs = await cdpRequest('/json')
  } catch {
    console.log('⚠️  Chrome CDP 未就绪，跳过 cookie 同步（可能 Chrome 尚未启动）')
    process.exit(0)
  }

  const tab = tabs.find((t) => t.type === 'page' && t.url.includes('mallcoo'))
  if (!tab) {
    console.log('⚠️  未找到 mp-t.mallcoo.cn tab，跳过 cookie 同步')
    console.log('   提示：用 --profile 启动 Chrome 并打开 mp-t.mallcoo.cn 登录后重试')
    process.exit(0)
  }

  // 2. 读取 mp_session，写入 localhost
  const results = await cdpWs(tab.webSocketDebuggerUrl, [
    { id: 1, method: 'Network.enable', params: {} },
    { id: 2, method: 'Network.getCookies', params: { urls: [SOURCE_URL] } },
  ])

  const cookies = results[2].cookies
  const mp = cookies.find((c) => c.name === COOKIE_NAME)

  if (!mp) {
    console.log('⚠️  未找到 mp_session，请先在 mp-t.mallcoo.cn 登录后重试')
    process.exit(0)
  }

  // 需要一个新的 ws 连接来执行 setCookie（上一个已关闭）
  await cdpWs(tab.webSocketDebuggerUrl, [
    { id: 1, method: 'Network.enable', params: {} },
    {
      id: 2,
      method: 'Network.setCookie',
      params: {
        name: COOKIE_NAME,
        value: mp.value,
        domain: TARGET_DOMAIN,
        path: '/',
        secure: false,
        httpOnly: mp.httpOnly,
        sameSite: 'Lax',
      },
    },
  ])

  console.log(`✅ mp_session 已同步到 localhost（length: ${mp.value.length}）`)
}

main().catch((err) => {
  console.error('sync-cookie 出错:', err.message)
  process.exit(0) // 非致命，不阻断 dev server 启动
})
