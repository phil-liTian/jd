export interface GroupActivityModel {
  ID: number
  Name: string
  STime: string
  ETime: string
  Rank: number
  GroupOrderCount: number
  GroupPeopleCount: number
  TotalPrice: number
  TotalPoints: number
  GAType: GAType
  IsOnLine: boolean
}

export enum GAType {
  GeneralGroup = 1,
  LadderGroup = 2
}

export interface GroupSetting {
  ID: number
  IsDisplayIndex: boolean
  Title: string
  SubTitle: string
}

export interface SearchForm {
  Name?: string
  DateRange?: string[]
  StartTime?: string
  EndTime?: string
  LineStatus?: number
  GAType?: number
}

export interface PaginationParams {
  PageIndex: number
  PageSize: number
  MallID?: number
}