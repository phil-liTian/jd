// 补差优惠项类型
export enum RefType {
  None = 0,
  /** 优惠券 */
  DiscountCoupon = 1,
  /** 秒杀 */
  SecKill = 2,
  /** 满减 */
  MoneyOff = 3,
  /** 拼团 */
  Group = 4,
  /** 勋章 */
  Medal = 5,
  /** 积分抵现 */
  PointsCash = 6,
  /** 会员权益 */
  Member = 7,
}

// 补差比例类型
export enum SCRateType {
  None = 0,
  /** 按商场统一补差比例 */
  ByMall = 1,
  /** 按商户分别设置比例 */
  ByShop = 2,
  /** 按商品规格分别设置比例 */
  BySku = 3,
  /** 按商户或商品规格分别设置比例 */
  ByShopAndSku = 4,
}

// 补差引用项
export interface SCRefListModel {
  RefID: number
  RefName: string
}

// 补差商户比例配置
export interface SCRefShopModel {
  ID: number
  Name: string
  Rate: number
  IsNew: boolean
}

// 补差SKU比例配置
export interface SCRefSkuModel {
  ShopID: number
  ShopName: string
  ProductName: string
  ProductID: number
  PropertyValueIds: string
  PropertyValueNames: string
  Rate: number
  Photo: string
  SumPrice: number
  SeckillPrice: number
  GroupPriceDesc: string
  IsNew: boolean
}

// 补差商户/SKU比例响应
export interface SCRefShopResponse {
  SCRefShopList: SCRefShopModel[]
  SCRefSkuList: SCRefSkuModel[]
}

// 商户补差比例（保存用）
export interface SCShopRate {
  ID: number
  Name: string
  Rate: number
}

// SKU补差比例（保存用）
export interface SCSkuRate {
  ShopID: number
  PropertyValueIds: string
  Rate: number
}

// 编辑表单
export interface SCActivityEditForm {
  ID: number
  MallID: number
  RefType: number
  RefID: number
  ActivityStartTime: string
  ActivityEndTime: string
  SCRateType: number
  SCMallRate: number
  SCShopRateList: SCShopRate[]
  SCSkuRateList: SCSkuRate[]
}

// 获取补差商户/SKU列表请求
export interface SCRefShopRequest {
  ID: number
  MallID: number
  RefType: number
  RefID: number
  DefaultRate: number
  SCRateType: number
}