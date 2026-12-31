const assert = require('assert')
const fs = require('fs')
const path = require('path')
const vm = require('vm')
const root = path.resolve(__dirname, '../../..')
let plugin, host, redirect
const common = {
  getOkPath: () => '/views/user/selfintegralok/index',
  getAds: () => [],
  getJifen: () => '芸豆',
}
vm.runInNewContext(fs.readFileSync(path.join(root, 'wx.plugin.ocr/plugin/pages/selfintegralok/index.js'), 'utf8'), {
  require: () => common,
  Page: page => { plugin = page },
  wx: { redirectTo: options => { redirect = options } },
})
plugin.data.pagetype = 'ocr'
plugin.gotoHostPage({ shopList: [{ shopId: '123' }] })
const options = Object.fromEntries(new URLSearchParams(redirect.url.split('?')[1]))
assert.strictEqual(options.questionnaireType, 'ai_receipt_points_result')
const pagePath = 'custom/招商集团PAAS/views/user/selfintegralok/index.js'
vm.runInNewContext(fs.readFileSync(path.join(root, 'Weapp.Custom', pagePath), 'utf8'), {
  require: name => name.includes('master') ? { build: page => page } : {},
  Page: page => { host = page },
  getApp: () => ({ globalData: {} }),
})
host.setData = data => Object.assign(host.data, data)
host.getMarketingData = () => { throw new Error('OCR 回传不应查询开卡推荐位') }
host.getrecommend = () => {}
host.onLoad(options)
assert.strictEqual(host.data.questionnaireType, 'ai_receipt_points_result')
assert.strictEqual(host.data.shopId, '123')
host.onLoad({ pagetype: 'ocr' })
assert.strictEqual(host.data.questionnaireType, 'photo_scan_points_result')
host.onLoad({ pagetype: 'ocr', questionnaireType: 'unexpected' })
assert.strictEqual(host.data.questionnaireType, 'photo_scan_points_result')
console.log('通过：AI 插件触点回传、商户 ID、旧入口默认类型及未知类型回退')
