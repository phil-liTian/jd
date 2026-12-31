import request from '@/utils/request'
const api = '/api/enterprisewx'
//获取活动日历
export function getActiveCalendarApi(data: any): Promise<unknown> {
  return request({
    url: api + '/corpActivity/getActivityCalendar',
    data,
  })
}
//新增活动
export function addActiveApi(data: any): Promise<unknown> {
  return request({
    url: api + '/corpActivity/save',
    data,
  })
}
//修改活动状态
export function fixActiveStatusApi(data: any): Promise<unknown> {
  return request({
    url: api + '/corpActivity/updateStatus',
    data,
  })
}
//获取活动列表
export function getActiveListApi(data: any): Promise<unknown> {
  return request({
    url: api + '/corpActivity/list',
    data,
  })
}
// 根据id获取活动
export function getActiveConfitByIDApi(data: any): Promise<unknown> {
  return request({
    url: api + '/corpActivity/config',
    params: data,
    method: 'get',
  })
}
//新增任务
export function addTaskApi(data: any): Promise<unknown> {
  return request({
    url: api + '/corpJob/save',
    data,
  })
}
//修改任务状态
export function fixTaskStatusApi(data: any): Promise<unknown> {
  return request({
    url: api + '/corpJob/updateStatus',
    data,
  })
}
//获取任务列表
export function getTaskListApi(data: any): Promise<unknown> {
  return request({
    url: api + '/corpJob/list',
    data,
  })
}
// 根据id获取任务
export function getTaskConfitByIDApi(data: any): Promise<unknown> {
  return request({
    url: api + '/corpJob/config',
    params: data,
    method: 'get',
  })
}
