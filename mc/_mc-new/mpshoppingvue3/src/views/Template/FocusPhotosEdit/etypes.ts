/**
 * 跳转页面类型枚举
 * 对应 ShoppingMall_DataDict.TargetPageTypeDict
 */
export enum TargetPageType {
  /** 列表 */
  List = 1,
  /** 详情 */
  Detail = 2,
  /** HTML页面 */
  WebView = 3,
}

/**
 * 活动类型枚举
 * 对应 ShoppingMall_DataDict.ActivityTypeDict
 */
export enum ActivityType {
  
  /** 优惠活动 */
  Discount = 1,
  /** 秒杀活动 */
  Seckill = 2,
  /** 拼团活动 */
  Group = 3,
  /** 分销活动 */
  Distribution = 4,
}

/**
 * 滚动屏类型
 */
export enum FocusPhotosType {
  /** 首页滚动屏 */
  Index = 1,
  /** 搜索页推荐位 */
  Search = 3,
}

/**
 * 照片信息
 */
export interface PhotoInfo {
  /** 活动名称 */
  ActivityName: string
  /** 活动ID */
  ActivityID: number
  /** 类型 */
  Type: number
  /** 图片地址 */
  Photo: string
  /** 跳转URL */
  Url: string
  /** 开始时间 */
  StartTime: string
  /** 结束时间 */
  EndTime: string
  /** 内容 */
  Content: string
  /** Web图片路径 */
  PhotoForWeb: string
  /** 跳转页面类型 */
  TargetPageType: number
  /** 是否需要登录 */
  NeedLogin: boolean
  /** 排序权重 */
  Rank: number
  /** 下线时间 */
  OfflineTime: string
  /** 分类ID */
  CategoryID: number
}

/**
 * 滚动屏实体
 */
export interface FocusPhotos {
  ID: number
  MallID: number
  PhotoInfoList: PhotoInfo[]
}

/**
 * 滚动屏分类返回结果
 */
export interface FocusPhotosCategory {
  FocusPhotoEntity: FocusPhotos
  CustomerCategoryList: CustomerCategory[]
}

/**
 * 客户分类
 */
export interface CustomerCategory {
  ID: number
  Name: string
}

/**
 * 商品信息
 */
export interface Product {
  ID: number
  Code: string
  Name: string
  MarketPrice: number
  Price: number
  ShopID: number
  Url?: string
  StartTime?: string
  EndTime?: string
  Content?: string
}

/**
 * 照片信息
 */
export interface Photo {
  RID: number
  Url: string
}

/**
 * 商品列表返回结果
 */
export interface ProductDomain {
  Products: Product[]
  ProductCount: number
  PhotoUrls: Photo[]
}

/**
 * 跳转页面类型选项
 */
export const targetPageTypeOptions = [
  { value: TargetPageType.List, label: '列表' },
  { value: TargetPageType.Detail, label: '详情' },
  { value: TargetPageType.WebView, label: 'HTML页面' },
]

/**
 * 活动类型选项
 */
export const activityTypeOptions = [
  {value:92,label:"商家商品"},
  // { value: ActivityType.Discount, label: '优惠活动' },
  // { value: ActivityType.Seckill, label: '秒杀活动' },
  // { value: ActivityType.Group, label: '拼团活动' },
  // { value: ActivityType.Distribution, label: '分销活动' },
]