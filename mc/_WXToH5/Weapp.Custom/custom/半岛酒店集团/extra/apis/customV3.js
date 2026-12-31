import { customV3Options, customV3BaseUrl } from './apiConfig'
import instance from './instance'

// Visa认证接口
/**
 * Visa认证
 * @param {Object} data - 请求参数
 * @returns {Promise}
 * @returns {Object} response
 * @returns {number} response.bizCode - 业务状态码
 * @returns {Object} response.data - 返回数据
 * @returns {string} response.msg - 返回消息
 */
export const visaValidate = data => instance(`${customV3BaseUrl}/BanDao/VisaValidate`, data, false, customV3Options)

// 消费相关接口
/**
 * 获取消费汇总信息
 * @param {Object} data - 请求参数
 * @returns {Promise}
 * @returns {Object} response
 * @returns {number} response.bizCode - 业务状态码
 * @returns {Object} response.data - 消费汇总数据
 * @returns {number} response.data.AllConsume - 总消费金额
 * @returns {number} response.data.HistoryConsume - 历史消费金额
 * @returns {number} response.data.TodayConsume - 今日消费金额
 * @returns {string} response.msg - 返回消息
 */
export const getConsume = data => instance(`${customV3BaseUrl}/BanDao/GetConsume`, data, false, customV3Options)

/**
 * 根据交易ID获取消费详情
 * @param {Object} data - 请求参数
 * @returns {Promise}
 * @returns {Object} response
 * @returns {number} response.bizCode - 业务状态码
 * @returns {Object} response.data - 消费详情数据
 * @returns {number} response.data.Amount - 消费金额
 * @returns {number} response.data.Bonus - 积分
 * @returns {string} response.data.CardNo - 会员卡号
 * @returns {Array} response.data.ConsumePayList - 支付列表
 * @returns {number} response.data.ConsumePayList[].Amount - 支付金额
 * @returns {string} response.data.ConsumePayList[].PayNo - 支付单号
 * @returns {number} response.data.ConsumePayList[].PayType - 支付方式
 * @returns {string} response.data.ConsumePayList[].TradeNO - 交易单号
 * @returns {string} response.data.ConsumePayList[].TradeSerialNo - 交易流水号
 * @returns {Array} response.data.ConsumePromotionList - 优惠列表
 * @returns {number} response.data.ConsumePromotionList[].Amount - 优惠金额
 * @returns {string} response.data.ConsumePromotionList[].Desc - 优惠说明
 * @returns {string} response.data.ConsumePromotionList[].No - 优惠码
 * @returns {number} response.data.ConsumePromotionList[].PromotionType - 优惠类型
 * @returns {string} response.data.ConsumePromotionList[].RuleNo - 优惠规则编码
 * @returns {string} response.data.ConsumePromotionList[].TradeNO - 交易单号
 * @returns {string} response.data.ConsumePromotionList[].TradeSerialNo - 交易流水号
 * @returns {Array} response.data.ConsumeSkuList - 商品列表
 * @returns {number} response.data.ConsumeSkuList[].DealWithAmount - 应付金额
 * @returns {number} response.data.ConsumeSkuList[].DiscountsAmount - 优惠金额
 * @returns {string} response.data.ConsumeSkuList[].Remark - 备注
 * @returns {string} response.data.ConsumeSkuList[].ShopName - 商品名称
 * @returns {number} response.data.ConsumeSkuList[].ShopNumber - 数量
 * @returns {number} response.data.ConsumeSkuList[].ShopTotalPrice - 总价（原价）
 * @returns {string} response.data.ConsumeSkuList[].ShopType - 商品类别
 * @returns {number} response.data.ConsumeSkuList[].ShopUnitCost - 商品单价
 * @returns {string} response.data.ConsumeSkuList[].SkuNumber - SKU编号
 * @returns {string} response.data.ReturnHistoryList[]
 * @returns {string} response.data.CreateTime - 记录创建时间
 * @returns {string} response.data.DeviceID - 设备ID
 * @returns {number} response.data.ID - 消费ID
 * @returns {number} response.data.MallID - 商场ID
 * @returns {string} response.data.Mobile - 用户手机
 * @returns {string} response.data.Other - 预留拓展字段
 * @returns {number} response.data.PromotionAmount - 优惠金额
 * @returns {string} response.data.ShopCode - 商户编号
 * @returns {number} response.data.ShopID - 商家ID
 * @returns {string} response.data.ShopName - 商家名称
 * @returns {number} response.data.TotalAmount - 订单总金额
 * @returns {string} response.data.TradeID - 内部交易单号
 * @returns {string} response.data.TradeNO - 交易单号
 * @returns {string} response.data.TradeSerialNo - 交易流水号
 * @returns {string} response.data.TradeTime - 交易时间
 * @returns {number} response.data.UserID - 用户ID
 * @returns {string} response.msg - 返回消息
 */
export const getConsumeByTradeId = data => instance(`${customV3BaseUrl}/BanDao/GetConsumeByTradeId`, data, false, customV3Options)

/**
 * 获取消费信息列表
 * @param {Object} data - 请求参数
 * @returns {Promise}
 * @returns {Object} response
 * @returns {number} response.bizCode - 业务状态码
 * @returns {Object} response.data - 消费列表数据
 * @returns {Array} response.data.ConsumeHistoryList - 消费历史记录列表
 * @returns {number} response.data.ConsumeHistoryList[].Amount - 消费金额
 * @returns {number} response.data.ConsumeHistoryList[].AuditStatus - 积分审核状态
 * @returns {number} response.data.ConsumeHistoryList[].Bonus - 积分
 * @returns {string} response.data.ConsumeHistoryList[].CardNo - 会员卡号
 * @returns {Array} response.data.ConsumeHistoryList[].ConsumePayList - 支付列表
 * @returns {Array} response.data.ConsumeHistoryList[].ConsumePromotionList - 优惠列表
 * @returns {Array} response.data.ConsumeHistoryList[].ConsumeSkuList - 商品列表
 * @returns {string} response.data.ConsumeHistoryList[].CreateTime - 记录创建时间
 * @returns {number} response.data.ConsumeHistoryList[].DataStatus - 数据状态
 * @returns {string} response.data.ConsumeHistoryList[].DeviceID - 设备ID
 * @returns {number} response.data.ConsumeHistoryList[].Id - 消费ID
 * @returns {number} response.data.ConsumeHistoryList[].MallID - 商场ID
 * @returns {string} response.data.ConsumeHistoryList[].Mobile - 用户手机
 * @returns {string} response.data.ConsumeHistoryList[].Other - 预留拓展字段
 * @returns {number} response.data.ConsumeHistoryList[].PromotionAmount - 优惠金额
 * @returns {string} response.data.ConsumeHistoryList[].ShopCode - 商户编号
 * @returns {number} response.data.ConsumeHistoryList[].ShopID - 商家ID
 * @returns {string} response.data.ConsumeHistoryList[].ShopName - 商家名称
 * @returns {number} response.data.ConsumeHistoryList[].TotalAmount - 订单总金额
 * @returns {string} response.data.ConsumeHistoryList[].TradeID - 内部交易单号
 * @returns {string} response.data.ConsumeHistoryList[].TradeNO - 交易单号
 * @returns {string} response.data.ConsumeHistoryList[].TradeSerialNo - 交易流水号
 * @returns {string} response.data.ConsumeHistoryList[].TradeTime - 交易时间
 * @returns {number} response.data.ConsumeHistoryList[].UserID - 用户ID
 * @returns {number} response.data.Count - 总条数
 * @returns {string} response.msg - 返回消息
 */
export const getConsumeList = data => instance(`${customV3BaseUrl}/BanDao/GetConsumeList`, data, false, customV3Options)

// 拍照申请记录相关接口
/**
 * 获取拍照申请记录列表V2
 * @param {Object} data - 请求参数
 * @param {number} data.dateType - 日期类型：1-去年，2-今年
 * @param {number} data.pageIndex - 页码
 * @param {number} data.pageSize - 页数
 * @returns {Promise}
 * @returns {Object} response
 * @returns {number} response.bizCode - 业务状态码
 * @returns {string} response.msg - 业务信息
 * @returns {Object} response.data - 业务结果
 * @returns {Array} response.data.d - 拍照申请记录列表
 * @returns {number} response.data.d[].ID - 记录ID
 * @returns {string} response.data.d[].ShopName - 商户名称
 * @returns {number} response.data.d[].Amount - 金额
 * @returns {number} response.data.d[].Bonus - 积分
 * @returns {string} response.data.d[].CreateTime - 创建时间
 * @returns {number} response.data.d[].Status - 状态
 * @returns {string} response.data.d[].ApprovedTime - 审批时间
 * @returns {boolean} response.data.d[].IsOnlyMark - 是否仅标记
 * @returns {string} response.data.d[].PosTicketPhoto - 拍照票据照片
 * @returns {Array} response.data.d[].PosTicketPhotoList - 拍照票据照片列表
 * @returns {Array} response.data.d[].ReturnHistoryList - 退货历史记录列表
 * @returns {string} response.data.d[].ReturnHistoryList[].ReturnTime - 退货时间
 * @returns {number} response.data.d[].ReturnHistoryList[].ReturnAmount - 退货金额
 * @returns {number} response.data.d[].ReturnHistoryList[].ComsumeBonus - 消费积分
 * @returns {number} response.data.d[].ReturnHistoryList[].RealBonus - 实际积分
 * @returns {number} response.data.d[].ReturnHistoryList[].BonusAmountDifference - 积分差额
 */
export const getPosTicketBonusV2 = data => instance(`${customV3BaseUrl}/BanDao/GetPosTicketBonusV2`, data, false, customV3Options)

/**
 * 获取拍照申请记录详情
 * @param {Object} data - 请求参数
 * @param {number} data.consumeId - 消费ID
 * @returns {Promise}
 * @returns {Object} response
 * @returns {number} response.bizCode - 业务状态码
 * @returns {string} response.msg - 业务信息
 * @returns {Object} response.data - 业务结果
 * @returns {Object} response.data.d - 拍照申请记录详情
 * @returns {number} response.data.d.ID - 记录ID
 * @returns {string} response.data.d.ShopName - 商户名称
 * @returns {number} response.data.d.Amount - 金额
 * @returns {number} response.data.d.Bonus - 积分
 * @returns {string} response.data.d.CreateTime - 创建时间
 * @returns {number} response.data.d.Status - 状态
 * @returns {string} response.data.d.ApprovedTime - 审批时间
 * @returns {boolean} response.data.d.IsOnlyMark - 是否仅标记
 * @returns {string} response.data.d.PosTicketPhoto - 拍照票据照片
 * @returns {Array} response.data.d.PosTicketPhotoList - 拍照票据照片列表
 * @returns {Array} response.data.d.ReturnHistoryList - 退货历史记录列表
 * @returns {string} response.data.d.ReturnHistoryList[].ReturnTime - 退货时间
 * @returns {number} response.data.d.ReturnHistoryList[].ReturnAmount - 退货金额
 * @returns {number} response.data.d.ReturnHistoryList[].ComsumeBonus - 消费积分
 * @returns {number} response.data.d.ReturnHistoryList[].RealBonus - 实际积分
 * @returns {number} response.data.d.ReturnHistoryList[].BonusAmountDifference - 积分差额
 */
export const getPosTicketBonusDetails = data => instance(`${customV3BaseUrl}/BanDao/GetPosTicketBonusDetails`, data, false, customV3Options)