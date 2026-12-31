export interface Shop {
  ID: number
  Name: string
}

export interface DepositConfigDto {
  ID: number
  ShopID: number
  MallID: number
  EffectTime: number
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

export enum DateTimePeriodType {
  Day = 1,
  Week = 2,
  Mouth = 3,
  YEAR = 4
}