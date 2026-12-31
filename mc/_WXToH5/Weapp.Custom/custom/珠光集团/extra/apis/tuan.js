import instance from './instance'

/**
 * 团购分类列表(含 Tuans 数据)
 * 底层 API: api/tuan/Tuan/List?_type=3
 *
 * @param {Object} data 请求参数
 * @param {number} data.Count - 每页数量
 * @param {number} [data.CategoryId] - 分类ID
 * @param {number} [data.PageIndex=0] - 页码（从0开始）
 * @param {boolean} [data.QueryCategory=true] - 是否查询分类
 * @param {boolean} [data.QueryListType=true] - 是否查询列表类型
 * @returns {Promise<TuanResponse>} 响应结果
 *
 * @typedef {Object} TuanResponse
 * @property {number} c - 状态码
 * @property {number} m - 消息码
 * @property {TuanData} d - 团购数据
 *
 * @typedef {Object} TuanData
 * @property {TuanItem[]} Tuans - 团购列表
 * @property {TuanCategory[]} Categories - 分类列表
 * @property {number} TuanListType - 列表类型
 * @property {number} ServerTime - 服务器时间戳
 * @property {boolean} ShowSoldout - 是否显示售罄
 * @property {number} TuanImageShowType - 图片展示类型
 *
 * @typedef {Object} TuanItem
 * @property {number} Id - 团购ID
 * @property {string} Name - 团购名称
 * @property {string} BigImage - 团购大图（主图）
 * @property {string} SmallImage - 团购小图
 * @property {number} Price - 团购价格
 * @property {number} OriginalPrice - 原价
 * @property {number} Stock - 库存
 * @property {number} TotalSaled - 已售数量
 * @property {boolean} CanRefund - 是否可退款
 * @property {number} BeginTime - 开始时间戳
 * @property {number} EndTime - 结束时间戳
 *
 * @typedef {Object} TuanCategory
 * @property {number} Id - 分类ID
 * @property {string} Name - 分类名称
 * @property {number} Sort - 排序
 *
 * @example
 * getTuanCategoryList({ Count: 10, PageIndex: 0, QueryCategory: true, QueryListType: false })
 */
export const getTuanCategoryList = data =>
  instance('Tuan/List?_type=3', data, false, {
    mallIdKey: 'MallId',
    baseUrl: getApp().globalData.ApiRootUrl_Tuan,
  })