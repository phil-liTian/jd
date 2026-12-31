// 商品详情查看页面相关类型定义

// 商品类型枚举
export enum ProductPrepaidType {
  Common = 0,    // 实物商品
  Coupon = 2,    // 电子卡券
  Virtual = 3,   // 虚拟商品
  TakeOut = 4,   // 餐饮类商品
}

// 商品平台枚举
export enum ProductPlatformEnum {
  None = 0,
  McCoupon = 10,      // 猫酷券
  XGCoupon = 11,      // 西瓜券
  TiktokCode = 20,    // 抖音码
  AllinPay = 1,       // 通联储值卡充值
  Fulu = 2,           // 福禄权益
  ChengQuan_Tel = 12, // 橙券_话费充值
  ChengQuan_Direct = 13, // 橙券_直充商品
  JDPlus_Direct = 14,   // 京东plus会员
}

// 商品来源枚举
export enum ProductSource {
  SelfCreated = 0,      // 自建
  PublicProduct = 1,    // 公共商品库
  ThirdPartProduct = 2, // 第三方商品
}

// 第三方商品来源枚举
export enum ProductSource3TP {
  None = 0,
  JDInternational = 1,  // 京东国际
  JDWorldwide = 2,      // 京东全球购
  RMIS = 4,             // 昂捷
  Fulu = 10,            // 福禄
}

// 运送方式枚举
export enum DeliverType {
  None = 0,
  StorePickup = 1,  // 自提
  Logistics = 2,    // 物流
}

// 限购类型枚举
export enum QtyLimitTypeEnum {
  TotalLimit = 1,   // 总限购
  PeriodLimit = 2,  // 周期性限购
}

// 周期性限购类型枚举
export enum PeriodLimitTypeEnum {
  Day = 1,    // 每天
  Week = 2,   // 每周
  Mouth = 3,  // 每月
}

// 自提时间类型枚举
export enum PickUpTimeType {
  Hour = 1,         // 小时
  Day = 2,          // 天
  FixedInterval = 3, // 固定时段
  PreBookHour = 4,  // 预约小时
  PreBookDay = 5,   // 预约天
}

// 自提过期处理类型枚举
export enum PickUpOverDueType {
  Refund = 1,   // 自动退款
  Complete = 2, // 完成交易
}

// 充值账号类型枚举
export enum RechargeAccountType {
  Mobile = 1,       // 手机号
  WeChat = 2,       // 微信号
  QQ = 3,           // QQ号
  KuGouID = 4,      // 酷狗ID
  SinaUserName = 5, // 新浪微博用户昵称
}

// 抖音商品类型枚举
export enum TiktokProductTypeEnum {
  Voucher = 11,  // 代金券
  GroupBuy = 1,  // 团购套餐
}

// 抖音结算类型枚举
export enum TiktokSettleTypeEnum {
  None = 0,
  HeadQuarter = 1, // 总部结算
  Region = 2,      // 区域结算
  Store = 3,       // 商场结算
}

// 配送渠道类型枚举
export enum DeliveryChannelType {
  Default = 0,
  TiktokApplet = 24, // 抖音小程序
}

// 商品信息
export interface Product {
  ID: number
  MallID: number
  ShopID: number
  Code: string
  Name: string
  Unit: string
  SellingPoints: string
  StoreCount: number
  MarketPrice: number
  Price: number
  Bonus: number
  SumPrice: number
  CostPrice: number
  Rank: number
  OnSaleStatus: number
  DeliverType: DeliverType
  DeliverTemplateID: number
  HasQtyLimit: boolean
  QtyLimit: number
  QtyLimitType: QtyLimitTypeEnum
  PeriodLimitType: PeriodLimitTypeEnum
  ProductPrepaidType: ProductPrepaidType
  ProductPlatform: ProductPlatformEnum
  ProductSource: ProductSource
  ProductSource3TP: ProductSource3TP
  ChannelID: number
  GroupID: number
  PutawayStartTime: string
  PutawayEndTime: string
  BeforeStartTimeHide: boolean
  OverEndTimeHide: boolean
  HasCustomClear: boolean
  IsOpenCLDiscount: boolean
  IsSBDTime: boolean
  WarehouseCode: string
  ParkingFee: number
  PlatformLimitType: number
  Remark1: string
  Remark2: string
}

// 商品描述
export interface ProductDesc {
  ID: number
  ProductID: number
  Desc: string
  ShareTitle: string
  SharePhoto: string
}

// 商品图片
export interface ProductPhoto {
  ID: number
  ProductID: number
  Url: string
  Rank: number
}

// 商品规格属性
export interface ProductProperty {
  ID: number
  ProductID: number
  PropertyID: number
  PropertyName: string
  PropertyValueID: number
  PropertyValueName: string
  Rank: number
}

// 商品规格数据
export interface ProductSpecExpense {
  ID: number
  ProductID: number
  ProductSpecID: number
  MarketPrice: number
  Price: number
  Points: number
  SumPrice: number
  CostPrice: number
  SkuCode: string
  StoreCount: number
  IsDefault: boolean
  IsSale: boolean
}

// 商品扩展信息
export interface ProductExpand {
  ProductId: number
  StartNum: number
  PreSaleCount: number
  OpenedPreSaleCount: boolean
  ServiceLabelIdList: number[]
  TiktokProductType: TiktokProductTypeEnum
  TiktokCodeTimeType: number
  TiktokCodeValidDay: number
  TiktokCodeSTime: string
  TiktokCodeETime: string
  TiktokShopIdList: number[]
  TiktokSettleType: TiktokSettleTypeEnum
  OnlyLiveBroadcast: boolean
  ThirdSkuList: ThirdSku[]
  RechargeAccountTypeList: RechargeAccountType[]
  CloseShare: boolean
  IsFullScreen: boolean
}

// 第三方SKU
export interface ThirdSku {
  SkuName: string
  SkuCode: string
  SkuPrice: number
}

// 商品自提配置
export interface PickUpConfig {
  ID: number
  ProductID: number
  TimeType: PickUpTimeType
  Time: number
  OverDueType: PickUpOverDueType
  BeginTime: string
  EndTime: string
  StorePickUpConfigID: number
  PickUpConfigIDList: number[]
}

// 商品视频
export interface ProductVideo {
  Url: string
  CoverUrl: string
}

// 商品分类ID列表
export interface CategoryIdList {
  CategoryID: number
}

// 商品详情领域模型
export interface ProductOneDomain {
  Product: Product
  ProductDesc: ProductDesc
  Photos: ProductPhoto[]
  ProductPropertys: ProductProperty[]
  SpecExpenses: ProductSpecExpense[]
  Expand: ProductExpand
  PickUpConfig: PickUpConfig
  Video: string
  SharePhoto: string
  CategoryIdList: number[]
  CustomerCategoryIDList: number[]
  ToJsonGuiGe(): string
  ToJsonGuiGeData(): string
}

// 商品标签
export interface LabelModel {
  ID: number
  Name: string
  Desc: string
  LabelScope: number
}

// 运费模板
export interface DeliverTemplate {
  ID: number
  Name: string
  TransportFormTypeList: number[]
}

// 自提点配置
export interface StorePickUpConfigResponse {
  ID: number
  PText: string
  CText: string
  AText: string
  Address: string
}

// 商品渠道信息
export interface ProductDeliveryChannels {
  ProductID: number
  ChannelType: DeliveryChannelType
  SaleStatus: number
  ThirdProductID: string
}

// 抖音小程序配置
export interface TiktokAppletConfig {
  AppID: string
  AppSecret: string
  AccountID: string
  ThirdShopID: string
  TiktokNo: string
  KfTiktokNo: string
  OpenSubAccount: boolean
  CorrelationGroup: boolean
  RefundApprove: boolean
}

// 商场配置
export interface MallConfig {
  AllowThirdProductType: ProductSource3TP
  ProductMoney: number
  ProductBonus: number
}

// 商户显示配置
export interface ShopShowConfig {
  IsMallShop: boolean
}

// 商品详情页模型
export interface ShopProducIndexModel {
  ProductOneDomain: ProductOneDomain
  Labels: LabelModel[]
  MallConfig: MallConfig
  ShopShowConfig: ShopShowConfig
  DeliverTemplates: DeliverTemplate[]
  ProductChannels: ProductChannelModel[]
  LabelForceOn: boolean
}

// 商品渠道模型
export interface ProductChannelModel {
  ID: number
  Name: string
  GroupID: number
}

// 规格项
export interface GuigeItem {
  select: string
  selectID: number
  option: GuigeOption[]
}

// 规格选项
export interface GuigeOption {
  id: number
  name: string
  img?: string
}

// 规格数据
export interface GuigeData {
  option1: string
  option1ID: number
  option2: string
  option2ID: number
  option3: string
  option3ID: number
  marketPrice: number
  costPrice: number
  sumPrice: number
  price: number
  point: number
  stock: number
  code: string
  isDefault: boolean
  isSale: boolean
  guigeCouponDatas?: GuigeCouponData[]
  expireAutoRefund?: boolean
  anyRefund?: boolean
}

// 规格卡券数据
export interface GuigeCouponData {
  CVRID: string
  Type: number
  TypeName: string
  RuleNo: string
  Name: string
  StoreOverCount: number
  Provide: string
  IsSupportPassword: boolean
  IsThirdVCode: boolean
  YXQ: string
}

// 券信息
export interface CouponItem {
  ID: string
  Type: number
  TypeName: string
  RuleNo: string
  Name: string
  StoreOverCount: number
  MallOrShopName: string
  IsPwdForVerify: boolean
  IsThirdVCode: boolean
  YXQ: string
  PlatformType: number
}