import request from '@/utils/request'

/**
 * 获取用户列表
 */
export function chatWorkWorkbenchgetUserListAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/assistant/workbench/getUserList',
    data,
    returnOrigin: true,
    extraData: {
      showLoading: false,
    },
  })
}
/**
 * 获取历史用户消息列表
 */
export function chatWorkworkbenchGetUserMessagesAPI(data: unknown): Promise<unknown> {
  return request({
    url: '/api/assistant/workbench/getUserMessages',
    data,
    returnOrigin: true,
    extraData: {
      showLoading: false,
    },
  })
}
/**
 * 获取最新的用户消息列表
 */
export function chatWorkworkbenchGetUserMessagesCurrentAPI(data: unknown): Promise<unknown> {
  return request({
    url: '/api/assistant/workbench/getUserMessagesCurrent',
    data,
    returnOrigin: true,
    extraData: {
      showLoading: false,
    },
  })
}

/**
 * 发送消息给用户
 */
export function chatworkWorkbenchsendMessageToUserAPI(data: unknown): Promise<unknown> {
  return request({
    url: '/api/assistant/workbench/sendMessageToUser',
    data,
    returnOrigin: true,
  })
}
/**
 * 更新用户状态
 */
export function chatworkWorkbenchUpdateStatusAPI(data: unknown): Promise<unknown> {
  return request({
    url: '/api/assistant/workbench/updateStatus',
    data,
    returnOrigin: true,
  })
}
/**
 * 结束会员
 */
export function chatworkWorkbenchStopManualAPI(data: unknown): Promise<unknown> {
  return request({
    url: '/api/assistant/workbench/stopManual',
    data,
    returnOrigin: true,
  })
}
/**
 * 获取用户状态
 */
export function chatworkWorkbenchGetStatusAPI(data: unknown): Promise<unknown> {
  return request({
    url: '/api/assistant/workbench/getManualInfoStatus',
    data,
    returnOrigin: true,
  })
}
