import request from '@/utils/request'
import type { CustomerCategorySearchParams, CategoryForm } from './etypes'

const API_BASE = '/api/shopping/CustomerCategory'

/**
 * POST /api/shopping/CustomerCategory/SearchList
 * 获取分类列表（商场层）
 * @param data - 查询参数
 */
export function CustomerCategorySearchListAPI(data: CustomerCategorySearchParams) {
  return request({
    url: `${API_BASE}/SearchList`,
    method: 'post',
    data,
  })
}

/**
 * POST /api/shopping/CustomerCategory/SearchListForPCL
 * 获取分类列表（公共商品库）
 * @param data - 查询参数
 */
export function CustomerCategorySearchListPCLAPI(data: CustomerCategorySearchParams) {
  return request({
    url: `${API_BASE}/SearchListForPCL`,
    method: 'post',
    data,
  })
}

/**
 * POST /api/shopping/CustomerCategory/SearchListGroup
 * 获取分类列表（集团层）
 * @param data - 查询参数
 */
export function CustomerCategorySearchListGroupAPI(data: CustomerCategorySearchParams) {
  return request({
    url: `${API_BASE}/SearchListForGroup`,
    method: 'get',
    params:data,
  })
}

/**
 * GET /api/shopping/CustomerCategory/Get/{id}
 * 获取分类详情（商场层）
 * @param id - 分类ID
 * @param mallId - 商场ID
 */
export function CustomerCategoryGetAPI(id: number, mallId: number) {
  return request({
    url: `${API_BASE}/Get/${id}?mallId=${mallId}`,
    method: 'get',
    params: { mallId ,id},
  })
}

/**
 * GET /api/shopping/CustomerCategory/GetForPCL/{id}
 * 获取分类详情（公共商品库）
 * @param id - 分类ID
 */
export function CustomerCategoryGetPCLAPI(id: number) {
  return request({
    url: `${API_BASE}/GetForPCL/${id}`,
    method: 'get',
    params: { id },
  })
}

/**
 * GET /api/shopping/CustomerCategory/GetForGroup/{id}
 * 获取分类详情（集团层）
 * @param id - 分类ID
 * @param groupId - 集团ID
 */
export function CustomerCategoryGetGroupAPI(id: number, groupId: number) {
  return request({
    url: `${API_BASE}/GetForGroup/${id}?groupId=${groupId}`,
    method: 'get',
    params: { id, groupId },
  })
}

/**
 * POST /api/shopping/CustomerCategory/AddUpdate
 * 新增/更新分类（商场层）
 * @param data - 分类数据
 */
export function CustomerCategoryAddUpdateAPI(data: CategoryForm) {
  return request({
    url: `${API_BASE}/AddUpdate`,
    method: 'post',
    data,
  })
}

/**
 * POST /api/shopping/CustomerCategory/AddUpdateForPCL
 * 新增/更新分类（公共商品库）
 * @param data - 分类数据
 */
export function CustomerCategoryAddUpdatePCLAPI(data: CategoryForm) {
  return request({
    url: `${API_BASE}/AddUpdateForPCL`,
    method: 'post',
    data,
  })
}

/**
 * POST /api/shopping/CustomerCategory/AddUpdateForGroup
 * 新增/更新分类（集团层）
 * @param data - 分类数据
 */
export function CustomerCategoryAddUpdateGroupAPI(data: CategoryForm) {
  return request({
    url: `${API_BASE}/AddUpdateForGroup`,
    method: 'post',
    data,
  })
}

/**
 * GET /api/shopping/CustomerCategory/StatusChange
 * 更新分类状态（商场层）
 * @param id - 分类ID
 * @param status - 状态值 (0: 冻结, 1: 正常)
 * @param mallId - 商场ID
 */
export function CustomerCategoryStatusChangeAPI(id: number, status: number, mallId: number) {
  return request({
    url: `${API_BASE}/StatusChange`,
    method: 'get',
    params: { id, status, mallId },
  })
}

/**
 * GET /api/shopping/CustomerCategory/StatusChangeForPCL
 * 更新分类状态（公共商品库）
 * @param id - 分类ID
 * @param status - 状态值 (0: 冻结, 1: 正常)
 */
export function CustomerCategoryStatusChangePCLAPI(id: number, status: number) {
  return request({
    url: `${API_BASE}/StatusChangeForPCL`,
    method: 'get',
    params: { id, status },
  })
}

/**
 * GET /api/shopping/CustomerCategory/StatusChangeForGroup
 * 更新分类状态（集团层）
 * @param id - 分类ID
 * @param status - 状态值 (0: 冻结, 1: 正常)
 * @param groupId - 集团ID
 */
export function CustomerCategoryStatusChangeGroupAPI(id: number, status: number, groupId: number) {
  return request({
    url: `${API_BASE}/StatusChangeForGroup`,
    method: 'get',
    params: { id, status, groupId },
  })
}

/**
 * POST /api/shopping/CustomerCategory/CustomerControlGetItem
 * 获取分类选择弹窗数据
 * @param data - 查询参数（mallId, groupId）
 */
export function CustomerControlGetItemAPI(data: { mallId: number; groupId?: number }) {
  return request({
    url: `${API_BASE}/CustomerControlGetItem`,
    method: 'post',
    data,
  })
}

// ============ 以下为兼容旧API，保留便于其他页面调用 ============

/**
 * POST /api/shopping/CustomerCategory/GetList
 * 获取分类列表（兼容旧接口）
 * @param data - 查询参数
 */
export function CustomerCategoryGetListAPI(data: any) {
  return request({
    url: `${API_BASE}/GetList`,
    method: 'post',
    data,
  })
}

/**
 * POST /api/shopping/CustomerCategory/Delete
 * 删除分类
 * @param id - 分类ID
 * @param mallID - 商场ID
 */
export function CustomerCategoryDeleteAPI(id: number, mallID: number) {
  return request({
    url: `${API_BASE}/Delete/${id}`,
    method: 'post',
    data: { mallID },
  })
}

/**
 * POST /api/shopping/CustomerCategory/UpdateStatus/{id}
 * 更新分类状态（兼容旧接口）
 * @param id - 分类ID
 * @param status - 状态值
 * @param mallID - 商场ID
 */
export function CustomerCategoryUpdateStatusAPI(id: number, status: number, mallID: number) {
  return request({
    url: `${API_BASE}/UpdateStatus/${id}?status=${status}&mallID=${mallID}`,
    method: 'post',
  })
}

/**
 * POST /api/shopping/CustomerCategory/Save
 * 保存分类（兼容旧接口）
 * @param data - 分类数据
 */
export function CustomerCategorySaveAPI(data: any) {
  return request({
    url: `${API_BASE}/Save`,
    method: 'post',
    data,
  })
}

/**
 * GET /api/shopping/CustomerCategory/GetDetail/{id}
 * 获取分类详情（兼容旧接口）
 * @param id - 分类ID
 * @param mallID - 商场ID
 */
export function CustomerCategoryGetDetailAPI(id: number, mallID: number) {
  return request({
    url: `${API_BASE}/GetDetail/${id}?mallID=${mallID}`,
    method: 'get',
    params: { mallID, id },
  })
}

/**
 * GET /api/shopping/CustomerCategory/GetParentCategories
 * 获取一级分类列表
 * @param data - 查询参数（mallId, groupId, isPCL）
 */
export function CustomerCategoryGetParentCategoriesAPI(data: any) {
  return request({
    url: `${API_BASE}/GetParentCategories`,
    method: 'post',
    data,
  })
}