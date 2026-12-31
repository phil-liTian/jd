// 退单列表相关类型定义

// 搜索表单
export interface SearchForm {
  orderNo?: string
  shopID?: number
  mallID?: number
  groupID?: number
  isPCL?: number
  mallIDs?: number
  shopIDs?: number
  orderLevel?: number
  returnOrderStatus?: number
  startTime?: string
  endTime?: string
  returnedTimeStart?: string
  returnedTimeEnd?: string
  searchWords?: string
  ownPayType?: number
}

// 退单列表项
export interface ReturnOrderItem {
  id: number
  orderNo: string
  refundNo: string
  orderID: number
  mallID: number
  shopID: number
  sourceMallID: number
  sourceShopID: number
  groupID: number
  returnAmount: number
  returnBonus: number
  returnReason: string
  returnNote: string
  applyReturnTime: string
  checkReturnTime?: string
  returnedTime?: string
  returnOrderStatus: number
  autoRefund: boolean
  isOffline: boolean
  rejectReason: string
  returnFailReason: string
  eNumber?: string
  returnAddressDetail?: string
  productSource3TP?: number
}

// 订单详情
export interface OrderDetail {
  orderDetailId: number
  productName: string
  productSpecCode?: string
  propertyValueNames?: string
  salePrice: number
  points: number
  quantity: number
  backQuantity: number
}

// 订单信息
export interface OrderInfo {
  id: number
  uid: number
  userName?: string
  mobile?: string
  deliverType?: number
  orderPayStatus?: number
  payType?: number
  memberPay?: number
  receiver?: string
  receiverPhone?: string
  orderStatus?: number
  groupID?: number
}

// 商场商铺信息
export interface ShopMallInfo {
  shopID: number
  shopName: string
  mallID: number
  mallName: string
}

// 退单详情
export interface ReturnOrderDetail {
  returnOrder: ReturnOrderItem
  order: OrderInfo
  orderDetails: OrderDetail[]
  shops: ShopMallInfo[]
  deliveryLogs?: DeliveryLog[]
  orderDetailPickUp?: OrderDetailPickUp
}

// 物流日志
export interface DeliveryLog {
  remark: string
  operatorID: number
  operatorName: string
  operationTime: string
}

// 自提核销记录
export interface OrderDetailPickUp {
  pickUpRecords?: PickUpRecord[]
}

// 核销记录
export interface PickUpRecord {
  quantity: number
  createTime: string
}

// 驳回表单
export interface RejectForm {
  returnid: number
  mallId: number
  reason: string
}

// 手动退款标记表单
export interface OrderRemarkForm {
  returnOrderId: number
  dealMethod: string
  dealTime: string
  groupId?: number
  mallid?: number
}

// 手动退款表单
export interface RefundForm {
  orderNo: string
  orderDetailId: string
  qty: number
  reason: string
}

// 退单商品信息
export interface ReturnOrderProduct {
  orderDetailId: string
  productName: string
  productSpecCode?: string
  propertyValueNames?: string
  qty: number
}

// 支付方式选项
export interface PayTypeOption {
  value: number
  label: string
}

// 订单类型选项
export interface OrderLevelOption {
  value: number
  label: string
}

// 退单状态选项
export interface ReturnOrderStatusOption {
  value: number
  label: string
}

// 商场选项
export interface MallOption {
  mallID: number
  mallName: string
}

// 商铺选项
export interface ShopOption {
  shopID: number
  shopName: string
}

// 分页响应
export interface PageResponse<T> {
  list: T[]
  total: number
  pageIndex: number
  pageSize: number
}

// 促销项
export interface PromotionItem {
  promotionType: number
}