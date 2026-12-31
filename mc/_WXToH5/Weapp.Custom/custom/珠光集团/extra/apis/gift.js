import instance from './instance'

/**
 * 积分换礼商品列表
 * 底层 API: api/gift/giftmanager/GetGiftInfoList
 *
 * @param {Object} data 请求参数
 * @param {number} [data.pi=1] 页码 (pageIndex)
 * @param {number} [data.ps=10] 每页数量 (pageSize)
 * @param {number} [data.cid=0] 分类ID (GiftCategoryID)
 * @param {string} [data.bs=''] 搜索关键词 (keyword)
 * @returns {Promise<GiftResponse>} 响应结果
 *
 * @typedef {Object} GiftResponse
 * @property {number} c - 状态码，1表示成功
 * @property {number} m - 消息码
 * @property {GiftItem[]} d - 商品列表
 *
 * @typedef {Object} GiftItem
 * @property {number} id - 商品ID
 * @property {string} n - 商品名称
 * @property {string} p - 商品图片地址
 * @property {number} b - 积分值（Bonus）
 * @property {number} sc - 库存数量（StockCount）
 * @property {number} ec - 已兑换数量（ExchangedCount）
 * @property {number} rc - 剩余库存（RemainingCount）
 * @property {number} mcc - 商品分类数量
 * @property {boolean} iht - 是否热卖
 * @property {string} tn - 缩略图地址
 * @property {number} OrderRank - 排序权重
 * @property {number} GiftCategoryID - 礼品分类ID
 * @property {number} CurrencyType - 货币类型：1=积分
 * @property {number} CurrencyValue - 货币价值
 * @property {string} OnlineTime - 上线时间
 * @property {string} OfflineTime - 下线时间
 * @property {boolean} IsNeedCard - 是否需要会员卡
 * @property {number} MPPrice - 小程序价格
 * @property {boolean} IsMPGiftUseNow - 是否小程序立即使用
 * @property {boolean} IsAdvancedRestriction - 是否有高级限制
 * @property {number} AdvancedRestriction - 高级限制类型
 * @property {MallCardType[]} MallCardTypeList - 可用会员卡类型列表
 * @property {number} PayType - 支付类型：0=积分
 * @property {number} PayMoney - 支付金额
 * @property {boolean} IsNotShowSellStock - 是否隐藏销量
 * @property {string} ExchangeStartTime - 兑换开始时间
 * @property {string} ExchangeEndTime - 兑换结束时间
 * @property {boolean} IsOpenDiscount - 是否开启折扣
 * @property {number} DiscountBonus - 折扣积分
 * @property {number} DiscountPayMoney - 折扣金额
 * @property {boolean} IsVipPrice - 是否有会员价
 * @property {string} CurrentTime - 当前服务器时间
 * @property {boolean} IsAboutBegin - 是否即将开始
 * @property {string} Remark - 备注
 * @property {number} Status - 状态：1=上架
 * @property {number} LimitStockType - 限购类型
 * @property {number} LimitStockCount - 限购数量
 * @property {boolean} IsShowCountdown - 是否显示倒计时
 * @property {string[]} Labels - 标签列表
 * @property {number} ExchangedCountByDay - 每日兑换数量
 *
 * @typedef {Object} MallCardType
 * @property {number} ID - 会员卡类型ID
 * @property {string} Name - 会员卡名称
 * @property {boolean} IsVipCard - 是否为VIP卡
 *
 * @example
 * getGiftInfoList({ pi: 1, ps: 10, cid: 0, bs: '' })
 *   .then(res => console.log(res.d))
 */
export const getGiftInfoList = data =>
  instance('api/gift/giftmanager/GetGiftInfoList', data, false, { mallIdKey: 'mid' })