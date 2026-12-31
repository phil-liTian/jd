import instance from './instance'

/**
 * 优惠/领券列表
 * 底层 API: api/hui/Promotion/GetList?_type=3
 *
 * @param {Object} data 请求参数
 * @param {number} data.MallID - 商场ID
 * @param {number} [data.Type=2] - 类型：1=活动，2=优惠
 * @param {number} [data.pageIndex=1] - 页码
 * @param {number} [data.pageSize=10] - 每页数量
 * @param {number} [data.dataType=0] - 数据类型：0=当前，1=往期
 * @param {number} [data.orderField=6] - 排序字段
 * @param {number|null} [data.shopID] - 店铺ID
 * @param {number} [data.CategoryID=-1] - 分类ID
 * @param {number} [data.timeType=0] - 时间类型
 * @param {boolean|null} [data.isNeedSign] - 是否需要签到
 * @returns {Promise<PromotionResponse>} 响应结果
 *
 * @typedef {Object} PromotionResponse
 * @property {number} c - 状态码
 * @property {number} m - 消息码
 * @property {PromotionItem[]} d - 优惠列表
 *
 * @typedef {Object} PromotionItem
 * @property {number} ID - 优惠ID
 * @property {string} Title - 优惠标题
 * @property {string} Photo - 优惠图片
 * @property {string} PhotoSmall - 小图
 * @property {string} HeadImage - 头图
 * @property {string} StartTime - 开始时间
 * @property {string} EndTime - 结束时间
 * @property {number} Status - 状态：1=进行中，2=即将开始，3=已结束
 * @property {number} Version - 版本号
 * @property {number} PayBonus - 所需积分
 * @property {number} PayAmount - 所需金额
 * @property {number} CategoryID - 分类ID
 * @property {string} CategoryName - 分类名称
 *
 * @example
 * getPromotionList({ MallID: 123, Type: 2, pageIndex: 1, pageSize: 10 })
 */
export const getPromotionList = data =>
  instance('Promotion/GetList?_type=3', data, false, {
    mallIdKey: 'MallId',
    baseUrl: getApp().globalData.ApiRootUrl_Hui,
  })