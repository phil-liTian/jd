import { customV3BaseUrl, customV3Options } from './apiConfig'
import instance from './instance'

const common = require('../../utils/common.js')

/* 第三方问卷插件（Provider wx67a0934f8c4da650，别名 hello-plugin） */
export const QUESTIONNAIRE_PLUGIN = {
  NAME: 'hello-plugin',
  FILL_PAGE: 'questionnaire-page',
  RECORD_PAGE: 'my-questionnaires-page',
}

/* 触点类型，取值见第三方接入文档，对应各结果页（结果页入口 A） */
export const QUESTIONNAIRE_TYPE = {
  CARD_OPENING_RESULT: 'card_opening_result',
  PARKING_PAYMENT_RESULT: 'parking_payment_result',
  GROUP_PURCHASE_SUCCESS: 'group_purchase_success',
  RENTAL_SUCCESS: 'rental_success',
  PHOTO_SCAN_POINTS_RESULT: 'photo_scan_points_result',
  AI_RECEIPT_POINTS_RESULT: 'ai_receipt_points_result',
  POINTS_REDEMPTION_SUCCESS: 'points_redemption_success',
  EVENT_REGISTRATION_SUCCESS: 'event_registration_success',
  PROMOTION_CLAIM_SUCCESS: 'promotion_claim_success',
}

/* 问卷接口地址覆盖（联调开关，**留空 = 正式环境**）：
   留空时问卷接口走相对路径 `api/paas-custom`，由 instance 补 globalData.domain
   （本包 = ext.json 的 domain，正式环境 https://m-bms.cmsk1979.com/），
   与 accessControl.js 的 GetDoorConfig 等兄弟接口完全同域、同一套登录态（token 在环境内通用）。

   现状（2026-09-28）：正式环境 m-bms 已部署问卷接口，本开关已置空，正常无需再改。
   只有临时指向别的环境联调时才填「域名 + context-path」（只影响本文件里的问卷接口，
   页面其它接口一律仍走 ext.json 的 domain）：
   - Mallcoo 测试环境 = 'https://m-t.mallcoo.cn/api/paas-custom'
     ⚠️ 跨环境只能验证前端拼装：Header.Token 是 bms 环境发的，m-t 是另一套登录态，一律 m:320
   - 本机联调 = 'http://127.0.0.1:8080'（api-host 没配 context-path 时） */
const QUESTIONNAIRE_API_BASE = ''

/* 问卷接口路径，base 取 QUESTIONNAIRE_API_BASE（联调）或 customV3BaseUrl（线上） */
const QUESTIONNAIRE_ENTRY_PATH = '/ZhaoShang/GetQuestionnaireEntry'
/* 问卷记录入口（仅令牌模式，入口 B 专用）路径 */
const QUESTIONNAIRE_RECORD_ENTRY_PATH = '/ZhaoShang/GetQuestionnaireRecordEntry'

/**
 * 问卷平台的「项目 ID」= 当前商场的 MallCoo mallId
 * 问卷平台按商场建项目，项目 ID 与 mallId 一致（实测测试环境 member 4480231，2026-09-23）：
 *   Type=card_opening_result + ProjectId=12994（= 本包 mallId）-> 问卷 22「杭州城北招商花园城体验反馈」✅
 *   Type=card_opening_result + ProjectId=12376 -> 空列表（12376 是后端调试项目，只配了活动报名类型）
 * 单个页面要用别的项目时，用组件的 projectId 属性覆盖
 * @returns {string} 当前商场 mallId
 */
export const getQuestionnaireProjectId = () => String((getApp().globalData || {}).mallId || '')

/* 问卷桥接接口的超时时间（毫秒）：
   公共请求层（utils/util/netUtil.js）在收到 m:320/311 时走的是「清 cookie + 跳授权页」分支，
   既不调用成功回调也不调用失败回调，这个 Promise 会永久 pending；这里用超时兜底，
   保证调用方一定会拿到结果（成功或失败），不会一直卡在「没有卡片、也没有日志」的状态。 */
const QUESTIONNAIRE_TIMEOUT = 6000
const withTimeout = promise =>
  Promise.race([
    promise,
    new Promise((resolve, reject) =>
      setTimeout(
        () => reject(new Error('问卷接口超时——多半是登录态已过期（接口返回 320，请求层未回传）')),
        QUESTIONNAIRE_TIMEOUT
      )
    ),
  ])

/**
 * 获取问卷插件入口信息
 * 后端内部完成「换取临时 token」+「查询当前会员可用问卷」，一次性返回
 * BaseUrl / TemporaryToken / ExpiresIn / MemberId / Questionnaires
 * @param {Object} data 入参 Type、ProjectId、ShopId、DepartmentId，MallID 由 instance 按 customV3Options 自动注入
 * @returns {Promise<Object>} 接口原始 data
 */
export const getQuestionnaireEntry = async data => {
  // 桥接接口是「会员态」接口，登录态（Header.Token）由公共请求层从本地 cookie `_token` 带上去。
  // 这里必须先判登录态再发请求（原因见上面 QUESTIONNAIRE_TIMEOUT 的注释）：
  // 没有 token 时后端一定返回 m:320，而公共请求层对 320 的处理是「清登录 cookie + 跳授权页」，
  // 并且不会 settle 这个 Promise —— 对「结果页上的辅助卡片」来说代价太大（会把用户从结果页顶走）。
  // 抛出的文案里带「token」，组件侧会按「登录态未就绪」重试（冷启动静默登录常晚于组件 attached）。
  if (!common.isLogin || !common.isLogin()) throw new Error('未登录（本地 Storage 没有 _token），按设计不发问卷接口请求——请先在开发者工具登录会员')
  let res
  try {
    const entryUrl = `${QUESTIONNAIRE_API_BASE || customV3BaseUrl}${QUESTIONNAIRE_ENTRY_PATH}`
    // 超时兜底：请求层收到 m:320/311 时既 resolve 也不 reject（netHelper.successCallback 直接 return），
    // Promise 会永久 pending，不加超时就是「卡片永远不出现、控制台也没有任何日志」
    res = await withTimeout(instance(entryUrl, data, true, customV3Options))
  } catch (raw) {
    // 网络层失败（wx.request fail）会把原始错误对象 reject 出来，统一当成接口失败处理
    res = raw
  }
  if (!res || res.m !== 1 || !res.d) {
    // 把后端 e 字段 / 网络层错误信息带进 Error.message，联调时控制台能直接看到原因
    // （res.message 兜住 withTimeout 抛出的超时信息与 wx.request 的失败信息）
    throw new Error((res && (res.e || res.errMsg || res.message)) || '获取问卷入口失败')
  }
  return res.d
}

/**
 * 把接口数据统一成组件内部结构，兼容两种字段风格：
 * - 后端桥接接口（PascalCase）：Id / Name / Description / ThemeColor / Allowed
 * - 第三方原始返回（camelCase）：id / name / description / themeColor / allowed（调试时直接粘贴用例）
 * allowed 可能缺失（null）：仅在显式 false 时剔除，避免误伤可用问卷
 * @param {Object} raw 原始返回，可以是 { d } / { data } 包装，也可以是数据本身
 * @returns {Object} { baseUrl, temporaryToken, expiresIn, memberId, questionnaires }
 */
export const normalizeQuestionnaireEntry = raw => {
  const d = (raw && (raw.d || raw.data)) || raw || {}
  const list = d.Questionnaires || d.questionnaires || []
  return {
    baseUrl: d.BaseUrl || d.baseUrl,
    temporaryToken: d.TemporaryToken || d.temporaryToken,
    expiresIn: d.ExpiresIn || d.expiresIn,
    memberId: d.MemberId || d.memberId,
    questionnaires: list
      .filter(item => item && item.Allowed !== false && item.allowed !== false && (item.Id || item.id))
      .map(item => ({
        id: String(item.Id || item.id),
        name: item.Name || item.name || '',
        description: item.Description || item.description || '',
        themeColor: item.ThemeColor || item.themeColor || '',
      })),
  }
}

/**
 * 结果页入口 A 用：取当前会员在该触点下的可用问卷（已过滤 + 转成视图友好字段）
 * 空数组属正常业务态（当前会员无可用问卷），不是错误
 * @returns {Promise<Object>} 同 normalizeQuestionnaireEntry
 */
export const getAvailableQuestionnaires = async data =>
  normalizeQuestionnaireEntry(await getQuestionnaireEntry(data))

/**
 * 获取问卷记录入口信息（仅令牌模式，入口 B 专用）
 * 后端只做「换取临时 token」+「取会员卡号」，不查询问卷列表，入参不要 Type / ProjectId；
 * MallID 由 instance 按 customV3Options 自动注入。
 * @returns {Promise<Object>} 接口原始 data：{ BaseUrl, TemporaryToken, MemberId }
 */
export const getQuestionnaireRecordEntry = async () => {
  // 入口 B 同样是「会员态」接口，登录态未就绪时后端会回 320，
  // 公共请求层对 320 的处理会让 Promise 永久 pending，这里同样用超时兜底（见 getQuestionnaireEntry 注释）
  if (!common.isLogin || !common.isLogin()) throw new Error('未登录（本地 Storage 没有 _token），按设计不发问卷接口请求——请先在开发者工具登录会员')
  let res
  try {
    const url = `${QUESTIONNAIRE_API_BASE || customV3BaseUrl}${QUESTIONNAIRE_RECORD_ENTRY_PATH}`
    res = await withTimeout(instance(url, {}, true, customV3Options))
  } catch (raw) {
    res = raw
  }
  if (!res || res.m !== 1 || !res.d) {
    throw new Error((res && (res.e || res.errMsg || res.message)) || '获取问卷记录入口失败')
  }
  return res.d
}

/**
 * 把仅令牌模式的接口数据统一成插件页所需结构（兼容 PascalCase / camelCase）
 * @param {Object} raw 原始返回，可以是 { d } / { data } 包装，也可以是数据本身
 * @returns {Object} { baseUrl, temporaryToken, memberId }
 */
export const normalizeQuestionnaireRecordEntry = raw => {
  const d = (raw && (raw.d || raw.data)) || raw || {}
  return {
    baseUrl: d.BaseUrl || d.baseUrl,
    temporaryToken: d.TemporaryToken || d.temporaryToken,
    memberId: d.MemberId || d.memberId,
  }
}

/**
 * 拼装第三方插件页地址，所有参数值逐个 encodeURIComponent（含 baseUrl）
 * @param {string} page 插件页名，见 QUESTIONNAIRE_PLUGIN
 * @param {Object} params 参数对象，空值自动剔除
 * @returns {string} 形如 plugin://hello-plugin/xxx?a=b
 */
export const buildQuestionnairePluginUrl = (page, params = {}) => {
  const query = Object.keys(params)
    .filter(key => params[key] !== undefined && params[key] !== null && String(params[key]) !== '')
    .map(key => `${key}=${encodeURIComponent(params[key])}`)
    .join('&')
  return `plugin://${QUESTIONNAIRE_PLUGIN.NAME}/${page}${query ? `?${query}` : ''}`
}
