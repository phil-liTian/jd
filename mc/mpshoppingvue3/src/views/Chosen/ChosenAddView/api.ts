import request from '@/utils/request'

/**
 * 精选分类添加视图相关API
 * 根据ChosenController.cs中的ChosenAddView方法
 * 使用 CMSAPIUrlConfig.CustomerCategory_SearchList 接口
 */

/**
 * 获取可选分类列表
 * POST /api/shopping/CustomerCategory/SearchList
 * 用于添加精选分类时显示可选的分类列表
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
 * 获取父级分类列表
 * POST /api/shopping/CustomerCategory/Search
 * 获取一级分类列表
 */
export function GetParentListAPI(data: any) {
  return request({
    url: '/api/shopping/CustomerCategory/Search',
    method: 'post',
    data
  })
}