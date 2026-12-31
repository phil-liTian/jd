/**
 * store 层风控通用封装
 *
 * 目标：把「同盾设备指纹 header + 命中风控后弹风控弹窗校验 + 携带校验结果重试」
 * 的完整逻辑内聚在一处，页面层与 action 调用方无需感知，保持原始业务逻辑不变。
 *
 * 统一入口 executeRiskCheck({ bizType, ... })，通过 bizType 区分具体业务：
 *   - 'LOGIN'      登录：命中码 353/354，用全局 GlobalMcRiskPop
 *   - 'PARK'       车场缴费：命中码 352(短信)/353(图形)，用传入 getRiskPop
 *   - 'AI_TICKET'  AI小票：命中 res.d.bizCode 10102/10103，用传入 getRiskPop
 *
 * getRiskPop：有传用传入的，没传取全局 GlobalMcRiskPop。
 *
 * 用法：
 *   import { executeRiskCheck } from '@/libs/utils/util/risk_helper'
 *   const { d, m, e } = await executeRiskCheck({
 *     bizType: 'MEMBER',
 *     sendRequest: (tdHeader, riskVerifyData) =>
 *       axios({ url, header: tdHeader, data: { ...业务参数, ...riskVerifyData } }),
 *   })
 *
 * sendRequest(tdHeader, riskVerifyData) 必须返回 Promise<{ d, m, e }>。
 * 命中风控时会弹窗校验，成功后组装 riskVerifyData 递归重试；
 * 用户取消/校验失败则原样返回最后一次命中风控的结果。
 */
import fp from '@/libs/utils/util/fp.js'
import pageHelper from '@/libs/utils/util/page.js'
import common from '@/libs/utils/common.js'
import { getGlobalRiskPop } from '@/libs/utils/util/global_risk_pop.js'

// 风控命中码(顶层 m)
const RISK_CODE = {
  SMS: 352, // 车场：短信验证
  GRAPHIC: 353, // 图形验证(登录/车场通用)
  SLIDE: 354, // 登录：滑块验证
  INTERCEPT: 355, // 直接拦截，跳转登录页
  // CODE_USE: 40163, // code：被使用 40029 invalid code、40163 code use
}

// AI小票命中码(res.d.bizCode)
const TICKET_BIZ_CODE = {
  GRAPHIC: 10102,
  SLIDE: 10103,
}

// 弹窗校验版本
const VERIFY_VERSION = {
  GRAPHIC: 1, // 图形验证码
  SLIDE: 2, // 京东滑块(仅 H5)
  SMS: 3, // 短信验证码
}

// 命中风控后最多重试次数，防止后端持续判风控导致死循环/无限弹窗
const MAX_RISK_RETRY = 3

const useRisk = false

// 安全获取同盾设备指纹 header(失败自动降级为空对象)
async function getTdHeaderSafe() {
  if (!useRisk) return {}
  try {
    const td = await fp.getTdVerifyData(pageHelper.getPageThis())
    return (td && td.header) || {}
  } catch (e) {
    return {}
  }
}

/* ========================================================================
 * 各业务数据组装函数
 * ======================================================================== */

// 将弹窗回调的滑块结果(大写字段)映射为后端所需的小写字段结构
function mapSlideTokenRequest(detail = {}) {
  const c = detail.verifySlideTokenCRequest || {}
  return {
    verifyToken: c.VerifyToken,
    sessionId: c.SessionId,
    appId: c.AppId,
    sceneId: c.SceneId,
    ip: c.IP,
    clientType: c.ClientType,
    userAgent: c.UserAgent,
  }
}

// 登录：将风控弹窗回调 data 组装成后端所需的 riskVerifyData
// v1 图形验证码 / v2 京东滑块(仅 H5) / v3 短信
async function buildLoginRiskVerifyData(data) {
  const { version, detail = {} } = data || {}
  const ip = detail.ip
  if (version === VERIFY_VERSION.GRAPHIC) {
    return {
      riskVerifyDto: {
        scene: 4,
        graphicType: 2,
        graphicVcode: detail.graphicVcode,
        keyword: detail.graphicVcodeKeyword,
      },
      ip,
    }
  }
  if (version === VERIFY_VERSION.SLIDE) {
    return {
      riskVerifyDto: {
        verifySlideTokenCRequest: detail.verifySlideTokenCRequest,
      },
      ip,
    }
  }
  return {}
}

// 车场：由风控命中结果组装重试所需的业务附加字段
function buildParkExtraData(riskRes = {}) {
  const d = (riskRes && riskRes.d) || {}
  return {
    BusinessId: d.BusinessId,
    BusinessOrderNo: d.OrderTradeNo,
    IsVerify: true,
  }
}

// 车场：将风控弹窗回调 data 组装成后端所需的 riskVerify 结构
function buildParkRiskVerifyData(data, extraData = {}) {
  const { version, detail = {} } = data || {}
  if (version === VERIFY_VERSION.GRAPHIC) {
    return {
      RiskVerify: {
        Scene: 10,
        GraphicType: version,
        GraphicVCode: detail.graphicVcode,
        Keyword: detail.graphicVcodeKeyword,
      },
      ...extraData,
    }
  }
  if (version === VERIFY_VERSION.SLIDE) {
    return {
      RiskVerify: {
        GraphicType: version,
        VerifySlideTokenCRequest: mapSlideTokenRequest(detail),
      },
      ...extraData,
    }
  }
  if (version === VERIFY_VERSION.SMS) {
    return {
      RiskVerify: {
        GraphicType: version,
        SmsVcode: detail.VerifyCode,
      },
      ...extraData,
    }
  }
  return {}
}

// AI小票：将风控弹窗回调 data 组装成后端所需结构
function buildTicketRiskVerifyData(data, extra = {}) {
  const { version, detail = {} } = data || {}
  if (version === VERIFY_VERSION.GRAPHIC) {
    return {
      graphicType: version,
      simpleCodeVerifyRequest: {
        verifyCode: detail.graphicVcode,
        verifyKeyword: detail.graphicVcodeKeyword,
        orderNo: extra.orderNo || '',
        mallId: extra.mallId,
      },
    }
  }
  if (version === VERIFY_VERSION.SLIDE) {
    return {
      graphicType: version,
      complexCodeVerifyRequest: mapSlideTokenRequest(detail),
    }
  }
  return {}
}

/* ========================================================================
 * 业务配置表：按 bizType 区分各业务的差异点
 *   popOptions   弹窗初始化的固定场景参数
 *   useGlobalPop 是否默认使用全局 GlobalMcRiskPop(登录用全局)
 *   isHit        命中风控判断
 *   getPopExtra  命中时给窗回调组装数据用的额外上下文(可选)
 *   onHit        命中时的副作用(如 toast)与动态弹窗参数(可选)
 *   buildData    弹窗回调 data + 上下文 => 后端所需 riskVerifyData
 * ======================================================================== */
const RISK_CONFIGS = {
  MEMBER: {
    popOptions: { mobileScene: 4, versionScene: 'login', bizType: 'MEMBER' },
    useGlobalPop: true,
    isBlock: (res) => !!res && res.m === RISK_CODE.INTERCEPT,
    isHit: (res) => !!res && (res.m === RISK_CODE.GRAPHIC || res.m === RISK_CODE.SLIDE),
    buildData: async (data) => buildLoginRiskVerifyData(data),
  },
  PARK: {
    popOptions: { mobileScene: 10, versionScene: 'parkpay', bizType: 'PARK' },
    useGlobalPop: true,
    isHit: (res) => !!res && (res.m === RISK_CODE.SMS || res.m === RISK_CODE.GRAPHIC),
    // 352：短信验证，需 toast + riskCheckType:3/riskMobile
    onHit: (res) => {
      if (res.m === RISK_CODE.SMS) {
        res.e && common.showToast(res.e)
        return { popOptions: { riskCheckType: 3, riskMobile: res.d?.riskMobile || '' } }
      }
      return {}
    },
    getPopExtra: (res) => buildParkExtraData(res),
    buildData: (data, ctx) => buildParkRiskVerifyData(data, ctx.extraData),
  },
  AI_TICKET: {
    popOptions: { mobileScene: 1, versionScene: 'ai_ticket_submit', bizType: 'AI_TICKET' },
    useGlobalPop: true,
    isHit: (res) => !!res && !!res.d && (res.d.bizCode === TICKET_BIZ_CODE.GRAPHIC || res.d.bizCode === TICKET_BIZ_CODE.SLIDE),
    buildData: (data, ctx) => buildTicketRiskVerifyData(data, ctx.extra),
  },
}

// 获取风控弹窗实例：优先传入的 getRiskPop，
// 其次 H5 全局单例（脱离页面生命周期，适配启动即登录场景），
// 最后回退到页面 inset 注入的 GlobalMcRiskPop（小程序/页面内场景）
function resolveRiskPop(getRiskPop, useGlobalPop) {
  if (typeof getRiskPop === 'function') {
    const pop = getRiskPop()
    if (pop) {
      return pop
    }
  }
  if (useGlobalPop) {
    // #ifdef H5
    const globalPop = getGlobalRiskPop()
    if (globalPop) {
      return globalPop
    }
    // #endif
    return pageHelper.getComponent('GlobalMcRiskPop')
  }
  return null
}

/**
 * 弹出风控弹窗并组装校验结果。
 * @param {Object} config     当前 bizType 的配置
 * @param {Object} popInstance 弹窗实例
 * @param {Object} ctx        组装上下文(extraData / extra 等)
 * @param {Object} dynamicPopOptions 命中时动态追加的弹窗参数
 * @returns {Promise<Object|null>} 校验成功返回 riskVerifyData；取消/失败返回 null
 */
function popRiskVerify(config, popInstance, ctx, dynamicPopOptions) {
  return new Promise((resolve) => {
    if (!popInstance || typeof popInstance.init !== 'function') {
      console.warn('[risk_helper] 风控弹窗未挂载，风控降级', {
        hasInstance: !!popInstance,
        initType: popInstance && typeof popInstance.init,
      })
      resolve(null)
      return
    }
    uni.hideLoading()
    popInstance.init({
      ...config.popOptions,
      ...dynamicPopOptions,
      success: async (res) => {
        if (!res || res.type !== 'success') {
          resolve(null)
          return
        }
        resolve(await config.buildData(res.data || {}, ctx))
      },
      fail: () => resolve(null),
    })
  })
}

/**
 * 统一风控执行入口。
 * @param {Object} opts
 * @param {string} opts.bizType   业务类型：'LOGIN' | 'PARK' | 'AI_TICKET'
 * @param {() => Object} [opts.getRiskPop] 返回弹窗组件实例；不传则取全局 GlobalMcRiskPop
 * @param {() => Object} [opts.getExtra]   返回业务附加上下文(AI小票需要 { orderNo, mallId })
 * @param {(tdHeader: Object, riskVerifyData: Object) => Promise<{d,m,e}>} opts.sendRequest 发请求函数
 * @returns {Promise<{d,m,e}>}
 */
async function executeRiskCheck(opts = {}) {
  const { bizType, getRiskPop, getExtra, sendRequest } = opts

  // 开关关闭
  if (!useRisk) {
    console.warn('[risk_helper] 风控开关关闭，直接发请求')
    return sendRequest ? sendRequest({}, {}) : undefined
  }

  const config = RISK_CONFIGS[bizType]
  const params = {}
  if (bizType === 'MEMBER') {
    const ip = await common.getIP()
    params.ip = ip
  }
  if (!config) {
    console.warn(`[risk_helper] 未知 bizType: ${bizType}`)
    return sendRequest ? sendRequest({}, params) : undefined
  }

  // 1. 同盾设备指纹 header(失败自动降级为空)
  const tdHeader = await getTdHeaderSafe()

  // 2. 首次请求(无风控校验结果)
  let res = await sendRequest(tdHeader, params)
  // 3. 命中风控：弹窗校验后携带结果重试(最多 MAX_RISK_RETRY 次，防止后端持续判风控导致死循环)
  // 直接拦截，跳转登录
  if (config.isBlock?.(res)) {
    const _this = pageHelper.getPageThis()
    if (_this?.pageUrl) {
      pageHelper.nextTick(() => {
        common.goAuthPage({ url: _this.pageUrl })
      })
    } else {
      pageHelper.nextTick(() => {
        common.goAuthPage()
      })
    }
    return res
  }
  let retryCount = 0
  while (config.isHit(res)) {
    if (retryCount >= MAX_RISK_RETRY) {
      console.warn(`[risk_helper] ${bizType} 风控校验超过最大重试次数(${MAX_RISK_RETRY})，返回最后一次结果`)
      return res
    }
    retryCount++

    // 命中副作用(如车场 352 toast)与动态弹窗参数
    const hitResult = typeof config.onHit === 'function' ? config.onHit(res) || {} : {}
    const dynamicPopOptions = hitResult.popOptions || {}

    // 弹窗回调组装数据用的上下文
    const ctx = {
      extraData: typeof config.getPopExtra === 'function' ? config.getPopExtra(res) : {},
      extra: typeof getExtra === 'function' ? getExtra() || {} : {},
    }

    const popInstance = resolveRiskPop(getRiskPop, config.useGlobalPop)
    const riskVerifyData = await popRiskVerify(config, popInstance, ctx, dynamicPopOptions)
    if (!riskVerifyData) {
      // 用户取消或校验失败，返回命中风控的原始结果
      return res
    }
    res = await sendRequest(tdHeader, riskVerifyData)
  }

  return res
}

export default { executeRiskCheck }
export { executeRiskCheck, getTdHeaderSafe }
