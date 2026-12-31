const fs = require('fs')
const path = require('path')
const Module = require('module')
const assert = require('assert')

/**
 * 入口 A（结果页卡片）「到底有没有发出 GetQuestionnaireEntry 请求」的离线回归用例。
 *
 * 背景：卡片不出现时，最难判断的是「组件没挂载」「请求发了但失败」「按设计没发」这三种情况。
 * 本用例用 Node 打桩小程序运行时，加载 dist 里**真实**的组件与接口层，跑完整链路
 * （组件 -> extra/apis/questionnaire -> instance -> utils/common -> utils/util/netUtil -> wx.request），
 * 断言在下面三种输入下 wx.request 的次数。
 *
 * 注意：读的是 dist（构建产物，开发者工具真正跑的代码），所以改完源码要先跑
 *       bash docs/tools/sync-questionnaire.sh 再跑本用例。
 */

const DIST = path.resolve('dist')
const COMPONENT = path.join(DIST, 'extra/components/mc-questionnaire-entry/index.js')

// Storage 里 cookie `_token` 的格式：值|过期时间|path|domain（这里用假值，只验证链路会把它带进 Header.Token）
const FAKE_TOKEN = 'OFFLINE-CASE-TOKEN|1792822155308|/|'

const makeNodeModuleShim = () => {
  const origLoad = Module._load
  Module._load = function (request, parent, isMain) {
    // 小程序 npm 包（dist/miniprogram_npm）在 Node 里解析不到，打个桩就够了
    if (request === 'crypto-js') {
      const aes = { encrypt: () => ({ toString: () => 'x' }), decrypt: () => ({ toString: () => '{}' }) }
      return { AES: aes, default: { AES: aes }, enc: { Utf8: {} }, mode: {}, pad: {} }
    }
    return origLoad.apply(this, arguments)
  }
}

// dist 里是 ESM（import / export），Node 只认 CJS，就地转一下（只覆盖本链路用到的几种写法）
const makeEsmShim = () => {
  const origCompile = Module.prototype._compile
  Module.prototype._compile = function (content, filename) {
    if (/\.js$/.test(filename) && /^\s*(import|export)\s/m.test(content)) {
      let code = content
      const names = []
      code = code.replace(/^\s*import\s*\{([^}]*)\}\s*from\s*'([^']+)'\s*;?\s*$/gm, (m, vars, mod) => `const {${vars}} = require('${mod}')`)
      code = code.replace(/^\s*import\s+([A-Za-z0-9_$]+)\s+from\s*'([^']+)'\s*;?\s*$/gm, (m, name, mod) => `const ${name} = require('${mod}')`)
      code = code.replace(/^\s*export\s+const\s+([A-Za-z0-9_$]+)/gm, (m, n) => { names.push(n); return `const ${n}` })
      if (names.length) code += `\nmodule.exports = { ${names.map(n => `${n}: ${n}`).join(', ')} }`
      return origCompile.call(this, code, filename)
    }
    return origCompile.call(this, content, filename)
  }
}

// 跑一次「组件 attached」，返回 { requests, instance }
const runComponent = ({ storage, type = 'event_registration_success' }) => {
  const requests = []
  global.wx = {
    getStorageSync: k => (storage[k] === undefined ? '' : storage[k]),
    setStorageSync: (k, v) => { storage[k] = v },
    removeStorageSync: k => { delete storage[k] },
    getExtConfigSync: () => ({ mallId: 12994, domain: 'https://m-bms.cmsk1979.com/' }),
    getAccountInfoSync: () => ({ miniProgram: { envVersion: 'develop' } }),
    getSystemInfoSync: () => ({ model: 'iPhone X', SDKVersion: '3.0.0', system: 'iOS 16.0', version: '8.0.5', statusBarHeight: 44, windowHeight: 800, windowWidth: 375, platform: 'ios' }),
    request: opts => {
      requests.push(opts)
      opts.success && opts.success({ statusCode: 200, header: {}, data: { m: 1, d: { BaseUrl: 'http://q.example.com/', TemporaryToken: 'TK', ExpiresIn: 900, MemberId: '57644448', Questionnaires: [{ Id: '22', Name: 'N', Description: 'D', ThemeColor: '#246BFD', Allowed: true }] } } })
      opts.complete && opts.complete({})
    },
    showToast: () => {}, showLoading: () => {}, hideLoading: () => {},
    navigateTo: () => {}, onMemoryWarning: () => {}, onError: () => {},
  }
  global.getApp = () => ({ globalData: { mallId: 12994, domain: 'https://m-bms.cmsk1979.com/', currentVersion: '2.5.1' } })
  global.getCurrentPages = () => []
  let def = null
  global.Component = d => { def = d }

  delete require.cache[require.resolve(COMPONENT)]
  require(COMPONENT) // 组件文件自己会 require 到真实的接口层（同样走上面的 ESM shim）
  assert.ok(def, 'dist 里的组件没有调用 Component()')

  const inst = { data: Object.assign({}, def.data, { type, projectId: '', shopId: '' }), setData (d) { Object.assign(this.data, d) } }
  Object.assign(inst, def.methods)
  def.lifetimes.attached.call(inst)
  return { requests, inst }
}

makeNodeModuleShim()
makeEsmShim()

// 组件内部是 async（await 接口 Promise），断言前要让微任务跑完
const tick = ms => new Promise(resolve => setTimeout(resolve, ms))

;(async () => {
  // ① 已登录 + 有 type：必须发出 1 次 GetQuestionnaireEntry，且带上 MallID / Type / ProjectId / Header.Token
  const a = runComponent({ storage: { '_token': FAKE_TOKEN, '_mid': '12994|1792822155308|/|' } })
  await tick(50)
  assert.strictEqual(a.requests.length, 1, `已登录时应该发出 1 次请求，实际 ${a.requests.length} 次（0 次 = 组件没挂载或请求被拦）`)
  const req = a.requests[0]
  assert.strictEqual(req.method, 'POST')
  assert.ok(req.url.endsWith('/api/paas-custom/ZhaoShang/GetQuestionnaireEntry'), `请求地址不对：${req.url}`)
  assert.strictEqual(req.data.MallID, 12994, '入参缺 MallID（instance 按 mallIdKey 注入）')
  assert.strictEqual(req.data.Type, 'event_registration_success', '入参缺 Type')
  assert.strictEqual(req.data.ProjectId, '12994', 'ProjectId 应缺省取当前商场 mallId')
  assert.ok(req.data.Header && req.data.Header.Token, '入参缺 Header.Token（公共请求层从 cookie 带）')
  assert.strictEqual(a.inst.data.show, true, '接口返回问卷后组件应展示')
  assert.strictEqual(a.inst.data.questionnaires.length, 1)
  console.log('① 已登录 -> 发出 1 次请求并展示卡片 -> OK')
  console.log('   ' + req.method + ' ' + req.url)
  console.log('   body = ' + JSON.stringify({ MallID: req.data.MallID, Type: req.data.Type, ProjectId: req.data.ProjectId, Header: { Token: '<从 cookie 带>' } }))

  // ② 未登录（Storage 没有 _token）：按设计一次都不发（发了会被公共请求层清 cookie + 跳授权页）
  const b = runComponent({ storage: {} })
  await tick(50)
  assert.strictEqual(b.requests.length, 0, '未登录时不应该发请求（否则会清登录 cookie 并把页面跳去授权页）')
  assert.strictEqual(b.inst.data.show, false, '未登录时组件不应展示')
  console.log('② 未登录 -> 0 次请求（登录态守卫生效）-> OK')

  // ③ 组件没拿到 type（页面漏传属性）：也不发请求，避免打无意义的接口
  const c = runComponent({ storage: { '_token': FAKE_TOKEN }, type: '' })
  await tick(50)
  assert.strictEqual(c.requests.length, 0, '没传 type 时不应发请求')
  console.log('③ 缺 type -> 0 次请求 -> OK')

  console.log('\n全部通过（入口 A 请求链路）')
  // ② 触发的是「登录态未就绪 -> 3 次重试」，还有两个 setTimeout 挂着，断言跑完直接收工
  process.exit(0)
})().catch(err => { console.error(err); process.exit(1) })
