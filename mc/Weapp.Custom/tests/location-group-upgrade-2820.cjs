const fs = require('fs')
const path = require('path')
const vm = require('vm')
const assert = require('assert')
const espree = require('espree')

const root = path.resolve(__dirname, '..')
const read = file => fs.readFileSync(path.join(root, file), 'utf8')
const targets = [
  "custom/湖北交投/utils/page/initPageData.js",
  "custom/梅州兴一/utils/page/initPageData.js",
  "custom/香港置地/utils/page/initPageData.js",
  "custom/大悦城PASS/utils/page/initPageData.js",
  "custom/武汉摩尔城/utils/page/initPageData.js",
  "custom/联投PAAS/utils/page/initPageData.js",
  "custom/民盈国贸城/utils/page/initPageData.js",
  "custom/珠光集团/utils/page/initPageData.js",
  "custom/龙凤PRSCO/utils/page/initPageData.js",
  "custom/西岸中環/utils/page/initPageData.js",
  "custom/定制通用文件夹/utils/app/permissionGuard.js",
  "custom/定制通用文件夹/utils/util/locationUtil.js",
  "custom/万达/custom/shopping/home/index.js",
  "custom/万达-南京江宁/views/home/index_c/index.js",
  "custom/中南集团/custom/home/index/index.js",
  "custom/南翔印象城/custom/views/home/index_c/index.js",
  "custom/吾悦集团-月租车/views/home/index_c/index.js",
  "custom/新天地V2/views/home/index_c/index.js",
  "custom/杭州复地活力广场/views/home/index_c/index.js",
  "custom/武商集团/custom/home/index/index.js",
  "custom/绿地集团/custom/home/index/index.js",
  "custom/缤纷金茂/custom/home/index/index.js",
  "custom/荟聚/views/home/index_c/index.js",
  "custom/荟聚办公楼/views/home/index_c/index.js",
  "custom/银泰电商/custom/shopping/home/index.js",
  "custom/ZX创趣场/views/user/checkin/index/index.js",
  "custom/星河集团/views/user/checkin/index_c/index.js",
  "custom/光环集团/views/home/chooseMall_c/index.js",
  "custom/光环集团/utils/app/changeMall.js",
  "custom/恒隆集团v2/utils/app/changeMall.js",
  "custom/恒隆集团v2/views/home/chooseMall_c/index.js",
  "custom/仁恒置地广场/views/home/chooseMall_c/index.js",
  "custom/BFC外滩国际金融中心/extra/page/initPageData.js",
  "custom/park1903/extra/page/initPageData.js",
  "custom/三亚天悦城/extra/page/initPageData.js",
  "custom/中洲湾/extra/page/initPageData.js",
  "custom/云上豫园/extra/page/initPageData.js",
  "custom/仁恒置地邻里圈/extra/page/initPageData.js",
  "custom/前滩太古里/extra/page/initPageData.js",
  "custom/吉宝季景天地/extra/page/initPageData.js",
  "custom/哈尔滨王府井/extra/page/initPageData.js",
  "custom/尚嘉中心/extra/page/initPageData.js",
  "custom/徐州万科/extra/page/initPageData.js",
  "custom/恒隆集团v2/extra/page/initPageData.js",
  "custom/成都天府大悦城/extra/page/initPageData.js",
  "custom/星河集团/extra/page/initPageData.js",
  "custom/武商集团单/extra/page/initPageData.js",
  "custom/渝北吾悦/extra/page/initPageData.js",
  "custom/重庆IFS/extra/page/initPageData.js",
  "custom/长沙IFS/extra/page/initPageData.js",
  "custom/上海世纪汇/extra/page/initPageData.js",
  "custom/武商集团新/extra/page/initPageData.js",
  "custom/卓越集团/extra/page/initPageData.js",
  "custom/珠海环宇城/extra/page/initPageData.js",
  "custom/南翔印象城/extra/page/initPageData.js",
  "custom/兴业太古汇/extra/page/initPageData.js",
  "custom/仁恒置地广场/extra/page/initPageData.js",
  "custom/颐堤港/extra/page/initPageData.js",
  "custom/成都IFS/extra/page/initPageData.js"
]
let checks = 0
const check = (value, label) => { assert.ok(value, label); checks++ }
const nodes = source => {
  const found = []
  const visit = node => {
    if (!node || typeof node !== 'object') return
    if (node.type) found.push(node)
    for (const key of Object.keys(node)) {
      if (Array.isArray(node[key])) node[key].forEach(visit)
      else if (node[key] && typeof node[key] === 'object') visit(node[key])
    }
  }
  visit(espree.parse(source, { ecmaVersion: 2020, sourceType: 'module', range: true }))
  return found
}
const property = (file, name, context) => {
  const source = read(file)
  const item = nodes(source).find(n => n.type === 'Property' && (n.key.name || n.key.value) === name && /FunctionExpression/.test(n.value.type))
  assert.ok(item, file + ': ' + name)
  return vm.runInNewContext('({' + source.slice(...item.range) + '})[' + JSON.stringify(name) + ']', context)
}
const page = data => ({
  data,
  setData(update, done) {
    for (const [key, value] of Object.entries(update)) {
      const parts = key.replace(/\[(\d+)\]/g, '.$1').split('.')
      let current = this.data
      for (const part of parts.slice(0, -1)) current = current[part]
      current[parts[parts.length - 1]] = value
    }
    if (done) done()
  },
})
const quiet = { log() {} }
const flush = async () => { for (let i = 0; i < 6; i++) await Promise.resolve() }
function loadGuard(wx, privacy) {
  const context = { wx, Promise, module: { exports: {} }, require: () => privacy }
  vm.runInNewContext(read('custom/定制通用文件夹/utils/app/permissionGuard.js'), context)
  return context.module.exports
}
function settings(scope, privacyAuthorized) {
  const wx = {
    getSetting: options => options.success({ authSetting: { 'scope.userLocation': scope } }),
    getPrivacySetting: options => options.success({ needAuthorization: !privacyAuthorized }),
    showToast() {},
    showModal() { throw new Error('自动定位不得弹授权询问') },
  }
  return wx
}

async function run() {
  // 真实权限模块：首次、拒绝、隐私未授权均不能自动定位；兼容旧隐私管理器。
  for (const scope of [undefined, false, true]) {
    for (const privacy of [false, true]) {
      for (const manager of [{}, { checkPrivacyAuthorized: () => Promise.resolve(privacy) }]) {
        let actions = 0, denies = 0
        const guard = loadGuard(settings(scope, privacy), manager)
        guard.requireScope({ scene: 'location', checkOnly: true, action: () => actions++, deny: () => denies++ })
        await flush()
        check(actions === (scope === true && privacy ? 1 : 0) && actions + denies === 1, 'scope 与隐私双层预检')
      }
    }
  }
  const legacyWx = settings(true, true)
  delete legacyWx.getPrivacySetting
  let oldApiAction = 0
  loadGuard(legacyWx, {}).requireScope({ scene: 'location', checkOnly: true, action: () => oldApiAction++ })
  await flush()
  check(oldApiAction === 1, '旧微信无隐私 API 时仍可执行')
  const failedWx = settings(true, true)
  failedWx.getPrivacySetting = options => options.fail({})
  let failedDeny = 0
  loadGuard(failedWx, {}).requireScope({ scene: 'location', checkOnly: true, action: () => assert.fail('隐私查询失败不能定位'), deny: () => failedDeny++ })
  await flush()
  check(failedDeny === 1, '隐私查询失败结算 deny')

  // 真正定位模块转换及失败回调；不调用微信或线上接口。
  let nativeOptions
  const locContext = { module: { exports: {} }, wx: { getLocation: options => { nativeOptions = options } }, require: () => ({ ensureScope: () => Promise.resolve(false) }) }
  vm.runInNewContext(read('custom/定制通用文件夹/utils/util/locationUtil.js'), locContext)
  let success, complete, failure
  locContext.module.exports.getLocationPoint({ type: 'gcj02', convertTo: 'bd09', isHighAccuracy: true, success: res => { success = res }, complete: res => { complete = res }, fail: res => { failure = res } })
  check(nativeOptions.type === 'gcj02' && nativeOptions.isHighAccuracy === true, '参数透传')
  const raw = { latitude: 31.2, longitude: 121.5, errMsg: 'getLocation:ok' }
  nativeOptions.success(raw)
  nativeOptions.complete(raw)
  check(success.coordType === 'bd09' && success.latitude !== raw.latitude && complete.latitude === success.latitude, '签到与侧边栏的 BD09 转换')
  nativeOptions.fail({ errMsg: 'getLocation:fail timeout' })
  await flush()
  check(failure.errMsg.includes('timeout'), '定位失败完成回调')

  // 两种目录下的三十九份侧边栏方法：排序、不污染配置、失败结束、连续点击。
  for (const file of targets.filter(f => f.endsWith('/page/initPageData.js'))) {
    let options, locationCount = 0
    const context = { console: quiet, wx: { showToast() {} }, getLocationPoint: arg => { options = arg; locationCount++ }, common: { getDistance: (lat, lng, target) => target } }
    const p = page({ pageJson: [{ PageAsse: 5, SideBar: 3, SideBarContent: [{ Mall: [4, 2, 1, 3].map(n => ({ MallId: n, Location: { Latitude: n, Longitude: n } })) }] }] })
    p.triggerNearbyLocation = property(file, 'triggerNearbyLocation', context)
    p.showNearbyMallInSidebar = property(file, 'showNearbyMallInSidebar', context)
    const original = JSON.stringify(p.data.pageJson[0].SideBarContent)
    p.triggerNearbyLocation()
    p.triggerNearbyLocation()
    check(locationCount === 1 && p.data.pageJson[0].isLocating, file + ' 连点')
    options.success({ latitude: 31, longitude: 121 })
    check(JSON.stringify(p.data.pageJson[0].nearbyMallList.map(n => n.MallId)) === '[1,2,3]' && !p.data.pageJson[0].isLocating, file + ' 附近排序')
    check(JSON.stringify(p.data.pageJson[0].SideBarContent) === original, file + ' 配置不污染')
    p.triggerNearbyLocation()
    options.fail({ errMsg: 'getLocation:fail timeout' })
    check(!p.data.pageJson[0].isLocating && p.data.pageJson[0].locationFailed, file + ' 失败终结')
    p.data.pageJson[0].SideBarContent = []
    p.triggerNearbyLocation()
    options.success({ latitude: 31, longitude: 121 })
    check(!p.data.pageJson[0].isLocating, file + ' 空场列表')
    p.data.pageJson = []
    p.triggerNearbyLocation()
    check(locationCount === 3, file + ' 无侧边栏不定位')
  }

  for (const file of targets.filter(f => f.includes('/checkin/'))) {
    let options, joined = 0, notices = 0
    const context = { console: quiet, getLocationPoint: arg => { options = arg }, wx: { showToast: () => notices++, showModal: () => notices++ } }
    const p = page({})
    p.joinFn = () => joined++
    property(file, 'getlocate', context).call(p)
    check(options.type === 'gcj02' && options.convertTo === 'bd09', file + ' 签到坐标')
    options.success(raw)
    check(p.data.location === raw && joined === 1, file + ' 保留签到调用')
    options.fail({ errMsg: 'getLocation:fail timeout' })
    check(notices === 1 && joined === 1, file + ' 失败不签到')
  }

  // 来源保护只限制自动选场；列表初始化和失败日志仍应执行。
  let autoSites = 0, dormantSites = 0, logSites = 0
  for (const file of targets.filter(f => f.includes('/home/') && !f.includes('chooseMall'))) {
    const source = read(file)
    const astNodes = nodes(source)
    const wrappers = astNodes.filter(n => n.type === 'CallExpression' && n.callee.name === 'requireScope' && n.arguments[0] && (source.slice(...n.arguments[0].range).includes('getLocationPoint(') || n.arguments[0].properties.some(p => p.key.name === 'action' && p.value.name === 'locate')))
    for (const wrapper of wrappers) {
      autoSites++
      const owner = astNodes.find(n => n.type === 'Property' && n.value.body && n.value.body.type === 'BlockStatement' && n.range[0] < wrapper.range[0] && n.range[1] > wrapper.range[1] && n.value.body.body[0] && n.value.body.body[0].type === 'ReturnStatement')
      if (owner) {
        dormantSites++
        check(!source.slice(...wrapper.range).includes('notSwitchMallByLocation'), file + ' 不给不可达旧定位增加来源保护')
        continue
      }
      const list = source.slice(...wrapper.range).includes('renderMallList()')
      const helper = list ? astNodes.find(n => n.type === 'VariableDeclaration' && n.declarations.some(d => d.id.name === 'renderMallList') && n.range[0] < wrapper.range[0]) : null
      const locate = astNodes.filter(n => n.type === 'VariableDeclaration' && n.declarations.some(d => d.id.name === 'locate') && n.range[0] < wrapper.range[0]).sort((a, b) => b.range[0] - a.range[0])[0]
      const make = (flag, cookie = '', privacy = true, manager = null) => {
        const app = { globalData: { mallId: 1, setMallStatus: 0, notSwitchMallByLocation: flag }, setMallId(id) { this.globalData.mallId = id; switches++ } }
        let options, locations = 0, switches = 0, logs = 0, privacyChecks = 0
        const updates = []
        const p = page({ pageJson: [{ PageAsse: 5, arr: [{ MallId: 2 }] }] })
        const setData = p.setData.bind(p)
        p.setData = update => { updates.push(update); setData(update) }
        p.onPullDownRefresh = () => switches++
        p.showGuide = () => p.setData({ guide: { showGuide: true } })
        p.selectComponent = () => ({ setMallName() {} })
        const mall = { mallId: 2, MallId: 2, mallName: '附近商场', MallName: '附近商场', Location: { latitude: 31, longitude: 121, Latitude: 31, Longitude: 121 } }
        const configValue = [{ mall: [mall], malls: [mall], Mall: [mall] }]
        const common = { getDistance: () => 1, getCookie: () => cookie, isNullOrEmpty: value => value === '' || value == null, setCookie() {}, removeCookie() {}, switchMall: () => switches++ }
        const privacyConfig = manager || { checkPrivacyAuthorized: () => { privacyChecks++; return Promise.resolve(privacy) } }
        const context = { privacyConfig, console: { log: () => logs++ }, getApp: () => app, getLocationPoint: arg => { options = arg; locations++ }, that: p, _that: p, common, arr: [mall], configValue, selectMallId: 0, mallInfoList: [{ Mall: [mall] }], dismissedMallId: '', changeYzcMall: () => switches++ }
        const object = vm.runInNewContext('(function(){' + (helper ? source.slice(...helper.range) + '\n' : '') + source.slice(...locate.range) + '\nreturn (' + source.slice(...wrapper.arguments[0].range) + ') })', context).call(p)
        return { app, object, p, updates, get options() { return options }, get locations() { return locations }, get switches() { return switches }, get logs() { return logs }, get privacyChecks() { return privacyChecks } }
      }
      const recommended = h => h.updates.some(u => u.isShowModal || u.showSelect)
      const listRendered = h => h.p.data.mallList && h.p.data.pageJson[0].mallList === h.p.data.mallList
      for (const scope of [undefined, false, true]) {
        for (const privacy of [false, true]) {
          const h = make(false, '', privacy)
          loadGuard(settings(scope, privacy), {}).requireScope(h.object)
          await flush()
          const expected = scope !== false && privacy ? 1 : 0
          check(h.privacyChecks === (scope === undefined ? 1 : 0), file + ' 仅 firstAsk 补充隐私预检')
          check(h.locations === expected, file + ' 自动定位预检')
          if (!expected && list) check(listRendered(h), file + ' 未授权仍初始化选场列表')
        }
      }
      // 初询失败、旧管理器缺方法与其他拒绝原因均不应获取定位。
      const old = make(false, '', true, {})
      loadGuard(settings(undefined, true), {}).requireScope(old.object)
      await flush()
      check(old.locations === 0, file + ' 旧管理器缺少隐私预检方法时不报错')
      if (list) check(listRendered(old), file + ' 旧版初询仍显示商场列表')
      const rejected = make(false, '', true, { checkPrivacyAuthorized: () => Promise.reject(new Error('privacy failed')) })
      loadGuard(settings(undefined, true), {}).requireScope(rejected.object)
      await flush()
      check(rejected.locations === 0 && rejected.logs === 1, file + ' 捕获 firstAsk 隐私预检失败')
      for (const reason of ['denied', 'privacyNotAuthorized', 'getSettingFail']) {
        const h = make(false)
        h.object.deny(reason)
        await flush()
        check(h.locations === 0 && h.privacyChecks === 0, file + ' ' + reason + ' 不继续定位')
      }
      // 等隐私查询时来源标记变化，最终仍由共用 locate 的入口保护。
      let resolvePrivacy
      const delayed = make(false, '', true, { checkPrivacyAuthorized: () => new Promise(resolve => { resolvePrivacy = resolve }) })
      delayed.object.deny('firstAsk')
      delayed.app.globalData.notSwitchMallByLocation = true
      resolvePrivacy(true)
      await flush()
      check(delayed.locations === 0 && delayed.switches === 0, file + ' 初询隐私等待期间来源变化不定位')
      const entry = make(true)
      loadGuard(settings(true, true), {}).requireScope(entry.object)
      await flush()
      check(entry.locations === 0 && !recommended(entry) && entry.switches === 0, file + ' 来源入口不发起自动定位')
      if (list) check(listRendered(entry), file + ' 来源入口保留商场列表')
      const probe = make(false)
      probe.object.action()
      for (const callback of ['success', 'fail', 'complete'].filter(key => typeof probe.options[key] === 'function')) {
        const h = make(false)
        h.object.action()
        h.app.globalData.notSwitchMallByLocation = true
        h.options[callback](callback === 'fail' ? { errMsg: 'getLocation:fail timeout' } : { ...raw, errMsg: 'getLocation:ok' })
        check(h.app.globalData.mallId === 1 && h.switches === 0 && !recommended(h), file + ' 迟到 ' + callback + ' 不自动切场或弹选场')
        if (list && callback !== 'complete') check(listRendered(h), file + ' 迟到 ' + callback + ' 保留列表初始化')
        if (callback === 'fail' && h.logs > 0) { logSites++; check(h.logs === 1, file + ' 来源保护不吞定位错误日志') }
      }
      for (const cookie of ['', '1']) {
        const h = make(false, cookie)
        h.object.action()
        const callback = h.options.success || h.options.complete
        callback({ ...raw, errMsg: 'getLocation:ok' })
        check(h.switches > 0 || recommended(h), file + ' 普通入口保留首次切场或后续推荐')
      }
    }
  }
  check(autoSites === 15 && dormantSites === 1, '覆盖十五处源码定位，其中一处旧入口不可达')
  check(logSites === 9, '九处纯日志失败回调不被来源保护跳过')

  for (const mall of ['仁恒置地广场', '光环集团']) {
    const file = targets.find(f => f.startsWith('custom/' + mall + '/') && f.includes('chooseMall') && f.endsWith('.js'))
    for (const allowed of [false, true]) {
      let options, located = 0, rendered = 0
      const context = { console: quiet, getLocationPoint: arg => { options = arg; located++ }, requireScope: o => { check(o.checkOnly === true, mall + ' 自动查询模式'); (allowed ? o.action : o.deny)() } }
      const p = page({})
      p.getCategory = () => rendered++
      p.getMallList = () => { if (p.data.hasLocationAuth) { p.getLocation().then(() => rendered++) } else rendered++ }
      p.getConfig = () => {}
      for (const name of mall === '仁恒置地广场' ? ['loadCategoryWithoutLocation'] : ['getLocation']) p[name] = property(file, name, context)
      property(file, 'onShow', context).call(p)
      await flush()
      check(located === (allowed ? 1 : 0), mall + ' 进入选场页')
      if (allowed) { options.fail({ errMsg: 'getLocation:fail timeout' }); await flush() }
      check(rendered === 1 && !p.locationPending, mall + ' 拒绝或失败仍显示列表')
    }
  }
  const yanlord = 'custom/仁恒置地广场/views/home/chooseMall_c/index.js'
  for (const scope of [undefined, false, true]) {
    for (const privacy of [false, true]) {
      let options, located = 0, rendered = 0, privacyChecks = 0
      const guard = loadGuard(settings(scope, privacy), {})
      const context = { console: quiet, privacyConfig: { checkPrivacyAuthorized: () => { privacyChecks++; return Promise.resolve(privacy) } }, requireScope: guard.requireScope, getLocationPoint: arg => { options = arg; located++ } }
      const p = page({})
      p.getCategory = () => rendered++
      p.loadCategoryWithoutLocation = property(yanlord, 'loadCategoryWithoutLocation', context)
      property(yanlord, 'onShow', context).call(p)
      await flush()
      const expected = scope !== false && privacy ? 1 : 0
      check(located === expected && privacyChecks === (scope === undefined ? 1 : 0), '仁恒仅初询且隐私授权时继续定位')
      if (expected) options.success(raw)
      check(rendered > 0, '仁恒初询、拒绝或已授权进入均能显示列表')
    }
  }
  for (const manager of [{}, { checkPrivacyAuthorized: () => Promise.reject(new Error('privacy failed')) }]) {
    let located = 0, rendered = 0
    const context = { console: quiet, privacyConfig: manager, requireScope: loadGuard(settings(undefined, true), {}).requireScope, getLocationPoint: () => located++ }
    const p = page({})
    p.getCategory = () => rendered++
    p.loadCategoryWithoutLocation = property(yanlord, 'loadCategoryWithoutLocation', context)
    property(yanlord, 'onShow', context).call(p)
    await flush()
    check(located === 0 && rendered === 1, '仁恒旧管理器或隐私查询失败时保留列表')
  }
  const globalData = { mallInfoList: [], mallId: 1 }
  const context = { console: quiet, getApp: () => ({ globalData }), common: { getCookie: () => '', getDistance: () => 1 } }
  const p = page({ locationAuth: false })
  for (const name of ['getCategory', 'getSortListNow', 'getSortList', 'SortAscending']) p[name] = property(yanlord, name, context)
  p.getCategory()
  check(p.data.mallInfoList.length === 0, '仁恒空全局列表可渲染')
  globalData.mallInfoList = [{ City: '上海', Mall: [{ MallId: 1, Location: { Latitude: 1, Longitude: 2 } }] }]
  const before = JSON.stringify(globalData.mallInfoList)
  p.getCategory()
  check(JSON.stringify(globalData.mallInfoList) === before && p.data.mallInfoList[0].City === '附近', '仁恒未授权列表不污染全局')
  for (const mall of ['仁恒置地广场', '恒隆集团v2', '光环集团']) {
    const file = 'custom/' + mall + '/views/home/chooseMall_c/index.js'
    const p = page({})
    property(file, 'onLoad', {}).call(p, { force: '1' })
    check(p.data.isForceMode === true, mall + ' 首次强制选场参数')
    property(file, 'onLoad', {}).call(p, {})
    check(p.data.isForceMode === false, mall + ' 普通选场参数')
    check(read(file.replace('.js', '.wxml')).includes('isForceMode'), mall + ' 头部与参数成套')
  }

  // 光环管理器只负责自动推荐：入口与迟到 complete 均保护来源场。
  for (const initialFlag of [false, true]) {
    for (const cookie of ['', '1']) {
      let apiOptions, locationOptions, logs = 0, switches = 0
      const app = { globalData: { mallId: 1 }, setMallId(id) { this.globalData.mallId = id; switches++ } }
      app.globalData.notSwitchMallByLocation = initialFlag
      const p = page({ layoutData: {} })
      p.route = 'views/home/index/index'
      const common = { invokeAPI: (url, data, options) => { apiOptions = options }, getDistance: () => 1, getCookie: () => cookie, isNullOrEmpty: value => value === '', setCookie() {}, switchMall: fn => { switches++; fn() }, goHomePage: () => switches++, logError: () => logs++ }
      const module = { exports: {} }
      vm.runInNewContext(read('custom/光环集团/utils/app/changeMall.js'), { module, getApp: () => app, getLocationPoint: options => { locationOptions = options }, require: key => key === '../common.js' ? common : key === '../config/api.js' ? { ApiRootUrl_LiteApp: '' } : key === '../util/locationUtil.js' ? { getLocationPoint: options => { locationOptions = options } } : {} })
      const manager = module.exports
      manager.afterAuth(p)
      if (initialFlag) {
        check(!apiOptions && !locationOptions, '光环来源入口不查询自动推荐')
        continue
      }
      apiOptions.successCallback({ d: JSON.stringify({ ExItemList: [{ PageAsse: 5, SideBar: 4, arr: [{ MallId: 2, Location: { Latitude: 31, Longitude: 121 } }] }] }) })
      app.globalData.notSwitchMallByLocation = true
      locationOptions.fail({ errMsg: 'getLocation:fail timeout' })
      locationOptions.complete({ ...raw, errMsg: 'getLocation:ok' })
      check(app.globalData.mallId === 1 && switches === 0 && !p.data.layoutData.changeMallData, '光环迟到定位不切场或弹推荐')
      check(logs === 1, '光环来源保护仍记录定位错误')
      app.globalData.notSwitchMallByLocation = false
      locationOptions.complete({ ...raw, errMsg: 'getLocation:ok' })
      check(cookie ? p.data.layoutData.changeMallData.isShowModal : switches > 0, '光环普通定位保留首次切场与后续推荐')
    }
  }

  // 光环手动授权成功复用这一次定位结果，避免第二次定位和限频。
  const halo = 'custom/光环集团/views/home/chooseMall_c/index.js'
  let manualOptions, manualCalls = 0, haloRendered = 0
  const haloContext = { requireScope: o => o.action(), getLocationPoint: o => { manualOptions = o; manualCalls++ } }
  const haloPage = page({})
  haloPage.getLocation = property(halo, 'getLocation', haloContext)
  haloPage.getMallList = () => { haloRendered++; haloPage.getLocation() }
  haloPage.onLocationAuthed = property(halo, 'onLocationAuthed', haloContext)
  property(halo, 'openLocationSetting', haloContext).call(haloPage)
  manualOptions.success(raw)
  check(manualCalls === 1 && haloRendered === 1 && await haloPage.getLocation() === raw, '光环手动定位只调用一次')

  // 恒隆强制选择时不直接返回上一页；普通同场选择先保存标记再返回。
  const hanglung = 'custom/恒隆集团v2/views/home/chooseMall_c/index.js'
  const actions = []
  const hanglungContext = {
    console: quiet,
    setTimeout: fn => fn(),
    getApp: () => ({ globalData: { mallId: 1 }, setMallId: id => actions.push(['setMallId', id]) }),
    common: { setCookie: (key, value) => actions.push([key, value]), switchMall: fn => fn(), goRoutePage: () => actions.push(['route']) },
    wx: { navigateBack: () => actions.push(['back']) },
  }
  for (const hasPrePage of [true, false]) {
    actions.length = 0
    const p = page({ hasPrePage })
    p.getPrePageUrl = () => 'home'
    property(hanglung, 'changeMall', hanglungContext).call(p, { currentTarget: { dataset: { id: 1, type: -1 } } })
    check(actions.some(a => a[0] === 'selectMallId') && actions.some(a => a[0] === (hasPrePage ? 'back' : 'route')), '恒隆同场选择与强制选择')
  }
  console.log(JSON.stringify({ passed: checks, autoLocationSites: autoSites }))
}
run().catch(error => { console.error(error); process.exitCode = 1 })
