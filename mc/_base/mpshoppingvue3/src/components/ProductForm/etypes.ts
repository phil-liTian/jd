// 商品来源类型
export enum ProductSource3TP {
  None = 0,
  MallCoo = 1,
  JD = 2,
  JDCPT = 3,
  RMIS = 4,
  XKCUN = 5,
  JDVOP = 6,
  JDInternational = 7,
  JDWorldwide = 8,
  AllinPay = 9,
  Fulu = 10,
  ChengQuan = 12,
  JDJingXuan = 13,
  ShanGao = 14
}

// 商品类型
export enum ProductPrepaidType {
  Physical = 0, // 实物商品
  Coupon = 2, // 电子卡券
  Virtual = 3, // 虚拟商品
  TakeOut = 4 // 餐饮类商品
}

// 抖音商品类型
export enum TiktokProductType {
  Normal = 11, // 普通商品
  Virtual = 12 // 虚拟商品
}

// 电子券平台
export enum CouponPlatform {
  Mallcoo = 10, // 猫酷券
  XiGua = 11, // 西瓜券
  Tiktok = 20 // 抖音码
}

// 商品表单数据
export interface ProductFormData {
  ID?: number
  MallID?: number
  GroupID?: number
  ShopID?: number
  ShopCode?: string
  ChannelID?: number
  ProductSource3TP?: ProductSource3TP
  ProductPrepaidType?: ProductPrepaidType
  ProductPlatform?: number // 电子券平台
  TiktokProductType?: TiktokProductType
  OnlyLiveBroadcast?: boolean // 仅直播间展示
  
  // 基本信息
  Code?: string
  Name?: string
  Unit?: string
  SellingPoints?: string
  
  // 分类
  CustomerCategoryID?: number[]
  CategoryIdList?: number[]
  
  // 限购
  HasQtyLimit?: boolean
  QtyLimitType?: number // 1:总限购 2:周期性限购
  QtyLimit?: number
  PeriodLimitType?: number // 1:每天 2:每周 3:每月
  
  // 其他
  StartNum?: number
  OpenedPreSaleCount?: boolean
  PreSaleCount?: number
  
  // 规格相关
  GuiGes?: string
  GuiGeDatas?: string
  ThirdSkuList?: any[]
  
  // 图片和视频
  PictureOne?: string[] // 商品图片列表
  Video?: string // 商品视频
  
  // 内容
  Content?: string
  
  // 抖音相关
  TiktokShopIdList?: number[]
  TiktokCodeTimeType?: number
  TiktokCodeSTime?: string
  TiktokCodeETime?: string
  TiktokCodeValidDay?: string
  
  // 服务标签
  OpenServiceLabel?: boolean
  ServiceLabelIds?: number[]
  
  // 充值账户类型
  RechargeAccountTypeList?: number[]
  
  // 清关信息
  HasCustomClear?: boolean
  
  // 总库存
  StoreCount?: number
  
  // 全屏模式
  OpenedIsFullScreen?: boolean
  
  // 运送方式：1-自提 2-物流（UI用数组，提交时转换为整数）
  DeliverType?: number[]
  
  // 自提有效期类型：1-下单后有效期内 2-按固定时段 3-用户预约提货
  PickUpType?: number
  
  // 自提相关
  time?: number // 超过预约时段数值
  TimeType?: number // 1-小时 2-天
  overDueType?: number // 1-自动退款 2-完成交易
  BeginTime?: string // 固定时段开始时间
  EndTime?: string // 固定时段结束时间
  storePickUpConfigID?: number // 自提点ID
  PickUpConfigIDList?: number[] // 自提点ID列表
  
  // 运费模板ID
  DeliverTemplateID?: number
  
  // 支持用户预约配送时间
  IsSBDTime?: boolean
  
  // 排序
  Rank?: number
  
  // 备用字段
  Remark1?: string
  Remark2?: string
  
  // 自动开售时间设置
  PutawayStartTime?: string // 自动开售时间
  BeforeStartTimeHide?: boolean // 开售前隐藏C端展示
  
  // 销售结束时间设置
  PutawayEndTime?: string // 销售结束时间
  OverEndTimeHide?: boolean // 结束后隐藏C端展示
  
  // 分享图设置
  ShareTitle?: string // 分享标题
  SharePhoto?: string // 分享图
  CloseShare?: boolean // 关闭分享
  
  // 电子券相关
  isExpireAutoRefund?: boolean
  isAnyRefund?: boolean
  specCoupons?: any[]
  
  [key: string]: any
}

// 提交入参结构
export interface ProductSubmitData {
  ProductCategoryMapList: number[]
  Product: {
    ID: number
    GroupID: number
    MallID: number
    ShopID: number
    ChannelID: number
    ProductSource: number
    ProductSource3TP: number
    ProductTypeID: number
    BrandID: number
    Name: string
    Code: string
    Price: number
    MarketPrice: number
    Bonus: number
    Unit: string
    SellingPoints: string
    StoreCount: number
    SaleCount: number
    HasQtyLimit: boolean
    QtyLimit: number
    PeriodLimitType: number
    QtyLimitType: number
    DeliverTemplateID: number
    IsNeedBooking: boolean
    IsAllowRefund: boolean
    RefundDays: number | null
    CouponValidityDays: number | null
    DeliverType: number
    OnSaleTime: string | null
    RejctOnSaleTime: string | null
    OnSaleStatus: number
    Remark1: string | null
    Remark2: string | null
    Rank: number
    RankByMall: number
    ProductPrepaidType: number
    ProductPlatform: number
    PlatformLimitType: number
    PutawayStartTime: string | null
    BeforeStartTimeHide: boolean
    PutawayEndTime: string | null
    OverEndTimeHide: boolean
    ExpensesType: number
    HasCustomClear: boolean
    IsOpenCLDiscount: boolean
    IsSBDTime: boolean
    WarehouseCode: string | null
    ParkingFee: number
    Status: number
    CreatorID: number
    Creator: string | null
    CreateTime: string
    UpdatorID: number
    Updator: string | null
    UpdateTime: string
  }
  GuiGes: any[]
  GuiGeDatas: any[]
  Photos: string[]
  PhotoGuiges: any[]
  Content: string
  Video: string | null
  SharePhoto: string | null
  ShareTitle: string | null
  PickUpConfig: {
    ID: number
    GroupID: number
    MallID: number
    ShopID: number
    ProductID: number
    ProductCode: string | null
    StorePickUpConfigID: number
    PickUpConfigIDList: number[] | null
    Time: number
    TimeType: number
    BeginTime: string | null
    EndTime: string | null
    OverDueType: number
    Status: number
    CreateTime: string
    CreatorID: number
    Creator: string | null
    UpdateTime: string
    UpdatorID: number
    Updator: string | null
  }
  IsLimitPickUp: boolean
  Expand: {
    ID: number
    MallId: number
    ShopId: number
    ProductId: number
    OpenedPreSaleCount: boolean
    PreSaleCount: number
    StartNum: number
    Tax: number
    VATTax: number
    TaxCategoryCode: string | null
    TaxProductCode: string | null
    BanTax: boolean
    RejectReson: string | null
    IsFullScreen: boolean
    ThirdSkuList: any[]
    OpenServiceLabel: boolean
    ServiceLabelIdList: number[]
    ThirdProductTemplateID: string | null
    ThirdProductType: string | null
    CloseShare: boolean
    OnlyLiveBroadcast: boolean
    TiktokProductType: number
    TiktokSettleType: number
    RechargeAccountTypeList: any[] | null
    TiktokShopIdList: any[] | null
    TiktokShopList: any[] | null
    TiktokCodeTimeType: number
    TiktokCodeSTime: string | null
    TiktokCodeETime: string | null
    TiktokCodeValidDay: number
    CreateTime: string
    CreatorID: number
    Creator: string | null
    UpdateTime: string
    UpdatorID: number
    Updator: string | null
  }
  CategoryIdList: number[]
  DeliveryChannelType: number
}

// 渠道模型
export interface ProductChannelModel {
  ID: number
  Name: string
  SourceType: ProductSource3TP
  DeliverTemplateID: number
}

// 标签模型
export interface LabelModel {
  ID: number
  Name: string
  Desc: string
  LabelScope: number
}

// 自提点配置
export interface StorePickUpConfigResponse {
  ID: number
  PText: string
  CText: string
  AText: string
  Address: string
}