import request from '@/utils/request'

const API_BASE = '/api/shopping/CustomerCategory'
const CHOSEN_BASE = '/api/shopping/customercategorychosen'

/**
 * 获取分类列表（精选分类列表）
 * POST /api/shopping/CustomerCategory/SearchList
 */
export function GetListAPI(data: any) {
  return request({
    url: `${API_BASE}/SearchList`,
    method: 'post',
    data
  })
}

/**
 * 获取一级分类列表
 * POST /api/shopping/CustomerCategory/Search
 */
export function GetParentListAPI(data: any) {
  return request({
    url: `${API_BASE}/Search`,
    method: 'post',
    data
  })
}

/**
 * 删除分类
 * POST /api/shopping/CustomerCategory/Delete/{id}
 */
export function DeleteAPI(data: { ID: number; MallID?: number }) {
  return request({
    url: `${API_BASE}/Delete/${data.ID}`,
    method: 'post',
    data: { MallID: data.MallID }
  })
}

/**
 * 添加精选分类
 * POST /api/shopping/customercategorychosen/AddEntity
 */
export function AddChosenAPI(data: any) {
  return request({
    url: `${CHOSEN_BASE}/AddEntity`,
    method: 'post',
    data
  })
}

/**
 * 更新精选分类
 * POST /api/shopping/customercategorychosen/UpdateEntity
 */
export function UpdateChosenAPI(data: any[]) {
  return request({
    url: `${CHOSEN_BASE}/UpdateEntity`,
    method: 'post',
    data
  })
}

// ============ PCL 公共商品库相关接口 ============

/**
 * PCL - 获取分类列表
 */
export function GetListPCLAPI(data: any) {
  return request({
    url: `${API_BASE}/SearchListForPCL`,
    method: 'post',
    data
  })
}

/**
 * PCL - 获取一级分类列表
 */
export function GetParentListPCLAPI(data: any) {
  return request({
    url: `${API_BASE}/SearchForPCL`,
    method: 'post',
    data
  })
}

/**
 * PCL - 添加精选分类
 */
export function AddChosenPCLAPI(data: any) {
  return request({
    url: `${CHOSEN_BASE}/AddEntityForPCL`,
    method: 'post',
    data
  })
}

/**
 * PCL - 更新精选分类
 */
export function UpdateChosenPCLAPI(data: any[]) {
  return request({
    url: `${CHOSEN_BASE}/UpdateEntityForPCL`,
    method: 'post',
    data
  })
}