import { request } from '@/utils/request'

const baseUrl = process.env.VUE_APP_CustomV3

// ============ 配置卡片 ============

// 配置卡片列表
export function getConfigList(data) {
  return request({
    url: baseUrl + '/Xtd3CommunityConfig/GetList',
    method: 'post',
    data
  })
}

// 新建/编辑配置卡片
export function saveConfig(data) {
  return request({
    url: baseUrl + '/Xtd3CommunityConfig/Save',
    method: 'post',
    data
  })
}

// 删除配置卡片
export function deleteConfig(data) {
  return request({
    url: baseUrl + '/Xtd3CommunityConfig/Delete',
    method: 'post',
    data
  })
}

// 切换配置卡片启停
export function changeConfigStatus(data) {
  return request({
    url: baseUrl + '/Xtd3CommunityConfig/ChangeStatus',
    method: 'post',
    data
  })
}

// 拖拽排序配置卡片
export function sortConfig(data) {
  return request({
    url: baseUrl + '/Xtd3CommunityConfig/Sort',
    method: 'post',
    data
  })
}

// ============ 楼宇 ============

// 楼宇列表
export function getBuildingList(data) {
  return request({
    url: baseUrl + '/Xtd3CommunityConfig/GetBuildingList',
    method: 'post',
    data
  })
}

// 导入楼宇（覆盖式）
export function importBuildings(data) {
  return request({
    url: baseUrl + '/Xtd3CommunityConfig/ImportBuildings',
    method: 'post',
    data
  })
}

// 删除楼宇
export function deleteBuilding(data) {
  return request({
    url: baseUrl + '/Xtd3CommunityConfig/DeleteBuilding',
    method: 'post',
    data
  })
}
