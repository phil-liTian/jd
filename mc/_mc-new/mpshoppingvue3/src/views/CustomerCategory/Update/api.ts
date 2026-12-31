import request from '@/utils/request'
import type { CategoryForm } from './etypes'

const API_BASE = '/api/shopping/CustomerCategory'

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
 * POST /api/sysfunction/UpdateSysfunctionRes
 * 更新系统功能跳转配置
 * @param data - 系统功能数据
 */
export function UpdateSysfunctionResAPI(data: any) {
  return request({
    url: '/api/sysfunction/UpdateSysfunctionRes',
    method: 'post',
    data,
  })
}

/**
 * POST /api/sysfunction/GetSysfunctionResList
 * 获取系统功能跳转配置列表
 * @param data - 资源ID列表
 */
export function GetSysfunctionResListAPI(data: { ResIDList: number[] }) {
  return request({
    url: '/api/sysfunction/GetSysfunctionResList',
    method: 'post',
    data,
  })
}