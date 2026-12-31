// 积分抵现列表项
export interface PointsCashListItem {
  ID: number
  Name: string
  StartTime: string
  EndTime: string
  RemainBudget: number
  TotalBudget: number
  OpenBudget: boolean
  JoinType: number
  ShopList: string[]
  RuleDesc: string
  IsOnline: boolean
}

// 卡等级配置
export interface CardLevelConfig {
  CardLevelID: number
  IsPlus: boolean
  RatePoints: number | null
  RateMoney: number | null
}

// 卡等级列表项
export interface CardLevelListItem {
  cardLevelId: number
  name: string
  ratePoints: number | null
  rateMoney: number | null
  isPlus: boolean
}

// 比例表单
export interface RateForm {
  mallId: number
  rateMoney: number | null
  ratePoints: number | null
  cardRateList: CardLevelConfig[]
}

// 商场卡等级响应
export interface MallCardLevelModel {
  MallCardLevelList: {
    ID: number
    Title: string
  }[]
  MemberCardConfig: {
    Name: string
    CardLevelList: {
      ID: number
      CardLevelName: string
    }[]
  }
}

// 配置响应
export interface ConfigResponse {
  RateMoney: string
  RatePoints: string
  CardRateList: CardLevelConfig[]
}