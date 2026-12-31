// 活动表单
export interface ActivityForm {
  id: number
  mallId: number
  name: string
  startTime: string
  endTime: string
  joinType: number
  shopIDList: number[]
  openBudget: boolean
  totalBudget: string
  remainBudget: string
  budgetDesc: string
  rateMoney: string
  ratePoints: string
  discountRate: number | null
  singleOrderMax: number | null
  singleDayMax: number | null
  activityMax: number | null
  dailyLimit: number | null
  activityLimit: number | null
  orderThreshold: number | null
  foldConfigList: string[]
  cardLevelConfig: any[]
}

// 调整预算表单
export interface AdjustBudgetForm {
  id: number
  adjustType: number
  adjustBudget: number
  mallId: number
}

// 活动详情响应
export interface ActivityInfoResponse {
  Name: string
  BudgetDesc: string
  ActivityLimit: number
  ActivityMax: number
  CardLevelConfig: any[]
  DailyLimit: number
  DiscountRate: number
  EndTime: string
  FoldConfigList: string[]
  JoinType: number
  OpenBudget: boolean
  OrderThreshold: number
  RateMoney: number
  RatePoints: number
  RemainBudget: number
  ShopIDList: number[]
  SingleDayMax: number
  SingleOrderMax: number
  StartTime: string
  TotalBudget: number
}

// 卡等级列表项
export interface CardLevelListItem {
  cardLevelId: number
  name: string
  ratePoints: string
  rateMoney: string
  isPlus: boolean
}