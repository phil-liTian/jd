// 搜索表单
export interface SearchForm {
  MallID: number
  ActivityStartDate: string
  ActivityEndDate: string
  SCOnlineStatus: number | string
  RefTypeTable: number
  RefType?: number
  IsOnline?: boolean
  PageIndex: number
  PageSize: number
}

// 优惠券详情
export interface SCDiscountCouponModel {
  ID: number
  CouponName: string
  CouponCode: string
  CouponType: number
}

// 秒杀详情
export interface SCSecKillModel {
  ID: number
  Name: string
  BeginTime: string
  EndTime: string
}

// 拼团详情
export interface SCGroupModel {
  ID: number
  Name: string
  STime: string
  ETime: string
}

// 满减详情
export interface SCMoneyOffModel {
  ID: number
  Name: string
  BeginTime: string
  EndTime: string
}

// 勋章详情
export interface SCMedalModel {
  ID: number
  Name: string
  BeginTime: string
  EndTime: string
}

// 积分抵现详情
export interface SCPointsCashModel {
  ID: number
  Name: string
  StartTime: string
  EndTime: string
}

// 补差活动列表项
export interface SCActivityItem {
  ID: number
  RefType: number
  RefID: number
  ActivityStartTime: string
  ActivityEndTime: string
  IsOnline: boolean
  SCDiscountCouponModel?: SCDiscountCouponModel
  SCSecKillModel?: SCSecKillModel
  SCGroupModel?: SCGroupModel
  SCMoneyOffModel?: SCMoneyOffModel
  SCMedalModel?: SCMedalModel
  SCPointsCashModel?: SCPointsCashModel
}

// 补差引用项
export interface SCRefListModel {
  RefID: number
  RefName: string
}