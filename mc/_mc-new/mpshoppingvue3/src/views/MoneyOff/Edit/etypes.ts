// 满减类型枚举
export enum MoneyOffType {
  FullMoney = 1, // 满额立减
  FullQuantity = 2 // 满件立减
}

// 参与方式枚举
export enum MoneyOffJoinMode {
  Shop = 1, // 按商户
  Product = 2 // 按商品
}

// 参与类型枚举
export enum MoneyOffJoinType {
  AllShop = 1, // 全部商户
  PartShop = 2, // 按业态/商户选择
  ApplyProduct = 3 // 选择商品
}

// 优惠规则类型枚举
export enum DiscountRuleType {
  DiscountAmount = 1, // 阶梯满减
  DiscountRate = 2 // 循环满减
}

// 优惠类型枚举
export enum DiscountType {
  DiscountAmount = 1, // 订单优惠
  DiscountRate = 2 // 订单打折
}

// 满减活动详情接口
export interface MoneyOffGetListModel {
  ID: number
  MallID: number
  Name: string
  MoneyOffType: number
  BeginTime: string
  EndTime: string
  OpenBudget: boolean
  TotalBudget: number
  RemainBudget: number
  ShopRemainBudget: number
  BudgetDesc: string
  MoneyOffDiscountList: MoneyOffDiscountItem[]
  // 表单临时属性
  dateRange?: string[]
}

// 满减优惠项
export interface MoneyOffDiscountItem {
  UniqueCode: string
  JoinMode: number
  JoinType: number
  IsCrossShop: boolean
  Items?: MoneyOffDiscountSubItem[]
  DiscountRuleType: number
  DiscountRuleList?: DiscountRule[]
  MoneyOffBudgetList?: MoneyOffBudget[]
}

// 满减优惠子项（商户或商品）
export interface MoneyOffDiscountSubItem {
  ShopId?: number
  ShopName?: string
  ProductId?: number
  ProductCode?: string
  ProductName?: string
  PropertyValueIds?: string
  PropertyValueNames?: string
  PhotoFullUrl?: string
  StoreCount?: number
  SumPrice?: number
}

// 优惠规则
export interface DiscountRule {
  SatisfyAmount: number
  DiscountType: number
  Discount: number
  LimitAmount?: number
}

// 商户预算
export interface MoneyOffBudget {
  ID?: number
  ShopID: number
  TotalBudget: number
  RemainBudget: number
}

// 保存请求
export interface SaveMoneyOffRequest {
  ID?: number
  MallID: number
  MoneyOffType: number
  Name: string
  BeginTime: string
  EndTime: string
  OpenBudget: boolean
  TotalBudget?: number
  BudgetDesc?: string
  MoneyOffDiscountList: MoneyOffDiscountItem[]
  Status?: number
  IsOnline?: boolean
}