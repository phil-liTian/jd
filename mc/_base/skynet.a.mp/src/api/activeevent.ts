import request from '@/utils/request'

// 活跃事件 元数据
export function getActiveeventMetadata() {
  return request({
    url: '/activeevent/metadata',
    method: 'get',
  })
}

// 活跃事件 运算符
export function getActiveeventOperator() {
  return request({
    url: '/activeevent/filter/condition/operator',
    method: 'get',
  })
}

// 活跃事件 枚举
export function getActiveeventEnum() {
  return request({
    url: '/activeevent/enum',
    method: 'get',
  })
}
// 活跃事件 已配置项目ID
export function getActiveeventProjectIDs() {
  return request({
    url: '/activeevent/projectIDs',
    method: 'get',
  })
}

// 活跃事件 列表
export function getActiveeventList(data: any) {
  return request({
    url: '/activeevent/list',
    method: 'post',
    data,
  })
}

// 活跃事件 新增/编辑
export function postActiveevent(data: any) {
  return request({
    url: '/activeevent',
    method: 'post',
    data,
  })
}

// 活跃事件 删除
export function deleteActiveevent(params: any) {
  return request({
    url: '/activeevent',
    method: 'delete',
    params,
  })
}

// 活跃事件 获取定义详情
export function getActiveeventDetail(params: any) {
  return request({
    url: '/activeevent/detail',
    method: 'get',
    params,
  })
}

// 活跃事件 复制项目
export function postActiveeventCopy(data: any) {
  return request({
    url: '/activeevent/copy',
    method: 'post',
    data,
  })
}
