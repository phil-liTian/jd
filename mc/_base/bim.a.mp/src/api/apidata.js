import request from '@/utils/request'
//菜单
export function getApiEventTaintList(data) {
  return request({
    url: '/ApiEventTaint/list',
    method: 'post',
    data,
  })
}
/** 删除 api 过滤数据 **/
export function deleteApiEventTaint(id) {
  return request({
    url: `/ApiEventTaint/${id}`,
    method: 'delete',
  })
}
// 新增  api 过滤数据
export function addApiEventTaint(data) {
  return request({
    url: '/ApiEventTaint',
    method: 'post',
    data,
  })
}
