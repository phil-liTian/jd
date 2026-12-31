// 邀请记录列表项
export interface InviteRecordItem {
  UID: string
  Name: string
  Moblie: string
  InviteTime: string
  InviteeUID: string
  Invitee: string
  InviteeMoblie: string
  OrderNum: number
  TotalAmount: number
  ID?: number
}

// 邀请记录详情项
export interface InviteDetailItem {
  OrderNo: string
  OrderTime: string
  ProductName: string
  Quantity: number
  TotalAmount: number
  IsRefund: boolean
  RefundAmount: number
}

// 分享配置
export interface ShareConfig {
  MallID: number
  Title: string
  Content: string
  Photo: string
}

// 搜索表单
export interface SearchForm {
  mallId: number
  inviterMoblie: string
  inviterID: string
  inviteeMoblie: string
  inviteeID: string
  pageIndex: number
  pageSize: number
}

// 页面结果
export interface PageResult<T> {
  Data: T[]
  Count: number
}

// API响应
export interface ApiResponse<T = any> {
  Code: number
  Data: T
  Message: string
}