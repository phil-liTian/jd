// 源码模拟授权回跳，不构建、不调用线上接口。
/* eslint-disable camelcase, require-await, @typescript-eslint/no-empty-function */
const assert = require('assert')
const fs = require('fs')
const path = require('path')
const vm = require('vm')

const root = path.resolve(__dirname, '..')
let checks = 0

function environment (nativeNetwork = false) {
  const state = { requests: [], callbacks: 0, cookies: {}, agreements: 0, removed: 0, navigation: [], token: '' }
  let now = 20000
  const current = {
    route: 'views/park/ParkFee/FeeDetails/FeeDetails',
    options: { wxp_token: 'token%2B%2F%3D', mchid: 'merchant', auth_scene: '10007', transaction_id: 'transaction' },
  }
  const app = { globalData: { domain: 'https://m.mallcoo.cn/', mallId: 10008, appId: 'app-id', homePageUrl: '/home', goRoutePage: '/pages/index/index' } }
  const common = {
    getAuthToken: () => state.token,
    getcode: callback => callback('mp-code'),
    invokeAPI: (url, data, options) => state.requests.push({ url, data, options }),
    setUserCookie: () => { state.token = 'token' },
    removeUserCookie: () => { state.removed++ },
    goRoutePage: (url, type, internal) => state.navigation.push({ url, type, internal }),
  }
  let wxAuthCode
  const dependencies = name => {
    if (name === '../IMaster.js') return load('Mall/utils/IMaster.js')
    if (name === '../common.js') return common
    if (name === '../app/userAgreement.js') return { execute: () => { state.agreements++ } }
    if (name === '../../utils/config/site.js') return { Cookie_MiniProgramOpenIDName: 'openid', Cookie_LightUID: 'lightUid' }
    if (name === '../../utils/util/util.js') return { getCookie: () => state.token, setCookie: (key, value) => { state.cookies[key] = value } }
    if (name === '../log/log.js') return { logInfo () {}, logError () {} }
    if (name === '../../utils/util/trustdecision.js') return async () => 'black-box'
    if (name === './wxAuthCode.js') return wxAuthCode
    throw new Error(`未模拟依赖：${name}`)
  }
  function load (file) {
    const module = { exports: {} }
    vm.runInNewContext(fs.readFileSync(path.join(root, file), 'utf8'), {
      module, require: dependencies, getApp: () => app, getCurrentPages: () => [current],
      Date: { now: () => now },
      wx: { getSystemInfoSync: () => ({}), request: options => state.requests.push({ url: options.url, data: options.data, options }) },
    }, { filename: file })
    return module.exports
  }
  wxAuthCode = load('Mall/utils/auth/wxAuthCode.js')
  if (nativeNetwork) common.invokeAPI = load('custom/崇邦集团/utils/util/netUtil.js').invokeAPI
  const auth = load('custom/崇邦集团/utils/auth/auth.js')
  const page = { autologinCallback () { state.callbacks++ } }
  async function initialize (options) {
    new auth.auth(page, options)
    await new Promise(resolve => setImmediate(resolve))
  }
  function reply (index, res, completeFirst = false) {
    const { options } = state.requests[index]
    if (nativeNetwork) {
      const response = { data: res, statusCode: 200, header: {} }
      options.success(response)
      options.complete(response)
      return
    }
    if (completeFirst && options.completeCallback) options.completeCallback(res)
    const callback = res && res.m === 1 ? options.successCallback : options.errorCallback
    callback(res)
    if (!completeFirst && options.completeCallback) options.completeCallback(res)
  }
  return { state, auth, page, initialize, reply, wxAuthCode, current, advance: () => { now += 11000 } }
}

async function check (name, run) {
  await run()
  checks++
  console.log(`通过：${name}`)
}

async function main () {
  await check('保留 TD 接口、请求头和普通登录字段', async () => {
    const env = environment()
    await env.initialize()
    const req = env.state.requests[0]
    assert(req.url.endsWith('api/passport/td/wx/mp/login'))
    assert.strictEqual(req.options.header['TD-Requested-BlackBox'], 'black-box')
    assert.strictEqual(req.data.mpAuthCode, 'mp-code')
    assert.strictEqual(req.data.mpAppId, 'app-id')
    assert.strictEqual(req.data.mallId, 10008)
    assert.strictEqual(req.data.authCode, '')
  })
  await check('已有 token 不重复请求', async () => {
    const env = environment()
    env.state.token = 'token'
    await env.initialize({ authcode: 'public-code', fromWxAuthCode: '1' })
    assert.strictEqual(env.state.requests.length, 0)
    assert.strictEqual(env.state.callbacks, 1)
  })
  for (const res of [{ m: 1 }, { m: 328, d: { mpOpenId: 'open', lightUid: 'light' } }, { m: 334, d: { mpOpenId: 'open', lightUid: 'light' } }, { m: -1, d: { Result: 'decline' } }, { m: 500 }, undefined]) {
    await check(`普通登录结束并只回调一次：${res && res.m}`, async () => {
      const env = environment()
      await env.initialize()
      env.reply(0, res)
      assert.strictEqual(env.state.callbacks, 1)
      assert.strictEqual(env.state.agreements, res && res.m === 1 ? 1 : 0)
      assert.strictEqual(env.state.removed, res && res.m === -1 ? 1 : 0)
      if (res && [328, 334].includes(res.m)) assert.deepStrictEqual(env.state.cookies, { openid: 'open', lightUid: 'light' })
      await env.initialize()
      assert.strictEqual(env.state.requests.length, 1)
      assert.strictEqual(env.state.callbacks, 2)
    })
  }
  for (const completeFirst of [false, true]) {
    await check(`308 跳转不结算旧页面，完成回调先执行：${completeFirst}`, async () => {
      const env = environment()
      await env.initialize()
      env.reply(0, { m: 308, d: {} }, completeFirst)
      assert.strictEqual(env.state.callbacks, 0)
      assert.strictEqual(env.state.navigation.length, 1)
      const navigation = env.state.navigation[0]
      assert.strictEqual(navigation.type, 'redirectTo')
      assert.strictEqual(navigation.internal, true)
      const callback = new URL(navigation.url).searchParams.get('callbackUrl')
      assert(callback.includes('wxp_token=token%2B%2F%3D'))
      assert(callback.includes('mchid=merchant'))
      assert(callback.includes('transaction_id=transaction'))
      assert(callback.includes('auth_scene=10007'))
      assert(callback.endsWith('fromWxAuthCode=1'))
      await env.initialize({ authcode: 'public-code', fromWxAuthCode: '1' })
      assert.strictEqual(env.state.requests[1].data.authCode, 'public-code')
      env.reply(1, { m: 1 })
      assert.strictEqual(env.state.callbacks, 1)
      assert.strictEqual(env.state.token, 'token')
    })
  }
  await check('冷却拒绝跳转后正常结束，回跳仍可续登', async () => {
    const env = environment()
    env.wxAuthCode.goGetAuthCode()
    await env.initialize()
    env.reply(0, { m: 308 })
    assert.strictEqual(env.state.callbacks, 1)
    assert.strictEqual(env.state.navigation.length, 1)
    await env.initialize({ authcode: 'public-code', fromWxAuthCode: 1 })
    assert.strictEqual(env.state.requests.length, 2)
    assert.strictEqual(env.state.requests[1].data.authCode, 'public-code')
  })
  await check('携 authCode 再次返回 308，冷却结束仍不重复授权', async () => {
    const env = environment()
    env.advance()
    await env.initialize({ authcode: 'public-code', fromWxAuthCode: 1 })
    env.reply(0, { m: 308 })
    assert.strictEqual(env.state.navigation.length, 0)
    assert.strictEqual(env.state.callbacks, 1)
  })
  for (const options of [{ authcode: 'ignored' }, { fromWxAuthCode: 1 }, { authcode: 'ignored', fromWxAuthCode: 0 }]) {
    await check(`普通参数不能触发授权续登：${JSON.stringify(options)}`, async () => {
      const env = environment()
      await env.initialize(options)
      assert.strictEqual(env.state.requests[0].data.authCode, '')
    })
  }
  for (const m of [1, 328, 334, 500]) {
    await check(`AcceptMNPTokenSync 原返回语义：${m}`, async () => {
      const env = environment()
      const pending = env.auth.AcceptMNPTokenSync(env.page)
      const settled = pending.then(res => ({ res }), error => ({ error }))
      await new Promise(resolve => setImmediate(resolve))
      env.reply(0, { m, d: { mpOpenId: 'open', lightUid: 'light' } })
      const result = await settled
      assert.strictEqual((result.res || result.error).m, m)
      assert.strictEqual(!!result.error, m === 500)
    })
  }
  for (const m of [1, 328]) {
    await check(`崇邦实际 netUtil 与 IMaster：308 回跳后返回 ${m}`, async () => {
      const env = environment(true)
      await env.initialize()
      env.reply(0, { m: 308 })
      assert.strictEqual(env.state.callbacks, 0)
      assert.strictEqual(env.state.navigation.length, 1)
      await env.initialize({ authcode: 'public-code', fromWxAuthCode: '1' })
      assert.strictEqual(env.state.requests[1].data.authCode, 'public-code')
      assert.strictEqual(env.state.requests[1].options.header['TD-Requested-BlackBox'], 'black-box')
      env.reply(1, { m, d: { mpOpenId: 'open', lightUid: 'light' } })
      assert.strictEqual(env.state.callbacks, 1)
      if (m === 328) assert.deepStrictEqual(env.state.cookies, { openid: 'open', lightUid: 'light' })
    })
  }
  console.log(`全部通过：${checks} 项`)
}

main().catch(error => { console.error(error); process.exitCode = 1 })
