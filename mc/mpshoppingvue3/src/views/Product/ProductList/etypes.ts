// 商品状态
export enum ProductStatus {
  Normal = 1,
  Freezed = 2,
  Deleted = 3
}

// 上架状态
export enum OnSaleStatus {
  None = 0,
  ApplyOnSale = 1,
  OnSale = 3,
  Offline = 4,
  RejectOnSale = 5
}

// 抖音上架状态
export enum ChannelSaleStatus {
  None = 0,
  SyncWait = 1,
  SyncAudit = 2,
  SyncReject = 3,
  SyncSuccess = 4,
  OffSale = 5
}

// 商品来源
export enum ProductSource3TP {
  Fulu = 1,
  RMIS = 2
}

// 配送方式
export enum DeliverType {
  None = 0,
  Coupon = 1,
  Entity = 2
}

// 配送渠道状态
export enum DeliveryChannelStatus {
  None = 0,
  SyncWait = 1,
  SyncAudit = 2,
  ApprovalFail = 3,
  Delivering = 4,
  OffSale = 5
}

// 搜索表单数据
export interface ProductSearchForm {
  mallID?: number
  shopID?: number
  deliveryChannelType?: number
  onSaleStatus?: number
  needBooking?: string
  status?: number
  name?: string
  code?: string
  skuCode?: string
  channelSaleStatus?: number
  onlyLiveBroadcast?: string
  pageIndex: number
  pageSize: number
  groupId?: number
  sf?: string
  sd?: string
  sortField?: string
  sortOrder?: string
}

// 商品规格信息
export interface ProductSpecInfo {
  ID: number
  ProductID: number
  PropertyValueNames: string
  Price: number
  Points?: number
  StoreCount: number
  SaleCount: number
  Status: number
  IsDefault?: boolean
}

// 商品规格价格信息
export interface ProductSpecExpenses {
  ID: number
  ProductID: number
  ProductSpecID: number
  Price: number
  Points?: number
  SumPrice?: number
  CostPrice?: number
}

// 商品扩展信息
export interface ProductExpand {
  ProductId: number
  Tax: number
  TaxCategoryCode: string
  TaxProductCode: string
  BanTax: boolean
  VATTax: number
  OnlyLiveBroadcast?: boolean
  RejectReson?: string
}

// 商品配送渠道信息
export interface ProductDeliveryChannel {
  ProductID: number
  SaleStatus: number
  ThirdProductID?: string
  OnSaleTime?: string
  OffSaleTime?: string
}

// 商品信息
export interface ProductInfo {
  ID: number
  Name: string
  Code: string
  ShopID: number
  MallID: number
  MarketPrice: number
  OnSaleStatus: number
  Status: number
  CreateTime: string
  OnSaleTime: string
  Rank: number
  ProductSource3TP: number
  DeliverType: number
  Remark1: string
}

// 商品图片
export interface ProductPhoto {
  RID: number
  Url: string
}

// 商品域数据
export interface ProductDomain {
  Products: ProductInfo[]
  ProductSaleDescs: ProductSpecInfo[]
  PhotoUrls: ProductPhoto[]
  ProductExpands?: ProductExpand[]
  ProductDeliveryChannels?: ProductDeliveryChannel[]
  ProductSpecExpenses?: ProductSpecExpenses[]
  ProductCount: number
}

// 调整价格信息
export interface AdjustPriceInfo {
  ProductSpecExpensesID: number
  SkuName: string
  Price: number
  Points: number
}

// 调整价格请求
export interface AdjustPriceRequest {
  mallID: number
  productID: number
  AdjustPriceInfoList: AdjustPriceInfo[]
}

// 税率配置
export interface TaxConfig {
  tax: number
  taxCode: string
  pCode: string
  vatTax: number
  banTax: boolean
}

// 更新排序请求
export interface UpdateRankRequest {
  productId: number
  shopId: number
  mallId: number
  rank: number
}

// 更新库存请求
export interface UpdateStoreCountRequest {
  specID: number
  storeCount: number
  mallID: number
  groupId?: number
}

// 保存税率请求
export interface SaveTaxRequest {
  productId: number
  tax: string
  taxCategoryCode: string
  taxProductCode: string
  banTax: boolean
  shopId: number
  vatTax: string
}

// 更新上架状态请求
export interface UpdateOnSaleStatusRequest {
  shopID?: number
  id?: number
  status?: number
  groupId?: number
  MallID?: number
  ProductIDs?: number[]
  BatchOnSaleStatus?: number
}

// 批量更新上架状态请求
export interface UpdateOnSaleStatusBatchRequest {
  shopID?: number
  MallID?: number
  ProductIDs?: number[]
  BatchOnSaleStatus?: number
  groupId?: number
}

// 商品状态修改请求
export interface ProductChangeStatusRequest {
  shopID?: number
  id?: number
  status?: number
  groupId?: number
}

// 获取规格信息请求
export interface SpecInfoRequest {
  mallID: number
  productID: number
  shopID?: number
  isMall?: boolean
}

// 调整售价规格信息
export interface GetPubSpecInfoByProductIDModel {
  ProductSpecExpensesID: number
  SkuName: string
  MarketPrice: number
  CostPrice: number
  SumPrice: number
  Price: number
  Points: number
}

// 获取商户列表请求
export interface GetShopsRequest {
  mallId: number
  includeGroup?: boolean
}

// 获取渠道列表请求
export interface ChannelListRequest {
  pageSize?: number
}