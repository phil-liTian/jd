// 直接加载页面与微信卡模块，验证点击异常与开卡时序；不构建、不请求线上接口。
/* eslint-disable camelcase, @typescript-eslint/no-empty-function */
const assert = require('assert')
const fs = require('fs')
const path = require('path')
const Module = require('module')
const helperPath = path.join(__dirname, 'business-circle-compat.cjs')
const helper = new Module(helperPath, module)
helper.filename = helperPath
helper.paths = Module._nodeModulePaths(__dirname)
const helperSource = fs.readFileSync(helperPath, 'utf8')
const entry = 'main().catch(error => { console.error(error); process.exitCode = 1 })'
assert(helperSource.includes(entry))
helper._compile(helperSource.replace(entry, 'module.exports = { setup }'), helperPath)
const { setup } = helper.exports
const fixtures = require('./business-circle-custom-fixtures.json')
const malls = ['TX淮海', 'TX长沙年轻力中心', '半岛酒店集团', '崇邦集团', '湖北交投', '新天地V2', '新天地V3', '苏宁广场', '香港置地V2', '荟聚']
const tick = () => new Promise(resolve => setImmediate(resolve))
let checks = 0

function prepare (mall, scenario, original = false) {
  const fixture = fixtures.find(f => f.card.startsWith(`custom/${mall}/`))
  const run = setup(fixture, scenario, original)
  run.env.useCard(run.card)
  const page = run.env.load(fixture.identity, original)
  page.checkIsConfirmAgreement = () => true
  page.data.flow = 'wxcard'
  page.data.wxCard.mch_id = 'mch'
  page.data.wxMNPOpenID = 'mini-openid'
  page.data.isRegVerifiCodePlat = false
  return { ...run, page, fixture }
}

function navigations (run) {
  return run.env.state.navigation.filter(n => n.url.startsWith('plugin://'))
}

async function click (run) {
  let completed = false
  let failure
  Promise.resolve(run.page.wxLoginTap()).then(() => { completed = true }, error => { failure = error })
  await tick()
  await tick()
  assert.ifError(failure)
  assert(completed, '点击方法应结束')
}

async function main () {
  for (const mall of malls) {
    for (const scenario of ['正常', '插件失败', '定位同步异常', '定位异步失败', '定位未完成', '等待插件']) {
      const run = prepare(mall, scenario)
      if (scenario === '等待插件') {
        const pending = run.page.wxLoginTap()
        await tick()
        // 荟聚原流程独立发起定位与开卡，其余页面等待插件后开卡。
        assert.strictEqual(navigations(run).length, mall === '荟聚' ? 1 : 0, '保留原插件等待时序')
        run.env.state.pluginResolve(run.env.state.pluginInterface)
        await pending
        await tick()
        await tick()
      } else {
        await click(run)
      }
      const expected = scenario === '插件失败' && mall !== '荟聚' ? 0 : scenario === '定位同步异常' && mall !== '荟聚' ? 0 : 1
      assert.strictEqual(navigations(run).length, expected, `${mall} ${scenario}`)
      if (expected) {
        assert.strictEqual(run.page.data.viewHidden, false)
        assert.strictEqual(run.page.data.wxCard.isWxCardOpen, true)
      }
      if (['正常', '定位未完成'].includes(scenario)) {
        const original = prepare(mall, scenario, true)
        await click(original)
        assert.deepStrictEqual(navigations(run), navigations(original), '保留原导航及参数')
      }
      if (scenario === '插件失败') {
        run.env.state.pluginUnavailable = false
        const before = navigations(run).length
        await click(run)
        assert.strictEqual(navigations(run).length, before + 1, '插件恢复后可以再次点击开卡')
      }
      checks++
      console.log(`通过：${mall} ${scenario}`)
    }
    const declined = prepare(mall, '正常')
    declined.page.checkIsConfirmAgreement = () => false
    await click(declined)
    assert.strictEqual(declined.env.state.pluginCount, 0)
    assert.strictEqual(navigations(declined).length, 0)
    checks++
  }
  for (const mall of ['苏宁广场', '香港置地V2']) {
    for (const scenario of ['正常', '插件失败', '定位异步失败']) {
      const run = prepare(mall, scenario)
      run.page.data.isRegVerifiCodePlat = true
      let verifications = 0
      run.page.triggerVerifyGraphicVcode = callback => {
        verifications++
        if (typeof callback === 'function') callback()
        else callback.success()
      }
      await click(run)
      assert.strictEqual(verifications, 1)
      assert.strictEqual(navigations(run).length, scenario === '插件失败' ? 0 : 1)
      checks++
    }
  }
  console.log(`全部通过：${checks} 项按钮异常与开卡验证`)
}

main().catch(error => { console.error(error); process.exitCode = 1 })
