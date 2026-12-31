import request from '@/utils/request'

/**
 * POST /api/shopping/Order/OrderSearch
 * 获取订单列表
 */
export function OrderOrdersForShopAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/Order/OrderSearch',
    method: 'post',
    data,
  })
}

/**
 * POST /api/shopping/Order/OrdersForPCL
 * 获取PCL订单列表
 */
export function OrderOrdersForPCLAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/Order/OrdersForPCL',
    method: 'post',
    data,
  })
}

/**
 * POST /api/shopping/Order/GetShops
 * 获取商户列表
 */
export function OrderGetShopsAPI(data: { MallId: number }): Promise<unknown> {
  return request({
    url: '/api/shopping/MallShop/GetShops',
    method: 'get',
    params: data,
  })
}

/**
 * POST /api/shopping/Order/GetMalls
 * 获取商场列表
 */
export function OrderGetMallsAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/Order/GetOpenedMalls',
    method: 'post',
    data,
  })
}

/**
 * POST /api/shopping/Order/GetProductChannels
 * 获取商品渠道
 */
export function OrderGetProductChannelsAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/ProductChannel/GetChannels',
    method: 'post',
    data,
  })
}

/**
 * POST /api/shopping/Order/GetPayTypes
 * 获取支付方式列表
 */
export function OrderGetPayTypesAPI(data: { MallID: number }): Promise<unknown> {
  return request({
    url: '/api/shopping/Order/GetPayTypes',
    method: 'post',
    data,
  })
}

/**
 * POST /api/shopping/Order/Send
 * 订单发货
 */
export function OrderSendAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/Order/OrderSend',
    method: 'post',
    data,
  })
}

/**
 * POST /api/shopping/Order/JDSend
 * 京东速配发货
 */
export function OrderJDSendAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/Order/JDSend',
    method: 'post',
    data,
  })
}

/**
 * POST /api/shopping/Order/JDTransform
 * 京东速配转成普通物流订单
 */
export function OrderJDTransformAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/Order/JDTransform',
    method: 'post',
    data,
  })
}

/**
 * GET /api/shopping/Express/GetCompanys
 * 获取物流公司列表
 */
export function OrderGetExpressCompanysAPI(): Promise<unknown> {
  return request({
    url: '/api/shopping/Express/GetCompanys',
    method: 'get',
  })
}

/**
 * POST /api/shopping/Order/GetOrderOnlieDelivery
 * 获取线上发货信息（含快递公司及服务类型）
 */
export function OrderGetOrderOnlieDeliveryAPI(data: { MallID: number; ShopID: number; OrderID: number }): Promise<unknown> {
  return request({
    url: '/api/shopping/Order/GetOrderOnlieDelivery',
    method: 'post',
    data,
  })
}

/**
 * POST /api/shopping/ShopAddress/Search
 * 获取商户地址列表
 */
export function OrderGetShopAddressAPI(data: { MallID: number; ShopID: number; PageSize?: number }): Promise<unknown> {
  return request({
    url: '/api/shopping/ShopAddress/Search',
    method: 'post',
    data,
  })
}

/**
 * POST /api/shopping/Order/ShopDelivery
 * 商户发货
 */
export function OrderShopDeliveryAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/Order/ShopDelivery',
    method: 'post',
    data,
  })
}

/**
 * POST /api/shopping/Order/Accept
 * 受理订单
 */
export function OrderAcceptAPI(data: { orderId: number; mallID: number }): Promise<unknown> {
  return request({
    url: '/api/shopping/Order/OrderAccept',
    method: 'post',
    data,
  })
}

/**
 * POST /api/shopping/Order/AcceptPCL
 * PCL受理订单
 */
export function OrderAcceptPCLAPI(data: { orderId: number; mallID: number }): Promise<unknown> {
  return request({
    url: '/api/shopping/Order/OrderAcceptForPCL',
    method: 'post',
    data,
  })
}

/**
 * POST /api/shopping/Order/AddOrUpdateOrderNote
 * 保存订单备注
 */
export function OrderAddOrUpdateOrderNoteAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/Order/AddOrUpdateOrderNote',
    method: 'post',
    data,
  })
}

/**
 * POST /api/shopping/Order/GetCouponDetailList
 * 获取券明细列表
 */
export function OrderGetCouponDetailListAPI(data: { orderID: number; mallId: number }): Promise<unknown> {
  return request({
    url: '/api/shopping/Order/GetCouponDetailList',
    method: 'get',
    params:data,
  })
}

/**
 * POST /api/shopping/Order/VerifyCoupon
 * 验证提货券
 */
export function OrderVerifyCouponAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/Order/VerifyCoupon',
    method: 'post',
    data,
  })
}

/**
 * POST /api/shopping/Order/Retry3TPPay
 * 重试第三方支付
 */
export function OrderRetry3TPPayAPI(data: { orderId: number }): Promise<unknown> {
  return request({
    url: '/api/shopping/Order/Retry3TPPay',
    method: 'post',
    data,
  })
}

/**
 * POST /api/shopping/Order/RetrySendCoupon
 * 重试发券
 */
export function OrderRetrySendCouponAPI(data: { orderId: number }): Promise<unknown> {
  return request({
    url: '/api/shopping/Order/RetrySendCoupon',
    method: 'post',
    data,
  })
}

/**
 * POST /api/shopping/Order/Export
 * 导出订单
 */
export function OrderExportAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/Order/OrderExport',
    method: 'post',
    data,
  })
}

/**
 * POST /api/shopping/Order/PCLExport
 * PCL导出订单
 */
export function OrderPCLExportAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/Order/PCLExport',
    method: 'post',
    data,
  })
}

/**
 * POST /api/shopping/Order/AccountStatementExport
 * 导出Excel对账单
 */
export function OrderExportAccountAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/Order/AccountStatementExport',
    method: 'post',
    data,
  })
}

/**
 * POST /api/shopping/Order/PCLAccountStatementExport
 * PCL导出Excel对账单
 */
export function OrderPCLAccountStatementExportAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/Order/PCLAccountStatementExport',
    method: 'post',
    data,
  })
}

/**
 * POST /api/shopping/Order/AcceptBatch
 * 批量受理订单
 */
export function OrderAcceptBatchAPI(data: { orderIds: number[]; mallID: number; shopID?: number; groupId?: number }): Promise<unknown> {
  return request({
    url: '/api/shopping/Order/AcceptBatch',
    method: 'post',
    data,
  })
}

/**
 * POST /api/shopping/Order/AcceptAll
 * 一键受理订单
 */
export function OrderAcceptAllAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/Order/AcceptAll',
    method: 'post',
    data,
  })
}

/**
 * POST /api/shopping/Order/cancelJDSendOrder
 * 取消京东速配订单
 */
export function OrderCancelJDSendOrderAPI(data: { orderId: number }): Promise<unknown> {
  return request({
    url: '/api/shopping/Order/cancelJDSendOrder',
    method: 'post',
    data,
  })
}

/**
 * POST /api/shopping/Order/InboundOrder
 * 京东速配确认收货
 */
export function OrderInboundOrderAPI(data: { orderId: number }): Promise<unknown> {
  return request({
    url: '/api/shopping/Order/InboundOrder',
    method: 'post',
    data,
  })
}

/**
 * POST /api/shopping/Order/InformUserToReturn
 * 通知用户退款
 */
export function OrderInformUserToReturnAPI(data: { orderId: number; msg: string }): Promise<unknown> {
  return request({
    url: '/api/shopping/Order/InformUserToReturn',
    method: 'post',
    data,
  })
}

/**
 * POST /api/shopping/Order/refundByHand
 * 手动退款
 */
export function OrderRefundByHandAPI(data: { orderId: number; refundReason: string }): Promise<unknown> {
  return request({
    url: '/api/shopping/Order/refundByHand',
    method: 'post',
    data,
  })
}

/**
 * POST /api/shopping/Order/refundByForce
 * 强制退款
 */
export function OrderRefundByForceAPI(data: { orderId: number; mallID: number }): Promise<unknown> {
  return request({
    url: '/api/shopping/Order/refundByForce',
    method: 'post',
    data,
  })
}

/**
 * POST /api/shopping/order/ForceRefundShanGao
 * 山高强制退款
 */
export function OrderForceRefundShanGaoAPI(data: {
  MallId: number
  OrderNo: string
  Reason: string
  OrderDetailId: number
  Qty: number
}): Promise<unknown> {
  return request({
    url: '/api/shopping/order/ForceRefundShanGao',
    method: 'post',
    data,
  })
}

/**
 * POST /api/shopping/Order/GetOrderDelivery
 * 获取订单发货信息
 */
export function OrderGetOrderDeliveryAPI(data: { mallId: number; shopId: number; orderId: number }): Promise<unknown> {
  return request({
    url: '/api/shopping/Order/GetOrderDelivery',
    method: 'post',
    data,
  })
}

/**
 * POST /api/shopping/Order/GetOrderDetail
 * 获取订单详情
 */
export function OrderGetOrderDetailAPI(data: { orderId: number; mallId: number }): Promise<unknown> {
  return request({
    url: '/api/shopping/Order/GetOrderDetail',
    method: 'post',
    data,
  })
}

/**
 * POST /api/shopping/Order/GetOrderExpress
 * 获取订单物流信息
 */
export function OrderGetOrderExpressAPI(data: { mallID: number; orderID: number; returnOrderID: number; expressID?: number }): Promise<unknown> {
  return request({
    url: '/api/shopping/Order/GetOrderExpress',
    method: 'get',
    params: data,
  })
}

export function OrderUpdateExpressAPI(data: { OrderID: number; MallID: number; OldExpressID: number; NewOrderSend: { ExpressCompanyID: number; ExpressNo: string } }): Promise<unknown> {
  return request({
    url: '/api/shopping/Order/OrderUpdateExpress',
    method: 'post',
    data,
  })
}

/**
 * POST /api/shopping/Order/GetOrderComment
 * 获取订单评价
 */
export function OrderGetOrderCommentAPI(data: { orderId: number; mallId: number }): Promise<unknown> {
  return request({
    url: '/api/shopping/Order/GetOrderComment',
    method: 'post',
    data,
  })
}

/**
 * POST /api/shopping/Order/GetOrderHistory
 * 获取订单历史记录
 */
export function OrderGetOrderHistoryAPI(data: any): Promise<unknown> {
  return request({
    url: `/api/shopping/Order/GetHistory`,
    method: 'get',
    params:data,
  })
}

/**
 * get /api/shopping/Order/GetHistoryForGroup
 * 获取订单历史记录 集团
 */
export function OrderGetGroupHistoryAPI(data: any): Promise<unknown> {
  return request({
    url: `/api/shopping/Order/GetHistoryForGroup`,
    method: 'get',
    params:data,
  })
}

/**
 * get /api/shopping/Order/GetHistoryForPCL
 * 获取订单历史记录
 */
export function OrderGetPCLHistoryAPI(data: any): Promise<unknown> {
  return request({
    url: `/api/shopping/Order/GetHistoryForPCL`,
    method: 'get',
    params:data,
  })
}

/**
 * POST /api/shopping/Order/GetHistoryDetail
 * 获取订单历史详情
 */
export function OrderGetHistoryDetailAPI(data: { historyId: number; mallId: number }): Promise<unknown> {
  return request({
    url: '/api/shopping/Order/GetHistoryDetail',
    method: 'get',
    params:data,
  })
}

/**
 * POST /api/shopping/DeliveryCoupon/Search
 * 获取提货券列表
 */
export function OrderGetDeliveryCouponListAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/DeliveryCoupon/Search',
    method: 'post',
    data,
  })
}

/**
 * POST /api/shopping/DeliveryCoupon/Detail
 * 获取提货券详情(根据验证码)
 */
export function OrderGetDeliveryCouponDetailByVCodeAPI(data: { mallID: number; shopID: number; sVCode: string }): Promise<unknown> {
  return request({
    url: '/api/shopping/DeliveryCoupon/DeliveryDetail',
    method: 'post',
    data,
  })
}

/**
 * POST /api/shopping/Order/GetDeliveryCouponDetail
 * 获取提货券详情
 */
export function OrderGetDeliveryCouponDetailAPI(data: { orderId: number }): Promise<unknown> {
  return request({
    url: '/api/shopping/Order/GetDeliveryCouponDetail',
    method: 'post',
    data,
  })
}

/**
 * POST /api/shopping/Order/VerifyDeliveryCoupon
 * 验证提货券
 */
export function OrderVerifyDeliveryCouponAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/DeliveryCoupon/Verify',
    method: 'post',
    data,
  })
}

/**
 * POST /api/shopping/DeliveryCoupon/GetDeliveryLog
 * 获取提货券日志
 */
export function OrderGetDeliveryLogAPI(data: { orderId: number; orderDetailId: number ,mallID:number}): Promise<unknown> {
  return request({
    url: '/api/shopping/DeliveryCoupon/GetDeliveryLog',
    method: 'get',
    params:data,
  })
}

/**
 * POST /api/shopping/Order/DeliveryCouponExport
 * 导出提货券
 */
export function OrderDeliveryCouponExportAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/DeliveryCoupon/Export',
    method: 'post',
    data,
  })
}

/**
 * POST /api/shopping/Order/JDSendToOrdinary
 * 京东速配转普通物流
 */
export function OrderJDSendToOrdinaryAPI(data: { orderId: number; expressCompanyId: number; expressNumber: string }): Promise<unknown> {
  return request({
    url: '/api/shopping/Order/JDSendToOrdinary',
    method: 'post',
    data,
  })
}

/**
 * POST /api/shopping/Order/onlieDeliveryCancel
 * 取消线上发货
 */
export function OrderOnlineDeliveryCancelAPI(data: { mallId: number; shopId: number; orderId: number }): Promise<unknown> {
  return request({
    url: '/api/shopping/Order/onlieDeliveryCancel',
    method: 'post',
    data,
  })
}

/**
 * POST /api/shopping/Order/DeliveryOnline
 * 线上发货
 */
export function OrderDeliveryOnlineAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/Order/DeliveryOnline',
    method: 'post',
    data,
  })
}

/**
 * POST /api/shopping/ReturnOrder/JDOrderRefundByHand
 * 手动退款
 */
export function OrderJDOrderRefundByHandAPI(data: { orderId: number; refundReason: string }): Promise<unknown> {
  return request({
    url: '/api/shopping/ReturnOrder/JDOrderRefundByHand',
    method: 'post',
    data,
  })
}

/**
 * POST /api/shopping/ReturnOrder/RefundForceForTiktok
 * 抖音订单强制退款
 */
export function OrderRefundForceForTiktokAPI(data: { OrderID: number; MallID: number }): Promise<unknown> {
  return request({
    url: '/api/shopping/ReturnOrder/RefundForceForTiktok',
    method: 'post',
    data,
  })
}

/**
 * POST /api/shopping/ShopAddress/GetShopAddressList
 * 获取商户地址列表
 */
export function GetShopAddressListAPI(data: { shopId: number; mallId?: number }): Promise<unknown> {
  return request({
    url: '/api/shopping/ShopAddress/GetShopAddressList',
    method: 'post',
    data,
  })
}

/**
 * GET /api/shopping/MallAgreement/GetInfo
 * 获取商场协议信息
 */
export function MallAgreementGetInfoAPI(data: { mallID: number }): Promise<unknown> {
  return request({
    url: '/api/shopping/MallAgreement/GetInfo',
    method: 'get',
    params: data,
  })
}

/**
 * POST /api/shopping/MallAgreement/SetRecord
 * 同意商场协议
 */
export function MallAgreementSetRecordAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/MallAgreement/SetRecord',
    method: 'post',
    data,
  })
}