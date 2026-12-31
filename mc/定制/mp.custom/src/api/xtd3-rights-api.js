import { request } from '@/utils/request'

const baseUrl = process.env.VUE_APP_CustomV3

// ============ 权益分类 ============

// 分类列表
export function queryCategoryList(data) {
  return request({
    url: baseUrl + '/Xtd3RightsCategory/QueryList',
    method: 'post',
    data
  })
}

// 新增/编辑分类
export function saveCategory(data) {
  return request({
    url: baseUrl + '/Xtd3RightsCategory/Save',
    method: 'post',
    data
  })
}

// 分类启用/停用
export function changeCategoryStatus(data) {
  return request({
    url: baseUrl + '/Xtd3RightsCategory/ChangeStatus',
    method: 'post',
    data
  })
}

// 分类删除
export function deleteCategory(data) {
  return request({
    url: baseUrl + '/Xtd3RightsCategory/Delete',
    method: 'post',
    data
  })
}

// ============ 权益主表 ============

// 权益分页查询
export function queryRightsPage(data) {
  return request({
    url: baseUrl + '/Xtd3Rights/QueryPage',
    method: 'post',
    data
  })
}

// 新增/编辑权益
export function saveRights(data) {
  return request({
    url: baseUrl + '/Xtd3Rights/Save',
    method: 'post',
    data
  })
}

// 权益启用/停用
export function changeRightsStatus(data) {
  return request({
    url: baseUrl + '/Xtd3Rights/ChangeStatus',
    method: 'post',
    data
  })
}

// 权益精选切换
export function changeRightsFeatured(data) {
  return request({
    url: baseUrl + '/Xtd3Rights/ChangeFeatured',
    method: 'post',
    data
  })
}

// 权益详情（编辑回显）
export function getRights(data) {
  return request({
    url: baseUrl + '/Xtd3Rights/Get',
    method: 'post',
    data
  })
}

// ============ 卡级背景图全局配置 ============

// 全局配置回显
export function getCardLevelBg(data) {
  return request({
    url: baseUrl + '/Xtd3CardLevelBg/Get',
    method: 'post',
    data
  })
}

// 保存卡级背景图配置
export function saveCardLevelBg(data) {
  return request({
    url: baseUrl + '/Xtd3CardLevelBg/Save',
    method: 'post',
    data
  })
}
