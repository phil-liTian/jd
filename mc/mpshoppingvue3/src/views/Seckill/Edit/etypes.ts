export interface SearchForm {
  name?: string
  keyword?: string
  shopID?: number | string
  activityDate?: string
  activityType?: number
  classify?: number
  pageIndex?: number
  pageSize?: number
}

export interface SeckillItem {
  ID: number
  ProductID: number
  ProductCode: string
  ProductName: string
  SpecID: number
  PropertyValueIds?: string
  PropertyValueNames?: string
  PhotoUrl?: string
  PhotoFullUrl?: string
  StoreCount: number
  SeckillStock: number
  MarketPrice: number
  SeckillPrice: number
  Price: number
  Points: number
  Rank: number
  ShopName?: string
  ShopStatus?: number
}

export interface SeckillItemModel extends SeckillItem {
  itemModels?: SeckillItem[]
}

export interface Seckill {
  id: number
  mallID: number
  name: string
  activityType: number
  beginTime?: string
  endTime?: string
  activityDate?: string
  period?: number
  rank: number
  stockReleaseType: boolean
  openedPT?: boolean
  partTimeList?: number[]
  openedDPT?: boolean
  dptList?: DPT[]
  itemModels?: SeckillItem[]
}

export interface DPT {
  timeBegin: string
  timeEnd: string
}

export interface SeckillSetting {
  id: number
  isDisplayIndex: boolean
  openShopSetting: boolean
  openAudit: boolean
}

export interface Pagination {
  pageIndex: number
  pageSize: number
  totalCount: number
}

export interface Shop {
  ID: number
  Name: string
}