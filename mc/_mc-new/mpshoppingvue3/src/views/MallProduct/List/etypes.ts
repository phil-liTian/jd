// 商品列表相关类型定义

// 商品状态枚举
export enum OnSaleStatus {
  All = 0,
  OnSale = 1,       // 已上架
  Offline = 3,      // 已下架
  ApplyOnSale = 4,  // 上架待审核
  RejectOnSale = 5, // 上架驳回
}

// 抖音上架状态枚举
export enum ChannelSaleStatus {
  All = '',       // 全部
  NotSync = 0,    // 未同步
  Pending = 1,    // 上架待审核
  Rejected = 2,   // 上架驳回
  OnSale = 3,     // 已上架
  Offline = 4,    // 下架
}

// 商品来源枚举
export enum ProductSource {
  SelfCreated = 0,     // 自建
  PublicProduct = 1,   // 公共商品库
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

// 商品搜索参数
export interface ProductSearch {
  MallID: number
  PageIndex: number
  PageSize: number
  ShopID?: number
  Name?: string
  Code?: string
  SkuCode?: string
  OnSaleStatus?: OnSaleStatus
  ChannelSaleStatus?: ChannelSaleStatus
  DeliveryChannelType?: number
  ChannelID?: number
  floor?: string
  OnlyLiveBroadcast?: boolean
  sf?: string  // 排序字段
  sd?: string  // 排序方向 asc/desc
}

// 商品信息
export interface Product {
  ID: number
  MallID: number
  ShopID: number
  Name: string
  Code: string
  MarketPrice: number
  Remark1: string
  RankByMall: number
  Rank: number
  OnSaleStatus: OnSaleStatus
  OnSaleTime: string
  CreateTime: string
  ProductSource: ProductSource
  ProductSource3TP: ProductSource3TP
  ChannelID: number
  GroupID: number
  PutawayStartTime: string
  PutawayEndTime: string
}

// 商品规格信息
export interface ProductSaleDesc {
  ID: number
  ProductID: number
  SkuCode: string
  PropertyValueNames: string
  StoreCount: number
  SaleCount: number
  IsDefault: boolean
  Status: number
}

// 商品规格价格信息
export interface ProductSpecExpense {
  ID: number
  ProductID: number
  ProductSpecID: number
  MarketPrice: number
  Price: number
  Points: number
  SumPrice: number
  CostPrice: number
}

// 商品分类映射
export interface ProductCategoryMap {
  ID: number
  ProductID: number
  CategoryID: number
  IsDisplayOnList: boolean
}

// 商品列表返回数据
export interface ProductDomain {
  Products: Product[]
  ProductSaleDescs: ProductSaleDesc[]
  ProductSpecExpenses: ProductSpecExpense[]
  PhotoUrls: { RID: number; Url: string }[]
  ProductExpands: ProductExpand[]
  ProductDeliveryChannels: ProductDeliveryChannel[]
  ProductCount: number
}

// 商品扩展信息
export interface ProductExpand {
  ProductId: number
  RejectReson: string
  OnlyLiveBroadcast: boolean
}

// 商品渠道信息
export interface ProductDeliveryChannel {
  ProductID: number
  SaleStatus: ChannelSaleStatus
  ThirdProductID: string
}

// 商户信息
export interface Shop {
  ID: number
  Name: string
}

// 商品渠道模型
export interface ProductChannelModel {
  ID: number
  Name: string
  GroupID: number
}

// 调整价格请求参数
export interface AdjustPriceRequest {
  MallID: number
  ProductID: number
  AdjustPriceInfoList: AdjustPriceInfo[]
}

// 调整价格信息
export interface AdjustPriceInfo {
  ProductSpecExpensesID: string
  SkuName: string
  Price: number
  Points: number
  SumPrice: number
  MarketPrice: number
}

// 批量改价请求参数
export interface BatchChangePriceRequest {
  mallID: number
  channelID: number
  scale: number
  scaleType: number  // 1: 积分比例, 2: 价格比例
}

// 更新会员权限请求参数
export interface UpdateVipRightsRequest {
  MallID: number
  ProductIDs: number[]
  MallCardLevels: string
  VIPCardLevels: string
}

// 商品显示/隐藏请求参数
export interface ProductDisplayRequest {
  MallID: number
  ProductIDs: number[]
  IsDisplayOn: boolean
}

// 商品审核请求参数
export interface ProductExamineRequest {
  MallID: number
  ProductIDs: number[]
  IsPass: boolean
  RejectReson: string
}

// 驳回原因请求参数
export interface RejctOnSaleRequest {
  ProductID: number
  RejectReson: string
  MallID: number
}

// 修改排序请求参数
export interface ChangeMallRankRequest {
  MallID: number
  ID: number
  RankByMall: number
}

// 抖音配置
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

// 会员卡等级配置
export interface MemberCardConfigModel {
  ID: number
  Title: string
}

// 商品权限
export interface ProductAuth {
  MallCardLevels: string
  VIPCardLevels: string
}

// 第三方商品导入参数
export interface Import3tpProductsRequest {
  ProductCategoryMapList: number[]
  isAllImport: boolean
  importSkuCount: number
  shopId: number
  mallId: number
  ProductSource3TP: ProductSource3TP
  skuIDList: string[]
}