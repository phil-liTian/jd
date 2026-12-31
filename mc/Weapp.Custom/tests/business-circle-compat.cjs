// 直接加载定制源码模拟登录和插件分支，不构建、不调用线上接口。
/* eslint-disable camelcase, require-await, @typescript-eslint/no-empty-function */
const assert = require('assert')
const fs = require('fs')
const path = require('path')
const { environment } = require('./bv-upgrade-2820.cjs')
const fixtures = require('./business-circle-custom-fixtures.json')
const root = path.resolve(__dirname, '..')
let checks = 0

const extraDependencies = {
  '../../utils/util/trustdecision.js': {},
  '../../utils/util/tdSdk.js': {},
  '../../extra/extraUtils/getDataByTemplate2.js': async () => ({ list: [] }),
  '../../extra/apis/config': { getHomeConfig: async () => ({}) },
  '../../extra/apis/user/index': { isDoubleMember: async () => false },
  '../../extra/apis/common': { getMallExtentionConfig: async () => ({}), getCustomConfig: async () => ({}) },
  '../../extra/extraUtils/mallConfig': { shouldHideMemberAgreement: () => false },
  '../../extra/apis/login.js': { asyncCreateMember: async () => ({}) },
  '../../extra/extraUtils/employee.js': { gotoPage: () => {} },
}
const tick = () => new Promise(resolve => setImmediate(resolve))
async function check (name, run) {
  await run()
  checks++
  console.log(`通过：${name}`)
}
function selfPage () {
  const self = {
    data: {
      flow: 'classic', useUserAuthorize: true, isRegisterOpenCard: true,
      btnName1: '普通登录', btnName2: '验证码登录',
      wxMNPOpenID: 'page-mini', quickLogin: { wxcardOpen: false }, wxCard: { mch_id: 0 },
      redirectUrl: 'https://m.mallcoo.cn/a/home/10008/general/wxBusinessCircle?auth_scene=BOX&transaction_id=transaction',
    },
    setData: values => {
      for (const [key, value] of Object.entries(values)) {
        const parts = key.split('.')
        let target = self.data
        for (const part of parts.slice(0, -1)) target = target[part]
        target[parts[parts.length - 1]] = value
      }
    },
  }
  return self
}
function setup (fixture, scenario, original = false) {
  const env = environment(extraDependencies)
  const calls = []
  const callbackErrors = []
  let locationCalls = 0
  env.state.pluginUnavailable = scenario === '插件失败'
  env.state.deferPlugin = scenario === '等待插件'
  env.state.login = scenario === '已登录'
  env.state.pluginInterface = {
    getLocation: () => {
      locationCalls++
      if (scenario === '定位同步异常') throw new Error('location error')
      if (scenario === '定位异步失败') return Promise.reject(new Error('location error'))
      if (scenario === '定位未完成') return new Promise(() => {})
      return Promise.resolve()
    },
  }
  env.common.invokeAPI = (url, data, callbacks) => {
    calls.push({ url, data: JSON.parse(JSON.stringify(data)) })
    if (url.endsWith('GetConfig')) {
      if (scenario === '配置失败') callbacks.errorCallback({})
      else Promise.resolve(callbacks.successCallback({ d: { IsOpen: scenario !== '未开启' } })).catch(e => callbackErrors.push(e))
    } else if (url.endsWith('GetWxMchInfo')) {
      if (scenario === '商户号失败') callbacks.errorCallback({})
      else if (scenario === '商户号同步异常') throw new Error('request error')
      else callbacks.successCallback({ d: scenario === '商户号缺失' ? {} : { MchId: 'mch' } })
    } else throw new Error(`未模拟请求：${url}`)
  }
  const self = selfPage()
  if (scenario === '非注册开卡') self.data.isRegisterOpenCard = false
  const card = env.load(fixture.card, original)
  return { env, calls, callbackErrors, self, card, locationCalls: () => locationCalls }
}
async function assertCompleted (pending, name) {
  let completed = false
  let error
  pending.then(() => { completed = true }, e => { error = e })
  await tick()
  assert.ifError(error)
  assert.strictEqual(completed, true, `${name} 不得留下未结束的 Promise`)
}
function plain (value) {
  return JSON.parse(JSON.stringify(value))
}
async function main () {
  assert.strictEqual(fixtures.length, 23)
  for (const fixture of fixtures) {
    const baseline = setup(fixture, '正常', true)
    await assertCompleted(baseline.card.getWxCard(baseline.self), `${fixture.card}原正常流程`)
    for (const scenario of ['正常', '插件失败', '配置失败', '未开启', '非注册开卡', '已登录', '商户号失败', '商户号缺失', '商户号同步异常', '定位同步异常', '定位异步失败', '定位未完成']) {
      if (scenario.startsWith('定位') && !fixture.location) continue
      await check(`${fixture.card} ${scenario}`, async () => {
        const run = setup(fixture, scenario)
        await assertCompleted(run.card.getWxCard(run.self), scenario)
        assert.strictEqual(run.callbackErrors.length, 0)
        if (['插件失败', '配置失败', '未开启', '非注册开卡', '商户号失败', '商户号缺失', '商户号同步异常'].includes(scenario)) {
          assert.strictEqual(run.self.data.flow, 'classic')
          assert.strictEqual(run.self.data.wxCard.mch_id, 0)
          assert.strictEqual(run.self.data.quickLogin.wxcardOpen, false)
          assert.strictEqual(run.self.data.useUserAuthorize, true)
        } else if (scenario === '已登录') {
          const before = setup(fixture, scenario, true)
          await assertCompleted(before.card.getWxCard(before.self), '原已登录分支')
          assert.deepStrictEqual(plain(run.self.data), plain(before.self.data))
        } else {
          assert.deepStrictEqual(plain(run.self.data), plain(baseline.self.data))
          assert.deepStrictEqual(run.calls, baseline.calls)
          if (fixture.location) assert.strictEqual(run.locationCalls(), 1)
        }
        if (scenario === '插件失败') assert.strictEqual(run.calls.length, 0)
      })
    }
    await check(`${fixture.card} 等待插件期间不查询配置`, async () => {
      const run = setup(fixture, '等待插件')
      const pending = run.card.getWxCard(run.self)
      await tick()
      assert.strictEqual(run.calls.length, 0)
      assert.strictEqual(run.self.data.flow, 'classic')
      run.env.state.pluginResolve(run.env.state.pluginInterface)
      await assertCompleted(pending, '插件加载后')
      assert.deepStrictEqual(plain(run.self.data), plain(baseline.self.data))
    })
    await check(`${fixture.card} open 商户号为空时不导航`, async () => {
      const run = setup(fixture, '商户号失败')
      await assertCompleted(run.card.open(run.self, 'argument-mini'), 'open 商户号失败')
      assert.strictEqual(run.env.state.navigation.length, 0)
      assert(!run.self.data.wxCard.isWxCardOpen)
    })
    await check(`${fixture.card} open 保留消息参数和原 openid 来源`, async () => {
      const current = setup(fixture, '正常')
      const original = setup(fixture, '正常', true)
      current.self.data.wxCard.mch_id = original.self.data.wxCard.mch_id = 'stored-mch'
      await current.card.open(current.self, 'argument-mini')
      await original.card.open(original.self, 'argument-mini')
      assert.deepStrictEqual(plain(current.env.state.navigation), plain(original.env.state.navigation))
      assert.strictEqual(new URL(current.env.state.navigation[0].url).searchParams.get('auth_scene'), 'BOX')
      assert.strictEqual(new URL(current.env.state.navigation[0].url).searchParams.get('transaction_id'), 'transaction')
      assert.strictEqual(current.calls.length, 0)
    })
    for (const scenario of ['消息成功', '消息插件失败', '消息插件等待', '普通登录商户号失败', '普通登录配置失败']) {
      await check(`${fixture.identity} ${scenario}与后续初始化`, async () => {
        const configScenario = scenario === '普通登录商户号失败' ? '商户号失败' : scenario === '普通登录配置失败' ? '配置失败' : '正常'
        const run = setup(fixture, configScenario)
        run.env.state.pluginUnavailable = scenario === '消息插件失败'
        run.env.state.deferPlugin = scenario === '消息插件等待'
        run.env.useCard(run.card)
        const page = run.env.load(fixture.identity)
        const initialized = []
        for (const [key, value] of Object.entries(page)) {
          if (typeof value === 'function' && !['onLoad', 'setData', 'getCallbackUrl'].includes(key)) page[key] = () => {}
        }
        page.getMallCardSetting = async () => { page.data.isRegisterOpenCard = true }
        for (const method of ['getAgreement', 'getMallConfig', 'getPageSource']) page[method] = () => initialized.push(method)
        const suffix = scenario.startsWith('消息') ? '?mchid=message-mch&auth_scene=BOX' : ''
        const pending = page.onLoad({ authcode: 'code', redirectUrl: encodeURIComponent(`https://m.mallcoo.cn/a/home/10008/general/wxBusinessCircle${suffix}`) })
        if (scenario === '消息插件等待') {
          await tick()
          assert.strictEqual(page.data.flow, 'classic')
          assert.strictEqual(run.calls.length, 0)
          run.env.state.pluginResolve(run.env.state.pluginInterface)
        }
        await assertCompleted(pending, '页面初始化')
        const success = ['消息成功', '消息插件等待'].includes(scenario)
        assert.strictEqual(page.data.flow, success ? 'wxcard' : 'classic')
        assert.strictEqual(page.data.wxCard.mch_id, success ? 'message-mch' : 0)
        if (success) assert.strictEqual(page.data.quickLogin.wxcardOpen, true)
        const source = fs.readFileSync(path.join(root, fixture.identity), 'utf8')
        for (const method of ['getAgreement', 'getMallConfig', 'getPageSource']) {
          if (source.includes(`this.${method}()`)) assert(initialized.includes(method), `${method} 不应被中断`)
        }
      })
    }
  }
  const general = 'custom/招商集团PAAS/views/general/wxBusinessCircle/wxBusinessCircle.js'
  for (const scenario of ['正常', '插件失败', '定位同步异常', '定位异步失败', '定位未完成']) {
    await check(`${general} ${scenario}`, async () => {
      const run = setup(fixtures[0], scenario)
      const toasts = []
      run.env.common.showToast = text => toasts.push(text)
      const page = run.env.load(general)
      page.data.wxMchId = 'mch'
      page.data.authScene = 'BOX'
      page.data.transactionId = 'transaction'
      const pending = page.openBusinessCirclePlugin('mini', 1)
      if (scenario === '定位未完成') {
        await tick()
        assert.strictEqual(run.env.state.navigation.length, 0)
      } else {
        await assertCompleted(pending, scenario)
        assert.strictEqual(run.env.state.navigation.length, scenario === '正常' ? 1 : 0)
        assert.strictEqual(toasts.length, scenario === '正常' ? 0 : 1)
        if (scenario === '正常') {
          const url = new URL(run.env.state.navigation[0].url)
          assert.strictEqual(url.searchParams.get('member_status'), '1')
          assert.strictEqual(url.searchParams.get('auth_scene'), 'BOX')
          assert.strictEqual(url.searchParams.get('transaction_id'), 'transaction')
        }
      }
    })
  }
  console.log(`全部通过：${checks} 项小白盒兼容验证`)
}
main().catch(error => { console.error(error); process.exitCode = 1 })
