import request from '@/utils/request'

//订阅列表
export function postSubscriptionList(data) {
  return request({
    url: '/datasubscription/list',
    method: 'post',
    data,
  })
}

//查询订阅
export function getSubscription(id) {
  return request({
    url: '/datasubscription?planID=' + id,
    method: 'get',
  })
}

//新增订阅
export function postSubscription(data) {
  return request({
    url: '/datasubscription',
    method: 'post',
    data,
  })
}

//更新订阅
export function putSubscription(data) {
  return request({
    url: '/datasubscription',
    method: 'put',
    data,
  })
}

//删除订阅
export function deleteSubscription(id) {
  return request({
    url: '/datasubscription?planID=' + id,
    method: 'delete',
  })
}

//手动推送
export function putSubscriptionPush(id) {
  return request({
    url: '/datasubscription/push?planID=' + id,
    method: 'post',
  })
}

// 获取推送统计
export function postSubscriptionbadge(data) {
  return request({
    url: '/datasubscription/badge',
    method: 'post',
    data,
  })
}

// 获取可绑定数据面板
export function getSubscripDashboards(params) {
  return request({
    url: '/datasubscription/dashboards',
    method: 'get',
    params,
  })
}

// 获取商场订阅信息
export function getChannelConfig(params) {
  return request({
    url: '/datasubscription/channelConfig',
    method: 'get',
    params,
  })
}

// 预警管理

//预警列表
export function postEarlyWarningList(data) {
  return request({
    url: '/apiDataWarning/list',
    method: 'post',
    data,
  })
}
//预警详情
export function postEarlyWarningDetails(data) {
  return request({
    url: '/apiDataWarning/details',
    method: 'post',
    data,
  })
}

//预警事件
export function getApiWarningEvents() {
  return request({
    url: '/apiDataWarning/events',
    method: 'get',
  })
}

//预警开关
export function putApiWarningEnable(params) {
  return request({
    url: '/apiDataWarning/enable',
    method: 'put',
    params,
  })
}
export function putApiWarningEnabledisable(params) {
  return request({
    url: '/apiDataWarning/disable',
    method: 'put',
    params,
  })
}
//预警消息中心
export function getApiWarningChannelConfig(params) {
  return request({
    url: '/apiDataWarning/channelConfig',
    method: 'get',
    params,
  })
}

//新建预警
export function postApiWarning(data) {
  return request({
    url: '/apiDataWarning',
    method: 'post',
    data,
  })
}

//更新预警
export function putApiWarning(data) {
  return request({
    url: '/apiDataWarning',
    method: 'put',
    data,
  })
}
//删除
export function deleteApiWarning(id) {
  return request({
    url: '/apiDataWarning?id=' + id,
    method: 'delete',
  })
}

export function getDashboardBookmarks(dashboardID) {
  let url = `/dashboard/bookmarks?dashboardID=${dashboardID}`
  return request({
    url: url,
    method: 'get',
  })
}
