import request from '@/utils/request'

/**
 * 客户分类精选列表相关API
 * 根据ChosenController.cs中的CustomerCategoryChosenList方法
 * 使用 CMSAPIUrlConfig.CustomerCategoryChosen_Get 和 CustomerCategory_Search 相关接口
 */

// ============ 自建商品相关接口 ============

/**
 * 获取精选分类列表
 * GET /api/shopping/CustomerCategoryChosen/GetListByMallID/?mallId={mallID}
 * 对应Controller: ChosenController.CustomerCategoryChosenList
 * 使用 CMSAPIUrlConfig.CustomerCategoryChosen_Get
 */
export function GetListAPI(params: { mallID: number; groupID?: number }) {
  return request({
    url: `/api/shopping/CustomerCategoryChosen/GetListByMallID/`,
    method: 'get',
    params: { mallId: params.mallID }
  })
}

/**
 * 获取可选分类列表（商品分组列表）
 * POST /api/shopping/CustomerCategory/SearchList
 * 对应Controller: ChosenController.CustomerCategoryChosenList
 * 使用 CMSAPIUrlConfig.CustomerCategory_SearchList
 */
export function GetParentListAPI(data: any) {
  return request({
    url: '/api/shopping/CustomerCategory/SearchList',
    method: 'post',
    data
  })
}

/**
 * 添加精选分类
 * POST /api/shopping/CustomerCategoryChosen/AddEntity
 * 对应Controller: ChosenController.CategoryAdd
 * 使用 CMSAPIUrlConfig.CustomerCategoryChosen_Post
 */
export function SaveAPI(data: any) {
  return request({
    url: '/api/shopping/CustomerCategoryChosen/AddEntity',
    method: 'post',
    data
  })
}

/**
 * 更新精选分类排序（批量）
 * POST /api/shopping/CustomerCategoryChosen/UpdateEntity
 * 对应Controller: ChosenController.CategoryUpdate
 * 使用 CMSAPIUrlConfig.CustomerCategoryChosen_Update
 */
export function BatchUpdateAPI(data: any[]) {
  return request({
    url: '/api/shopping/CustomerCategoryChosen/UpdateEntity',
    method: 'post',
    data
  })
}

/**
 * 删除精选分类（通过更新IsChosen为false）
 * POST /api/shopping/CustomerCategoryChosen/UpdateEntity
 */
export function DeleteAPI(data: any) {
  return request({
    url: '/api/shopping/CustomerCategoryChosen/UpdateEntity',
    method: 'post',
    data: { ...data, IsChosen: false }
  })
}

/**
 * 调整排序
 * POST /api/shopping/CustomerCategory/ShiftSort
 */
export function ShiftSortAPI(data: { id: number; action: number }) {
  return request({
    url: '/api/shopping/CustomerCategory/ShiftSort',
    method: 'post',
    data
  })
}

// ============ PCL 公共商品库相关接口 ============

/**
 * PCL - 获取精选分类列表
 * GET /api/shopping/CustomerCategoryChosen/GetListByMallIDForPCL/
 */
export function GetListPCLAPI(params: { mallID: number; groupID?: number }) {
  return request({
    url: '/api/shopping/CustomerCategoryChosen/GetListByMallIDForPCL/',
    method: 'get',
    params
  })
}

/**
 * PCL - 获取可选分类列表
 * POST /api/shopping/CustomerCategory/SearchListForPCL
 * 使用 CMSAPIUrlConfig.PCL_CustomerCategory_SearchList
 */
export function GetParentListPCLAPI(data: any) {
  return request({
    url: '/api/shopping/CustomerCategory/SearchListForPCL',
    method: 'post',
    data
  })
}

/**
 * PCL - 添加精选分类
 * POST /api/shopping/CustomerCategoryChosen/AddEntityForPCL
 * 使用 CMSAPIUrlConfig.PCL_CustomerCategoryChosen_Post
 */
export function SavePCLAPI(data: any) {
  return request({
    url: '/api/shopping/CustomerCategoryChosen/AddEntityForPCL',
    method: 'post',
    data
  })
}

/**
 * PCL - 更新精选分类排序
 * POST /api/shopping/CustomerCategoryChosen/UpdateEntityForPCL
 * 使用 CMSAPIUrlConfig.PCL_CustomerCategoryChosen_Update
 */
export function BatchUpdatePCLAPI(data: any[]) {
  return request({
    url: '/api/shopping/CustomerCategoryChosen/UpdateEntityForPCL',
    method: 'post',
    data
  })
}

// ============ 保留旧接口名称以兼容现有代码 ============

/**
 * @deprecated 使用 GetListAPI 代替
 */
export const GetChosenListAPI = GetListAPI

/**
 * @deprecated 使用 GetParentListAPI 代替
 */
export const GetCategoryListAPI = GetParentListAPI

/**
 * @deprecated 使用 GetParentListAPI 代替
 */
export const GetParentCategoryListAPI = GetParentListAPI

/**
 * @deprecated 使用 SaveAPI 代替
 */
export const AddChosenCategoryAPI = SaveAPI

/**
 * @deprecated 使用 BatchUpdateAPI 代替
 */
export const UpdateChosenCategoryAPI = BatchUpdateAPI

/**
 * @deprecated 使用 GetParentListPCLAPI 代替
 */
export const GetCategoryListPCLAPI = GetParentListPCLAPI

/**
 * @deprecated 使用 GetParentListPCLAPI 代替
 */
export const GetParentCategoryListPCLAPI = GetParentListPCLAPI

/**
 * @deprecated 使用 SavePCLAPI 代替
 */
export const AddChosenCategoryPCLAPI = SavePCLAPI

/**
 * @deprecated 使用 BatchUpdatePCLAPI 代替
 */
export const UpdateChosenCategoryPCLAPI = BatchUpdatePCLAPI