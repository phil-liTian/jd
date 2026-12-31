// 搜索表单类型
export interface SearchForm {
  Name?: string
  ProvinceID?: number
  CityID?: number
  DistrictID?: number
  SendTime?: number
  BaoYou?: number
  Status?: number
  KeyWords?: string
  MallID?: number
  ShopID?: number
  GroupID?: number
  PageIndex?: number
  PageSize?: number
}

// 运送方式枚举
export enum TransportFormType {
  Express = 1,
  EMS = 2,
  General = 3,
  JDSend = 4,
  JDProduct = 5
}

// 运费承担类型枚举
export enum ShoulderFreightType {
  CustomFreight = 1,
  SellersShoulderFreight = 2
}

// 满额包邮类型枚举
export enum SatisfyPinkageType {
  SalePrice = 1,
  DiscountPrice = 2,
  None = 0
}

// 运费模板状态枚举
export enum Status {
  Normal = 1,
  Freezed = 0,
  Deleted = -1
}

// 运费模板项类型
export interface DeliverTemplateItem {
  ID: number
  Name: string
  Province: string
  City: string
  District: string
  ProvinceID: number
  CityID: number
  DistrictID: number
  SendTime: number
  ShoulderFreightType: number
  SatisfyPinkageType: number
  TransportFormTypeList: number[]
  Status: number
  CreateTime: string
  MallID: number
  ShopID: number
  GroupID: number
  DetailList?: DeliverTemplateDetail[]
}

// 运费模板详情类型
export interface DeliverTemplateDetail {
  ID: number
  DeliverTemplateID: number
  AreaIds: number[]
  AreaNames: string
  // 新增字段，用于分别存储城市ID和区县ID
  CityIds?: number[]  // 城市ID数组
  DistrictIds?: number[]  // 区县ID数组
  TransportFormType: number
  FirstNumber: number
  FirstAmount: number
  NextNumber: number
  NextAmount: number
  SatisfyPinkage?: number
}

// 运费模板表单类型
export interface DeliverTemplateForm {
  ID: number
  Name: string
  ProvinceID: number
  CityID: number
  DistrictID: number
  SendTime: number
  DeliverTemplateType: number
  ShoulderFreightType: number
  SatisfyPinkageType: number
  Status: number
  MallID: number
  ShopID: number
  GroupID: number
  TierType?: number // 层级类型：1=公共(PCL), 2=自有(标准)
  TransportFormTypeList: number[]
  DetailList: DeliverTemplateDetail[]
  Description?: string
  IsJDProductDeliverTemplate?: boolean
}

// 省份类型
export interface Province {
  ID: number
  Name: string
}

// 城市类型
export interface City {
  ID: number
  Name: string
  ProvinceID: number
}

// 区县类型
export interface District {
  ID: number
  Name: string
  CityID: number
}

// 提货时段配置类型
export interface PickUpPreTime {
  ID: number
  MallID: number
  ShopID?: number
  GroupID?: number
  EarliestTime: string
  LatestTime: string
  LongestPeriod?: number
  ShortestInterval?: number
}

// 自提点类型
export interface PickUpPoint {
  ID: number
  PID: number
  CID: number
  DID: number
  Address: string
  PText?: string
  CText?: string
  AText?: string
  MallID: number
  ShopID: number
  GroupID: number
}

// 自提点表单类型
export interface PickUpPointForm {
  ID: number
  ProvinceID: number
  CityID: number
  DistrictID: number
  Address: string
  MallID: number
}

// 分页响应类型
export interface PageResponse<T> {
  Data: T[]
  Total: number
  PageIndex: number
  PageSize: number
}