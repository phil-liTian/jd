// 源码模拟验证，不构建、不调用线上接口。
// 模拟对象保留真实接口字段；空函数与立即完成的 async 函数用于替代微信 API。
/* eslint-disable camelcase, require-await, @typescript-eslint/no-empty-function */
const assert = require('assert')
const fs = require('fs')
const path = require('path')
const vm = require('vm')
const cp = require('child_process')
const espree = require('espree')

const root = path.resolve(__dirname, '..')
const landMalls = ['光环集团', '恒隆集团v2', '招商集团PAAS', '湖北交投', '西岸中環', '香港置地']
const identityDirs = [
  '南京建邺吾悦广场/views/identity_c',
  '仁恒置地广场/pages/identity_12243',
  '恒隆集团v2/pages/identity_c',
  '半岛酒店集团/pages/identity_c',
  '香格里拉/pages/identity_c',
]
const parkMalls = ['香港置地', '西岸中環', '三里屯太古里']
let checks = 0

function source (file, original = false) {
  return original
    ? cp.execFileSync('git', ['show', `HEAD:${file}`], { cwd: root, encoding: 'utf8' })
    : fs.readFileSync(path.join(root, file), 'utf8')
}

function environment (extraDependencies = {}) {
  const state = { navigation: [], logs: [], requests: [], cookies: {}, login: false, switchCount: 0, configCount: 0, pluginCount: 0 }
  const app = {
    globalData: { mallId: 10008, domain: 'https://m.mallcoo.cn/', homePageUrl: '/home' },
    setMallId: mid => { app.globalData.mallId = mid },
  }
  const common = {
    getQueryString: (url, key) => new URL(url || '/', 'https://m.mallcoo.cn').searchParams.get(key) || '',
    getCookie: key => state.cookies[key] || 'mini-openid',
    setCookie: (key, value) => { state.cookies[key] = value },
    removeCookie: key => { delete state.cookies[key] },
    isLogin: () => state.login,
    getAuthToken: () => state.login ? 'token' : '',
    isNullOrEmpty: value => !value,
    isLocalDomain: () => true,
    getWxOpenId: () => 'wx-openid',
    addParametsForLoginAndOpencard: () => ({ ops_id: 10007, ops_data: '' }),
    goRoutePage: (url, type) => state.navigation.push({ url, type }),
    goAuthPage: url => state.navigation.push({ url, type: 'auth' }),
    saSetUtmData: () => {},
    logInfo: message => state.logs.push(message),
    logError: message => state.logs.push(message),
    getLigthUID: () => 'uuid',
  }
  common.switchMall = (callback, url) => {
    state.switchCount++
    state.switchCallback = callback
    state.switchUrl = url
    if (!state.deferSwitch) callback()
  }
  const util = {
    deepDecodeURIComponent: value => decodeURIComponent(value),
    getCustomized: () => {},
    getCurentPageUrlWithArgs: () => '',
    signFigures: value => value,
    apiPrefix: value => value,
    invokeAPI_Task: (url, data) => { state.requests.push({ url, data }); return {} },
  }
  let interceptorModule
  let wxcard
  const dependencies = name => {
    if (Object.prototype.hasOwnProperty.call(extraDependencies, name)) return extraDependencies[name]
    if (name.includes('common.js')) return common
    if (name.includes('landInterceptors')) return interceptorModule
    if (name.includes('master.js')) return { build: value => value }
    if (name.includes('WxCountUp')) return class { update () {} }
    if (name.includes('util.js')) return util
    if (name.includes('basicData')) return { getMiniOpenIdSync: async () => {} }
    if (name.includes('lightUser')) return { getLigthUIDSync: async () => {} }
    if (name.includes('auth.js')) return { AcceptMNPTokenSync: async () => {} }
    if (name.includes('wxcard')) return wxcard
    if (name.includes('route.js')) return { init: () => {} }
    if (name.includes('config/site')) return { Cookie_MiniProgramOpenIDName: 'openid' }
    if (name.includes('config/api') || name.includes('statistics') || name.includes('blacklist')) return {}
    throw new Error(`未模拟依赖：${name}`)
  }
  const wx = {
    navigateTo: options => state.navigation.push({ url: options.url, type: 'navigateTo' }),
    reLaunch: options => state.navigation.push({ url: options.url, type: 'reLaunch' }),
    setNavigationBarColor: () => {},
    getLaunchOptionsSync: () => ({ query: {} }),
  }
  const plugin = () => {
    state.pluginCount++
    if (state.pluginUnavailable) throw new Error('plugin unavailable')
    return state.pluginInterface || {}
  }
  plugin.async = async () => {
    if (state.deferPlugin) {
      state.pluginCount++
      return new Promise(resolve => { state.pluginResolve = resolve })
    }
    return plugin()
  }
  function load (file, original = false) {
    const module = { exports: {} }
    let page
    const code = source(file, original)
      .replace(/import\s*\{([^}]+)\}\s*from\s*(['"])([^'"]+)\2;?/g, (match, names, quote, dependency) => `const {${names.replace(/\bas\b/g, ':')}} = require('${dependency}')`)
      .replace(/import\s+(\w+)\s+from\s+(['"])([^'"]+)\2;?/g, 'const $1 = require(\'$3\')')
    vm.runInNewContext(code, {
      module, exports: module.exports, require: dependencies, getApp: () => app,
      getCurrentPages: () => [], wx, console, URL, setTimeout, clearTimeout, requirePlugin: plugin,
      Page: value => { page = preparePage(value); return page },
    }, { filename: file })
    if (!page) return module.exports
    return page
  }
  function preparePage (page) {
    page.data = JSON.parse(JSON.stringify(page.data))
    page.setData = data => {
      for (const [key, value] of Object.entries(data)) {
        const parts = key.split('.')
        let target = page.data
        for (const part of parts.slice(0, -1)) target = target[part] || (target[part] = {})
        target[parts[parts.length - 1]] = value
      }
    }
    return page
  }
  interceptorModule = load('Mall/utils/page/landInterceptors.js')
  wxcard = { getWxCard: async () => { state.configCount++ } }
  return { state, app, common, load, useCard: value => { wxcard = value } }
}

async function check (name, run) {
  await run()
  checks++
  console.log(`通过：${name}`)
}

async function main () {
  for (const mall of landMalls) {
    const file = `custom/${mall}/utils/page/land.js`
    for (const kind of ['B同场', 'B异场', 'B无来源商场', 'V同场', 'V异场', 'V缺参数', '普通首页', '普通URL', '普通q', '直接H5', '普通scene']) {
      await check(`${mall}入口 ${kind}`, async () => {
        const env = environment()
        const page = env.load(file).page()
        const mid = kind.includes('异场') ? '10009' : '10008'
        let options = {}
        if (kind.startsWith('B')) options = { from: 'wxpay_csb_msg', from_mid: mid, auth_scene: 'WXPAY_CIRCLE_SCAN_BOX', transaction_id: 'txn', mchid: 'mch' }
        if (kind === 'B无来源商场') delete options.from_mid
        if (kind.startsWith('V')) options = { from: 'vehicle_parking_order', from_mid: mid, parking_id: '17', plate_number: '粤B88888', wxp_token: 'token+/=' }
        if (kind === 'V缺参数') delete options.parking_id
        if (kind === '普通URL') options = { url: encodeURIComponent('https://m.mallcoo.cn/a/home/10008') }
        if (kind === '普通q') options = { q: encodeURIComponent('https://m.mallcoo.cn/a/home/10008') }
        if (kind === '直接H5') options = { url: encodeURIComponent('https://example.com/view'), __direct: 1 }
        if (kind === '普通scene') options = { scene: encodeURIComponent('pages/example/index?id=7') }
        await page.onLoad(options)
        for (let tick = 0; tick < 4; tick++) await Promise.resolve()
        if (kind === '直接H5') {
          assert.strictEqual(page.data.url, 'https://example.com/view')
          assert.strictEqual(env.state.navigation.length, 0)
        } else {
          assert.strictEqual(env.state.navigation.length, 1)
          const url = env.state.navigation[0].url
          if (kind.startsWith('B')) {
            assert(url.includes(`/a/home/${mid}/general/wxBusinessCircle`))
            assert(url.includes('auth_scene=WXPAY_CIRCLE_SCAN_BOX&transaction_id=txn&mchid=mch'))
          } else if (kind.startsWith('V') && kind !== 'V缺参数') {
            const parsed = new URL(url)
            assert(parsed.pathname.includes(`/a/parking/${mid}/ParkFee/FeeDetails`))
            assert.strictEqual(parsed.searchParams.get('pid'), '17')
            assert.strictEqual(parsed.searchParams.get('plate'), '粤B88888')
            assert.strictEqual(parsed.searchParams.get('wxp_token'), 'token+/=')
            assert.strictEqual(parsed.searchParams.get('from'), 'vehicle_parking_order')
          } else if (kind === '普通scene') assert.strictEqual(url, '/pages/example/index?id=7')
          else if (kind === '普通URL' || kind === '普通q') assert.strictEqual(url, 'https://m.mallcoo.cn/a/home/10008')
          else assert.strictEqual(url, '/home')
        }
        assert.strictEqual(env.state.switchCount, kind.includes('异场') ? 1 : 0)
        if (kind.includes('异场')) assert.strictEqual(env.state.cookies.selectMallId, mid)
        if ((kind.startsWith('B') || kind.startsWith('V')) && kind !== 'V缺参数') assert.strictEqual(env.app.globalData.notSwitchMallByLocation, true)
      })
    }
    await check(`${mall}切场完成前不导航`, async () => {
      const env = environment()
      env.state.deferSwitch = true
      const page = env.load(file).page()
      const pending = page.onLoad({ from: 'vehicle_parking_order', from_mid: '10009', parking_id: '17', plate_number: '粤B88888' })
      await Promise.resolve()
      assert.strictEqual(env.state.navigation.length, 0)
      env.state.switchCallback()
      await pending
      assert.strictEqual(env.state.navigation.length, 1)
    })
  }
  for (const dir of identityDirs) {
    for (const query of ['', '?auth_scene=BOX', '?transaction_id=txn', '?auth_scene=BOX&transaction_id=txn']) {
      await check(`${dir}插件参数 ${query || '普通入口'}`, async () => {
        const env = environment()
        const card = env.load(`custom/${dir}/wxcard.js`)
        card.getWxMchInfo = async () => 'mch'
        const page = { data: { wxCard: { mch_id: 'mch' }, wxMNPOpenID: 'mini-openid', redirectUrl: `https://m.mallcoo.cn/a/home/10008/general/wxBusinessCircle${query}` }, setData: () => {} }
        await card.open(page)
        const actual = new URL(env.state.navigation[0].url)
        const expected = new URL(page.data.redirectUrl)
        for (const key of ['auth_scene', 'transaction_id']) assert.strictEqual(actual.searchParams.get(key), expected.searchParams.get(key))
        assert.strictEqual(actual.searchParams.get('openid'), 'mini-openid')
        assert.strictEqual(actual.searchParams.get('mch_id'), 'mch')
        assert.strictEqual(actual.searchParams.get('card_open_nav'), 'back')
      })
    }
    for (const scenario of ['消息开卡', '消息插件不可用', '普通登录', '非注册开卡']) {
      await check(`${dir}登录配置 ${scenario}`, async () => {
        const env = environment()
        env.state.pluginUnavailable = scenario === '消息插件不可用'
        const file = `custom/${dir}/${dir.startsWith('南京') ? 'index' : 'identity'}.js`
        const page = env.load(file)
        page.getMallCardSetting = async () => { page.data.isRegisterOpenCard = scenario !== '非注册开卡' }
        for (const method of ['getMall', 'loginForThird', 'getAgreement', 'getMallConfig', 'getPageSource']) page[method] = () => {}
        await page.onLoad({ redirectUrl: encodeURIComponent(`https://m.mallcoo.cn/a/home/10008/general/wxBusinessCircle${scenario === '普通登录' ? '' : '?mchid=message-mch&auth_scene=BOX'}`), authcode: 'code' })
        assert.strictEqual(env.state.configCount, ['消息开卡', '消息插件不可用'].includes(scenario) ? 0 : 1)
        assert.strictEqual(env.state.pluginCount, ['消息开卡', '消息插件不可用'].includes(scenario) ? 1 : 0)
        if (scenario === '消息开卡') {
          assert.strictEqual(page.data.wxCard.mch_id, 'message-mch')
          assert.strictEqual(page.data.flow, 'wxcard')
          assert.strictEqual(page.data.quickLogin.wxcardOpen, true)
        }
        if (scenario === '消息插件不可用') {
          assert.strictEqual(page.data.flow, 'classic')
          assert.strictEqual(page.data.quickLogin.wxcardOpen, false)
          assert.strictEqual(page.data.wxCard.mch_id, 0)
          assert.strictEqual(page.data.useUserAuthorize, true)
        }
      })
    }
    await check(`${dir}异步插件加载成功前保持普通登录`, async () => {
      const env = environment()
      env.state.deferPlugin = true
      const page = env.load(`custom/${dir}/${dir.startsWith('南京') ? 'index' : 'identity'}.js`)
      page.getMallCardSetting = async () => { page.data.isRegisterOpenCard = true }
      for (const method of ['getMall', 'loginForThird', 'getAgreement', 'getMallConfig', 'getPageSource']) page[method] = () => {}
      const pending = page.onLoad({ redirectUrl: encodeURIComponent('https://m.mallcoo.cn/a/home/10008/general/wxBusinessCircle?mchid=message-mch'), authcode: 'code' })
      await new Promise(resolve => setImmediate(resolve))
      assert.strictEqual(page.data.flow, 'classic')
      assert.strictEqual(page.data.quickLogin.wxcardOpen, false)
      env.state.pluginResolve({})
      await pending
      assert.strictEqual(page.data.flow, 'wxcard')
      assert.strictEqual(page.data.wxCard.mch_id, 'message-mch')
    })
  }
  for (const mall of parkMalls) {
    const file = `custom/${mall}/views/park/ParkFee/FeeDetails_c/FeeDetails.js`
    await check(`${mall}实际路由与登录回跳保留消息参数`, () => {
      const env = environment()
      const routes = require(path.join(root, 'custom', mall, `config/${mall === '三里屯太古里' ? 'route' : 'park'}.js`))
      const url = 'https://m.mallcoo.cn/a/parking/10008/ParkFee/FeeDetails?pid=17&plate=%E7%B2%A4B88888&from=vehicle_parking_order&wxp_token=token%2B%2F%3D'
      const route = routes.find(item => new RegExp(item.rule).test(url))
      assert.strictEqual(route.subpackage + route.path, 'views/park/ParkFee/FeeDetails_c/FeeDetails')
      const layout = env.load('Mall/utils/sub_layoutConfig/park.js').layoutConfig
      layout.gotoLogin.call({ pageUrl: url }, { currentTarget: { dataset: {} } })
      const redirect = new URL(env.state.navigation[0].url)
      assert.strictEqual(redirect.searchParams.get('wxp_token'), 'token+/=')
      assert.strictEqual(redirect.searchParams.get('from'), 'vehicle_parking_order')
      assert.strictEqual(redirect.searchParams.get('pid'), '17')
      assert.strictEqual(redirect.searchParams.get('_ops_id'), '5')
    })
    for (const scenario of ['消息未登录', '消息已登录', '普通入口', '消息无token']) {
      await check(`${mall}停车 ${scenario}`, async () => {
        const env = environment()
        env.state.login = scenario === '消息已登录'
        const page = env.load(file)
        const options = { pid: '17', plate: encodeURIComponent('粤B88888') }
        if (scenario !== '普通入口') options.from = 'vehicle_parking_order'
        if (scenario !== '消息无token' && scenario !== '普通入口') options.wxp_token = encodeURIComponent('token+/=')
        page.options = options
        for (const method of ['userHelp', 'first', 'getUUID', '_getMCOpenid', '_clearTaskInterval']) page[method] = () => Promise.resolve()
        page.data.env = false
        await page.onLoad(options)
        await page.onShow()
        assert.strictEqual(page.data.showLoginBtn, scenario !== '普通入口' && !env.state.login)
        assert.strictEqual(page.data.plate, '粤B88888')
        page.uid = 7
        page.data.infoItem = { PlateNo: '粤B88888', Barcode: '', NeedPayAmount: 12.5 }
        page.discountModal = { getRightsModelList: () => ({ freeData: { Minutes: 10, Amount: 2 }, list: [] }) }
        page.requestSubscribeMessageByMsgkey = async () => 'subscribe-id'
        await (page.confirmOrder || page.payOrder).call(page)
        const request = env.state.requests[0]
        assert.strictEqual(request.url, '/ParkFee/PayFeeV31')
        assert.strictEqual(request.data.OrderPrice, 1250)
        assert.strictEqual(request.data.FreeMinutes, 10)
        assert.strictEqual(request.data.FreeAmount, 2)
        if (scenario === '普通入口') {
          assert(!Object.hasOwnProperty.call(request.data, 'WxpToken'))
          assert(!Object.hasOwnProperty.call(request.data, 'FromAppLiteType'))
        } else {
          assert.strictEqual(request.data.FromAppLiteType, 1)
          if (scenario === '消息无token') assert(!Object.hasOwnProperty.call(request.data, 'WxpToken'))
          else assert.strictEqual(request.data.WxpToken, 'token+/=')
        }
      })
    }
  }
  const pluginUpgradeFiles = [
    'custom/南京建邺吾悦广场/views/identity_c/wxcard.js',
    'custom/仁恒置地广场/pages/identity_12243/wxcard.js',
    'custom/香格里拉/pages/identity_c/wxcard.js',
  ]
  for (const file of pluginUpgradeFiles) {
    for (const unavailable of [false, true]) {
      await check(`${file}开卡配置插件${unavailable ? '加载失败' : '等待加载'}`, async () => {
        const env = environment()
        env.state.pluginUnavailable = unavailable
        env.state.deferPlugin = !unavailable
        env.common.invokeAPI = (url, data, callbacks) => {
          env.state.configCount++
          callbacks.successCallback({ d: { IsOpen: false } })
        }
        const card = env.load(file)
        const self = { data: { flow: 'classic' }, setData: () => { throw new Error('不应切换微信卡流程') } }
        const pending = card.getWxCard(self)
        await new Promise(resolve => setImmediate(resolve))
        assert.strictEqual(env.state.configCount, 0)
        assert.strictEqual(env.state.pluginCount, 1)
        if (!unavailable) env.state.pluginResolve({})
        await pending
        assert.strictEqual(env.state.configCount, unavailable ? 0 : 1)
        assert.strictEqual(self.data.flow, 'classic')
      })
    }
  }
  for (const file of pluginUpgradeFiles) {
    for (const scenario of ['开卡正常', '配置失败', '商户号失败', '商户号缺失', '定位同步异常', '定位异步失败']) {
      await check(`${file}${scenario}后结束等待`, async () => {
        const env = environment()
        env.state.pluginInterface = {
          getLocation: () => {
            if (scenario === '定位同步异常') throw new Error('location failed')
            if (scenario === '定位异步失败') return Promise.reject(new Error('location failed'))
            return Promise.resolve()
          },
        }
        env.common.invokeAPI = (url, data, callbacks) => {
          if (url.endsWith('GetConfig')) {
            if (scenario === '配置失败') callbacks.errorCallback({})
            else callbacks.successCallback({ d: { IsOpen: true } })
          } else if (url.endsWith('GetWxMchInfo')) {
            if (scenario === '商户号失败') callbacks.errorCallback({})
            else callbacks.successCallback({ d: scenario === '商户号缺失' ? {} : { MchId: 'mch' } })
          }
        }
        const card = env.load(file)
        const self = {
          data: { flow: 'classic', isRegisterOpenCard: true, wxMNPOpenID: 'mini', wxCard: { mch_id: 0 } },
          setData: data => {
            for (const [key, value] of Object.entries(data)) {
              if (key === 'wxCard.mch_id') self.data.wxCard.mch_id = value
              else self.data[key] = value
            }
          },
        }
        let completed = false
        card.getWxCard(self).then(() => { completed = true })
        await new Promise(resolve => setImmediate(resolve))
        assert.strictEqual(completed, true)
        const classic = ['配置失败', '商户号失败', '商户号缺失'].includes(scenario)
        assert.strictEqual(self.data.flow, classic ? 'classic' : 'wxcard')
        assert.strictEqual(self.data.wxCard.mch_id, classic ? 0 : 'mch')
      })
    }
    await check(`${file}商户号失败时不跳转插件`, async () => {
      const env = environment()
      env.common.invokeAPI = (url, data, callbacks) => callbacks.errorCallback({})
      const card = env.load(file)
      const self = { data: { wxCard: { mch_id: 0 } }, setData: () => { throw new Error('不应打开微信卡') } }
      let completed = false
      card.open(self).then(() => { completed = true })
      await new Promise(resolve => setImmediate(resolve))
      assert.strictEqual(completed, true)
      assert.strictEqual(env.state.navigation.length, 0)
    })
  }
  const modified = cp.execFileSync('git', ['diff', 'HEAD', '--diff-filter=M', '--name-only', '-z', '--', 'custom'], { cwd: root, encoding: 'utf8' }).split('\0').filter(file => file.endsWith('.js'))
  for (const file of modified) {
    // auth.js 的请求回调另由 auth 专项脚本验证。
    if (file === 'custom/崇邦集团/utils/auth/auth.js') continue
    await check(`${file}其他方法保持原逻辑`, () => {
      const parse = code => espree.parse(code, { ecmaVersion: 2020, sourceType: 'module' })
      const methods = code => {
        const results = new Map()
        const visit = node => {
          if (!node || typeof node !== 'object') return
          if (node.type === 'Property' && ['FunctionExpression', 'ArrowFunctionExpression'].includes(node.value.type)) {
            const key = node.key.name || node.key.value
            if (!['onLoad', 'onShow', 'open', 'confirmOrder', 'payOrder'].includes(key) && !(file.endsWith('/wxcard.js') && ['getWxCard', 'getWxMchInfo'].includes(key)) && !(file === 'custom/招商集团PAAS/views/general/wxBusinessCircle/wxBusinessCircle.js' && key === 'openBusinessCirclePlugin')) {
              results.set(key, JSON.stringify(node.value, (name, value) => ['start', 'end', 'raw'].includes(name) ? undefined : value))
            }
          }
          for (const value of Object.values(node)) {
            if (Array.isArray(value)) value.forEach(visit)
            else if (value && typeof value === 'object') visit(value)
          }
        }
        visit(parse(code))
        return results
      }
      assert.deepStrictEqual(methods(source(file)), methods(source(file, true)))
    })
  }
  console.log(`全部通过：${checks} 项`)
}

if (require.main === module) {
  main().catch(error => { console.error(error); process.exitCode = 1 })
}

module.exports = { environment }
