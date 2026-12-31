export interface DownLoadModel {
  ID: number
  DownLoadType: DownLoadTypeEnum
  DownLoadStatus: DownLoadStatusEnum
  CreateTime: string
  UpdateTime: string
  ExportInTime: string
  ExportEndTime: string
  MallName: string
  ShopName: string
  Desc: string
  UID: number
  UName: string
  DownloadUrl: string
  CostTime: number
}

export enum DownLoadTypeEnum {
  All = 0,
  OrderList = 1,
  ReconciliationList = 2,
  ReturnOrderList = 3,
  GroupOrderList = 4,
  GroupReturnOrderList = 5,
  ShopList = 6,
  ThreeFiveFriendsRecord = 220,
  ToastBlessingRecord = 221
}

export enum DownLoadStatusEnum {
  All = 0,
  Queuing = 1,
  Exporting = 2,
  ExportSuccess = 3,
  Failure = 4,
  Expired = 5
}

export interface SearchForm {
  DownLoadType?: number
  CreateTimeBegin?: string
  CreateTimeEnd?: string
  DownLoadStatus?: number
  MallID?: number
  ShopID?: number
  GroupID?: number
}

export interface PaginationParams {
  PageIndex: number
  PageSize: number
  MallID?: number
  ShopID?: number
  GroupID?: number
}

export interface PageResponse {
  DownLoads: DownLoadModel[]
  Page: string
}