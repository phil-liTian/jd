// 搜索表单参数
export interface SearchForm {
  MallID: number
  GroupOrderNo: string
  DisOrderNo: string
  ProductName: string
  ProductLPrice: number
  ProductHPrice: number
  StartTime: string
  EndTime: string
  PayStartTime: string
  PayEndTime: string
  SBDTimeStart: string
  SBDTimeEnd: string
  ReceiptTimeStart: string
  ReceiptTimeEnd: string
  ShopID: number
  Status: number
  ReturnStatus: number
  GroupOrderStatus: number
  OwnPayType: number
  OrderNo: string
  OrderTradeNo: string
  Keyword: string
  PromotionType: number
  floor: string
  PageIndex: number
  PageSize: number
}

// 商户选项
export interface ShopOption {
  ShopName: number
  ShopID: string
}

// 订单
export interface Order {
  ID: number
  OrderNo: string
  TradeRebateNo: string
  MallID: number
  ShopID: number
  CreateTime: Date
  PayTime: Date
  ReceiptTime: Date
  OrderStatus: number
  TransportFormType: number
  JDSendStatus: number
  JDSendMark: string
  ProductSource3TP: number
  SBDTimeStart: Date
  SBDTimeEnd: Date
  UID: number
  UserName: string
  Mobile: string
  OrderPayStatus: number
  PayType: number
  MemberPay: number
  ClientRemark: string
  OrderTradeID: number
}

// 订单明细
export interface OrderDetail {
  ID: number
  OrderID: number
  ProductName: string
  PropertyValueNames: string
  SalePrice: number
  Points: number
  Quantity: number
  SubTotalPrice2: number
  SubTotalPoints2: number
  BackQuantity: number
}

// 拼单订单
export interface GroupOrder {
  GroupOrderStatus: number
  GroupOrderNo: string
}

// 退款订单
export interface ReturnOrder {
  ReturnOrderStatus: number
  ReturnAmount: number
  ReturnBonus: number
}

// 订单领域模型
export interface OrderDomain {
  OrderRoots: OrderRoot[]
}

// 订单根节点
export interface OrderRoot {
  Order: Order
  OrderDetails: OrderDetail[]
  OrderPromotionDetails: OrderPromotionDetail[]
  GroupOrder: GroupOrder
  ReturnOrders: ReturnOrder[]
  OrderTrade: OrderTrade
}

// 订单优惠明细
export interface OrderPromotionDetail {
  OrderDetailId: number
  OrderID: number
  PromotionItems: PromotionItem[]
}

// 优惠项
export interface PromotionItem {
  PromotionType: number
  DiscountPrice: number
  DiscountPoints: number
}

// 订单交易
export interface OrderTrade {
  OrderTradeNo: string
}

// 订单列表响应
export interface OrderListResponse {
  OrderDomain: OrderDomain
  Shops: ShopOption[]
  TotalCount: number
}