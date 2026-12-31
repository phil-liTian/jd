import request from '@/utils/request'
import requestAndUpload from '@/utils/request_upload'
// const api = '/api/aigc'
//const api = 'https://mp-t.mallcoo.cn/api/aigc'

// 查询场景列表
export function getScenarioList(data: any): Promise<unknown> {
  return request({
    url: '/api/aigc/scenario/getScenarioList',
    data,
  })
}

// 更新状态
export function updateStatus(data: any): Promise<unknown> {
  return request({
    url: '/api/aigc/scenario/updateStatus',
    data,
  })
}

// 编辑场景
export function update(data: any): Promise<unknown> {
  return requestAndUpload({
    url: '/api/aigc/scenario/update',
    data,
  })
}
// 新增/复制场景
export function add(data: any): Promise<unknown> {
  return requestAndUpload({
    url: '/api/aigc/scenario/add',
    data,
  })
}
// 查询场景
export function getScenario(data: any): Promise<unknown> {
  return request({
    url: '/api/aigc/scenario/getScenario',
    data,
  })
}
//查询会话历史记录
export function getTextHistoryList(data: any): Promise<unknown> {
  return request({
    url: '/api/aigc/textHistory/getTextHistoryList',
    data,
  })
}
//查询会话历史记录详情
export function getHistoryDetail(data: any): Promise<unknown> {
  return request({
    url: '/api/aigc/textHistory/getHistoryDetail',
    data,
  })
}
// 删除场景
export function delScenario(data: any): Promise<unknown> {
  return request({
    url: '/api/aigc/scenario/delScenario',
    data,
  })
}

// 调试上传索引文件
export function uploadFile(data: any): Promise<unknown> {
  return requestAndUpload({
    url: '/api/aigc/scenario/uploadFile',
    data,
  })
}
