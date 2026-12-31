import instance from './instance'
import { customV3BaseUrl, customV3Options } from './apiConfig'

// 定义API URI常量
const uris = {
  reserve: `${customV3BaseUrl}/ZhongHuan/ReserveParkingSpace/Reserve`,
  getConfig: `${customV3BaseUrl}/ZhongHuan/ReserveParkingSpace/getConfig`,
  getOrderList: `${customV3BaseUrl}/ZhongHuan/ReserveParkingSpace/getOrderList`,
  sendSmsCode: `${customV3BaseUrl}/ZhongHuan/ReserveParkingSpace/SendSmSCode`,
  cancelReserve: `${customV3BaseUrl}/ZhongHuan/ReserveParkingSpace/CancelReserve`,
}

/**
 * 预约车位
 * @typedef {Object} ReserveRequest
 * @property {string} Code - 验证码
 * @property {string} EnterTime - 入场时间
 * @property {string} Mobile - 手机号
 * @property {string} PlateNo - 车牌号
 * 
 * @param {ReserveRequest} data - 请求参数
 * @returns {Promise<{bizCode: number, data: string, msg: string}>} Promise
 */
export const reserve = function (data) {
  return instance(uris.reserve, data, false, customV3Options)
}

/**
 * 获取配置
 * @typedef {Object} BannerInfoDto
 * @property {string} Picture - 图片
 * @property {string} Title - 标题
 * @property {string} Url - 跳转链接
 * 
 * @typedef {Object} ReserveParkingSpaceConfigDto
 * @property {BannerInfoDto[]} BannerInfo - 轮播图
 * @property {number[]} CardTypeIds - 限制卡等级
 * @property {string} CustomerServicePhone - 客服电话（多个,隔开）
 * @property {string} ServiceContent - 服务内容
 * @property {string} UseAgreement - 使用条款
 * 
 * @param {Object} data - 请求参数
 * @returns {Promise<{bizCode: number, data: ReserveParkingSpaceConfigDto, msg: string}>} Promise
 */
export const getConfig = function (data) {
  return instance(uris.getConfig, data, false, customV3Options)
}

/**
 * 获取预约订单列表
 * @typedef {Object} GetOrderListRequest
 * @property {number} LastId - 上一页最后一条数据ID,第一页传0
 * @property {number} PageSize - 每页大小
 * 
 * @typedef {Object} ReserveOrderDto
 * @property {string} CardNo - 卡号
 * @property {number} CardTypeId - 卡类型ID
 * @property {number} CardTypeTitle - 卡类型标题
 * @property {string} EnterTime - 入场时间
 * @property {string} Mobile - 手机号
 * @property {string} ParkName - 停车场名称
 * @property {string} PlateNo - 车牌号
 * @property {number} Status - 状态 状态(0：待入场,1：已入场,2：未入场,3:已取消)
 * @property {number} UserId - 用户ID
 * 
 * @param {GetOrderListRequest} data - 请求参数
 * @returns {Promise<{bizCode: number, data: ReserveOrderDto[], msg: string}>} Promise
 */
export const getOrderList = function (data) {
  return instance(uris.getOrderList, data, false, customV3Options)
}

/**
 * 发送验证码
 * @typedef {Object} SendSmsCodeRequest
 * @property {string} Mobile - 手机号
 *
 * @param {SendSmsCodeRequest} data - 请求参数
 * @returns {Promise<{d: any, e: string, m: number}>} Promise
 */
export const sendSmsCode = function (data) {
  return instance(uris.sendSmsCode, data, false, customV3Options)
}

/**
 * 取消预约
 * @typedef {Object} CancelReserveRequest
 * @property {number} MallID - 商场ID
 * @property {number} OrderId - 订单ID
 *
 * @param {CancelReserveRequest} data - 请求参数
 * @returns {Promise<{bizCode: number, data: any, msg: string}>} Promise
 */
export const cancelReserve = function (data) {
  return instance(uris.cancelReserve, data, false, customV3Options)
}