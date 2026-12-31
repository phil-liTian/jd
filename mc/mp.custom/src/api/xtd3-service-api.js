import { request } from '@/utils/request'

const baseUrl = process.env.VUE_APP_CustomV3

// ============ 服务分类 ============

// 服务分类列表
export function getCategoryList(data) {
  return request({
    url: baseUrl + '/Xtd3Service/GetCategoryList',
    method: 'post',
    data
  })
}

// 新建/编辑服务分类
export function saveCategory(data) {
  return request({
    url: baseUrl + '/Xtd3Service/SaveCategory',
    method: 'post',
    data
  })
}

// 删除服务分类
export function deleteCategory(data) {
  return request({
    url: baseUrl + '/Xtd3Service/DeleteCategory',
    method: 'post',
    data
  })
}

// 切换分类启用/禁用
export function changeCategoryStatus(data) {
  return request({
    url: baseUrl + '/Xtd3Service/ChangeCategoryStatus',
    method: 'post',
    data
  })
}

// 切换分类置顶
export function changeCategoryTop(data) {
  return request({
    url: baseUrl + '/Xtd3Service/ChangeCategoryTop',
    method: 'post',
    data
  })
}

// 拖拽排序分类
export function sortCategory(data) {
  return request({
    url: baseUrl + '/Xtd3Service/SortCategory',
    method: 'post',
    data
  })
}

// ============ 服务项 ============

// 服务项分页查询
export function getItemList(data) {
  return request({
    url: baseUrl + '/Xtd3Service/GetItemList',
    method: 'post',
    data
  })
}

// 服务项详情
export function getItemDetail(data) {
  return request({
    url: baseUrl + '/Xtd3Service/GetItemDetail',
    method: 'post',
    data
  })
}

// 新建/编辑服务项
export function saveItem(data) {
  return request({
    url: baseUrl + '/Xtd3Service/SaveItem',
    method: 'post',
    data
  })
}

// 删除服务项
export function deleteItem(data) {
  return request({
    url: baseUrl + '/Xtd3Service/DeleteItem',
    method: 'post',
    data
  })
}

// 切换服务项启用/禁用
export function changeItemStatus(data) {
  return request({
    url: baseUrl + '/Xtd3Service/ChangeItemStatus',
    method: 'post',
    data
  })
}

// 拖拽排序服务项
export function sortItem(data) {
  return request({
    url: baseUrl + '/Xtd3Service/SortItem',
    method: 'post',
    data
  })
}
