import instance from './instance'
import { customV3BaseUrl, customV3Options } from './apiConfig'

/**
 * 获取券
 * @param {object} data 
 * @returns {Promise<{bizCode: number, msg: string}>}
 */
export const getTicket = data =>
  instance(`${customV3BaseUrl}/TH/NationalCoupon/GetTicket`, data, true, customV3Options)

/**
 * 获取活动列表
 * @param {object} data
 * @param {number} data.pageIndex 页索引，从1开始
 * @param {number} data.pageSize 每页数量，最小为1
 * @param {number} data.prePageIndex 上一次的页索引，可以与当前页索引相同
 * @param {number} [data.CategoryId] 分类id
 * @param {number} [data.MallID] 商场ID
 * @param {number} [data.lastId] 上一次所在页的最后一条数据id
 * @returns {Promise<{
 *   bizCode: number,
 *   msg: string,
 *   data: Array<{
 *     CardTypeIds: number[], // 卡等级ID集合
 *     IsCardLevelLimited: boolean, // 限定卡级
 *     IsMembersExclusive: boolean, // 会员专享
 *     Name: string, // 券名称
 *     Thumbnail: string, // 缩略图
 *     UsableCount: number // 可用库存
 *   }>
 * }>}
 */
export const getActivityList = data =>
  instance(`${customV3BaseUrl}/TH/NationalCoupon/GetActivityList`, data, true, customV3Options)

/**
 * 获取活动详情
 * @param {object} data
 * @param {number} data.ActivityId 活动id
 * @param {number} [data.CategoryId] 分类id
 * @param {number} [data.MallID] 商场ID
 * @returns {Promise<{
 *   bizCode: number,
 *   msg: string,
 *   data: {
 *     Bonus: number, // 积分
 *     CardTypeIds: number[], // 卡等级ID集合
 *     CardTypeLimit: object[], // 卡等级限制
 *     Info: string, // 说明
 *     IsCardLevelLimited: boolean, // 限定卡级
 *     IsMembersExclusive: boolean, // 会员专享
 *     Name: string, // 券名称
 *     PaymentMethod: number, // 支付方式
 *     Thumbnail: string, // 缩略图
 *     UsableCount: number // 可用库存
 *   }
 * }>}
 */
export const getActivity = data =>
  instance(`${customV3BaseUrl}/TH/NationalCoupon/GetActivity`, data, false, customV3Options)

/**
 * 获取活动分类轮播图
 * @param {object} data
 * @param {number} data.pageIndex 页索引，从1开始
 * @param {number} data.pageSize 每页数量，最小为1
 * @param {number} data.prePageIndex 上一次的页索引，可以与当前页索引相同
 * @param {number} [data.CategoryId] 分类id
 * @param {number} [data.MallID] 商场ID
 * @param {number} [data.lastId] 上一次所在页的最后一条数据id
 * @returns {Promise<{
 *   bizCode: number,
 *   msg: string,
 *   data: Array<{
 *     Image: string, // 图片
 *     LinkUrl: string // 链接
 *   }>
 * }>}
 */
export const getBanner = data =>
  instance(`${customV3BaseUrl}/TH/NationalCoupon/GetBanner`, data, true, customV3Options)

/**
 * 领取券
 * @param {object} data
 * @param {number} data.ActivityId 活动id
 * @param {number} [data.CategoryId] 分类id
 * @param {number} [data.MallID] 商场ID
 * @returns {Promise<{
 *   bizCode: number,
 *   msg: string,
 *   data: object
 * }>}
 */
export const receiveCoupon = data =>
  instance(`${customV3BaseUrl}/TH/NationalCoupon/receiveCoupon`, data, true, customV3Options)


export const getCategory = data =>
  instance(`${customV3BaseUrl}/TH/NationalCoupon/GetCategory`, data, true, customV3Options)
