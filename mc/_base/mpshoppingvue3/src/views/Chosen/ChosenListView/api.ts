import request from '@/utils/request'

/**
 * 精选分类列表视图相关API
 * 根据ChosenController.cs中的方法
 * 使用 CMSAPIUrlConfig.CustomerCategory_SearchLIST 和 CustomerCategoryChosen 相关接口
 */

/**
 * 获取精选分类列表
 * POST /api/shopping/CustomerCategory/SearchList
 * 对应Controller: ChosenController.ChosenListView
 * 入参: CustomerCategorySearch
 * 出参: CustomerCategoryDomain
 */
export function GetListAPI(data: any) {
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
export function AddCategoryAPI(data: any) {
  return request({
    url: '/api/shopping/CustomerCategoryChosen/AddEntity',
    method: 'post',
    data
  })
}

/**
 * 更新精选分类排序
 * POST /api/shopping/CustomerCategoryChosen/UpdateEntity
 * 对应Controller: ChosenController.CategoryUpdate
 * 使用 CMSAPIUrlConfig.CustomerCategoryChosen_Update
 */
export function UpdateCategoryAPI(data: any) {
  return request({
    url: '/api/shopping/CustomerCategoryChosen/UpdateEntity',
    method: 'post',
    data
  })
}

/**
 * 删除精选分类
 * 注意：原始Controller中没有直接的删除接口
 * 通过更新IsChosen为false来实现移除
 */
export function DeleteAPI(data: any) {
  return request({
    url: '/api/shopping/CustomerCategoryChosen/UpdateEntity',
    method: 'post',
    data: { ...data, IsChosen: false }
  })
}

/**
 * 调整分类排序
 * POST /api/shopping/CustomerCategory/ShiftSort
 * 用于调整分类的排序位置
 */
export function ShiftSortAPI(data: any) {
  return request({
    url: '/api/shopping/CustomerCategory/ShiftSort',
    method: 'post',
    data
  })
}