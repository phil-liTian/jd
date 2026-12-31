import { DisActivityType } from '@/views/DisActivity/Index/etypes'

// 重新导出枚举，供其他模块使用
export { DisActivityType }
export enum CommissionType {
  None = 0,
  ByRate = 1, // 按比例
  ByAmount = 2, // 按金额
}
// 分销活动实体
export interface DistributionActivity {
  ID: number
  MallID: number
  Name: string
  STime: string
  ETime: string
  DisActivityType: DisActivityType
  CommissionType: CommissionType
  TotalCap: number
  UserCap: number
  TotalIncome: number
}

// 分销商品项
export interface DItemModel {
  ID: number
  MallID: number
  ShopID: number
  ShopName: string
  ProductID: number
  ProductName: string
  ProductCode: string
  PropertyValueNames: string
  PropertyValueIds: string
  ProductSpecID: number
  PhotoUrl: string
  PhotoFullUrl: string
  SumPrice: number
  StoreCount: number
  ChannelID: number
  ChannelName: string
  DItemRate: number | undefined
  DItemAmount: number | undefined
  IsJoined: boolean
  ShopStatus?: number
}

// 商户信息
export interface Shop {
  ID: number
  Name: string
}

// 分销活动保存请求
export interface DActivitySaveRequest {
  Activity: DistributionActivity
  Items: DItemModel[]
}

// 分销商品列表请求
export interface DItemListRequest {
  MallID: number
  ID: number
  postDataList?: string
  CommissionType: CommissionType
  ReadOnly: boolean
}

// 分销商品列表查询请求
export interface GetDisProductSpecRequest {
  MallID: number
  keyword?: string
  isInit?: boolean
  DisActivityType?: DisActivityType
  STime?: string
  ETime?: string
  shopId?: number
  pageIndex: number
  pageSize: number
}

// 基础请求
export interface DisBaseRequest {
  MallID: number
  ID: number
}

// 分销配置
export interface DistributionConfig {
  ID: number
  MallID: number
  BindingType: number
  SelfBuyingBrokerage: boolean
}