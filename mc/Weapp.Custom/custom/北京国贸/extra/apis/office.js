import instance from './instance'
import { customV3BaseUrl, customV3Options } from './apiConfig'

/**
 * 员工身份认证（接口文档第 7 条）
 * 按填写的信息向第三方查询员工身份，角色为租客、租客-行政、租客-前台、国贸中心员工时
 * 认证通过并发放勋章，返回 true；其他角色返回 false。
 * 第三方查询失败（如「该用户不存在」）或入参为空时返回业务失败，d.msg 可直接展示。
 * 重复认证会更新认证信息，勋章只发一次。
 * 入参：mobile 手机号 / cardCode 身份卡卡号 / company 公司全称（mallId 由 instance 自动携带）
 * 出参 d.data：true 认证通过 / false 身份不符合认证条件
 */export const officeIdentityAuth = data =>
  instance(`${customV3BaseUrl}/GuoMao/OfficeIdentityAuth`, data, true, {
    ...customV3Options,
    noShowLoading: true,
  })

/**
 * 员工身份认证信息查询（接口文档第 8 条）
 * 查询当前登录用户的认证记录，未认证时只有 authenticated=false，其余字段为空。
 * 入参：无（mallId 由 instance 自动携带）
 * 出参 d.data：authenticated 是否已认证 / cardCode 身份卡卡号 / company 公司全称 /
 * mobile 手机号 / role 角色（2 租客、3 租客-行政、4 租客-前台、5 国贸中心员工）/
 * authTime 认证时间 yyyy-MM-dd HH:mm:ss
 */
export const officeIdentityInfo = data =>
  instance(`${customV3BaseUrl}/GuoMao/OfficeIdentityInfo`, data, true, {
    ...customV3Options,
    noShowLoading: true,
  })
