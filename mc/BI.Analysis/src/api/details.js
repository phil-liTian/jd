import request from '@/utils/request'

export function getDatabackupBadge() {
  return request({
    url: '/databackup/badge',
    method: 'get',
  })
}
//获取明细数据备份列表
export function getDatabackupTaskList(data) {
  return request({
    url: '/databackup/task/list',
    method: 'post',
    data,
  })
}
// 备份详情
export function getDatabackupTask(id) {
  return request({
    url: '/databackup/task/' + id,
    method: 'get',
  })
}
//新增明细数据备份
export function postDatabackupTask(data) {
  return request({
    url: '/databackup/task',
    method: 'post',
    data,
  })
}
//修改明细数据备份
export function putDatabackupTask(data) {
  return request({
    url: '/databackup/task',
    method: 'put',
    data,
  })
}
//删除明细数据备份
export function deleteDatabackupTask(id) {
  return request({
    url: '/databackup/task/' + id,
    method: 'delete',
  })
}

// 导出数据字典
export function getDatabackupTaskSchema(id) {
  return request({
    url: '/databackup/task/schema/' + id,
    method: 'get',
    responseType: 'blob',
    isResolveHeader: true,
  })
}
// 刷数据
export function postDatabackupTaskRefresh(id) {
  return request({
    url: '/databackup/task/refresh/' + id,
    method: 'post',
  })
}
//获取卡片列表
export function getDatabackupBookmarkList(data) {
  return request({
    url: '/databackup/bookmark/list',
    method: 'post',
    data,
  })
}
//获取日志列表
export function getDatabackupLogList(data) {
  return request({
    url: '/databackup/log/list',
    method: 'post',
    data,
  })
}
