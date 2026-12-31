import instance from './instance'
import { customV3BaseUrl, customV3Options } from './apiConfig'

/**
 * 查询联名状态
 * 出参：needAuthorizeBind（boolean）——香格里拉授权失效、或授权有效但科传未绑定当前会员时为 true，
 * 用于页面入口判断是否需要拉取香格里拉授权码
 */
export const gmUserStatus = data =>
  instance(`${customV3BaseUrl}/GuoMao/UserStatus`, data, true, {
    ...customV3Options,
    noShowLoading: true,
  })

/**
 * 联名绑定
 * 传 code：授权码换 Token → 科传绑定 → 香格里拉绑定（科传已绑定当前会员时跳过），两步均成功 d.data=true；
 * 失败时 d.msg 以「科传绑定失败：」或「香格里拉绑定失败：」开头
 * 不传 code：使用现有授权直接绑定，授权失效时业务失败 d.msg=「请重新授权」
 */
export const gmAuthorizeBind = data =>
  instance(`${customV3BaseUrl}/GuoMao/AuthorizeBind`, data, true, {
    ...customV3Options,
    noShowLoading: true,
  })

/**
 * 查询已授权的香格里拉会员信息
 * 出参：gcid（会员号 GCID）/ level（香格里拉会员等级，可为 null）/ gcNo（积分接口会员号）/ points（会员积分余额）
 * 授权失效时业务失败，d.msg=「请重新授权」
 */
export const gmMemberInfo = data =>
  instance(`${customV3BaseUrl}/GuoMao/MemberInfo`, data, true, {
    ...customV3Options,
    noShowLoading: true,
  })

/**
 * 积分兑换规则及年度额度
 * originPoints / destPoints 兑换比例；minPointsPre 单次起兑；destType 目标积分类型；
 * exchangeRules 规则文案（可直接展示）；effectiveTime 生效时间；
 * annualMaxPoints / annualUsedPoints / annualRemainingPoints 年度额度；
 * transferable 可兑换积分（剩余积分，即当前可转出的国贸积分，number 或 null，未绑定时为空）
 */
export const gmExchangeRule = data =>
  instance(`${customV3BaseUrl}/GuoMao/ExchangeRule`, data, true, {
    ...customV3Options,
    noShowLoading: true,
  })

/**
 * 积分兑换：扣减国贸积分并向香格里拉加积分
 * 入参 bonus 须为 originPoints 整数倍，且满足 minPointsPre / transferable / annualRemainingPoints 限制；
 * 兑换单号由后端生成；出参 exchangeNo / originPoints / destPoints；
 * 香格里拉加积分失败时国贸积分自动返还
 */
export const gmExchange = data =>
  instance(`${customV3BaseUrl}/GuoMao/Exchange`, data, true, {
    ...customV3Options,
    noShowLoading: true,
  })

/**
 * 联名解绑：先科传解绑，再香格里拉解绑（科传已解绑时仍会执行香格里拉解绑），成功 d.data=true
 */
export const gmUnBind = data =>
  instance(`${customV3BaseUrl}/GuoMao/UnBind`, data, true, {
    ...customV3Options,
    noShowLoading: true,
  })
