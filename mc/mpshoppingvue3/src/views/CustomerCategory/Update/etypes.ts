// 商品来源枚举
export enum ProductSource {
  SelfCreated = 1, // 自建商品
  PublicProduct = 4, // 公共商品库
  GroupPublicProduct = 5, // 集团公共商品
}

// 分类类型枚举
export enum CategoryType {
  Parent = 1, // 一级分类
  Child = 2, // 二级分类
}

// 配送渠道枚举
export enum DeliveryChannel {
  Douyin = 24, // 抖音小程序
}

// 辅助函数
export const getCategoryTitle = (cType: number): string => {
  return cType === 1 ? '一级分类' : '二级分类'
}

export const getPhotoSize = (cType: number): { width: number; height: number } => {
  if (cType === 1) {
    return { width: 524, height: 360 }
  } else {
    return { width: 100, height: 100 }
  }
}

export const getNameMaxLength = (cType: number): number => {
  return cType === 1 ? 4 : 5
}

// 分类表单类型
export interface CategoryForm {
  id?: number
  mallId?: number
  groupId?: number
  name: string
  description: string
  picture: string
  rank: number | string
  status?: number
  cType?: number
  isParent?: boolean
  parentId?: number
  productSource?: number
  openDeliveryChannel?: boolean
  deliveryChannels?: number[]
  isSupportJumpOtherUrl?: boolean
  sysfunctionResID?: number
  sysfunctionData?: any
  linkedID?: number
}

// 分类详情返回类型
export interface CategoryDetail {
  ID: number
  Name: string
  Description: string
  Picture: string
  Rank: number
  Status: number
  CType: number
  ParentID: number
  MallID: number
  GroupID: number
  LinkedID: number
  OpenDeliveryChannel: boolean
  DeliveryChannels: number[]
  IsSupportJumpOtherUrl: boolean
  SysfunctionResID: number
  SysfunctionData: any
  ProductSource: number
}

// 系统功能跳转配置类型
export interface SysfunctionResModel {
  ID: number
  ResID: number
  CmsType: number
  Url: string
  Title: string
  success: boolean
  err: string
}