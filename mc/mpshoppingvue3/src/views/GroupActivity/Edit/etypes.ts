export interface GroupDetailModel {
  ID: number
  MallID: number
  Name: string
  TimeRange?: string[]
  STime?: string
  ETime?: string
  Rank: number
  Day: number
  Hour: number
  Minute: number
  GAType: GAType
  GroupLadder: GroupLadderModel[]
  IsPublic: boolean
  IsAutoFull: boolean
  AutoGroupType: AutoGroupType
  AutoNumber: number
  IsParentDisCount: boolean
  LimitType: GroupLimitType
  TimeLimitType: GroupTimeLimit
  LimitDays: number
  JoinTypeList: number[]
  StockReleaseType: number
  GroupItems: GroupItemsDetailModel[]
}

export interface GroupItemsDetailModel {
  ID: number
  ProductID: number
  ProductCode: string
  ProductName: string
  SpecID: number
  PropertyValueIds: string
  PropertyValueNames: string
  PhotoUrl: string
  PhotoFullUrl: string
  MarketPrice: number
  StoreCount: number
  GroupStock: number
  Rank: number
  GroupLadderItems: GroupLadderItemModel[]
  ShopName: string
  ShopStatus?: number
}

export interface GroupItemModel {
  ProductID: number
  ProductCode: string
  ProductName: string
  SpecID: number
  PropertyValueIds: string
  PropertyValueNames: string
  PhotoUrl: string
  PhotoFullUrl: string
  MarketPrice: number
  StoreCount: number
  GroupStock: number
  Rank: number
  ShopName: string
  ShopStatus?: number
  GroupLadderItems: GroupLadderItemModel[]
  ItemID?: number
  ItemType?: number
  PutInId?: number
  PutInItemId?: number
  IsJoin?: boolean
}

export interface GroupLadderModel {
  Size: number
}

export interface GroupLadderItemModel {
  ID?: number
  GroupPrice: number
  Price: number
  Points: number
  GLItemType: GLItemType
}

export enum GAType {
  GeneralGroup = 1,
  LadderGroup = 2
}

export enum AutoGroupType {
  AllGroup = 1,
  NumberlimitGroup = 2
}

export enum GroupLimitType {
  NoLimit = 0,
  NewMember = 1
}

export enum GroupTimeLimit {
  Day = 1,
  Activity = 2
}

export enum JoinType {
  Owner = 1,
  Member = 2
}

export enum GLItemType {
  GroupPrice = 1,
  LeaderPrice = 2
}

export interface ProductSearchForm {
  keyword: string
  mallId: number
  shopId: number
  STime: string
  ETime: string
  pageIndex: number
  pageSize: number
}

export interface GroupSettingModel {
  ID: number
  IsDisplayIndex: boolean
  Title: string
  SubTitle: string
}

export interface ShopModel {
  ID: number
  Name: string
}