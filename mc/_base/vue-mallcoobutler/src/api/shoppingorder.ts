import request from '@/utils/request_shopping'

//获取自行发货物流公司列表
export function getCompanyListBaseSelfApi(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/Express/GetCompanys',
    params: data,
    method: 'get',
  })
}
//获取线上发货物流公司列表
export function getCompanyListBaseOnlineApi(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/SeckillApi/GetSeckillSelectProduct',
    data,
  })
}
//获取微信sdk 配置
export function getweixinConfigApi(data: any): Promise<unknown> {
  return request({
    url: `${import.meta.env.VITE_mDomain}/api/home/MP/GetWxConfigForMGJ`,
    data,
    withCredentials: false,
  })
}
//根据单号获取物流公司
export function getcompanyByNoApi(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/Express/AutoNumger',
    params: data,
    method: 'get',
  })
}
//获取寄件人地址
export function getsendAddressApi(data: any): Promise<unknown> {
  return request({
    url: `/api/shopping/JDSendConfig/Get`,
    params: data,
    method: 'get',
  })
}
//获取寄件人地址
export function getsendShopLoacationApi(data: any): Promise<unknown> {
  return request({
    url: `${import.meta.env.VITE_m2Domain}/api/UserManager/GetCurrentShopLocation`,
    data,
    withCredentials: true,
  })
}
//修改寄件人地址
export function changeSendInfoApi(data: any): Promise<unknown> {
  return request({
    url: `/api/shopping/JDSendConfig/AddUpdate`,
    data,
  })
}
//获取地址管理数据
export function getRegionListApi(data: any): Promise<unknown> {
  return request({
    url: `${import.meta.env.VITE_mDomain}/api/home/RegionV2/GetList`,
    data,
    withCredentials: false,
  })
}
//根据订单id 获取订单详情数据 包括收件人地址
export function getShoppingOrderDetailApi(data: any): Promise<unknown> {
  return request({
    url: `/api/shopping/Order/Get`,
    params: data,
    method: 'get',
  })
}
//自行发货
export function shoppingOrderSendOfflineApi(data: any): Promise<unknown> {
  return request({
    url: `/api/shopping/Order/OrderSend`,
    data,
  })
}
//获取线上发货公司地址以及服务类型以及发货详细信息
export function getShoppingOnlineDeliveryApi(data: any): Promise<unknown> {
  return request({
    url: `/api/shopping/Order/GetOrderOnlieDelivery`,
    data,
  })
}
//获取线上发货已配置的地址信息
export function getShoppingOnlineSendAddressApi(data: any): Promise<unknown> {
  return request({
    url: `/api/shopping/ShopAddress/Search`,
    data,
  })
}
//保存更改线上发货已配置的地址信息
export function saveShoppingOnlineSendAddressApi(data: any): Promise<unknown> {
  return request({
    url: `/api/shopping/ShopAddress/Save`,
    data,
  })
}
//线上发货接口
export function shoppingOnlineSendOrderApi(data: any): Promise<unknown> {
  return request({
    url: `/api/shopping/Order/DeliveryOnline`,
    data,
  })
}
//订单受理
export function shoppingOrderAcceptApi(data: any): Promise<unknown> {
  return request({
    url: `/api/shopping/Order/OrderAccept`,
    data,
  })
}
//根据提货码获取订单id
export function getshoppingOrderIdByCodeApi(data: any): Promise<unknown> {
  return request({
    url: `/api/shopping/DeliveryCouponApi/VerifyQuery`,
    params: data,
    method: 'get',
  })
}
//详情页面查看标记
export function shoppingOrderdetailCheckMarkApi(data: any): Promise<unknown> {
  return request({
    url: `/api/shopping/ReturnOrder/GetRefundRemark`,
    params: data,
    method: 'get',
  })
}
// 上线发货的时候取消发货
export function shoppingOnlineCancelDeliveryApi(data: any): Promise<unknown> {
  return request({
    url: `/api/shopping/Order/OnlineDeliveryCancel?mallId=${useUserStore().mid}&shopId=${useUserStore().sid}&orderId=${data.orderId}`,
    data,
  })
}
// 上线发货的时候取消发货
export function shoppingBaseCodeGetOrderDetailsApi(data: any): Promise<unknown> {
  return request({
    url: `/api/shopping/DeliveryCouponApi/VerifyQuery`,
    params: data,
    method: 'get',
  })
}
//获取订单列表
export function getShoppingOrderListApi(data: any): Promise<unknown> {
  return request({
    url: `/api/shopping/Order/OrderSearch`,
    data,
  })
}
//获取订单数量
export function getShoppingOrderStatusCountApi(data: any): Promise<unknown> {
  return request({
    url: `/api/shopping/Order/OrderSearchCount`,
    data,
  })
}
//获取退单列表
export function getShoppingRefundOrderListApi(data: any): Promise<unknown> {
  return request({
    url: `/api/shopping/ReturnOrder/Search`,
    data,
  })
}
//获取退单数量
export function getShoppingRefundOrderStatusCountApi(data: any): Promise<unknown> {
  return request({
    url: `/api/shopping/ReturnOrder/SearchCount`,
    data,
  })
}
/**
 *  同意退款
 * @param data
 * @returns
 */
export function shoppingApplyRefundAgreeApi(data: any): Promise<unknown> {
  return request({
    url: `/api/shopping/ReturnOrder/Delivered/${data.ReturnOrderId}?mallID=${data.mallID}`,
    data,
  })
}
/**
 *  退款重试
 * @param data
 * @returns
 */
export function shoppingApplyRefundRetryApi(data: any): Promise<unknown> {
  return request({
    url: `/api/shopping/ReturnOrder/ReDelivered/${data.ReturnOrderId}?mallID=${data.mallID}`,
    data,
  })
}
/**
 *  售后列表标记
 * @param data
 * @returns
 */
export function shoppingAftersaleOrdersRemarkApi(data: any): Promise<unknown> {
  return request({
    url: `/api/shopping/ReturnOrder/RefundRemark`,
    data,
  })
}
/**
 *  获取提货数据
 * @param data
 * @returns
 */
export function getShoppingOrderPickupDetailApi(data: any): Promise<unknown> {
  return request({
    url: `/api/shopping/Order/GetOrderPrePickUpDetail`,
    data,
  })
}
/**
 *  获取提货数据
 * @param data
 * @returns
 */
export function getShoppingMallProductShopListApi(data: any): Promise<unknown> {
  return request({
    url: `/api/shopping/MallProduct/GetShops`,
    params: data,
    method: 'get',
  })
}
/**
 *  电商数据统计
 * @param data
 * @returns
 */
export function getShoppingStatisticsListApi(data: any): Promise<unknown> {
  return request({
    url: `/api/shopping/OrderStatistics/GetStatisticsForMc`,
    data,
  })
}

/**
 *  获取商户信息
 * @param data
 * @returns
 */
export function getshopInforApi(data: any): Promise<unknown> {
  return request({
    url: `${import.meta.env.VITE_mDomain}/api/home/shop/get`,
    data,
    withCredentials: false,
  })
}
/**
 *  获取获取物流信息
 * @param data
 * @returns
 */
export function shoppingGetLogisticDataApi(data: any): Promise<unknown> {
  return request({
    url: `/api/shopping/Order/GetOrderExpress`,
    params: data,
    method: 'get',
  })
}
/**
 *  变更物流信息
 * @param data
 * @returns
 */
export function shoppingOrderUpdateExpressApi(data: any): Promise<unknown> {
  return request({
    url: `/api/shopping/Order/OrderUpdateExpress`,
    data,
  })
}
/**
 *  根据核销码查询提货券
 * @param data
 * @returns
 */
export function shoppingDeliveryCouponVerifyQueryAPI(data: any): Promise<unknown> {
  return request({
    url: `/api/shopping/DeliveryCouponApi/VerifyQuery`,
    params: data,
    method: 'get',
  })
}
/**
 *  确认核销
 * @param data
 * @returns
 */
export function shoppingCouponVerifyCofirmAPI(data: any): Promise<unknown> {
  return request({
    url: `/api/shopping/DeliveryCouponApi/Verify`,
    data,
  })
}
/**
 *  确认审核通过
 * @param data
 * @returns
 */
export function shoppingReturnOrderApproveAPI(data: any): Promise<unknown> {
  return request({
    url: `/api/shopping/ReturnOrder/Approve?id=${data.id}&isForce=true&mallID=${useUserStore().mid}`,
    data,
  })
}
/**
 *  审核驳回
 * @param data
 * @returns
 */
export function shoppingReturnOrderRejectAPI(data: any): Promise<unknown> {
  return request({
    url: `/api/shopping/ReturnOrder/Reject?id=${data.id}&isForce=true&mallID=${useUserStore().mid}&reason=${data.reason}`,
    data,
  })
}

/**
 *  商品查询
 * @param data
 * @returns
 */
export function shoppingUserManagerGetShopsAPI(data: any): Promise<unknown> {
  return request({
    url: `/api/UserManager/GetShops`,
    data,
  })
}
/**
 *  获取oma待处理事项
 * @param data
 * @returns
 */
export function shoppingOAMGetNoticeListAPI(data: any): Promise<unknown> {
  return request({
    url: `/api/OAM/GetNoticeList`,
    data,
  })
}
