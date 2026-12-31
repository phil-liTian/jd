// 内容类型枚举
export enum ContentType {
  Item = 1,    // 商品
  Brand = 2    // 品牌
}

// 显示类型枚举
export enum DisplayType {
  One = 1,
  Two = 2,
  Three = 3,
  Four = 4,
  Five = 5,
  Six = 6
}

// 商品类型枚举
export enum ItemType {
  Product = 1,       // 纯商品展示
  Advertisement = 2  // 广告位展示
}

// 销售渠道类型枚举
export enum DeliveryChannelType {
  General = 0,      // 通用渠道
  TiktokApplet = 2  // 抖音小程序
}

// 分类树节点
export interface CategoryTreeNode {
  id: string
  pareId: number
  name: string
  Name?: string  // 原始名称字段
  open?: boolean
  isParent?: boolean
  isPcl?: boolean
  nocheck?: boolean  // 是否不显示checkbox
  level?: number
  checked?: boolean
  children?: CategoryTreeNode[]
  ContentType?: number
}

// 精选分类表单
export interface ProductChosenCategory {
  ID: number
  MallID: number
  ParentID: number
  Name: string
  ContentType: ContentType
  DisplayType: DisplayType
  IsDisplayOnIndex: boolean
  DisplayOnIndexCount: number
  Photo_Decorate: string
  Rank: number
  LinkedID: number
  ProductSource: number
}

// 精选商品
export interface ProductChosen {
  ID: number
  MallID: number
  CategoryID: number
  CategoryName: string
  ItemID: number
  Code: string
  Name: string
  Title: string
  Price: number
  MarketPrice: number
  Point: number
  Photo: string
  Rank: number
  ContentType: ContentType
  Type: ItemType
  IsDisplayOnIndex: boolean
  SysfunctionResID: number
  LinkedID: number
  ProductSource: number
}

// 分类表单
export interface CategoryForm {
  ID: number
  Name: string
  ContentType: ContentType | number
  ParentID: number
  IsDisplayOnIndex: boolean
  DisplayOnIndexCount: number
  DisplayType: DisplayType | number
  Photo_Decorate: string
  ProductSource: number
  MallID: number
  oldDisplayType?: number
}

// 商品表单
export interface ProductForm {
  ID: number
  ItemID: number
  CategoryID: number
  CategoryName: string
  Code: string
  Name: string
  Price: number | string
  MarketPrice: number | string
  Point: number | string
  Photo: string
  Title: string
  IsDisplayOnIndex: boolean
  ProductSource: number
  ContentType: ContentType | number
  Type: ItemType | number
  MallID: number
}

// 商品搜索表单
export interface ProductSearchForm {
  mallId: number
  shops?: number
  pclChannnels?: number
  channelType?: number | string
  keyword?: string
  pageIndex: number
  pageSize: number
  shopID?: number
  ChannnelId?: number
  ChannelType?: number | string
}

// 商户
export interface Shop {
  ID: number
  Name: string
}

// 商品库渠道
export interface ProductChannel {
  ID: number
  Name: string
  GroupID: number
}

// 商品列表项
export interface ProductListItem {
  ID: number
  Code: string
  Name: string
  ShopID: number
  MarketPrice: number
  CreateTime: string
  Photo?: string
  PhotoUrl?: string
  Price?: number
  Points?: number
  GroupID?: number
  ProductSource?: number
}

// 排序参数
export interface SortParams {
  id1: number
  id2: number
  type?: string
  MallID: number
}

// 内容类型选项
export interface ContentTypeOption {
  label: string
  value: ContentType
}

// 显示类型选项
export interface DisplayTypeOption {
  label: string
  value: DisplayType
  photo?: string
}