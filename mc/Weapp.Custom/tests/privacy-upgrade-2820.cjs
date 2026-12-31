// 只运行源码与微信 API 模拟，不构建小程序或写入 dist
const assert = require('assert')
const fs = require('fs')
const path = require('path')
const vm = require('vm')
const cp = require('child_process')

const root = path.resolve(__dirname, '..')
const malls = ['TX淮海', 'TX长沙年轻力中心', '卓越集团', '新天地V2', '荟聚', '荟聚办公楼', '重庆IFS', '重庆时代广场']
const managerMalls = ['卓越集团', '荟聚', '荟聚办公楼']
let checks = 0
const historicalSources = new Map()

function baselineSource (tag, file) {
  const key = `${tag}:${file}`
  if (!historicalSources.has(key)) {
    historicalSources.set(key, cp.execFileSync('git', ['-C', path.join(root, 'Mall'), 'show', key], { encoding: 'utf8' }))
  }
  return historicalSources.get(key)
}

function environment (mall, tag, original = false) {
  const state = {
    pages: [{ route: 'views/home/index' }],
    events: [],
    navigation: [],
    toasts: [],
    cookies: {},
    needAuthorization: true,
    saveResult: { m: 1 },
    consentResult: { bizCode: 1 },
    queryResult: { bizCode: 1, data: true },
    openId: 'open-id',
    consentRequests: [],
    queryRequests: [],
    pendingSaves: [],
    app: { globalData: { mallId: 123, _privacyBrowseOnly: false } },
  }
  const common = {
    getCookie: key => state.cookies[key],
    setCookie: (key, value) => { state.cookies[key] = value },
    removeCookie: key => { delete state.cookies[key] },
    getUid: () => 7,
    getLigthUID: () => 8,
    isNullOrEmpty: value => !value,
    saAddEventArg: () => { /* 本测试不发送埋点 */ },
    showToast: message => state.toasts.push(message),
    goHomePage: type => state.navigation.push({ type: 'home', mode: type }),
    goRoutePage: (url, type) => state.navigation.push({ type, url }),
    invokeAPI: (url, data, callbacks) => {
      if (url.endsWith('GetNewPrivacyAgreement')) {
        callbacks.successCallback({ m: 1, d: { ID: 99, Type: 1, AgreementShowType: 0, PrivacyAgreementName: '定制协议' } })
      } else if (state.deferSave) {
        state.pendingSaves.push(callbacks)
      } else if (state.saveResult instanceof Error) {
        callbacks.errorCallback(state.saveResult)
      } else {
        callbacks.successCallback(state.saveResult)
      }
    },
  }
  const wx = {
    getPrivacySetting: options => options.success({ needAuthorization: state.needAuthorization, privacyContractName: '微信隐私协议' }),
    navigateTo: options => {
      state.navigation.push({ type: 'navigateTo', url: options.url })
      if (state.navigateFail) options.fail()
    },
    navigateBack: () => {
      state.navigation.push({ type: 'navigateBack' })
      if (state.pages.length > 1) state.pages.pop()
    },
    reLaunch: options => state.navigation.push({ type: 'reLaunch', url: options.url }),
    exitMiniProgram: options => { state.navigation.push({ type: 'exit' }); options.success() },
  }
  let manager
  let page
  function requireMock (name) {
    if (name.includes('privacyAgreement')) return manager
    if (name.includes('common.js')) return common
    if (name.includes('config/api')) return { 'ApiRootUrl_User': '/user/' }
    if (name.includes('config/site')) return { 'Cookie_LightUID': 'lightUid' }
    if (name.includes('master.js')) return { build: value => value }
    if (name.includes('changeMall.js')) return { params: {} }
    if (name.includes('mallConfig')) return { shouldHideMemberAgreement: () => false }
    throw new Error(`未模拟依赖：${name}`)
  }
  const shared = { wx, require: requireMock, getApp: () => state.app, getCurrentPages: () => state.pages }
  const customManager = path.join(root, 'custom', mall, 'utils/app/privacyAgreement.js')
  const managerPath = fs.existsSync(customManager) ? customManager : path.join(root, 'Mall/utils/app/privacyAgreement.js')
  const module = { exports: {} }
  const managerSource = original && fs.existsSync(customManager)
    ? cp.execFileSync('git', ['show', `HEAD:custom/${mall}/utils/app/privacyAgreement.js`], { encoding: 'utf8' })
    : tag && !fs.existsSync(customManager) ? baselineSource(tag, 'utils/app/privacyAgreement.js') : fs.readFileSync(managerPath, 'utf8')
  vm.runInNewContext(managerSource, { ...shared, module }, { filename: managerPath })
  manager = module.exports
  const pagePath = path.join(root, 'custom', mall, 'pages/privacy/privacy.js')
  const pageSource = original
    ? cp.execFileSync('git', ['show', `HEAD:custom/${mall}/pages/privacy/privacy.js`], { encoding: 'utf8' })
    : fs.readFileSync(pagePath, 'utf8')
  const source = pageSource.replace(/^import .+$/gm, '')
  function createPage () {
    vm.runInNewContext(source, {
      ...shared,
      Page: value => { page = value },
      getOpenId: () => state.openId instanceof Error ? Promise.reject(state.openId) : Promise.resolve(state.openId),
      getConsent: data => {
        state.queryRequests.push(data)
        if (state.onQuery) state.onQuery()
        return state.queryError ? Promise.reject(state.queryError) : Promise.resolve(state.queryResult)
      },
      consentHandler: data => {
        state.consentRequests.push(data)
        return state.consentResult instanceof Error ? Promise.reject(state.consentResult) : Promise.resolve(state.consentResult)
      },
      getCustomConfig: () => Promise.resolve({ data: { configValuesJson: '{}' } }),
      getMallExtentionConfig: () => Promise.resolve({ d: { ConfigValue: '{}' } }),
    }, { filename: pagePath })
    const created = page
    created.setData = data => Object.assign(created.data, data)
    return created
  }
  createPage()
  const begin = async () => {
    manager.handlePrivacyNeed(result => state.events.push(result.event))
    state.pages.push({ route: 'pages/privacy/privacy' })
    await page.onLoad({ mode: 'onNeed' })
    await Promise.resolve()
    page.data.agreementId = 99
  }
  return { state, manager, get page () { return page }, begin, wx, createPage }
}

async function check (name, test) {
  await test()
  checks += 1
  console.log(`通过：${name}`)
}

function plain (value) {
  return JSON.parse(JSON.stringify(value))
}

async function settle () {
  await Promise.resolve()
  await Promise.resolve()
}

function deferred () {
  let resolve
  let reject
  const promise = new Promise((onResolve, onReject) => {
    resolve = onResolve
    reject = onReject
  })
  return { promise, resolve, reject }
}

function declinePage (mall, page) {
  const decline = mall === '卓越集团' ? page.handleBrowseOnly : page.handleDisagree
  decline.call(page)
}

function launchSnapshot (env) {
  const data = plain(env.page.data)
  delete data.mode
  delete data.canBrowseOnly
  return plain({
    data,
    navigation: env.state.navigation,
    cookies: env.state.cookies,
    requests: env.state.consentRequests,
    toasts: env.state.toasts,
    globalData: env.state.app.globalData,
  })
}

async function main () {
  for (const runtime of [false, true]) {
    for (const failure of ['openId', 'query', 'invalidQuery']) {
      await check(`荟聚办公楼：初始化 ${runtime ? '运行期' : '普通'} / ${failure} 异常捕获及后续提交`, async () => {
        const env = environment('荟聚办公楼')
        if (failure === 'openId') env.state.openId = new Error('初始化 OpenID 失败')
        if (failure === 'query') env.state.queryError = new Error('初始化协议查询失败')
        if (failure === 'invalidQuery') env.state.queryResult = null
        const unhandled = []
        const collect = error => unhandled.push(error)
        process.on('unhandledRejection', collect)
        try {
          await assert.doesNotReject(() => runtime ? env.begin() : env.page.onLoad({}))
          await new Promise(resolve => setImmediate(resolve))
          assert.deepStrictEqual(unhandled, [])
        } finally {
          process.removeListener('unhandledRejection', collect)
        }
        assert.deepStrictEqual(env.state.events, [])
        assert.strictEqual(env.page.data.isSubmit, false)
        assert.strictEqual(env.page.data.isShowPrivacy, true)
        assert.strictEqual(env.state.queryRequests.length, failure === 'openId' ? 0 : 1)
        assert.strictEqual(env.state.navigation.length, runtime ? 1 : 0)
        env.state.openId = 'new-open-id'
        await env.page.handleAgree()
        assert.deepStrictEqual(env.state.events, runtime ? ['agree'] : [])
        assert.strictEqual(env.state.consentRequests.length, 1)
      })
    }
  }
  for (const waiting of ['openId', 'query']) {
    for (const close of ['decline', 'unload']) {
      for (const outcome of ['success', 'failure']) {
        await check(`荟聚办公楼：初始化等待 ${waiting} / ${close} 后 ${outcome} 不影响新授权`, async () => {
          const env = environment('荟聚办公楼')
          const request = deferred()
          const queryStarted = deferred()
          env.state.onQuery = () => queryStarted.resolve()
          if (waiting === 'openId') env.state.openId = request.promise
          else env.state.queryResult = request.promise
          const oldPage = env.page
          env.manager.handlePrivacyNeed(result => env.state.events.push(result.event))
          env.state.pages.push({ route: 'pages/privacy/privacy' })
          const pending = oldPage.onLoad({ mode: 'onNeed' })
          if (waiting === 'query') await queryStarted.promise
          else await settle()
          if (close === 'decline') oldPage.handleDisagree()
          else env.wx.navigateBack({ delta: 1 })
          oldPage.onUnload()
          const oldData = plain(oldPage.data)
          const queriedBefore = env.state.queryRequests.length
          env.state.openId = 'new-open-id'
          env.state.queryResult = { bizCode: 1, data: true }
          env.createPage()
          await env.begin()
          const before = plain(env.state.navigation)
          const queriesBefore = env.state.queryRequests.length
          if (outcome === 'success') request.resolve(waiting === 'openId' ? 'old-open-id' : { bizCode: 1, data: false })
          else request.reject(new Error('初始化延迟失败'))
          await assert.doesNotReject(() => pending)
          await settle()
          assert.deepStrictEqual(plain(oldPage.data), oldData)
          assert.deepStrictEqual(env.state.events, ['disagree'])
          assert.deepStrictEqual(plain(env.state.navigation), before)
          assert.strictEqual(env.state.queryRequests.length, queriesBefore)
          assert.strictEqual(queriedBefore, waiting === 'openId' ? 0 : 1)
          await env.page.handleAgree()
          assert.deepStrictEqual(env.state.events, ['disagree', 'agree'])
        })
      }
    }
  }
  for (const mall of managerMalls) {
    await check(`${mall}：新增隐私预检及低基础库分支`, async () => {
      const { manager, state, wx } = environment(mall)
      assert.strictEqual(await manager.checkPrivacyAuthorized(), false)
      state.needAuthorization = false
      assert.strictEqual(await manager.checkPrivacyAuthorized(), true)
      delete wx.getPrivacySetting
      assert.strictEqual(await manager.checkPrivacyAuthorized(), true)
    })
    await check(`${mall}：原管理器方法和白名单保持原样`, () => {
      const current = environment(mall)
      const original = environment(mall, undefined, true)
      for (const [name, value] of Object.entries(original.manager)) {
        if (mall === '荟聚' && name === 'checkPrivacyAuth') continue
        if (['卓越集团', '荟聚办公楼'].includes(mall) && ['execute', 'checkPrivacyAuth'].includes(name)) continue
        if (typeof value === 'function') assert.strictEqual(current.manager[name].toString(), value.toString(), name)
        else assert.deepStrictEqual(plain(current.manager[name]), plain(value), name)
      }
    })
    await check(`${mall}：运行期回调处理与 Mall 2.82.0 一致`, () => {
      function run (env) {
        const events = []
        env.manager.handlePrivacyNeed(result => events.push(['first', result.event]))
        env.manager.handlePrivacyNeed(result => events.push(['second', result.event]))
        env.manager.resolvePrivacyAuth('agree')
        env.manager.resolvePrivacyAuth('disagree')
        return { events, navigation: env.state.navigation }
      }
      const expected = run(environment('TX淮海'))
      assert.deepStrictEqual(plain(run(environment(mall))), plain(expected))
    })
    await check(`${mall}：跳转失败及协议页内调用按标准结束回调`, () => {
      const { manager, state } = environment(mall)
      state.navigateFail = true
      manager.handlePrivacyNeed(result => state.events.push(result.event))
      assert.deepStrictEqual(state.events, ['disagree'])
      state.navigateFail = false
      state.pages = [{ route: 'pages/privacy/privacy' }]
      manager.handlePrivacyNeed(result => state.events.push(result.event))
      assert.deepStrictEqual(state.events, ['disagree', 'disagree'])
      assert.strictEqual(state.navigation.length, 1)
    })
  }
  for (const mall of malls) {
    await check(`${mall}：原保存、协议读取、链接及跳转函数未改动`, () => {
      const current = environment(mall)
      const original = environment(mall, undefined, true)
      const allowed = ['onLoad', 'handleAgree', 'handleDisagree', 'handleBrowseOnly']
      for (const [name, value] of Object.entries(original.page)) {
        if (typeof value === 'function' && !allowed.includes(name)) {
          assert.strictEqual(current.page[name].toString(), value.toString(), name)
        }
      }
      const data = plain(current.page.data)
      delete data.mode
      delete data.canBrowseOnly
      assert.deepStrictEqual(data, plain(original.page.data))
    })
    const scenarios = ['success', 'businessFailure', 'noAgreement', 'emptyOpenId', 'decline']
    for (const scenario of scenarios.filter(value => mall !== '荟聚办公楼' || value !== 'decline')) {
      await check(`${mall}：首屏 ${scenario} 行为与修改前一致`, async () => {
        async function run (original) {
          const env = environment(mall, scenario === 'decline' ? 'std2.80.0' : undefined, original)
          await env.page.onLoad({ fromUrl: encodeURIComponent('/views/custom/origin?mallId=123'), useOriginRoute: 'true' })
          await settle()
          env.page.data.agreementId = scenario === 'noAgreement' ? '' : 99
          if (scenario === 'businessFailure') {
            env.state.saveResult = { m: -1 }
            env.state.consentResult = { bizCode: -1 }
          }
          if (scenario === 'emptyOpenId') env.state.openId = ''
          if (scenario === 'decline') {
            const decline = mall === '卓越集团' ? env.page.handleBrowseOnly : env.page.handleDisagree
            decline.call(env.page)
          } else {
            await env.page.handleAgree()
          }
          await settle()
          return launchSnapshot(env)
        }
        const current = await run(false)
        const original = await run(true)
        if (mall === '卓越集团' && scenario === 'decline') {
          assert.strictEqual(current.globalData._privacyBrowseOnly, false)
          assert.strictEqual(original.globalData._privacyBrowseOnly, true)
          current.globalData._privacyBrowseOnly = original.globalData._privacyBrowseOnly
        }
        if (mall.startsWith('荟聚') && scenario === 'businessFailure') {
          assert.strictEqual(current.data.isSubmit, false)
          assert.strictEqual(original.data.isSubmit, true)
          current.data.isSubmit = original.data.isSubmit
        }
        assert.deepStrictEqual(current, original)
      })
    }
    await check(`${mall}：运行期入口无 fromUrl，同意后结算并回原页`, async () => {
      const { state, page, begin } = environment(mall)
      await begin()
      assert.strictEqual(page.data.fromUrl, '')
      assert.strictEqual(page.data.canBrowseOnly, true)
      await page.handleAgree()
      await settle()
      assert.deepStrictEqual(state.events, ['agree'])
      assert.strictEqual(state.navigation[state.navigation.length - 1].type, 'navigateBack')
      page.onUnload()
      assert.deepStrictEqual(state.events, ['agree'])
    })
    await check(`${mall}：运行期拒绝和物理返回结算回调`, async () => {
      const env = environment(mall)
      await env.begin()
      const decline = mall === '卓越集团' ? env.page.handleBrowseOnly : env.page.handleDisagree
      decline.call(env.page)
      env.page.onUnload()
      assert.deepStrictEqual(env.state.events, ['disagree'])
      assert.strictEqual(env.state.navigation[env.state.navigation.length - 1].type, 'navigateBack')
      const returned = environment(mall)
      await returned.begin()
      returned.page.onUnload()
      assert.deepStrictEqual(returned.state.events, ['disagree'])
    })
    if (!mall.startsWith('荟聚')) {
      await check(`${mall}：仅微信协议按标准结算运行期授权`, async () => {
        const { state, page, begin } = environment(mall)
        await begin()
        page.data.agreementId = ''
        page.handleAgree()
        assert.deepStrictEqual(state.events, ['agree'])
      })
    }
  }
  for (const mall of malls) {
    for (const close of ['decline', 'unload']) {
      for (const outcome of ['success', 'failure']) {
        await check(`${mall}：${close} 后迟到 ${outcome} 不返回或结算后续授权`, async () => {
          for (const nextRequest of [false, true]) {
            const env = environment(mall)
            env.state.pages.push({ route: 'views/service/index' })
            await env.begin()
            const oldPage = env.page
            const request = deferred()
            if (mall.startsWith('荟聚')) env.state.consentResult = request.promise
            else env.state.deferSave = true
            const pending = oldPage.handleAgree()
            await settle()
            if (close === 'decline') declinePage(mall, oldPage)
            else env.wx.navigateBack({ delta: 1 })
            oldPage.onUnload()
            assert.deepStrictEqual(env.state.events, ['disagree'])
            if (nextRequest) {
              env.createPage()
              await env.begin()
            }
            const navigationBefore = plain(env.state.navigation)
            const pagesBefore = plain(env.state.pages)
            if (mall.startsWith('荟聚')) {
              if (outcome === 'success') request.resolve({ bizCode: 1 })
              else request.reject(new Error('延迟请求失败'))
            } else {
              assert.strictEqual(env.state.pendingSaves.length, 1)
              const callbacks = env.state.pendingSaves.pop()
              if (outcome === 'success') callbacks.successCallback({ m: 1 })
              else callbacks.errorCallback(new Error('延迟请求失败'))
            }
            await pending
            await settle()
            assert.deepStrictEqual(env.state.events, ['disagree'])
            assert.deepStrictEqual(plain(env.state.navigation), navigationBefore)
            assert.deepStrictEqual(plain(env.state.pages), pagesBefore)
            if (nextRequest) {
              env.state.deferSave = false
              env.state.consentResult = { bizCode: 1 }
              await env.page.handleAgree()
              assert.deepStrictEqual(env.state.events, ['disagree', 'agree'])
            }
          }
        })
      }
    }
    await check(`${mall}：完成后重复事件和旧页卸载不影响新授权`, async () => {
      const env = environment(mall)
      await env.begin()
      const oldPage = env.page
      await oldPage.handleAgree()
      assert.deepStrictEqual(env.state.events, ['agree'])
      env.createPage()
      await env.begin()
      const before = plain(env.state.navigation)
      oldPage.completePrivacyAgreement()
      declinePage(mall, oldPage)
      await oldPage.handleAgree()
      oldPage.onUnload()
      assert.deepStrictEqual(env.state.events, ['agree'])
      assert.deepStrictEqual(plain(env.state.navigation), before)
      await env.page.handleAgree()
      assert.deepStrictEqual(env.state.events, ['agree', 'agree'])
    })
    await check(`${mall}：普通入口离页后迟到成功不跳转`, async () => {
      const env = environment(mall)
      await env.page.onLoad({ fromUrl: encodeURIComponent('/views/custom/origin'), useOriginRoute: 'true' })
      await settle()
      env.page.data.agreementId = 99
      const request = deferred()
      if (mall.startsWith('荟聚')) env.state.consentResult = request.promise
      else env.state.deferSave = true
      const pending = env.page.handleAgree()
      await settle()
      declinePage(mall, env.page)
      env.page.onUnload()
      const before = plain(env.state.navigation)
      if (mall.startsWith('荟聚')) request.resolve({ bizCode: 1 })
      else env.state.pendingSaves.pop().successCallback({ m: 1 })
      await pending
      await settle()
      assert.deepStrictEqual(plain(env.state.navigation), before)
      assert.deepStrictEqual(env.state.events, [])
    })
  }
  for (const mall of ['荟聚', '荟聚办公楼']) {
    for (const close of ['decline', 'unload']) {
      for (const outcome of ['success', 'failure']) {
        await check(`${mall}：${close} 后 OpenID 迟到 ${outcome} 不发起保存`, async () => {
          const env = environment(mall)
          await env.begin()
          const oldPage = env.page
          const request = deferred()
          env.state.openId = request.promise
          const pending = oldPage.handleAgree()
          if (close === 'decline') declinePage(mall, oldPage)
          else env.wx.navigateBack({ delta: 1 })
          oldPage.onUnload()
          env.state.openId = 'new-open-id'
          env.createPage()
          await env.begin()
          const before = plain(env.state.navigation)
          if (outcome === 'success') request.resolve('old-open-id')
          else request.reject(new Error('延迟 OpenID 失败'))
          await pending
          assert.strictEqual(env.state.consentRequests.length, 0)
          assert.deepStrictEqual(env.state.events, ['disagree'])
          assert.deepStrictEqual(plain(env.state.navigation), before)
          await env.page.handleAgree()
          assert.deepStrictEqual(env.state.events, ['disagree', 'agree'])
        })
      }
    }
  }
  const tags = ['std2.78.0', 'std2.79.0', 'std2.80.0', 'std2.81.0', '2.81.1', '2.82.0']
  for (const tag of tags) {
    for (const mall of malls) {
      await check(`${tag} / ${mall}：运行期能力判断与旧入口兼容`, async () => {
        const env = environment(mall, tag)
        if (typeof env.manager.resolvePrivacyAuth === 'function') {
          await env.begin()
          await env.page.handleAgree()
          await settle()
          env.page.onUnload()
          assert.deepStrictEqual(env.state.events, ['agree'])
        } else {
          const fromUrl = '/views/custom/origin?mallId=123'
          await env.page.onLoad({ mode: 'onNeed', fromUrl: encodeURIComponent(fromUrl), useOriginRoute: 'true' })
          assert.strictEqual(env.page.data.mode, '')
          env.page.data.agreementId = 99
          await env.page.handleAgree()
          env.page.onUnload()
          assert.strictEqual(env.state.navigation[env.state.navigation.length - 1].url, fromUrl)
          assert.deepStrictEqual(env.state.events, [])
        }
      })
    }
  }
  for (const tag of tags) {
    for (const mall of malls) {
      await check(`${tag} / ${mall}：仅浏览能力、拒绝去向和同意状态配对`, async () => {
        const env = environment(mall, tag)
        const native = ['卓越集团', '荟聚'].includes(mall)
        const hasDeclinedState = typeof env.manager.setUserDeclined === 'function'
        const changes = []
        if (hasDeclinedState) {
          const setDeclined = env.manager.setUserDeclined
          env.manager.setUserDeclined = value => {
            changes.push(value)
            setDeclined(value)
          }
        }
        await env.page.onLoad({ fromUrl: encodeURIComponent('/views/custom/origin'), useOriginRoute: 'true' })
        await settle()
        assert.strictEqual(env.page.data.canBrowseOnly, native || hasDeclinedState)
        env.state.cookies['_privacy_agreement'] = 'old'
        const decline = mall === '卓越集团' ? env.page.handleBrowseOnly : env.page.handleDisagree
        decline.call(env.page)
        const destination = env.state.navigation[env.state.navigation.length - 1]
        if (hasDeclinedState) {
          env.createPage()
          await env.page.onLoad({ fromUrl: encodeURIComponent('/views/custom/origin'), useOriginRoute: 'true' })
          await settle()
        }
        if (mall === '卓越集团') {
          assert.strictEqual(env.state.app.globalData._privacyBrowseOnly, false)
          assert.strictEqual(destination.url, '/views/custom/origin')
          assert.deepStrictEqual(changes, [true])
          assert.strictEqual(env.state.cookies._privacy_agreement, undefined)
          env.page.data.agreementId = ''
          env.page.handleAgree()
          assert.deepStrictEqual(changes, [true, false])
          assert.strictEqual(env.state.app.globalData._privacyBrowseOnly, false)
        } else if (mall === '荟聚') {
          assert.strictEqual(destination.type, 'home')
          assert.deepStrictEqual(changes, [true])
          await env.page.handleAgree()
          assert.deepStrictEqual(changes, [true, false])
        } else if (hasDeclinedState) {
          assert.strictEqual(destination.url, '/views/custom/origin')
          assert.deepStrictEqual(changes, [true])
          assert.strictEqual(env.state.cookies._privacy_agreement, undefined)
          env.page.data.agreementId = ''
          env.page.handleAgree()
          assert.deepStrictEqual(changes, [true, false])
        } else {
          assert.strictEqual(destination.type, 'exit')
          assert.deepStrictEqual(changes, [])
        }
      })
    }
  }
  await check('卓越集团：提供新版仅浏览能力时拒绝/同意状态配对', async () => {
    const env = environment('卓越集团')
    const changes = []
    env.manager.setUserDeclined = value => changes.push(value)
    await env.page.onLoad({ fromUrl: encodeURIComponent('/views/custom/origin'), useOriginRoute: 'true' })
    await settle()
    env.state.cookies['_privacy_agreement'] = 'old'
    env.page.handleBrowseOnly()
    assert.deepStrictEqual(changes, [true])
    assert.strictEqual(env.state.cookies._privacy_agreement, undefined)
    assert.strictEqual(env.state.app.globalData._privacyBrowseOnly, false)
    assert.strictEqual(env.state.navigation[env.state.navigation.length - 1].url, '/views/custom/origin')
    env.createPage()
    await env.page.onLoad({})
    await settle()
    env.page.data.agreementId = ''
    env.page.handleAgree()
    assert.deepStrictEqual(changes, [true, false])
  })
  await check('卓越集团：运行期拒绝不设置首屏仅浏览状态', async () => {
    const env = environment('卓越集团')
    const changes = []
    env.manager.setUserDeclined = value => changes.push(value)
    await env.begin()
    env.page.handleBrowseOnly()
    assert.deepStrictEqual(changes, [])
    assert.deepStrictEqual(env.state.events, ['disagree'])
    assert.strictEqual(env.state.app.globalData._privacyBrowseOnly, false)
    assert.strictEqual(env.state.navigation[env.state.navigation.length - 1].type, 'navigateBack')
  })
  for (const mall of malls) {
    await check(`${mall}：按钮文案及支持分支绑定拒绝处理`, () => {
      const source = fs.readFileSync(path.join(root, 'custom', mall, 'pages/privacy/privacy.wxml'), 'utf8')
      const active = source.replace(/<!--[\s\S]*?-->/g, '')
      if (mall === '卓越集团') {
        assert.ok(/bindtap="handleBrowseOnly"[^>]*>不同意仅浏览<\/button>/.test(active))
      } else if (mall === '荟聚') {
        assert.ok(/data-tap="handleDisagree"[^>]*>\s*不同意仅浏览\s*<\/button>/.test(active))
      } else {
        const button = active.match(/<button[^>]*data-tap="handleDisagree"[^>]*>[\s\S]*?<\/button>/)
        assert.ok(button)
        assert.ok(button[0].includes('canBrowseOnly'))
        assert.ok(button[0].includes('不同意仅浏览'))
        assert.strictEqual(button[0].includes('agreePrivacyAuthorization'), false)
        if (['TX淮海', 'TX长沙年轻力中心', '荟聚办公楼'].includes(mall)) {
          assert.ok(button[0].includes('不同意并退出'))
        } else {
          assert.ok(button[0].includes('wx:if="{{canBrowseOnly}}"'))
        }
      }
    })
  }
  for (const mall of malls) {
    await check(`${mall}：拒绝后使用实际管理器检查普通路由`, async () => {
      const env = environment(mall)
      await env.page.onLoad({ fromUrl: encodeURIComponent('/views/custom/origin'), useOriginRoute: 'true' })
      await settle()
      const decline = mall === '卓越集团' ? env.page.handleBrowseOnly : env.page.handleDisagree
      decline.call(env.page)
      env.state.pages = [{ route: 'views/home/index' }]
      const before = env.state.navigation.length
      let resolved = false
      env.manager.checkPrivacyAuth('/views/custom/next').then(() => { resolved = true })
      await settle()
      await settle()
      assert.strictEqual(resolved, true)
      assert.strictEqual(env.state.navigation.length, before)
    })
    await check(`${mall}：运行期业务保存失败按各场策略结算`, async () => {
      const env = environment(mall)
      await env.begin()
      env.state.saveResult = { m: -1 }
      env.state.consentResult = { bizCode: -1 }
      await env.page.handleAgree()
      await settle()
      if (mall.startsWith('荟聚')) {
        assert.deepStrictEqual(env.state.events, ['disagree'])
        assert.strictEqual(env.page.data.isSubmit, false)
        assert.strictEqual(env.state.navigation[env.state.navigation.length - 1].type, 'navigateBack')
        env.page.onUnload()
        assert.deepStrictEqual(env.state.events, ['disagree'])
      } else {
        assert.deepStrictEqual(env.state.events, ['agree'])
        assert.strictEqual(env.state.navigation[env.state.navigation.length - 1].type, 'navigateBack')
      }
    })
  }
  for (const mall of ['卓越集团', '荟聚', '荟聚办公楼']) {
    await check(`${mall}：实际拒绝状态切换同时作用于首屏和路由`, async () => {
      const env = environment(mall)
      env.manager.setUserDeclined(true)
      let loaded = false
      env.manager.execute(env.state.pages[0], {}, () => { loaded = true })
      assert.strictEqual(loaded, true)
      await env.manager.checkPrivacyAuth('/views/custom/next')
      assert.strictEqual(env.state.navigation.length, 0)
      env.manager.setUserDeclined(false)
      env.manager.checkPrivacyAuth('/views/custom/next')
      await settle()
      assert.strictEqual(env.state.navigation.length, 1)
      assert.ok(env.state.navigation[0].url.startsWith('/pages/privacy/privacy?fromUrl='))
      const runtime = environment(mall)
      runtime.manager.setUserDeclined(true)
      await runtime.begin()
      const decline = mall === '卓越集团' ? runtime.page.handleBrowseOnly : runtime.page.handleDisagree
      decline.call(runtime.page)
      assert.deepStrictEqual(runtime.state.events, ['disagree'])
    })
  }
  await check('卓越集团：旧管理器无 setter 时仍能仅浏览', async () => {
    const env = environment('卓越集团')
    delete env.manager.setUserDeclined
    await env.page.onLoad({})
    await settle()
    env.page.handleBrowseOnly()
    assert.strictEqual(env.state.app.globalData._privacyBrowseOnly, true)
    assert.strictEqual(env.page.data.isShowPrivacy, false)
    assert.strictEqual(env.state.navigation[env.state.navigation.length - 1].type, 'home')
    env.createPage()
    await env.page.onLoad({})
    await settle()
    env.page.data.agreementId = ''
    env.page.handleAgree()
  })
  await check('荟聚办公楼：普通入口仅浏览与旧管理器退出分支', async () => {
    const current = environment('荟聚办公楼')
    await current.page.onLoad({})
    await settle()
    assert.strictEqual(current.page.data.canBrowseOnly, true)
    current.page.handleDisagree()
    assert.strictEqual(current.state.navigation[current.state.navigation.length - 1].type, 'home')
    await current.manager.checkPrivacyAuth('/views/custom/next')
    const legacy = environment('荟聚办公楼')
    delete legacy.manager.setUserDeclined
    await legacy.page.onLoad({})
    await settle()
    assert.strictEqual(legacy.page.data.canBrowseOnly, false)
    legacy.page.handleDisagree()
    assert.strictEqual(legacy.state.navigation[legacy.state.navigation.length - 1].type, 'exit')
  })
  await check('卓越集团：标准 setter 与原浏览标记相互独立', async () => {
    const env = environment('卓越集团')
    env.manager.setUserDeclined(true)
    assert.strictEqual(env.state.app.globalData._privacyBrowseOnly, false)
    await env.manager.checkPrivacyAuth('/views/custom/next')
    assert.strictEqual(env.state.navigation.length, 0)
    env.manager.setUserDeclined(false)
    assert.strictEqual(env.state.app.globalData._privacyBrowseOnly, false)
    env.manager.checkPrivacyAuth('/views/custom/next')
    await settle()
    assert.strictEqual(env.state.navigation.length, 1)
    env.state.app.globalData._privacyBrowseOnly = true
    env.manager.setUserDeclined(true)
    env.manager.setUserDeclined(false)
    assert.strictEqual(env.state.app.globalData._privacyBrowseOnly, true)
    await env.manager.checkPrivacyAuth('/views/custom/legacy')
    assert.strictEqual(env.state.navigation.length, 1)
  })
  for (const mall of ['荟聚', '荟聚办公楼']) {
    for (const runtime of [false, true]) {
      for (const failure of ['business', 'request', 'openId']) {
        await check(`${mall}：${runtime ? '运行期' : '普通'}入口 ${failure} 失败恢复及后续授权`, async () => {
          const env = environment(mall)
          if (runtime) await env.begin()
          else await env.page.onLoad({ fromUrl: encodeURIComponent('/views/custom/origin'), useOriginRoute: 'true' })
          await settle()
          if (failure === 'business') env.state.consentResult = { bizCode: -1 }
          if (failure === 'request') env.state.consentResult = new Error('请求失败')
          if (failure === 'openId') env.state.openId = new Error('OpenID 失败')
          const before = env.state.navigation.length
          await env.page.handleAgree()
          assert.strictEqual(env.page.data.isSubmit, false)
          assert.deepStrictEqual(env.state.events, runtime ? ['disagree'] : [])
          assert.strictEqual(env.state.navigation.length, before + (runtime ? 1 : 0))
          if (runtime) {
            env.page.onUnload()
            assert.deepStrictEqual(env.state.events, ['disagree'])
          }
          env.state.consentResult = { bizCode: 1 }
          env.state.openId = 'open-id'
          if (runtime) {
            env.createPage()
            await env.begin()
          }
          await env.page.handleAgree()
          assert.strictEqual(env.page.data.isSubmit, false)
          assert.deepStrictEqual(env.state.events, runtime ? ['disagree', 'agree'] : [])
          assert.strictEqual(env.state.navigation[env.state.navigation.length - 1].type, runtime ? 'navigateBack' : 'reLaunch')
        })
      }
    }
  }
  const directory = 'custom/锦沧文华广场/views/park/ParkFee/FeeDetails/'
  const wxml = fs.readFileSync(path.join(root, directory, 'FeeDetails.wxml'), 'utf8')
  await check('锦沧文华广场：直接挂载风控组件，继续继承标准 JS/JSON', () => {
    assert.strictEqual(fs.existsSync(path.join(root, directory, 'FeeDetails.js')), false)
    assert.strictEqual(fs.existsSync(path.join(root, directory, 'FeeDetails.json')), false)
    const original = cp.execFileSync('git', ['show', `HEAD:${directory}FeeDetails.wxml`], { encoding: 'utf8' })
    assert.strictEqual(wxml, `${original}<mc-risk-pop id="mcRiskPop" />\n`)
    assert.strictEqual((wxml.match(/<mc-risk-pop id="mcRiskPop"\s*\/>/g) || []).length, 1)
    const config = JSON.parse(fs.readFileSync(path.join(root, 'Mall/views/park/ParkFee/FeeDetails/FeeDetails.json'), 'utf8'))
    assert.strictEqual(config.usingComponents['mc-risk-pop'], '/views/commonPackage/components/mc-risk-pop/mc-risk-pop')
    assert.strictEqual(config.componentPlaceholder['mc-risk-pop'], 'view')
    assert.ok(fs.existsSync(path.join(root, 'Mall', `${config.usingComponents['mc-risk-pop']}.js`)))
    assert.ok(fs.readFileSync(path.join(root, 'custom/锦沧文华广场/config/bin.js'), 'utf8').includes('/views/park/**/*'))
  })
  for (const tag of tags) {
    await check(`锦沧文华广场 / ${tag}：核对旧版调用与新版组件依赖`, () => {
      const pageJs = baselineSource(tag, 'views/park/ParkFee/FeeDetails/FeeDetails.js')
      const config = JSON.parse(baselineSource(tag, 'views/park/ParkFee/FeeDetails/FeeDetails.json'))
      if (['std2.78.0', 'std2.79.0', 'std2.80.0'].includes(tag)) {
        assert.strictEqual(pageJs.includes('selectComponent(\'#mcRiskPop\')'), false)
        assert.strictEqual(config.usingComponents['mc-risk-pop'], undefined)
        // 未注册标签的无报错行为由用户实测确认，本脚本不模拟 WXML 编译器
      } else {
        assert.ok(pageJs.includes('selectComponent(\'#mcRiskPop\')'))
        const componentPath = config.usingComponents['mc-risk-pop']
        assert.strictEqual(componentPath, '/views/commonPackage/components/mc-risk-pop/mc-risk-pop')
        assert.strictEqual(config.componentPlaceholder['mc-risk-pop'], 'view')
        for (const extension of ['.js', '.json', '.wxml']) {
          assert.ok(baselineSource(tag, `${componentPath.slice(1)}${extension}`).length > 0)
        }
      }
    })
  }
  console.log(`共 ${checks} 项源码模拟回归通过；未执行构建或真机验证`)
}

main().catch(error => {
  console.error(error)
  process.exitCode = 1
})
