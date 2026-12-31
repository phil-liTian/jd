export interface SearchForm {
  name?: string
  keyword?: string
  shopID?: number
  activityDate?: string
  activityType?: number
  classify?: number
  pageIndex?: number
  pageSize?: number
  mallID?: number
}

export interface SeckillItem {
  id: number
  productID: number
  productCode: string
  productName: string
  specID: number
  propertyValueIds?: string
  propertyValueNames?: string
  photoUrl?: string
  photoFullUrl?: string
  storeCount: number
  seckillStock: number
  marketPrice: number
  seckillPrice: number
  price: number
  points: number
  rank: number
  shopName?: string
  shopStatus?: number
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
  isOnline?: boolean
  auditStatus?: number
  totalSeckillPrice?: number
  payedOrderCount?: number
  shopID?: number
  shopName?: string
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
  openMallAudit: boolean
}

export interface Pagination {
  pageIndex: number
  pageSize: number
  totalCount: number
}

export interface Shop {
  id: number
  name: string
}