import instance from './instance'

/**
 * 积分换礼商品列表
 * 底层 API: api/gift/giftmanager/GetGiftInfoList
 *
 * @param {Object} data 请求参数
 * @param {number} [data.pi=1] 页码 (pageIndex)
 * @param {number} [data.ps=10] 每页数量 (pageSize)
 * @param {number} [data.cid=0] 分类ID (GiftCategoryID)，0 表示全部分类（单分类场景，如 gift-waterfall 列表页）
 * @param {number[]} [data.cids] 分类ID数组 (List<long>)，首页多选配置时传全部叶子分类ID，
 *                              一次调用覆盖多分类（与 cid 互斥，优先使用 cids）
 * @param {string} [data.bs=''] 搜索关键词 (keyword)
 * @param {boolean} [data.ce=false] 仅返回当前用户可兑换的商品（依据用户积分过滤；
 *                                  需登录态；后端按 getMallCard.Bonus 过滤）
 * @returns {Promise<Object>} 响应结果，res.d 为商品数组
 *
 * 商品项关键字段：
 * - id  商品ID
 * - n   商品名称
 * - p   商品图片地址
 * - b   积分值（Bonus）
 * - sc  库存数量
 * - iht 是否热卖
 *
 * @example
 * // 拉全部
 * getGiftInfoList({ pi: 1, ps: 10, cid: 0, bs: '' }).then(res => res.d)
 * // 拉当前用户可兑换的
 * getGiftInfoList({ pi: 1, ps: 10, cid: 0, bs: '', ce: true }).then(res => res.d)
 * // 首页多选分类一次性拉取
 * getGiftInfoList({ pi: 1, ps: 10, cids: [130, 131], bs: '' }).then(res => res.d)
 */
export const getGiftInfoList = data => {
  return instance('api/gift/giftmanager/GetGiftInfoList', data, false, {
    mallIdKey: 'mid',
    noShowLoading: true,
    apiName: 'getGiftInfoList',
  })
}