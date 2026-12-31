// 搜索表单类型
export interface SearchForm {
  name?: string
  code?: string
  skuCode?: string
  status?: number
  isNeedReservation?: number
  channelSaleStatus?: number
  onSaleStatus?: number
  onlyLiveBroadcast?: boolean
  mallId?: number
  shopId?: number
  groupId?: number
  pageIndex?: number
  pageSize?: number
}

// 商品列表项类型
export interface ProductItem {
  id: number
  name: string
  code: string
  imageUrl: string
  price: number
  status: number
  statusText: string
  isNeedReservation: boolean
  categoryName: string
  categoryId: number
  createTime: string
  mallId: number
  shopId: number
  groupId: number
  onlyLiveBroadcast?: boolean
  douyinStatus?: number
  douyinStatusText?: string
}

// 税率配置表单类型
export interface TaxForm {
  productId: number
  shopId: number
  taxCategoryCode?: string
  taxProductCode?: string
  tax?: number
  vatTax?: number
  banTax?: boolean
}

// 商品分类类型
export interface CategoryItem {
  id: number
  name: string
  parentId: number
  level: number
}

// 门店类型
export interface ShopItem {
  id: number
  name: string
}

// 商品状态枚举（普通商品）
export enum ProductStatus {
  OffShelf = 0,
  OnShelf = 1,
  Deleted = -1,
}

// 抖音商品状态枚举
export enum DouYinStatus {
  NotSynced = 0,
  PendingReview = 1,
  ReviewRejected = 2,
  OnShelf = 3,
  OffShelf = 4,
}
