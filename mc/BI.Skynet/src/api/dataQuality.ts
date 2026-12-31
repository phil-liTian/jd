import request from '@/utils/request'
import { getCondEventItems } from '@/api/eventfield'

// 获取增量数据比对列表
export function getIncrementCheckList(data: any) {
  return request({
    url: '/data/quality/event/check/list',
    method: 'post',
    data,
  })
}

// 获取基础事件下拉选项
export function getBaseEventItems() {
  return request({
    url: '/baseevent/selectItems',
    method: 'get',
  })
}

// 获取组合事件下拉选项
export { getCondEventItems }

// 获取基础事件下拉选项
export function getCondBaseEventRelations() {
  return request({
    url: '/condevent/baseevent/relation',
    method: 'get',
  })
}
// 获取商场列表
export function getMallList() {
  return request({
    url: '/mall/list',
    method: 'get',
  })
}

// 诊断任务列表
export function getTaskList(data: any) {
  return request({
    url: '/data/quality/task/list',
    method: 'post',
    data,
  })
}

// 新建诊断任务
export function postTaskGenerate(data: any) {
  return request({
    url: '/data/quality/task/generate',
    method: 'post',
    data,
  })
}
// 删除诊断任务
export function delTaskGenerate(params: number) {
  return request({
    url: '/data/quality/task/' + params,
    method: 'delete',
  })
}

// 重新诊断
export function putReviewTask(params: number) {
  return request({
    url: '/data/quality/task/review/' + params,
    method: 'put',
  })
}

// 获取异常信息
export function getDiagnosis(data: object) {
  return request({
    url: '/data/quality/event/diagnosis/reference',
    method: 'post',
    data
  })
}

// 备注
export function putTaskRemark(data: object) {
  return request({
    url: '/data/quality/task/event/check/remark',
    method: 'put',
    data
  })
}

// 枚举监控（异常列表）
export function postAbnormalList(data: any) {
  return request({
    url: '/enum/quality/abnormal/list',
    method: 'post',
    data,
  })
}

// 枚举监控（修复）
export function postAbnormalRepair(data: any) {
  return request({
    url: '/enum/quality/abnormal/repair',
    method: 'put',
    data,
  })
}
// 枚举监控（排除）
export function postAbnormalExclude(id: any) {
  return request({
    url: '/enum/quality/abnormal/exclude/'+id,
    method: 'put',
  })
}
// 枚举监控（删除）
export function postAbnormalRecord(id: any) {
  return request({
    url: '/enum/quality/abnormal/record/'+id,
    method: 'delete',
  })
}
