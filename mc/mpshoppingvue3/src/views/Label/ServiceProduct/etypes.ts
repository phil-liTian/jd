/**
 * 商品服务标签模型
 */
export interface LabelModel {
  ID: number
  Name: string
  Desc: string
  LabelScope: number
  LabelScopeDesc: string
  Sort: string
  CreateTime: string
  MallID: number
}

/**
 * 标签适用范围枚举
 */
export enum LabelScope {
  All = 1, // 全场通用
  MallShop = 2, // 商场自营商户通用
  NotCommon = 3 // 不通用
}

/**
 * 标签适用范围选项
 */
export const LabelScopeOptions = [
  { label: '全场通用', value: 1 },
  { label: '商场自营商户通用', value: 2 },
  { label: '不通用', value: 3 }
]

/**
 * 标签表单数据
 */
export interface LabelFormData {
  id: number
  mallId: number
  groupId: number
  name: string
  desc: string
  labelScope: number
  sort: string
}

/**
 * 适用范围表单数据
 */
export interface LabelScopeFormData {
  id: number
  mallId: number
  groupId: number
  labelScope: number
}