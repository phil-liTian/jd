import request from '@/utils/request'

// 获取 etl 计算元数据
export function getEtlOperator() {
  return request({
    url: '/etl/filter/condition/operator',
    method: 'get',
  })
}
// 获取 etl 列表
export function getEtlList() {
  return request({
    url: '/etl/event/list',
    method: 'get',
  })
}
// 新增 etl 事件
export function postEtlEvent(data: any) {
  return request({
    url: '/etl/event',
    method: 'post',
    data,
  })
}
// 更新 etl 事件
export function putEtlEvent(data: any) {
  return request({
    url: '/etl/event',
    method: 'put',
    data,
  })
}
// 删除 etl 事件
export function deleteEtlEvent(id: any) {
  return request({
    url: '/etl/event/' + id,
    method: 'delete',
  })
}
// 获取 etl 定义详情
export function getEtlEvent(id: any) {
  return request({
    url: '/etl/event/' + id + '/definition',
    method: 'get',
  })
}
// 更新 etl 定义
export function putEtlEventDefinition(data: any) {
  return request({
    url: '/etl/event/definition',
    method: 'put',
    data,
  })
}

// 查看 已上线 sql
export function getEtlEventSql(id: any) {
  return request({
    url: '/etl/event/' + id + '/sql',
    method: 'get',
  })
}
// 查看 编辑 sql
export function postEtlEventSql(data: any) {
  return request({
    url: '/etl/event/sql',
    method: 'post',
    data,
  })
}

// db 字段
export function getEtlEventdbfields() {
  return request({
    url: '/etl/eventdbfields',
    method: 'get',
  })
}

// 更新运行状态
export function postEventRunStatus(id: any, params: any) {
  return request({
    url: '/etl/event/' + id + '/runStatus',
    method: 'post',
    params,
  })
}
// 更新详情
export function gettEtlEventUpdateinfo(id: any) {
  return request({
    url: '/etl/event/' + id + '/updateinfo',
    method: 'get',
  })
}
// 提交审核
export function postEventCommitAudit(data: any) {
  return request({
    url: '/etl/event/commit/audit',
    method: 'post',
    data,
  })
}
// 提交更新
export function postEventCommitUpdate(data: any) {
  return request({
    url: '/etl/event/commit/update',
    method: 'post',
    data,
  })
}
// 审核日志
export function gettEtlEventAuditLogs(id: any) {
  return request({
    url: '/etl/event/' + id + '/auditLogs',
    method: 'get',
  })
}
