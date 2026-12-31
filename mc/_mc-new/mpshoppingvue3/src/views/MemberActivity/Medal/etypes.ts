// 表单数据
export interface MedalFormData {
  id: number
  activityType: number
  name: string
  beginTime: string
  endTime: string
  joinType: number
  ruleType: number | number[]
  joinItems: JoinItem[]
  rules: any[]
  openBudget: boolean
  foldConfigList: number[]
  totalBudget: number
  remainBudget: number
  budgetDesc: string
}

// 参与项
export interface JoinItem {
  shopId?: number
  img?: string
  code?: string
  productId?: number
  productName?: string
  skuName?: string
  skuId?: string
  shopName?: string
  store?: number
  sumPrice?: number
}

// 商场勋章
export interface MallMedal {
  Id: number
  Name: string
}

// 勋章条件
export interface MedalCondition {
  id: number
  name: string
}

// 勋章规则
export interface MedalRule {
  ruleId?: number
  conditionList: MedalCondition[]
  conditionPrice: string
  promotionType: number
  money: string
  discount: string
  promotionLimit: string
  promotion: string
}

// 卡级
export interface CardLevel {
  ID: number
  Title: string
}

// 付费会员卡
export interface VipCard {
  Name: string
  CardLevelList: VipCardLevel[]
}

// 付费会员卡级
export interface VipCardLevel {
  ID: number
  CardLevelName: string
}

// 卡级条件
export interface CardLevelCondition {
  id: number
  name: string
  isPro: boolean
  title: string
}

// 卡级规则
export interface CardLevelRule {
  conditionPrice: string
  promotionType: number
  money: string
  discount: string
  promotionLimit: string
  promotion: string
}

// 卡级列表项
export interface CardLevelListItem {
  ruleId?: number
  conditionList: CardLevelCondition[]
  ruleList: CardLevelRule[]
}

// 活动类型枚举
export enum ActivityType {
  Medal = 1, // 勋章优惠
  MemberCard = 2 // 会员卡级优惠
}

// 参与类型枚举
export enum JoinType {
  Product = 1, // 按商品
  Shop = 2 // 按业态/商户选择
}

// 活动规则类型枚举
export enum RuleType {
  MedalRight = 1, // 勋章权益
  MedalDiscount = 2, // 勋章优惠
  MedalBoth = 3, // 勋章权益+优惠
  StepDiscount = 4, // 阶梯满减
  CycleDiscount = 5 // 循环满减
}

// 优惠类型枚举
export enum PromotionType {
  Money = 1, // 优惠
  Discount = 2 // 打折
}

// 优惠叠加配置枚举
export enum FoldConfig {
  MoneyOffAndMember = 201, // 满减与会员权益优惠
  CouponAndMember = 202, // 券与会员权益优惠
  MedalAndMember = 203, // 勋章与会员权益优惠
  SeckillAndMember = 204, // 秒杀与会员权益优惠
  GroupAndMember = 205, // 拼团与会员权益优惠
  PointsCashAndMember = 206 // 积分抵现与会员权益优惠
}

// 同期数据
export interface SamePeriodData {
  ShopIDList?: number[]
  ProductList?: ProductItem[]
}

// 商品项
export interface ProductItem {
  ShopID: number
  SkuID: string
}

// 活动详情响应
export interface MedalActivityDetail {
  Name: string
  ActivityType: number
  JoinType: number
  FoldConfigList?: number[]
  RemainBudget: number
  TotalBudget: number
  OpenBudget: boolean
  BudgetDesc: string
  BeginTime: string
  EndTime: string
  RuleType: number
  ItemDtos: ItemDto[]
  RuleDtos: RuleDto[]
}

// 商品DTO
export interface ItemDto {
  Url: string
  ProductCode: string
  ProductId: number
  ProductName: string
  SkuName: string
  SkuId: string
  ShopId: number
  ShopName: string
  Store: number
  SumPrice: number
}

// 规则DTO
export interface RuleDto {
  RuleId: number
  ConditionList: ConditionDto[]
  ConditionPrice: string
  PromotionType: number
  Promotion: string
  PromotionLimit: string
  RuleList?: SubRuleDto[]
}

// 条件DTO
export interface ConditionDto {
  Id: number
  Name: string
  IsPro: boolean
  Title: string
}

// 子规则DTO
export interface SubRuleDto {
  ConditionPrice: string
  PromotionType: number
  Promotion: string
  PromotionLimit: string
}

// 卡级模型
export interface CardLevelModel {
  MallCardLevelList: CardLevel[]
  MemberCardConfig: VipCard
}

// 商户项
export interface ShopItem {
  ID: number
  Name: string
  Logo: string | null
  HasPasswordForVerify: boolean
  TypeID: number
}

// 业态项
export interface BusinessType {
  ID: number
  Name: string
}