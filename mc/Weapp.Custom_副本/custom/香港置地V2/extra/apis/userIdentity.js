/**
 * 用户身份服务 —— 快捷功能、近期热门、用户信息三个组件的共同依赖
 *
 * 三个维度：/Users/liuyong84/Downloads/%E8%A5%BF%E5%B2%B8%E4%B8%AD%E7%8E%AF%E5%89%8D%E5%90%8E%E7%AB%AF%E8%81%94%E8%B0%83%E6%8E%A5%E5%8F%A3%E6%80%BB%E6%96%87%E6%A1%A3.md
 *   商业身份：已登录即成立（同步可得）
 *   办公身份：C-16 zhongHuan/officeIdentity/getCurrent
 *   公寓身份：C-21 zhongHuan/apartmentResident/getIdentity
 *
 * 对外提供聚合身份 getUserIdentity，以及公寓业务直读的 getApartmentIdentity。
 * 聚合接口换了只改 fetchOffice / getApartmentIdentity，消费方不动。
 */

import { getCurrentOfficeIdentity, getCurrentApartmentIdentity } from './officeIdentity'

const common = require('../../utils/common.js')

/* C-16 办公身份；失败 / 未认证一律按无办公身份。透传企业名/办公楼名/楼层供会员码弹窗展示 */
function fetchOffice () {
  return getCurrentOfficeIdentity()
    .then(data => {
      return {
        hasOffice: !!data.authenticated,
        company: data.authenticated ? (data.company || '') : '',
        officeBuildingName: data.authenticated ? (data.officeBuildingName || '') : '',
        floor: data.authenticated ? (data.floor || '') : '',
      }
    })
    .catch(() => {
      return { hasOffice: false, company: '', officeBuildingName: '', floor: '' }
    })
}

/* C-21 公寓身份；失败 / 未认证一律按无公寓身份 */
export function getApartmentIdentity () {
  return getCurrentApartmentIdentity()
    .then(data => {
      return {
        hasApartment: !!data.verified,
        // 多条入住关系全部保留；residentId / apartmentId 是 18 位字符串，禁止转 Number
        relations: data.verified ? (data.relations || []) : [],
      }
    })
    .catch(() => {
      return { hasApartment: false, relations: [] }
    })
}

/* 办公/公寓维度请求缓存（仅缓存接口请求，登录态始终实时读取，不缓存）
 * 缓存默认 5s 过期：切号等登录态变化若没走到 clearUserIdentity，
 * 最多 5s 后也会自动重拉，不会长期读到上一个用户的身份。 */
const DIMENSIONS_CACHE_TTL = 5000
let dimensionsPromise = null
let dimensionsCachedAt = 0 // 0 = 请求进行中（共享去重），>0 = 缓存写入时间戳

/* 作废维度缓存 */
function invalidateDimensions () {
  dimensionsPromise = null
  dimensionsCachedAt = 0
}

/* 身份组合键 —— 快捷功能入口表与近期热门 TAB 都按它取值
 * 规则：商业身份人人恒成立（不绑登录态），办公/公寓是登录后的叠加项。
 * 因此未登录也走 business，只有办公/公寓身份成立时才升级为 office/apartment/office_apartment。 */
function identityKey (isLogin, hasOffice, hasApartment) {
  if (hasOffice && hasApartment) return 'office_apartment'
  if (hasOffice) return 'office'
  if (hasApartment) return 'apartment'
  return 'business'
}

/* 归一 + 派生，保证调用方拿到的结构恒定 */
function normalize (raw) {
  const r = raw || {}
  const isLogin = !!r.isLogin
  // 未登录一律视为无办公/公寓身份，避免脏数据漏出办公专属入口
  const hasOffice = isLogin && !!r.hasOffice
  const hasApartment = isLogin && !!r.hasApartment
  return {
    isLogin,
    hasOffice,
    hasApartment,
    // 办公详情：企业名 + 办公楼名 + 楼层（会员码弹窗「认证企业」「适用范围」数据源）
    company: hasOffice ? (r.company || '') : '',
    officeBuildingName: hasOffice ? (r.officeBuildingName || '') : '',
    floor: hasOffice ? (r.floor || '') : '',
    relations: hasApartment ? (r.relations || []) : [],
    key: identityKey(isLogin, hasOffice, hasApartment),
  }
}

/* 统一出口：登录态每次同步实时读取 common.isLogin()，不缓存；
 * 办公/公寓身份的接口请求同一 tick 内多组件共享一次，缓存 5s 后过期自动重拉。 */
export function getUserIdentity () {
  const isLogin = common.isLogin()
  if (!isLogin) {
    // 未登录：不发起办公/公寓请求，也不缓存，保证下次实时感知登录态变化
    return Promise.resolve(normalize({ isLogin: false }))
  }
  // 已登录：复用办公/公寓维度请求缓存（未过期的 5s 窗口内）；过期则重拉
  const cacheExpired = dimensionsCachedAt > 0 && Date.now() - dimensionsCachedAt >= DIMENSIONS_CACHE_TTL
  if (!dimensionsPromise || cacheExpired) {
    dimensionsCachedAt = 0
    dimensionsPromise = Promise.all([fetchOffice(), getApartmentIdentity()])
      .then(arr => {
        dimensionsCachedAt = Date.now()
        return {
          hasOffice: arr[0].hasOffice,
          company: arr[0].company,
          officeBuildingName: arr[0].officeBuildingName,
          floor: arr[0].floor,
          hasApartment: arr[1].hasApartment,
          relations: arr[1].relations,
        }
      })
      .catch(() => {
        // fetchOffice / fetchApartment 已各自兜底，走到这里属于兜底的兜底
        invalidateDimensions() // 允许下次重试
        return { hasOffice: false, company: '', officeBuildingName: '', floor: '', hasApartment: false, relations: [] }
      })
  }
  return dimensionsPromise.then(dims =>
    normalize({ isLogin: true, ...dims })
  )
}

/* 登录态变化（登录 / 退出 / 切换用户 / 刚完成办公或公寓认证）后必须调用，否则拿到的是旧办公/公寓身份；
 * 即便漏调，缓存也只有 5s 寿命，切号脏数据不会长期残留 */
export function clearUserIdentity () {
  invalidateDimensions()
}

let clearedThisTick = false

/**
 * 回到首页时刷新身份
 *
 * 三个身份组件各自在 pageLifetimes.show 里调这个方法，但身份只该重拉一次 ——
 * 同一 tick 内只清缓存一次，后到的组件直接复用新的 promise。
 * 若各组件自行 clearUserIdentity，会变成清一次发一次、三个组件三次请求。
 */
export function refreshUserIdentity () {
  if (!clearedThisTick) {
    clearedThisTick = true
    invalidateDimensions()
    Promise.resolve().then(() => { clearedThisTick = false })
  }
  return getUserIdentity()
}
