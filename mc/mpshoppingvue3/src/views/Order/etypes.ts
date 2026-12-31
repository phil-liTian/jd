// 搜索表单类型
export interface SearchForm {
  MallID: number
  ShopID: number
  ProductName: string
  ProductLPrice: number | undefined
  ProductHPrice: number | undefined
  StartTime: string
  EndTime: string
  PayStartTime: string
  PayEndTime: string
  SBDTimeStart: string
  SBDTimeEnd: string
  ReceiptTimeStart: string
  ReceiptTimeEnd: string
  Status: number
  ReturnStatus: number
  GroupOrderStatus: number
  OwnPayType: number
  OrderNo: string
  OrderTradeNo: string
  Keyword: string
  ChannelID: number
  UseStatus: number
  PromotionType: number | string
  OrderLevel: number
  PageIndex: number
  PageSize: number
  MallIDs?: number
  ShopIDs?: number
}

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

// 订单明细（完整版）
export interface OrderDetailFull {
  ID: number
  OrderID: number
  OrderNo: string
  OrderTradeID: number
  OrderTradeNo: string
  SourceOrderDetailID: number
  UID: number
  UserName: string
  ProductID: number
  ProductCode: string
  ProductName: string
  ProductSpecCode: string
  PropertyIds: string
  PropertyNames: string
  PropertyValueIds: string
  PropertyValueNames: string
  VipCode: string
  MarketPrice: number
  Price: number
  DiscountRate: number
  DiscountPrice: number
  DiscountPoints: number
  SalePrice: number
  OrlSalePrice: number
  OrlSalePoint: number
  Points: number
  Quantity: number
  SubTotalPrice: number
  SubTotalPoints: number
  SubTotalPrice2: number
  SubTotalPoints2: number
  BackQuantity: number
  BackPrice: number
  BackPoints: number
  ExpensesType: number
  OrderMode: number
  OrderDetailStatus: number
  MallID: number
  ShopID: number
  ShopCode: string
  SourceMallID: number
  SourceShopID: number
  Status: number
  CreateTime: string
  UpdatorID: number
  UpdateTime: string
  InventoryThirdType: number
  ProductPrepaidType: number
  ProductPlatform: number
  OrderProcessState: number
  IsRefund: boolean
  IsRefunding: boolean
  IsAllRefund: boolean
  DAID: number
  ServiceFee: number
  ServiceBonus: number
  BackServiceFee: number
  BackServiceBonus: number
  OrlServiceFee: number
  OrderDetailNbr: string
  TaxAmount: number
  ParkingFee: number
  BackParkingFee: number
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

// 订单根节点
export interface OrderRoot {
  Order: {
    ID: number
    OrderNo: string
    OrderTradeID: number
    OrderTradeNo: string
    SourceOrderID: number
    UID: number
    UserName: string
    Mobile: string
    CardNo: string
    TransportFormType: number
    DeliveryMethod: number
    DeliverType: number
    Receiver: string
    ReceiverPhone: string
    ProvinceID: number
    CityID: number
    DistrictID: number
    TownID: number
    Town: string
    InvoiceIssuedType: number
    InvoiceTitleType: number
    OrderPoints: number
    OrderPointsDeductionPrice: number
    TotalPrice: number
    TotalPoints: number
    TotalDiscountPrice: number
    TotalDiscountPoints: number
    PostFee: number
    OrlPostFee: number
    BackPostFee: number
    JDSendPostFee: number
    PostFeeToBonus: number
    TotalPrice2: number
    BackTotalPrice: number
    TotalPrice3: number
    BackTotalPoints: number
    TotalPoints2: number
    TotalPoints3: number
    PayType: number
    MemberPay: boolean
    OrderStatus: number
    JDSendStatus: number
    JDSendRetryCount: number
    OrderPayStatus: number
    LogisticsStatus: number
    IsComment: boolean
    GroupID: number
    MallID: number
    ShopID: number
    SourceMallID: number
    SourceShopID: number
    ShopCode: string
    ChannelID: number
    ClientRemark: string
    IsPrepaidCard: boolean
    IdentityName: string
    IdentityNo: string
    OrderProcessState: number
    OrderThirdPartyProcess: number
    InventoryThirdType: number
    ProductSource3TP: number
    ThirdPartyOrderStatus: number
    ThirdPartyOrderStatusMsg: string
    DataSource: number
    OrderType: number
    IsOpenStockUp: boolean
    IsOpenRefund: boolean
    Status: number
    CreateTime: string
    UpdatorID: number
    Updator: string
    UpdateTime: string
    IsRefund: boolean
    IsRefunding: boolean
    IsAllRefund: boolean
    IsConsumed: boolean
    IsUnPayRemind: boolean
    ServiceFee: number
    ServiceBonus: number
    BackServiceFee: number
    BackServiceBonus: number
    TotalTax: number
    ParkingFee: number
    BackParkingFee: number
  }
  OrderTrade: OrderTrade
  OrderDetails: OrderDetailFull[]
  OrderPromotionDetails: any[]
  ReturnOrders: any[]
  orderDetailPickUps: any[]
  orderPickUpDict: Record<string, any>
  IsShowStockup: boolean
  IsCouponOrder: boolean
  CouponOrderDetails: any[]
  OrderDetailExpands: any[]
  ShowPrePickUpBtn: boolean
  ThirdPartyOrderNo: string
  DeliveryMethod: number
  OrderOnlineDelivery: OrderOnlineDelivery
  CanOrderAcceptReset: boolean
  IsMallShop: boolean
}

// 商户选项
export interface ShopOption {
  ID: number
  Name: string
}

// 商场选项
export interface MallOption {
  MallID: number
  MallName: string
}

// 商品渠道
export interface ProductChannel {
  ID: number
  Name: string
}

// 支付方式
export interface PayTypeOption {
  Value: number
  Label: string
}

// 物流公司
export interface ExpressCompany {
  ID: number
  CompanyName: string
}

// 订单明细
export interface OrderDetail {
  ID: number
  OrderID: number
  OrderDetailID: number
  ProductName: string
  PropertyValueNames: string
  SalePrice: number
  Points: number
  Quantity: number
  BackQuantity: number
  SubTotalPrice: number
  SubTotalPoints: number
  ShopID: number
  MallID: number
}

// 团购订单
export interface GroupOrder {
  GroupOrderNo: string
  GroupOrderStatus: number
}

// 订单项
export interface OrderItem {
  ID: number
  OrderNo: string
  TradeNo: string
  CreateTime: string
  PayTime: string | null
  ReceiptTime: string | null
  ProductName: string
  PropertyValueNames: string
  SalePrice: number
  Points: number
  Quantity: number
  PayType: number
  PayTypeDesc: string
  OrderPayStatus: number
  UID: number
  UserName: string
  Mobile: string
  OrderStatus: number
  OrderStatusDesc: string
  JDSendStatus: number
  JDSendMark: string
  ProductSource3TP: number
  TransportFormType: number
  DeliverType: number
  DeliveryMethod: number
  ShopID: number
  MallID: number
  SourceShopID: number
  GroupID: number
  DataSource: number
  OrderType: number
  IsRefunding: boolean
  IsAllRefund: boolean
  SendCouponTask: {
    IsSuccess: boolean
    ExcuteCount: number
  } | null
  GroupOrder: GroupOrder | null
  SBDTimeStart: string | null
  SBDTimeEnd: string | null
  ClientRemark: string
  ExpressCompanyName: string
  ExpressNumber: string
  PostFee: number
  TotalPrice: number
  TotalPoints: number
  BackTotalPrice: number
  Receiver: string
  ReceiverPhone: string
  ReceiveAddress: string
  IsComment: boolean
  Note: string
  IdentityName: string
  IdentityNo: string
  HasExpress: boolean
  CouponStatus: string
  VerifyStatus: string
  ReturnStatus: number
  ReturnStatusDesc: string
  ReturnQuantity: number
  ReturnAmount: number
  ThirdPartyOrderStatus: number
  ThirdPartyOrderStatusMsg: string
  ThirdPartyOrderNo: string
  InvoiceInfo: {
    Title: string
    TaxNO: string
    Email: string
    InvoiceType: number
    TitleType: number
    Receiver: string
    ReceiverTel: string
    Address: string
    CompanyAddress: string
    CompanyMobile: string
    CompanyBank: string
    BackAccount: string
  } | null
  OrderDetails: OrderDetail[]
  PromotionInfo: string
  PickUpTime: string
  PickUpAddr: string
  ShopPickUpTime: string
  UserPickUpTime: string
  IsSupportInvoice: boolean
  MemberInfo: string
  OrderTotal: number
  OrderTotalPrice: number
  PromotionType: number
  PromotionDiscount: number
  PointsCash: number
  ReceiveInfo: string
  Evaluation: string
}

// 订单列表响应
export interface OrderListResponse {
  Code: number
  Message: string
  Data: {
    OrderRoots: OrderRoot[]
    Count: number
    list?: OrderItem[]
    total?: number
    Page?: string
  }
}

// 商户列表响应
export interface ShopListResponse {
  Code: number
  Message: string
  model: ShopOption[]
}

// 商场列表响应
export interface MallListResponse {
  Code: number
  Message: string
  Data: MallOption[]
}

// 商品渠道响应
export interface ProductChannelResponse {
  Code: number
  Message: string
  Data: ProductChannel[]
}

// 发货请求
export interface OrderSendRequest {
  OrderId: number
  MallID: number
  ExpressList: {
    ExpressCompanyID: number
    ExpressNumber: string
  }[]
}

// 京东发货请求
export interface JDSendRequest {
  OrderId: number
  WaybillCount: number
  PickUpStartTime: string
  GoodsType: number
}

// 备注请求
export interface OrderNoteRequest {
  OrderId: number
  MallID: number
  Note: string
}

// 券明细
export interface CouponDetailItem {
  ProductName: string
  PropertyValueNames: string
  CouponTemplateName: string
  CouponTemplateNo: string
  CouponCode: string
  Status: string
  FailReason: string
}

// 券明细响应
export interface CouponDetailResponse {
  Code: number
  Message: string
  Data: CouponDetailItem[]
}

// 订单详情 - 主订单信息
export interface Order {
  ID: number
  OrderNo: string
  TradeRebateNo: string
  CreateTime: string
  PayTime: string | null
  ReceiptTime: string | null
  MallID: number
  ShopID: number
  UID: number
  UserName: string
  Mobile: string
  Receiver: string
  ReceiverPhone: string
  ReceiveAddress: string
  OrderStatus: number
  OrderPayStatus: number
  PayType: number
  OrderType: number
  DeliverType: number
  DeliveryMethod: number
  TransportFormType: number
  ProductSource3TP: number
  JDSendStatus: number
  JDSendMark: string
  PostFee: number
  ParkingFee: number
  TotalPrice: number
  TotalPoints: number
  TotalPrice2: number
  TotalPoints2: number
  TotalPrice3: number
  TotalPoints3: number
  BackTotalPrice: number
  ExpressNumber: string
  ExpressCompanyName: string
  InvoiceTitle: string
  ClientRemark: string
  UserRemark: string
  IsComment: boolean
  IsRefunding: boolean
  IsAllRefund: boolean
  SBDTimeStart: string | null
  SBDTimeEnd: string | null
  Note: string
  IdentityName: string
  IdentityNo: string
}

// 订单明细详情
export interface OrderDetailItem {
  ID: number
  OrderID: number
  ProductName: string
  PropertyValueNames: string
  SalePrice: number
  Points: number
  Quantity: number
  BackQuantity: number
  DiscountPrice: number
  DiscountPoints: number
  SubTotalPrice: number
  SubTotalPoints: number
  SubTotalPrice2: number
  SubTotalPoints2: number
  ParkingFee: number
  OrderMode: number
  OrderDetailStatus: number
  Status: number
  CreateTime: string
  BackPrice: number
  BackPoints: number
}

// 订单促销明细
export interface OrderPromotionDetail {
  OrderDetailId: number
  OrderID: number
  ProductMoney: number
  ProductBonus: number
  PromotionItems: PromotionItem[]
}

// 促销项
export interface PromotionItem {
  PromotionCatetory: number
  DiscountMoney: number
  DiscountPoints: number
}

// 订单历史记录
export interface OrderHistory {
  ID: number
  OrderID: number
  OrderOperateType: number
  OrderLogContent: string
  Creator: string
  CreateTime: string
  OldOrder: any
  NewOrder: any
}

// 订单详情响应
export interface OrderDetailResponse {
  Code: number
  Message: string
  Data: {
    Order: Order
    OrderDetails: OrderDetailItem[]
    OrderPromotionDetails: OrderPromotionDetail[]
    ReturnOrders: any[]
    Shops: any[]
    GroupOrder: GroupOrder | null
    OrderPickUpTimes: any
    MallConfigs: any[]
    Invoices: any[]
  }
}

// 物流跟踪信息
export interface ExpressFollow {
  FollowTime: string
  ExpressContext: string
}

// 物流信息
export interface ExpressInfo {
  ID: number
  OrderID: number
  ReturnOrderID: number
  OrderNo: string
  RefundNo: string
  CompanyName: string
  ExpressNumber: string
  CreateTime: string
}

// 订单物流响应
export interface OrderExpressResponse {
  Code: number
  Message: string
  Data: {
    Express: ExpressInfo
    ExpressFollows: ExpressFollow[]
    OrderExpressModelList: {
      Express: ExpressInfo
    }[]
  }
}

// 订单评价
export interface OrderCommentItem {
  ID: number
  OrderDetailID: number
  Content: string
  CreateTime: string
}

// 订单评价响应
export interface OrderCommentResponse {
  Code: number
  Message: string
  Data: {
    Order: Order
    OrderDetails: OrderDetailItem[]
    Comments: OrderCommentItem[]
  }
}

// 提货券项
export interface DeliveryCouponItem {
  OrderDetailId: number
  ProductName: string
  PropertyValueNames: string
  PickUpStatus: number
  Quantity: number
  PickUpQuantity: number
  OrderDetailPickUpId: number
  CreateTime: string | null
  Creator: string
}

// 提货券
export interface DeliveryCoupon {
  OrderID: number
  OrderNo: string
  Name: string
  VCode: string
  CreateTime: string
  UName: string
  UID: number
  UMobile: string
  UseStatus: number
  UsedTime: string | null
  OperatorName: string
  deliveryCouponItems: DeliveryCouponItem[]
}

// 提货订单自提信息
export interface OrderDetailPickUp {
  ID: number
  OrderDetailID: number
  PickUpStatus: number
  PickUpExpire: string
  PickUpQuantity: number
  Quantity: number
  TimeType: number
  PickUpStartDate: string
}

// 订单明细(用于提货券详情)
export interface OrderDetailForDelivery {
  ID: number
  OrderID: number
  ProductName: string
  PropertyValueNames: string
  SalePrice: number
  Points: number
  SubTotalPrice2: number
  SubTotalPoints2: number
  ExpensesType: number
  OrderMode: number
}

// 订单信息(用于提货券详情)
export interface OrderForDelivery {
  ID: number
  OrderNo: string
}

// 订单根节点(用于提货券详情)
export interface OrderRootForDelivery {
  Order: OrderForDelivery
  OrderDetails: OrderDetailForDelivery[]
  orderDetailPickUps: OrderDetailPickUp[]
}

// 提货券详情
export interface DeliveryCouponDetail {
  DeliveryCoupon: DeliveryCoupon
  OrderRoot: OrderRootForDelivery
}

// 验证提货券商品项
export interface VerifyProductItem {
  orderDetailId: number
  quantity: number
}

// 验证提货券请求
export interface VerifyDeliveryCouponRequest {
  mallID: number
  shopID: number
  sVCode: string
  verifyProducts: VerifyProductItem[]
}

// 提货券列表响应
export interface DeliveryCouponListResponse {
  Code: number
  Message: string
  Data: {
    DeliveryCoupons: DeliveryCoupon[]
    Page: string
  }
}

// 提货券日志
export interface DeliveryLog {
  ID: number
  OrderID: number
  OrderDetailID: number
  Remark: string
  OperatorID: number
  OperatorName: string
  OperationTime: string
}

// 商户地址
export interface ShopAddress {
  ID: number
  Province: string
  City: string
  District: string
  Address: string
  Contact: string
  Mobile: string
}

// 线上发货信息
export interface OrderOnlineDelivery {
  DeliveryID: number
  DeliveryName: string
  DeliveryStatusDesc: string
  WaybillID: string
  ShopAddressID: number
  PreTime: string
  FromUser: string
  FromMobile: string
  Pakages: number
  Weight: number
  Length: number
  Width: number
  Height: number
  Insured: boolean
  InsuredPrice: number
  ServiceType: number
}

// 微信快递公司
export interface WxDeliveryCompany {
  DeliveryId: string
  DeliveryName: string
  ServiceTypeList: {
    Type: number
    Name: string
  }[]
}

// 订单发货信息响应
export interface OrderDeliveryResponse {
  Code: number
  Message: string
  Data: {
    CanOnlineDelivery: boolean
    WxDeliveryCompanyList: WxDeliveryCompany[]
    OrderOnlieDelivery: OrderOnlineDelivery | null
    shopAddressList: ShopAddress[]
  }
}

// 商品类型选项(京东速配)
export const GoodsTypeOptions = [
  { value: 1, label: '食品小吃' },
  { value: 2, label: '饮料' },
  { value: 3, label: '鲜花' },
  { value: 8, label: '文印票务' },
  { value: 9, label: '便利店' },
  { value: 19, label: '同城电商' },
  { value: 20, label: '医药' },
  { value: 21, label: '蛋糕' },
  { value: 24, label: '酒品' },
  { value: 25, label: '小商品市场' },
  { value: 26, label: '服装' },
  { value: 27, label: '汽修零配' },
  { value: 28, label: '数码' },
  { value: 29, label: '小龙虾' },
  { value: 5, label: '其他' },
]

// 订单状态枚举
export const OrderStatusDict: Record<number, string> = {
  1: '未支付',
  2: '已支付',
  3: '已受理',
  4: '已发货',
  8: '成功交易订单',
  10: '交易关闭(管理员关闭)',
  12:'交易关闭'
}

// 退款状态枚举
export const ReturnStatusDict: Record<number, string> = {
  0: '非退款',
  1: '退款中',
  2: '已退款',
  5: '已退款(部分)',
}

// 拼团状态枚举
export const GroupOrderStatusDict: Record<number, string> = {
  0: '非拼团',
  1: '未开团',
  2: '拼团中',
  3: '拼团成功',
  4: '拼团失败',
  5: '系统关闭',
}

// 提货券状态枚举
export const DeliveryCouponStatusDict: Record<number, string> = {
  0: '不可用',
  1: '待验证',
  2: '已验证',
  3: '部分验证',
  4: '部分验证(部分自动退款)',
  5: '部分验证(部分已过期)',
  [-1]: '已过期',
  [-2]: '不可用',
}

// 第三方订单状态枚举
export const ThirdPartyOrderStatusDict: Record<number, string> = {
  0: '无',
  1: '创建成功',
  2: '创建失败',
  3: '支付成功',
  4: '支付失败',
  5: '已发货',
  6: '已签收',
  7: '已取消',
  8: '已退款',
}

// 配送方式枚举
export const DeliverTypeDict: Record<number, string> = {
  1: '自提',
  2: '物流',
}

// 支付方式枚举
export const PayTypeDict: Record<number, string> = {
  1: '支付宝',
  2: '微信',
  3: '银联全渠道',
  4: '平安付',
  5: '会员积分',
  6: '钱+积分混合',
  7: '微信电商收付通',
  9: '抖音支付',
}