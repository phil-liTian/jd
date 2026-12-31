import instance from './instance'

/**
 * 商圈活动列表
 * 底层 API: api/hui/Promotion/GetList?_type=3
 *
 * @param {Object} data 请求参数
 * @param {number} data.MallID - 商场ID
 * @param {number} [data.Type=1] - 类型：1=活动
 * @param {number|null} [data.shopID] - 店铺ID
 * @param {number} [data.CategoryID=-1] - 分类ID
 * @param {number} [data.pageIndex=1] - 页码
 * @param {number} [data.pageSize=10] - 每页数量
 * @param {number} [data.orderField=6] - 排序字段
 * @param {number} [data.timeType=0] - 时间类型
 * @param {boolean|null} [data.isNeedSign] - 是否需要签到
 * @param {number} [data.dataType=0] - 数据类型：0=当前，1=往期
 * @returns {Promise<ActivityResponse>} 响应结果
 *
 * @typedef {Object} ActivityResponse
 * @property {number} c - 状态码
 * @property {number} m - 消息码
 * @property {ActivityItem[]} d - 活动列表
 *
 * @typedef {Object} ActivityItem
 * @property {number} ID - 活动ID
 * @property {string} Title - 活动标题
 * @property {string} Photo - 活动图片
 * @property {string} PhotoSmall - 小图
 * @property {string} HeadImage - 头图
 * @property {string} MainPic - 主图
 * @property {string} StartTime - 开始时间
 * @property {string} EndTime - 结束时间
 * @property {number} Status - 状态：1=进行中，2=即将开始，3=已结束
 * @property {number} Version - 版本号（2=新版详情页）
 * @property {number} CategoryID - 分类ID
 * @property {string} CategoryName - 分类名称
 * @property {string} Summary - 摘要
 * @property {string} Content - 内容详情
 *
 * @example
 * getActivityList({ MallID: 123, Type: 1, pageIndex: 1, pageSize: 10 })
 */
export const getActivityList = data =>
  instance('Promotion/GetList?_type=3', data, false, {
    mallIdKey: 'MallId',
    baseUrl: getApp().globalData.ApiRootUrl_Hui
  })



  