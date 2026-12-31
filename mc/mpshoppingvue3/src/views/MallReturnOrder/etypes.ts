// 商场退单列表相关类型定义

// 搜索表单
export interface SearchForm {
  mallID?: number
  orderNo?: string
  returnOrderStatus?: number
  startTime?: string
  endTime?: string
  returnedTimeStart?: string
  returnedTimeEnd?: string
  searchWords?: string
  ownPayType?: number
  pageIndex?: number
  pageSize?: number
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
  returnAmount: number
  returnBonus: number
  returnReason: string
  returnNote: string
  applyReturnTime: string
  checkReturnTime?: string
  returnedTime?: string
  returnOrderStatus: number
  rejectReason: string
  returnFailReason: string
  autoRefund: boolean
  promotionItems?: PromotionItem[]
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
  productSource3TP?: number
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

// 商场商铺信息
export interface ShopInfo {
  shopID: number
  mallID: number
  canApproveReturn: boolean
}

// 退单列表响应
export interface ReturnOrderListResponse {
  returnOrderRoot: ReturnOrderRoot[]
  shops: ShopInfo[]
  returnOrderCount: number
}

// 退单根对象
export interface ReturnOrderRoot {
  returnOrder: ReturnOrderItem
  order: OrderInfo
  orderDetailInfo: OrderDetailInfo
  orderDetailPickUp?: OrderDetailPickUp
  deliveryLogs?: DeliveryLog[]
  autoRefund?: boolean
  promotionItems?: PromotionItem[]
}

// 订单详情信息
export interface OrderDetailInfo {
  quantity: number
}

// 促销项
export interface PromotionItem {
  promotionType: number
}

// 驳回表单
export interface RejectForm {
  id: number
  mallId: number
  reason: string
}

// 审核通过表单
export interface ApproveForm {
  id: number
  mallId: number
  isForce: boolean
  shopAddressID?: number
}

// 确认退款表单
export interface DeliveredForm {
  id: number
  mallId: number
}

// 支付方式选项
export interface PayTypeOption {
  value: number
  label: string
}

// 分页响应
export interface PageResponse {
  pageIndex: number
  pageSize: number
  totalCount: number
}

// 收货方式枚举（对应后端ShoppingMall.Enum.DeliverType）
export enum DeliverType {
  StorePickup = 1, // 自提
  Logistics = 2, // 物流
  Coupon = 4, // 卡券
  Virtual = 5, // 虚拟商品
}

// 退单状态枚举（对应后端ShoppingMall.Enum.ReturnOrderStatus）
export enum ReturnOrderStatus {
  All = 0, // 全部
  Request = 1, // 申请退款
  Rejected = 2, // 退款驳回
  Approved = 6, // 审核通过待退款
  Delivering = 3, // 打款中
  Completed = 4, // 退款完成
  Failed = 5, // 退款失败
}

// 产品来源3TP枚举（对应后端ProductSource）
export enum ProductSource3TP {
  None = 0,
  JDCPT = 1, // 京东CPT（自建）
  JDWorldwide = 2, // 京东全球购
  RMIS = 4, // 昂捷
  Fulu = 10, // 福禄
}

// 订单状态枚举（对应后端ShoppingMall.Enum.OrderStatus）
export enum OrderStatus {
  Pending = 0, // 待支付
  Paid = 1, // 已支付
  Accomplished = 3, // 已完成
  Canceled = 8, // 已取消
}

// 退单状态选项
export const returnOrderStatusOptions = [
  { value: 0, label: '全部' },
  { value: 1, label: '申请退款' },
  { value: 2, label: '退款驳回' },
  { value: 6, label: '审核通过待退款' },
  { value: 3, label: '打款中' },
  { value: 4, label: '退款完成' },
  { value: 5, label: '退款失败' },
]

// 退单状态文本映射
export const returnOrderStatusTextMap: Record<number, string> = {
  0: '全部',
  1: '申请退款',
  2: '退款驳回',
  3: '打款中',
  4: '退款完成',
  5: '退款失败',
  6: '审核通过待退款',
}

// 收货方式文本映射（对应后端ShoppingMall.Enum.DeliverType）
export const deliverTypeTextMap: Record<number, string> = {
  1: '自提',
  2: '物流',
  4: '卡券',
  5: '虚拟商品',
}

// 产品来源3TP枚举已在上文定义，此处删除重复定义