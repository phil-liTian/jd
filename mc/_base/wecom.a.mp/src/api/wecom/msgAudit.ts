import request from '@/utils/request'
const api = '/api/enterprisewx'

// 查询会话存档配置
export function getMsgAuditConfigApi(data: any): Promise<unknown> {
  return request({
    url: api + '/msgAudit/getConfig',
    params: data,
    method: 'get',
  })
}

// 保存会话存档配置
export function saveUserCardTypeConfigApi(data: any): Promise<unknown> {
  return request({
    url: api + '/msgAudit/saveConfig',
    data,
  })
}

// 查询聊天记录列表
export function getMsgAuditListApi(data: any): Promise<unknown> {
  return request({
    url: api + '/msgAudit/list',
    data,
  })
}

// 查询聊天记录列表
export function getMsgAuditChatTargetListApi(data: any): Promise<unknown> {
  return request({
    url: api + '/msgAudit/getChatTargetList',
    data,
  })
}
