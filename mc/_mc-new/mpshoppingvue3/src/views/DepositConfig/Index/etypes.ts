export interface Shop {
  ID: number
  Name: string
}

export interface DepositConfigDto {
  ID: number
  ShopName?: string
  ShopID: number
  MallID: number
  EffectTime: number
  OverTimeDesc?: string
  DepositDesc?: string
  Updator?: string
  UpdateTime?: string
  ExpressWay: number
  BillTime: number
  BillType: number
  RecycleTime: number
  RecycleType: number
  RenewTime: number
  RenewType: number
  Desc: string
  Items?: DepositItem[]
}

export interface DepositItem {
  UniqueID?: string
  Name: string
  Intro: string
  Desc: string
  Photo: string
  PhotoWidth?: number
  PhotoHeight?: number
  UnitFee: string
  FreeDuration?: string
  Sort?: number
  Type?: number
}

export interface GetDepositConfigListRequest {
  PageIndex: number
  PageSize: number
  MallID: number
  ShopID: number
}

export interface GetDepositConfigListResponse {
  TotalCount: number
  DepositConfigDtos: DepositConfigDto[]
}

export enum DateTimePeriodType {
  Day = 1,
  Week = 2,
  Mouth = 3,
  YEAR = 4
}

export enum ExpressWayEnum {
  Shunfeng = 1,
  JD = 2
}