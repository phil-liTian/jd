// 订单交易信息
export interface OrderTrade {
  ID: number
  UID: number
  OrderTradeNo: string
  PayOrderID: string
  OrderPayStatus: number
  OrderMode: number
  IsCombinePay: boolean
  SumPrice: number
  TotalAmount: number
  TotalPoints: number
  PayPrice: number
  PayType: number
  MemberPay: boolean
  MallID: number
  OrderProcessState: number
  Status: number
  CreateTime: string
  UpdatorID: number
  UpdateTime: string
}

// 订单详情相关类型定义
export interface OrderDetailInfo {
  ProductName: string
  PropertyValueNames: string
  SalePrice: number
  Points: number
  Quantity: number
  BackQuantity: number
  ParkingFee: number
  SubTotalPrice2: number
  SubTotalPoints2: number
  OrderMode: number
  OrderDetailStatus: number
  CreateTime: string
  DiscountPrice: number
  DiscountPoints: number
  Status: number
  ID: number
  BackPrice?: number
  BackPoints?: number
  OrderDetailNbr?: string
  ProductCode?: string
  ProductSpecCode?: string
  PropertyIds?: string
  PropertyNames?: string
  PropertyValueIds?: string
  MarketPrice?: number
  Price?: number
  DiscountRate?: number
  SubTotalPrice?: number
  SubTotalPoints?: number
  OrderID?: number
  OrderNo?: string
  OrderTradeID?: number
  OrderTradeNo?: string
  UID?: number
  UserName?: string
  VipCode?: string
  OrlSalePrice?: number
  OrlSalePoint?: number
  ExpensesType?: number
  MallID?: number
  ShopID?: number
  ShopCode?: string
  SourceMallID?: number
  SourceShopID?: number
  InventoryThirdType?: number
  ProductPrepaidType?: number
  ProductPlatform?: number
  OrderProcessState?: number
  DAID?: number
  ServiceFee?: number
  ServiceBonus?: number
  BackServiceFee?: number
  BackServiceBonus?: number
  OrlServiceFee?: number
  TaxAmount?: number
}

export interface PromotionItem {
  Type: number
  SubPromotionPrice: number
  SubPromotionPoints: number
  SubSCAmount: number
}

export interface OrderPromotionDetail {
  OrderDetailId: number
  PromotionItems: PromotionItem[]
}

export interface OrderInfo {
  OrderNo: string
  CreateTime: string
  PayTime: string | null
  PostFee: number
  ParkingFee: number
  DeliverType: number
  ExpressNumber: string
  InvoiceTitle: string
  ClientRemark: string
  UserRemark: string
  Address: string
  HomeAddress?: string
  Province?: string
  City?: string
  District?: string
  Town?: string
  ReceiveAddress?: string
  TotalPrice: number
  TotalPrice2: number
  TotalPrice3: number
  TotalPoints2?: number
  TotalPoints3: number
  BackTotalPrice: number
  MallID: number
  ID: number
  HasExpress: () => boolean
  IsAllRefund?: boolean
  Receiver?: string
  ReceiverPhone?: string
  // 新增字段以匹配新数据结构
  OrderTradeID?: number
  OrderTradeNo?: string
  OrderPayStatus?: number
  PayType?: number
  TransportFormType?: number
  DeliveryMethod?: number
  IsComment?: boolean
  JDSendStatus?: number
  ShopID?: number
  UserName?: string
  Mobile?: string
  OrderStatus?: number
  IsRefunding?: boolean
  OrderProcessState?: number
  ThirdPartyOrderStatus?: number
  ThirdPartyOrderStatusMsg?: string
}

// 订单线上发货信息
export interface OrderOnlineDelivery {
  OrderID: number
  DeliveryStatus: number
  DeliveryStatusDesc: string
  CanDelivery: boolean
  CanCancel: boolean
  AccountType: number
}

export interface OrderRoot {
  Order: OrderInfo
  OrderTrade?: OrderTrade
  OrderDetails: OrderDetailInfo[]
  OrderPromotionDetails: OrderPromotionDetail[]
  ReturnOrders?: any[]
  orderDetailPickUps?: any[]
  orderPickUpDict?: Record<string, any>
  IsShowStockup?: boolean
  IsCouponOrder?: boolean
  CouponOrderDetails?: any[]
  OrderDetailExpands?: any[]
  ShowPrePickUpBtn?: boolean
  ThirdPartyOrderNo?: string
  DeliveryMethod?: number
  OrderOnlineDelivery?: OrderOnlineDelivery
  CanOrderAcceptReset?: boolean
  IsMallShop?: boolean
}

// 订单模式枚举
export enum OrderMode {
  Order = 1,          // 正常订单
  ReplenishOrder = 2   // 补单
}

// 订单详情状态枚举
export enum OrderDetailStatus {
  Normal = 1,        // 正常
  Refunding = 5,     // 申请退款中
  RefundAudited = 6, // 退款已审核
  Refunded = 7,      // 退款已完成
  SystemClose = 12,  // 退款驳回或失败作废
}

// 运输方式枚举
export enum DeliverType {
  StorePickup = 1,    // 自提
  Logistics = 2       // 物流
}

export enum PromotionType {
  Member = 1,
  Vouchers = 2,
  DiscountCoupon = 3,
  Seckill = 4,
  FullMoney = 20,
  FullQuantity = 21,
  Group = 30,
  Medal = 40,
  ProductBonus = 50,
  ServiceBonus = 51,
  TiktokAcitvityDiscount = 80,
  PointsCash = 90,
  MemberPromotion = 100,
}

export enum PromotionCatetory {
  Member = 1,
  Seckill = 100,
  Promotion = 200,
  MoneyOff = 300,
  Group = 500,
  Medal = 600,
  Distribution = 700,
  PointsCash = 900,
  PointsCashForPoints = 901,
  None = 999,
  AgentNone = 1001,
  StaffNone = 1002,
  TiktokAcitvity = 2000,
  MemberPromoton = 2010,
}

// 状态枚举
export enum Status {
  Normal = 1,
  Deleted = -1
}