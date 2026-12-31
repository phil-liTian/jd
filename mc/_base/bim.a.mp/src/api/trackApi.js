import request from '@/utils/request'
import autotrackrequest from '@/utils/autotrackrequest'

export function getPageEventLogs(data) {
  return request({
    url: '/track/pageEvent/logs',
    method: 'post',
    data: data,
  })
}

export function getPageViewLogs(data) {
  return request({
    url: '/track/pageView/logs',
    method: 'post',
    data: data,
  })
}

export function getPageVisitLogs(data) {
  return request({
    url: '/track/pageVisit/logs',
    method: 'post',
    data: data,
  })
}

export function getMiniEventLogs(data) {
  return request({
    url: '/track/miniEvent/logs',
    method: 'post',
    data: data,
  })
}

export function getTrackMarks(data) {
  return request({
    url: '/v2/track/list',
    method: 'post',
    data: data,
  })
}

export function addtrackmark(data) {
  return request({
    url: '/track',
    method: 'post',
    data: data,
  })
}

export function batchaddtrackmark(data) {
  return request({
    url: '/track/batch/add/mark',
    method: 'post',
    data: data,
  })
}

export function postPageTrackMark(data) {
  return request({
    url: '/v2/track/page/mark',
    method: 'post',
    data: data,
  })
}

export function putPageTrackMark(data) {
  return request({
    url: '/v2/track/page/mark',
    method: 'put',
    data: data,
  })
}

export function postEventTrackMark(data) {
  return request({
    url: '/v2/track/event/mark',
    method: 'post',
    data: data,
  })
}

export function putEventTrackMark(data) {
  return request({
    url: '/v2/track/event/mark',
    method: 'put',
    data: data,
  })
}

export function updatetrackmark(data) {
  return request({
    url: '/track',
    method: 'put',
    data: data,
  })
}

export function deletetrackmark(id) {
  return request({
    url: '/v2/track?id=' + id,
    method: 'delete',
  })
}

export function getModuleCascaderOptions() {
  return request({
    url: '/track/module/cascaderoptions',
    method: 'get',
  })
}

export function getModuleoptions(parentId) {
  return request({
    url: '/track/modules/' + parentId,
    method: 'get',
  })
}

export function getModules(data) {
  return request({
    url: '/track/modules',
    method: 'post',
    data,
  })
}

export function validatemodule(data) {
  return request({
    url: '/track/module/validate',
    method: 'post',
    data: data,
  })
}

export function addmodule(data) {
  return request({
    url: '/track/module',
    method: 'post',
    data: data,
  })
}

export function updatemodule(data) {
  return request({
    url: '/track/module',
    method: 'put',
    data: data,
  })
}

export function deletemodule(id) {
  return request({
    url: '/track/module?id=' + id,
    method: 'delete',
  })
}

export function getComponents(data) {
  return request({
    url: '/track/component/list',
    method: 'post',
    data,
  })
}

export function addComponent(data) {
  return request({
    url: '/track/component',
    method: 'post',
    data: data,
  })
}

export function updateComponent(data) {
  return request({
    url: '/track/component',
    method: 'put',
    data: data,
  })
}

export function deleteComponent(code) {
  return request({
    url: '/track/component?code=' + code,
    method: 'delete',
  })
}

export function validateComponentCode(code) {
  return request({
    url: '/track/component/code/validate?code=' + code,
    method: 'post',
  })
}

export function validateComponentName(data) {
  return request({
    url: '/track/component/name/validate',
    method: 'post',
    data,
  })
}

export function getAbnormalStatistics(data) {
  return request({
    url: '/track/abnormalStatistics/list',
    method: 'post',
    data,
  })
}

export function excludeMark(data) {
  return request({
    url: '/track/abnormalStatistics/exclude',
    method: 'put',
    data,
  })
}

export function restoreMark(data) {
  return request({
    url: '/track/abnormalStatistics/restore',
    method: 'put',
    data,
  })
}

export function amendMark(data) {
  return request({
    url: '/track/abnormalStatistics/amend',
    method: 'put',
    data,
  })
}

export function addTrackEarlywarn(data) {
  return request({
    url: '/trackEarlywarning',
    method: 'post',
    data,
  })
}

export function updateTrackEarlywarn(data) {
  return request({
    url: '/trackEarlywarning',
    method: 'put',
    data,
  })
}

export function getTrackEarlywarnList(data) {
  return request({
    url: '/trackEarlywarning/list',
    method: 'post',
    data,
  })
}

export function enableTrackEarlywarn(id) {
  return request({
    url: '/trackEarlywarning/enable?id=' + id,
    method: 'put',
  })
}

export function disableTrackEarlywarn(id) {
  return request({
    url: '/trackEarlywarning/disable?id=' + id,
    method: 'put',
  })
}

export function deleteTrackEarlywarn(id) {
  return request({
    url: '/trackEarlywarning?id=' + id,
    method: 'delete',
  })
}
export function getTrackEarlywarnChannelConfig(params) {
  return request({
    url: '/trackEarlywarning/channelConfig',
    method: 'get',
    params,
  })
}

export function insertBizModule(data) {
  return request({
    url: '/trackPageVisit/module',
    method: 'post',
    data,
  })
}

export function updateBizModule(data) {
  return request({
    url: '/trackPageVisit/module',
    method: 'put',
    data,
  })
}

export function getBizModule(data) {
  return request({
    url: '/trackPageVisit/module/list',
    method: 'post',
    data,
  })
}

export function deleteBizModule(id) {
  return request({
    url: '/trackPageVisit/module/delete?moduleID=' + id,
    method: 'delete',
  })
}

export function canDeleteModule(id) {
  return request({
    url: '/trackPageVisit/module/delete/confirmation?moduleID=' + id,
    method: 'post',
  })
}

export function getAllBizModules() {
  return request({
    url: '/trackPageVisit/module/alllist',
    method: 'post',
  })
}

export function getPageVisitMarks(data) {
  return request({
    url: '/trackPageVisit/mark/list',
    method: 'post',
    data,
  })
}

export function insertPageVisitMarks(data) {
  return request({
    url: '/trackPageVisit/mark',
    method: 'post',
    data,
  })
}

export function updatePageVisitMark(data) {
  return request({
    url: '/trackPageVisit/mark',
    method: 'put',
    data,
  })
}

export function deletePageVisitMark(id) {
  return request({
    url: '/trackPageVisit/mark/delete?id=' + id,
    method: 'delete',
  })
}

export function generatePageVisitMark(data) {
  return request({
    url: '/trackPageVisit/generate/mark',
    method: 'post',
    data,
  })
}

// 可视化圈选
export function getTrackUser(params) {
  return autotrackrequest({
    url: '/track/getUser',
    method: 'get',
    params,
    loading: true,
  })
}
// 可视化圈选日志
export function postTrackRollingLogs(data) {
  return autotrackrequest({
    url: '/track/logs',
    method: 'post',
    data,
  })
}

// 查找页面埋点
export function getTrack(params) {
  return request({
    url: '/v2/track',
    method: 'get',
    params,
  })
}
