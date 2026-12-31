/**
 * 分类列表查询参数
 */
export interface CategoryQueryParams {
  mallId?: number
  shopId?: number
  name?: string
  desc?: string
  status?: string
  pageIndex?: number
  pageSize?: number
}

/**
 * 分类数据项
 */
export interface CategoryItem {
  id: number
  mallId: number
  shopId: number
  name: string
  sort: number
  desc: string
  status: number
  lastOpTime: string
  lastOpMan: string
}

/**
 * 分类保存表单
 */
export interface CategoryFormData {
  id?: number
  mallId?: number
  shopId?: number
  name: string
  sort: number
  desc: string
}

/**
 * 列表响应数据
 */
export interface CategoryListResponse {
  Data: CategoryItem[]
  Count: number
}