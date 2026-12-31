// 模拟微信卡登录失败与风控回调；不构建、不调用线上接口。
/* eslint-disable camelcase, require-await, @typescript-eslint/no-empty-function */
const assert = require('assert')
const fs = require('fs')
const path = require('path')
const vm = require('vm')
const cp = require('child_process')
const fixtures = require('./business-circle-custom-fixtures.json')
const root = path.resolve(__dirname, '..')
const riskFile = 'custom/香港置地V2/pages/identity/wxcard.js'
const tick = () => new Promise(resolve => setImmediate(resolve))
const plain = value => JSON.parse(JSON.stringify(value))
let checks = 0

function environment (file, original = false) {
  const state = { requests: [], timers: [], toasts: [], navigation: [], cookies: {}, hideLoading: 0, riskCallbacks: null, blacklist: 0, agreement: 0 }
  const common = {
    getcodeSync: async () => 'auth-code',
    getCookie: key => state.cookies[key] || 'openid',
    setCookie: (key, value) => { state.cookies[key] = value },
    getIP: async () => '127.0.0.1',
    getQueryString: () => '',
    formatSlideRequestUrl: url => url,
    showToast: text => state.toasts.push(text),
    goRoutePage: (url, type, extra) => state.navigation.push({ url, type, extra }),
    invokeAPI: (url, data, callbacks) => state.requests.push({ url, data: plain(data), callbacks }),
  }
  const wx = {
    hideLoading: () => { state.hideLoading++ },
    showLoading: () => {},
    getLaunchOptionsSync: () => ({ query: {} }),
    getStorageSync: () => '',
    navigateTo: options => state.navigation.push({ url: options.url, type: 'navigateTo' }),
  }
  const site = new Proxy({}, { get: (target, key) => key })
  const self = {
    data: {
      wxCard: { mch_id: 'mch', isWxCardOpen: true, waitTimeLoading: 3 },
      wxMNPOpenID: 'mini-openid', wxOpenID: 'official-openid', wxOpenCode: 'auth-code',
      redirectUrl: '/original-target', viewHidden: false, loadGraphicPlugin: false,
      acceptAgreementData: {},
    },
    setData: values => {
      for (const [key, value] of Object.entries(values)) {
        const parts = key.split('.')
        let target = self.data
        for (const part of parts.slice(0, -1)) target = target[part]
        target[parts[parts.length - 1]] = value
      }
    },
    getOpenUrl: () => '/ordinary-login',
    fnBlackList: () => { state.blacklist++ },
    getVerifyGraphicParams: () => ({ GraphicToken: 'graphic-token' }),
    getRiskVerifyData: () => ({ RiskToken: 'risk-token' }),
    getTdVerifyData: async () => ({ header: { 'TD-Requested-BlackBox': 'blackbox' } }),
    resetRiskVerifyData: () => {},
    triggerRiskVerify: callbacks => { state.riskCallbacks = callbacks },
    acceptCurrentAgreement: async () => { state.agreement++ },
  }
  function dependency (name) {
    if (name.includes('wxcard')) return card
    if (name.includes('common.js')) return common
    if (name.includes('config/site')) return site
    if (name.includes('trustdecision')) return async () => 'blackbox'
    if (name.includes('basicData')) return { getMiniOpenIdSync: async () => 'mini-openid' }
    if (name.includes('master.js')) return { build: value => value }
    return {}
  }
  function load (target, baseline = false) {
    const module = { exports: {} }
    let page
    const source = baseline
      ? cp.execFileSync('git', ['show', `HEAD:${target}`], { cwd: root, encoding: 'utf8' })
      : fs.readFileSync(path.join(root, target), 'utf8')
    const code = source
      .replace(/import\s+(\w+)\s+from\s+(['"])([^'"]+)\2;?/g, 'const $1 = require(\'$3\')')
      .replace(/import\s*\{([^}]+)\}\s*from\s*(['"])([^'"]+)\2;?/g, 'const {$1} = require(\'$3\')')
    vm.runInNewContext(code, {
      module, require: dependency, wx, getApp: () => ({ globalData: { domain: 'https://m.mallcoo.cn/', mallId: 10008, appId: 'mini-app' } }),
      getCurrentPages: () => [], Page: value => { page = value },
      console: { log: () => {}, error: () => {} },
      setTimeout: (callback, delay) => { state.timers.push({ callback, delay }) },
      setInterval: () => 1, clearInterval: () => {},
      requirePlugin: { async: async () => ({}) },
    }, { filename: target })
    return page || module.exports
  }
  const card = load(file, original)
  function deliver (index, response, failure) {
    const request = state.requests[index]
    assert(request, `请求 ${index} 应已发起`)
    return failure ? request.callbacks.errorCallback(response) : request.callbacks.successCallback(response)
  }
  async function flushTimers () {
    for (let i = 0; state.timers.length; i++) {
      assert(i < 10, '失败后不得反复重试登录')
      const timer = state.timers.shift()
      timer.callback()
      await tick()
    }
  }
  return { state, self, card, deliver, flushTimers, load }
}
function observe (pending) {
  const result = { done: false, value: undefined, error: undefined }
  pending.then(value => { result.done = true; result.value = value }, error => { result.done = true; result.error = error })
  return result
}
async function check (name, run) {
  await run()
  checks++
  console.log(`通过：${name}`)
}
function requestValues (state) {
  return state.requests.map(({ url, data }) => ({ url, data }))
}
function visibleEvents (run) {
  return plain({
    toasts: run.state.toasts, navigation: run.state.navigation,
    hideLoading: run.state.hideLoading, blacklist: run.state.blacklist,
    viewHidden: run.self.data.viewHidden,
  })
}
async function main () {
  assert.strictEqual(fixtures.length, 23)
  for (const fixture of fixtures) {
    await check(`${fixture.card} 成功登录保留接口字段、Cookie、协议及回跳`, async () => {
      const current = environment(fixture.card)
      const original = environment(fixture.card, true)
      for (const run of [current, original]) {
        const result = observe(run.card.login(run.self))
        await tick()
        run.deliver(0, { d: { Mobile: '13800000000', Token: 'token', ProjectType: 11, UserID: 88 } }, false)
        await tick()
        assert.strictEqual(result.done, true)
        assert.strictEqual(result.error, undefined)
      }
      assert.deepStrictEqual(requestValues(current.state), requestValues(original.state))
      assert.deepStrictEqual(plain(current.state.cookies), plain(original.state.cookies))
      assert.deepStrictEqual(plain(current.state.navigation), plain(original.state.navigation))
      assert.deepStrictEqual(plain(current.self.data), plain(original.self.data))
      assert.strictEqual(current.state.agreement, original.state.agreement)
    })
    await check(`${fixture.card} 成功响应尚无手机号保留原处理`, async () => {
      const runs = [environment(fixture.card), environment(fixture.card, true)]
      for (const run of runs) {
        run.self.data.wxCard.waitTimeLoading = 0
        const result = observe(run.card.login(run.self))
        await tick()
        run.deliver(0, { d: {} }, false)
        await tick()
        assert.strictEqual(result.done, true)
        assert.strictEqual(result.error, undefined)
      }
      assert.deepStrictEqual(plain(runs[0].self.data), plain(runs[1].self.data))
      assert.deepStrictEqual(visibleEvents(runs[0]), visibleEvents(runs[1]))
    })
    if (!fixture.card.includes('/招商集团PAAS/')) {
      for (const response of [{}, { d: null }]) {
        await check(`${fixture.card} 成功响应 ${JSON.stringify(response)} 保留原等待到期恢复`, async () => {
          const runs = [environment(fixture.card), environment(fixture.card, true)]
          for (const run of runs) {
            run.self.data.wxCard.waitTimeLoading = 0
            const result = observe(run.card.login(run.self))
            await tick()
            run.deliver(0, response, false)
            await tick()
            assert.strictEqual(result.done, true)
            assert.strictEqual(result.error, undefined)
          }
          assert.deepStrictEqual(plain(runs[0].self.data), plain(runs[1].self.data))
          assert.deepStrictEqual(visibleEvents(runs[0]), visibleEvents(runs[1]))
        })
      }
      for (const response of [{}, { d: null }, { d: {} }]) {
        await check(`${fixture.card} 成功响应 ${JSON.stringify(response)} 等待期间保留原重试`, async () => {
          const runs = [environment(fixture.card), environment(fixture.card, true)]
          for (const run of runs) {
            const result = observe(run.card.login(run.self))
            await tick()
            run.deliver(0, response, false)
            await tick()
            assert.strictEqual(result.done, true)
            assert.strictEqual(result.error, undefined)
            assert.deepStrictEqual(run.state.timers.map(t => t.delay), [300])
            await run.flushTimers()
            assert.strictEqual(run.state.requests.length, 2)
            run.self.data.wxCard.waitTimeLoading = 0
            run.deliver(1, { d: {} }, false)
            await tick()
            await run.flushTimers()
            assert.strictEqual(run.state.timers.length, 0)
          }
          assert.deepStrictEqual(requestValues(runs[0].state), requestValues(runs[1].state))
          assert.deepStrictEqual(plain(runs[0].self.data), plain(runs[1].self.data))
          assert.deepStrictEqual(visibleEvents(runs[0]), visibleEvents(runs[1]))
        })
      }
    }
    const codes = fixture.card === riskFile ? [2, 0, -1, 40001, 2501] : [2, 0, -1, 40001, 2501, 353, 354]
    for (const code of codes) {
      await check(`${fixture.card} 登录失败 ${code} 保留提示和时机，结束等待`, async () => {
        const current = environment(fixture.card)
        const original = environment(fixture.card, true)
        const result = observe(current.card.login(current.self))
        // 升级前 Promise 保持等待，仅比较原回调产生的界面、提示和跳转行为。
        observe(original.card.getLoginStatus(original.self))
        await tick()
        for (const run of [current, original]) run.deliver(0, { m: code, e: '原接口错误提示' }, true)
        assert.deepStrictEqual(current.state.timers.map(t => t.delay), original.state.timers.map(t => t.delay))
        await current.flushTimers()
        await original.flushTimers()
        await tick()
        assert.strictEqual(result.done, true)
        assert.strictEqual(result.error, undefined)
        assert.strictEqual(current.self.data.wxCard.isWxCardOpen, false)
        assert.strictEqual(current.state.requests.length, 1, '普通失败不得进入无手机号重试')
        assert.deepStrictEqual(visibleEvents(current), visibleEvents(original))
      })
    }
    await check(`${fixture.card} getLoginStatus 普通失败返回 null`, async () => {
      const run = environment(fixture.card)
      const result = observe(run.card.getLoginStatus(run.self))
      await tick()
      run.deliver(0, { m: 2, e: '错误提示' }, true)
      await run.flushTimers()
      await tick()
      assert.strictEqual(result.done, true)
      assert.strictEqual(result.error, undefined)
      assert.strictEqual(result.value, null)
    })
  }
  for (const code of [353, 354]) {
    for (const scenario of ['success', 'failure', 'cancel', 'onShow-success', 'onShow-failure', 'onShow-cancel']) {
      const fromPage = scenario.startsWith('onShow-')
      const outcome = scenario.replace('onShow-', '')
      await check(`香港置地 V2 风控 ${code} ${scenario} 保留验证等待并正确结束`, async () => {
        const run = environment(riskFile)
        const page = fromPage && run.load('custom/香港置地V2/pages/identity/identity.js')
        run.self.showCountdown = () => {}
        const result = observe(fromPage ? page.onShow.call(run.self) : run.card.login(run.self))
        await tick()
        run.deliver(0, { m: code, e: '需风控验证' }, true)
        await tick()
        assert(run.state.riskCallbacks)
        assert.strictEqual(result.done, false, '验证完成前不能结束登录')
        assert.strictEqual(run.self.data.wxCard.isWxCardOpen, !fromPage)
        assert.strictEqual(run.state.requests.length, 1)
        if (outcome === 'cancel') {
          run.state.riskCallbacks.fail()
          await tick()
          assert.strictEqual(run.self.data.viewHidden, true)
          assert.strictEqual(run.state.navigation[0].url, '/ordinary-login')
          assert.strictEqual(run.state.requests.length, 1)
        } else {
          run.state.riskCallbacks.success()
          await tick()
          assert.strictEqual(run.state.requests.length, 2)
          assert.strictEqual(result.done, false, '风控通过后继续等待登录接口')
          if (outcome === 'success') run.deliver(1, { d: { Mobile: '13800000000', Token: 'token', ProjectType: 11, UserID: 88 } }, false)
          else run.deliver(1, { m: 2, e: '重试仍失败' }, true)
          await run.flushTimers()
          await tick()
          assert.strictEqual(run.state.requests.length, 2)
          if (outcome === 'success') assert.strictEqual(run.state.navigation[0].url, '/original-target')
          else assert.strictEqual(run.self.data.viewHidden, true)
        }
        assert.strictEqual(result.done, true)
        assert.strictEqual(result.error, undefined)
        assert.strictEqual(run.self.data.wxCard.isWxCardOpen, false)
      })
    }
  }
  for (const fixture of fixtures.filter(f => !f.card.includes('/招商集团PAAS/'))) {
    await check(`${fixture.identity} 实际 onShow 失败后结束，再显示不重复查询`, async () => {
      const run = environment(fixture.card)
      const page = run.load(fixture.identity)
      let countdown = 0
      run.self.getPhoneCode = () => {}
      run.self.showCountdown = () => { countdown++ }
      run.self.resumeCountdown = () => {}
      const result = observe(page.onShow.call(run.self))
      // 页面通过 require('./wxcard') 取得的是同一待测模块。
      await tick()
      run.deliver(0, { m: 2, e: '错误提示' }, true)
      await run.flushTimers()
      await tick()
      assert.strictEqual(result.done, true)
      assert.strictEqual(result.error, undefined)
      assert.strictEqual(countdown, typeof page.showCountdown === 'function' ? 1 : 0)
      assert.strictEqual(run.self.data.wxCard.isWxCardOpen, false)
      const next = observe(page.onShow.call(run.self))
      await tick()
      assert.strictEqual(next.done, true)
      assert.strictEqual(next.error, undefined)
      assert.strictEqual(run.state.requests.length, 1, '再次显示页面不得重复查询已失败的微信卡登录')
      await run.card.open(run.self, 'mini-openid')
      assert.strictEqual(run.self.data.wxCard.isWxCardOpen, true, '重新打开微信卡恢复查询标记')
      assert(run.state.navigation.some(n => n.url.startsWith('plugin://businessCirclePlugin/')))
      const reopened = observe(page.onShow.call(run.self))
      await tick()
      assert.strictEqual(run.state.requests.length, 2, '重新开卡返回后可以重新查询')
      run.deliver(1, { m: 2, e: '再次失败' }, true)
      await run.flushTimers()
      await tick()
      assert.strictEqual(reopened.done, true)
      assert.strictEqual(reopened.error, undefined)
      assert.strictEqual(run.self.data.wxCard.isWxCardOpen, false)
    })
  }
  console.log(`全部通过：${checks} 项微信卡登录失败与风控验证`)
}
main().catch(error => { console.error(error); process.exitCode = 1 })
