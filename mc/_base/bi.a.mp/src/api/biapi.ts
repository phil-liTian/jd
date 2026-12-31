import request from '@/utils/request'

//元数据版本
export function getMetadataVersion() {
  return request({
    url: '/metadata/version',
    method: 'get',
  })
}
// 事件元数据
export function getBehaviorMetadata() {
  return request({
    url: '/behavior/metadata',
    method: 'get',
  })
}
//事件分析（元数据定义 - 事件明细）
export function getBehaviorMetadataDetail(eventID: any) {
  return request({
    url: `/behavior/metadata/event/${eventID}`,
    method: 'get',
  })
}

//实体元数据
export function getAttributeMetadata() {
  return request({
    url: '/attribute/metadata',
    method: 'get',
  })
}
//属性分析（元数据定义 - 实体明细）
export function getAttrMetadataDetail(entityCode) {
  return request({
    url: `/attribute/metadata/entity/${entityCode}`,
    method: 'get',
  })
}

//分群元数据
export function getSegmentMetadata() {
  return request({
    url: '/segment/metadata',
    method: 'get',
  })
}
//分群分析 元数据 事件明细
export function getSegmentEventDetail(eventID) {
  return request({
    url: `/segment/metadata/event/${eventID}`,
    method: 'get',
  })
}
//分群分析 元数据 实体明细
export function getSegmentEntityDetail(eventID) {
  return request({
    url: `/segment/metadata/entity/${eventID}`,
    method: 'get',
  })
}

//模板事件元数据元数据
export function getTempBehaviorMetadata() {
  return request({
    url: '/template/behavior/metadata',
    method: 'get',
  })
}
// 模板分析（元数据定义 - 事件明细）
export function getTempBehaviorMetadataDetail(eventID) {
  return request({
    url: `/template/behavior/metadata/event/${eventID}`,
    method: 'get',
  })
}
//模板分布元数据
export function getScatterMetadata() {
  return request({
    url: '/template/scatter/metadata',
    method: 'get',
  })
}
//模板分布元数据 （元数据定义 - 事件明细）
export function getScatterMetadataDetail(eventID) {
  return request({
    url: `/template/scatter/metadata/event/${eventID}`,
    method: 'get',
  })
}

//元数据枚举
export function getMetadataEnums() {
  return request({
    url: '/metadata/enums',
    method: 'get',
  })
}

//时间设置数据
export function getGrouppreset() {
  return request({
    url: '/metadata/group/preset',
    method: 'get',
  })
}
//筛选条件
export function getFilterOperator(data?: any) {
  return request({
    url: '/metadata/filter/condition/operator',
    method: 'get',
    data,
  })
}

//事件分析查询
export function getBehaviorSearch(params: any, data: any) {
  return request({
    url: '/behavior/search',
    data,
    params,
  })
}

//属性分析查询
export function getAttributeSearch(params: any, data: any) {
  return request({
    url: '/attribute/search',
    data,
    params,
  })
}
//分群分析查询
export function getSegmentSearch(params: any, data: any) {
  return request({
    url: '/segment/search',
    data,
    params,
  })
}

//事件分析查询
export function getComplexreportBehaviorSearch(params: any, data: any) {
  return request({
    url: '/ComplexReport/behavior/search',
    method: 'post',
    data,
    params,
  })
}

//属性分析查询
export function getComplexreportAttributeSearch(params: any, data: any) {
  return request({
    url: '/ComplexReport/attribute/search',
    method: 'post',
    data,
    params,
  })
}
//分群分析查询
export function getComplexreportSegmentSearch(params: any, data: any) {
  return request({
    url: '/ComplexReport/segment/search',
    method: 'post',
    data,
    params,
  })
}
// 获取模板分析数据
export function getComplexreportTemplateDetailSearch(params: any, data: any) {
  return request({
    url: '/ComplexReport/template/search',
    method: 'post',
    data,
    params,
  })
}

// 临时定义新增
export function postPocket(data: any) {
  return request({
    url: '/pocket',
    data,
  })
}
// 临时定义获取
export function getPocket(id: any) {
  return request({
    url: '/pocket/' + id,
    method: 'get',
  })
}

//获取书签
export function getBookmark(id: any) {
  return request({
    url: '/bookmark/' + id,
    method: 'get',
  })
}

//新建书签
export function postBookmark(data: any) {
  return request({
    url: '/bookmark',
    data,
  })
}

//更新书签
export function putBookmark(data: any) {
  return request({
    url: '/bookmark',
    method: 'put',
    data,
  })
}

// 添加文件夹
export function addFolder(data: any) {
  return request({
    url: '/folder',
    data,
    method: 'post',
  })
}

// 修改文件夹
export function updateFolder(data: any) {
  return request({
    url: '/folder',
    data,
    method: 'put',
  })
}

// 删除文件夹
export function deleteFolder(folderID: any) {
  return request({
    url: '/folder?folderID=' + folderID,
    method: 'delete',
  })
}

//添加dashboard
export function addDashboard(data: any) {
  return request({
    url: 'dashboard',
    data,
    method: 'post',
  })
}

//更新 dashborad 名称
export function updataDashboard(data: any) {
  return request({
    url: '/dashboard',
    data,
    method: 'put',
  })
}

//删除dashboard
export function deleteDashboard(dashboardID: any) {
  return request({
    url: '/dashboard?dashboardID=' + dashboardID,
    method: 'delete',
  })
}

//锁定仪表盘页面
export function lockDashboard(param: any) {
  return request({
    url: '/dashboard/lock',
    method: 'put',
    params: param,
  })
}
//取消锁定仪表盘页面
export function unlockDashboard(param: any) {
  return request({
    url: '/dashboard/unlock',
    method: 'put',
    params: param,
  })
}
//锁定文件夹
export function lockFolder(param: any) {
  return request({
    url: '/folder/Lock',
    method: 'put',
    params: param,
  })
}
//取消锁定文件夹
export function unlockFolder(param: any) {
  return request({
    url: '/folder/unLock',
    method: 'put',
    params: param,
  })
}
//页面批量锁定、解锁卡片
export function setDashboardBookmarkLockStatus(param: any) {
  return request({
    url: '/dashboard/bookmarks/lock',
    method: 'put',
    params: param,
  })
}

// 添加书签
export function addBookMarks(data: any) {
  return request({
    url: '/dashboard/bookmark',
    data,
    method: 'put',
  })
}

//移除书签
export function removeBookmark(params: any) {
  return request({
    url: '/dashboard/bookmark',
    params,
    method: 'delete',
  })
}

//删除书签
export function deleteBookmark(id: any) {
  return request({
    url: '/bookmark/' + id,
    method: 'delete',
  })
}
// 获取书签
export function getBookmarks(type: any, dashboardID: any) {
  let url = `/dashboard/bookmarks?dashboardID=${dashboardID}`
  if (type && type != 'bi') url = `/dashboard/${type}/bookmarks?dashboardID=${dashboardID}`
  return request({
    url: url,
    method: 'get',
  })
}
// 卡片查询
export function postDashboardSearch(data: any) {
  return request({
    url: `/dashboard/search`,
    data,
    method: 'post',
  })
}

// 中国式报表（数据面板注入 查询结果）
export function postComplexreportInjection(data: any) {
  return request({
    url: `/complexreport/search/injection`,
    data,
    method: 'post',
  })
}

export function getDashboard(dashboardID: any) {
  return request({
    url: '/dashboard/' + dashboardID,
    method: 'get',
  })
}

// 调整Dashboard仪表盘顺序
export function updateBookmarkPosition(data: any) {
  return request({
    url: '/dashboard/bookmarkPosition',
    method: 'put',
    data,
  })
}

// 中国式报表 初始化任务
export function postComplexreportSearch(params: any, data: any) {
  return request({
    url: '/complexreport/search',
    data,
    params,
    method: 'post',
  })
}
// 中国式报表（查询结果）
export function getComplexreportSearch(id: any) {
  return request({
    url: '/complexreport/search/' + id,
    method: 'get',
  })
}

// 添加卡片
// 获取卡片列表
export function getComplexreportMetadata() {
  return request({
    url: '/complexreport/metadata',
    method: 'get',
  })
} // 获取卡片详情
export function getComplexreportMetadataDetail(id: any) {
  return request({
    url: '/complexreport/metadata/' + id,
    method: 'get',
  })
}

// 获取模板列表
export function getTemplate(data: any) {
  return request({
    url: '/template/dropdown',
    method: 'get',
    data,
  })
}
