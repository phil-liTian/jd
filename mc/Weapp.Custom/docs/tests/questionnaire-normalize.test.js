const fs = require('fs')
const path = require('path')
const Module = require('module')

const file = path.resolve('custom/招商集团PAAS/extra/apis/questionnaire.js')
let code = fs.readFileSync(file, 'utf8')
// 去掉 import 与 export 关键字，套一层 CommonJS 沙箱执行（只为验证纯函数逻辑）
code = code
  .replace(/^import .*$/gm, '')
  .replace(/^export const /gm, 'const ')
  // 接口层顶部 require 了 ../../utils/common.js（只为了 common.isLogin 判登录态）；
  // 这个文件在源码目录里不存在（真正生效的是构建产物 dist/utils/common.js），替换成桩，
  // 本文件只验证纯函数与源码形态，不发真实请求
  .replace(/require\('\.\.\/\.\.\/utils\/common\.js'\)/, '({ isLogin: () => true })')

code += '\nmodule.exports = { normalizeQuestionnaireEntry, buildQuestionnairePluginUrl }\n'

const m = new Module(file)
m.filename = file
m.paths = Module._nodeModulePaths(path.dirname(file))
m._compile(code, file)
const { normalizeQuestionnaireEntry, buildQuestionnairePluginUrl } = m.exports

const assert = require('assert')

// ① 第三方原始返回（用户 2026-09-23 提供的真实用例）
const thirdParty = { code: 0, msg: null, data: { memberId: '4481906', tenantId: '1', questionnaires: [{ id: '20', name: '活动报名成功后邀请您填写体验反馈', version: 1, description: '项目12376活动报名成功后的体验反馈测试问卷', themeColor: '#1677ff', allowed: true }], ok: true }, ok: true }
const a = normalizeQuestionnaireEntry(thirdParty)
assert.strictEqual(a.memberId, '4481906')
assert.strictEqual(a.questionnaires.length, 1)
assert.deepStrictEqual(a.questionnaires[0], { id: '20', name: '活动报名成功后邀请您填写体验反馈', description: '项目12376活动报名成功后的体验反馈测试问卷', themeColor: '#1677ff' })
console.log('① 第三方 camelCase 原始返回 -> OK', JSON.stringify(a.questionnaires[0]))

// ② 后端桥接接口返回（PascalCase）
const backend = { m: 1, d: { BaseUrl: 'https://q.example.com', TemporaryToken: 'TK', ExpiresIn: 7200, MemberId: '4481906', Questionnaires: [{ Id: '20', Name: 'A', Description: 'B', ThemeColor: '#1677ff', Allowed: true }] } }
const b = normalizeQuestionnaireEntry(backend.d)
assert.strictEqual(b.baseUrl, 'https://q.example.com')
assert.strictEqual(b.memberId, '4481906')
assert.deepStrictEqual(b.questionnaires.map(q => q.id), ['20'])
console.log('② 后端 PascalCase 返回 -> OK')

// ③ allowed 为 null / 缺失不应被误杀；显式 false 要剔除
const c = normalizeQuestionnaireEntry({ questionnaires: [{ id: '1', name: 'x', allowed: null }, { id: '2', name: 'y' }, { id: '3', name: 'z', allowed: false }] })
assert.deepStrictEqual(c.questionnaires.map(q => q.id), ['1', '2'])
console.log('③ allowed 过滤口径 -> OK', JSON.stringify(c.questionnaires.map(q => q.id)))

// ④ 空问卷列表是正常业务态
const d = normalizeQuestionnaireEntry({ data: { memberId: '1', questionnaires: [] } })
assert.deepStrictEqual(d.questionnaires, [])
console.log('④ 空列表 -> OK')

// ⑤ 插件 URL 拼装与转义
const url = buildQuestionnairePluginUrl('questionnaire-page', { baseUrl: 'https://q.example.com/a?b=1', temporaryToken: 'TK+1=', memberId: '4481906', ruleId: '20', empty: undefined })
assert.strictEqual(url, 'plugin://hello-plugin/questionnaire-page?baseUrl=https%3A%2F%2Fq.example.com%2Fa%3Fb%3D1&temporaryToken=TK%2B1%3D&memberId=4481906&ruleId=20')
assert.ok(!url.includes('questionnaireId'), '插件页 URL 不应再出现已废弃的 questionnaireId')
console.log('⑤ 插件页 URL -> OK', url)

// ⑥ 组件里不能再出现写死的联调数据（token / baseUrl / 问卷 id）—— 防回归到「假数据跑通」
const compFile = path.resolve('custom/招商集团PAAS/extra/components/mc-questionnaire-entry/index.js')
const compSrc = fs.readFileSync(compFile, 'utf8')
assert.ok(!compSrc.includes('DEBUG_ACCESS'), '组件里还残留 DEBUG_ACCESS 调试通道')
assert.ok(!/temporaryToken:\s*'/.test(compSrc), '组件里不应写死 temporaryToken')
assert.ok(!/baseUrl:\s*'/.test(compSrc), '组件里不应写死 baseUrl')
console.log('⑥ 组件无写死联调数据 -> OK')

// ⑦ 组件必须走桥接接口：入参 Type/ProjectId，出参用接口给的 baseUrl/temporaryToken/memberId
assert.ok(compSrc.includes('getAvailableQuestionnaires(this.buildParams())'), '组件未通过桥接接口取问卷')
assert.ok(/Type: this\.data\.type/.test(compSrc), '桥接接口入参缺 Type')
assert.ok(/baseUrl: entry\.baseUrl/.test(compSrc), '插件页参数未用接口返回的 baseUrl')
assert.ok(/temporaryToken: entry\.temporaryToken/.test(compSrc), '插件页参数未用接口返回的 temporaryToken')
assert.ok(/memberId: entry\.memberId/.test(compSrc), '插件页参数未用接口返回的 memberId')
console.log('⑦ 组件走真实桥接接口 -> OK')

// ⑧ ProjectId 缺省取当前商场 mallId（问卷平台的 project ID 与 mallId 一致，实测 12994 -> 问卷 22）
assert.ok(compSrc.includes('getQuestionnaireProjectId'), '组件未使用 getQuestionnaireProjectId')
assert.ok(/ProjectId:\s*String\(this\.data\.projectId \|\| getQuestionnaireProjectId\(\)\)/.test(compSrc), 'ProjectId 缺省值应为当前商场 mallId')
assert.ok(!compSrc.includes('QUESTIONNAIRE_PROJECT_ID'), '组件里不应再出现写死的 QUESTIONNAIRE_PROJECT_ID')
const apiSrc = fs.readFileSync(path.resolve('custom/招商集团PAAS/extra/apis/questionnaire.js'), 'utf8')
assert.ok(/getQuestionnaireProjectId = \(\) => String\(\(getApp\(\)\.globalData \|\| \{\}\)\.mallId \|\| ''\)/.test(apiSrc), 'getQuestionnaireProjectId 应读 getApp().globalData.mallId')
console.log('⑧ ProjectId 取当前商场 mallId -> OK')

// ⑨ 调样式脚手架（mock）已清理：文件、开关、短路分支都不应再出现（防止被重新加回来）
const mockFile = path.resolve('custom/招商集团PAAS/extra/apis/questionnaire.mock.js')
assert.ok(!fs.existsSync(mockFile), 'questionnaire.mock.js 应已删除（联调已完成，不留占位数据）')
assert.ok(!code.includes('QUESTIONNAIRE_MOCK_ENTRY'), '接口层不应再引用 mock 数据')
assert.ok(!/QUESTIONNAIRE_USE_MOCK/.test(code), '接口层不应再有 QUESTIONNAIRE_USE_MOCK 开关')
assert.ok(!/^import .*questionnaire\.mock/m.test(fs.readFileSync(file, 'utf8')), '接口层不应再 import questionnaire.mock')
console.log('⑨ mock 脚手架已清理 -> OK')

// ⑩ 纵向留白必须由页面的外部样式类提供：组件自身不写纵向 margin，根节点挂外部类（跟着 wx:if 一起消失）
assert.ok(/externalClasses:\s*\['q-entry-ext'\]/.test(compSrc), '组件未声明外部样式类 q-entry-ext')
const compWxml = fs.readFileSync(path.resolve('custom/招商集团PAAS/extra/components/mc-questionnaire-entry/index.wxml'), 'utf8')
assert.ok(/class="q-entry q-entry-ext"\s+wx:if="\{\{show\}\}"/.test(compWxml), '外部样式类应挂在带 wx:if 的根节点上')
const compScss = fs.readFileSync(path.resolve('custom/招商集团PAAS/extra/components/mc-questionnaire-entry/index.scss'), 'utf8')
assert.ok(!/margin:\s*[^;]*rpx auto/.test(compScss), '组件自身不应写纵向 margin（会与页面的外部类冲突）')
const pageWxml = fs.readFileSync(path.resolve('custom/招商集团PAAS/views/user/obc/success/success.wxml'), 'utf8')
const pageScss = fs.readFileSync(path.resolve('custom/招商集团PAAS/views/user/obc/success/success.scss'), 'utf8')
assert.ok(/q-entry-ext="q-entry-slot(?: [^"]*)?"/.test(pageWxml), '结果页未通过 q-entry-ext 传留白类')
assert.ok(/\.q-entry-slot\s*\{[^}]*margin-top:\s*120rpx/.test(pageScss), '结果页未定义 .q-entry-slot 的留白')
console.log('⑩ 留白走外部样式类 -> OK')

// ⑪ 入口 B（个人中心-问卷记录）：走后端「仅令牌」接口 GetQuestionnaireRecordEntry，
//    只拿 baseUrl/temporaryToken/memberId 跳 my-questionnaires-page，不再传触点类型 Type / ProjectId
assert.ok(/RECORD_PAGE: 'my-questionnaires-page'/.test(apiSrc), '插件页常量缺 RECORD_PAGE')
assert.ok(/QUESTIONNAIRE_RECORD_ENTRY_PATH = '\/ZhaoShang\/GetQuestionnaireRecordEntry'/.test(apiSrc), '接口层缺仅令牌接口路径常量')
assert.ok(/export const getQuestionnaireRecordEntry = async/.test(apiSrc), '接口层缺 getQuestionnaireRecordEntry')
assert.ok(/export const normalizeQuestionnaireRecordEntry = /.test(apiSrc), '接口层缺 normalizeQuestionnaireRecordEntry')
assert.ok(!/QUESTIONNAIRE_RECORD_TYPE/.test(apiSrc), '入口 B 不应再保留写死的 QUESTIONNAIRE_RECORD_TYPE（已改为仅令牌接口）')
const centerJs = fs.readFileSync(path.resolve('custom/招商集团PAAS/views/user/center/center.js'), 'utf8')
assert.ok(centerJs.includes('gotoQuestionnaireRecord'), '个人中心未新增 gotoQuestionnaireRecord 方法')
const recordFn = centerJs.slice(centerJs.indexOf('async gotoQuestionnaireRecord'), centerJs.indexOf('gotoQuestionnaireRecord') + 1400)
assert.ok(/common\.isLogin\(\)/.test(recordFn), '入口 B 未做登录校验')
assert.ok(/common\.goAuthPage\(/.test(recordFn), '未登录时应走统一授权页')
assert.ok(/getQuestionnaireRecordEntry\(\)/.test(recordFn), '入口 B 应调仅令牌接口 getQuestionnaireRecordEntry（无入参）')
assert.ok(/normalizeQuestionnaireRecordEntry\(/.test(recordFn), '入口 B 应用 normalizeQuestionnaireRecordEntry 归一化')
assert.ok(!/Type:\s*QUESTIONNAIRE_RECORD_TYPE/.test(recordFn), '入口 B 不应再传写死的 Type')
assert.ok(!/ProjectId:/.test(recordFn), '入口 B 不应再传 ProjectId（仅令牌接口不需要）')
assert.ok(/buildQuestionnairePluginUrl\(QUESTIONNAIRE_PLUGIN\.RECORD_PAGE/.test(recordFn), '入口 B 未跳问卷记录插件页')
assert.ok(/baseUrl: entry\.baseUrl/.test(recordFn) && /temporaryToken: entry\.temporaryToken/.test(recordFn) && /memberId: entry\.memberId/.test(recordFn), '入口 B 的 3 个必填参数未全部来自接口返回')
assert.ok(!/temporaryToken:\s*'/.test(centerJs) && !/baseUrl:\s*'/.test(centerJs), '个人中心里不应写死 temporaryToken / baseUrl')
assert.ok(!/console\.warn\([^)]*url/i.test(recordFn), '失败日志里不应打印完整插件页 URL')
const centerWxml = fs.readFileSync(path.resolve('custom/招商集团PAAS/views/user/center/center.wxml'), 'utf8')
assert.ok(/catchtap="gotoQuestionnaireRecord"/.test(centerWxml), '个人中心 wxml 未绑定问卷记录点击事件')
// 未登录隐藏入口：入口数据 memberId 只能来自登录态，未登录时点击必然失败，故直接不渲染
assert.ok(/<view class="cnt-questionnaire"[^>]*wx:if="\{\{isLogin\}\}"/.test(centerWxml), '问卷记录入口未按 isLogin 条件渲染（未登录应隐藏）')
assert.ok(/isLogin: false/.test(centerJs), '个人中心 data 缺 isLogin 字段（入口条件渲染依赖它）')
assert.ok(/this\.setData\(\{ isLogin/.test(centerJs), '个人中心未在登录态变化时刷新 isLogin（登录后入口不会出现）')
assert.ok(centerWxml.indexOf('cnt11') < centerWxml.indexOf('cnt-questionnaire') && centerWxml.indexOf('cnt-questionnaire') < centerWxml.indexOf('cnt12'), '问卷记录条目应插在「联系客服」与订单列表之间')
const centerScss = fs.readFileSync(path.resolve('custom/招商集团PAAS/views/user/center/center.scss'), 'utf8')
assert.ok(/\.cnt-questionnaire\s*\{/.test(centerScss) && /\.icon-questionnaire\s*\{/.test(centerScss), '个人中心 scss 缺问卷记录条目样式')
// 左侧图标：设计的「文档+对勾」稿（34×39），已上传 CDN；aspectFill 会被 48×41 的图标位裁掉
const qRow = centerWxml.slice(centerWxml.indexOf('cnt-questionnaire'), centerWxml.indexOf('icon-questionnaire-arrow'))
assert.ok(/src="https:\/\/i1-bms\.cmsk1979\.com\/mc\/[^"]+\.png"/.test(qRow), '问卷记录图标应为 CDN URL（已上 CDN）')
assert.ok(!/data:image\/png;base64/.test(qRow), '问卷记录图标已上 CDN，不应再内联 base64')
assert.ok(/mode="aspectFit"/.test(qRow), '图标比例 34:39，需用 aspectFit（aspectFill 会裁掉上下）')
console.log('⑪ 入口 B 个人中心问卷记录 -> OK')

// ⑫ 8 个结果页全量走查：type 一一对应、都传 q-entry-ext、本页都定义了 .q-entry-slot 留白
const PAGES = [
  ['views/user/obc/success/success', 'card_opening_result', false],
  ['views/park/Order/PayResult', 'parking_payment_result', false],
  ['views/tuan/order/payresult/result', 'group_purchase_success', false],
  ['views/content/rent/payresult/index', 'rental_success', false],
  ['views/gift/payresult/result', 'points_redemption_success', false],
  ['views/activity/joininfor/infoend', 'event_registration_success', false],
  ['views/incentive/receiveResult/receiveResult', 'promotion_claim_success', false],
  ['views/user/selfintegralok/index', '{{questionnaireType}}', true],
]
PAGES.forEach(([page, type, needShopId]) => {
  const dir = `custom/招商集团PAAS/${page}`
  const wxml = fs.readFileSync(`${dir.split('/').slice(0, -1).join('/')}/${page.split('/').pop()}.wxml`, 'utf8')
  const tag = wxml.match(/<mc-questionnaire-entry\b[^>]*>/)
  assert.ok(tag && tag[0].includes(`type="${type}"`), `${page} 未按 ${type} 接入问卷入口组件`)
  assert.ok(/q-entry-ext="q-entry-slot(?: [^"]*)?"/.test(wxml), `${page} 未传外部样式类 q-entry-ext`)
  assert.ok(needShopId === /shopId="\{\{/.test(wxml), `${page} 的 shopId 传参与规格不符（仅拍照/扫码积分页需要）`)
  const scss = fs.readFileSync(`${dir.split('/').slice(0, -1).join('/')}/${page.split('/').pop()}.scss`, 'utf8')
  assert.ok(/\.q-entry-slot\s*\{[^}]*margin-top:\s*\d+rpx/.test(scss), `${page} 未定义 .q-entry-slot 的纵向留白`)
})
// 方案 C：组件仅全局注册，8 个页面都不改 json（页面 json 是整文件覆盖，改了就丢注册）
PAGES.forEach(([page]) => {
  const parts = page.split('/')
  const jsonPath = `custom/招商集团PAAS/${parts.slice(0, -1).join('/')}/${parts[parts.length - 1]}.json`
  if (fs.existsSync(jsonPath)) {
    assert.ok(!fs.readFileSync(jsonPath, 'utf8').includes('mc-questionnaire-entry'), `${page} 的 json 里出现了组件注册（应走全局注册）`)
  }
})
const binSrc = fs.readFileSync('custom/招商集团PAAS/config/bin.js', 'utf8')
assert.ok(/'mc-questionnaire-entry': '\/extra\/components\/mc-questionnaire-entry\/index'/.test(binSrc), 'config/bin.js 缺全局组件注册映射')
console.log('⑫ 8 个结果页全量走查 -> OK')

// ⑬ 安全复核：前端代码/配置里不得出现固定令牌、真实 token、测试环境域名扩散
const scanned = [
  apiSrc,
  compSrc,
  centerJs,
  fs.readFileSync('custom/招商集团PAAS/views/user/selfintegralok/index.js', 'utf8'),
  fs.readFileSync('custom/招商集团PAAS/views/newPoints/index.js', 'utf8'),
]
scanned.forEach((src, i) => {
  assert.ok(!/[0-9a-f]{32}/.test(src), `第 ${i + 1} 个文件里出现疑似写死的 32 位 token`)
  assert.ok(!/Authorization|Bearer\s+[A-Za-z0-9]/.test(src), `第 ${i + 1} 个文件里出现疑似固定令牌`)
})
assert.ok(!/QUESTIONNAIRE_USE_MOCK|QUESTIONNAIRE_MOCK_ENTRY/.test(apiSrc), '接口层不应再残留 mock 开关/占位数据')
assert.ok(!apiSrc.includes('m-t.mallcoo.cn') || /QUESTIONNAIRE_API_BASE = /.test(apiSrc), '测试环境问卷域名只能出现在 QUESTIONNAIRE_API_BASE 这一处')
scanned.forEach((src, i) => {
  const logs = src.split('\n').filter(l => l.includes('console.'))
  logs.forEach(l => assert.ok(!/token|baseUrl|plugin:\/\//i.test(l), `第 ${i + 1} 个文件的日志里打印了 token / 插件页 URL：${l.trim()}`))
})
// 测试环境问卷域名只允许出现在接口封装里（换环境只改一处，不会散落到页面）
const leak = []
// 只看本期问卷功能涉及的文件（基线历史文件不在此列）
const owned = [
  'custom/招商集团PAAS/extra/apis',
  'custom/招商集团PAAS/extra/components/mc-questionnaire-entry',
  'custom/招商集团PAAS/views/user/center',
  'custom/招商集团PAAS/views/user/selfintegralok',
  'custom/招商集团PAAS/views/newPoints',
]
const walk = dir => fs.readdirSync(dir, { withFileTypes: true }).forEach(e => {
  const f = `${dir}/${e.name}`
  if (e.isDirectory()) return walk(f)
  if (!/\.(js|json|wxml|scss)$/.test(e.name)) return
  if (fs.readFileSync(f, 'utf8').includes('m-t.mallcoo.cn') && !f.endsWith('extra/apis/questionnaire.js')) leak.push(f)
})
owned.forEach(walk)
assert.deepStrictEqual(leak, [], `问卷接口域名越界出现：${leak.join(', ')}`)
console.log('⑬ 安全复核 -> OK')

// ⑭ 轮播指示器必须在卡片内部、距描述 14rpx（设计稿）
// 早期版本把 .q-dots 放在 swiper 外面，跑到了卡片下方
assert.ok(/\.q-dots\s*\{[^}]*margin-top:\s*14rpx/.test(compScss), '指示器应在描述下方 14rpx（.q-dots 的 margin-top 应为 14rpx）')
const cardBlock = compWxml.slice(compWxml.indexOf('class="q-card"'), compWxml.indexOf('</swiper>'))
assert.ok(/class="q-dots"/.test(cardBlock), '指示器必须放在卡片（.q-card）内部，而不是卡片下方')
assert.ok(/\.q-card\s*\{[^}]*flex-direction:\s*column/.test(compScss), '卡片应为纵向布局（正文一行 + 其下指示器）')
assert.ok(/\.q-card\s*\{[^}]*justify-content:\s*flex-start/.test(compScss), '卡片内容应从顶部起排（居中会让文案距顶变成 24rpx）')
assert.ok(/\.q-card\s*\{[^}]*padding:\s*32rpx 32rpx 0/.test(compScss), '卡片顶部留白应为 32rpx（文案距顶 32rpx、按钮距顶 36rpx 由它推出）')
assert.ok(/wx:for-index="dotIndex"/.test(compWxml) && /wx:for-index="qIndex"/.test(compWxml), '内外两层 wx:for 的 index 必须分开命名（否则内层覆盖外层，「去填写」会取错问卷）')
console.log('⑭ 轮播指示器在卡片内部 -> OK')

// ⑮ 桥接接口的两个保护（2026-09-24 联调发现）：
//    公共请求层收到 m:320/311 时既不 resolve 也不 reject（netHelper.successCallback 直接 return），
//    且会清登录 cookie / 跳授权页；所以(a)没登录态时不发请求、(b)加超时兜底保证一定 settle
assert.ok(/if \(!common\.isLogin \|\| !common\.isLogin\(\)\) throw new Error/.test(apiSrc), '接口层缺少「未登录不发请求」的保护')
assert.ok(/Promise\.race/.test(apiSrc) && /QUESTIONNAIRE_TIMEOUT/.test(apiSrc), '接口层缺少超时兜底（320 时 Promise 会永久 pending）')
assert.ok(/res\.e \|\| res\.errMsg \|\| res\.message/.test(apiSrc), '抛错时未把网络层 message 带出来（超时原因会被吞掉）')
// 入口 A 靠「文案里带 token/登录」触发重试，这两条文案必须能被组件的正则命中
assert.ok(/token\|登录\|过期/.test(compSrc), '组件侧未按 token/登录/过期 文案重试')
console.log('⑮ 320 兜底（登录态守卫 + 超时）-> OK')

console.log('\n全部通过')
