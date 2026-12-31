import requestFn from '@/utils/request'
const request = (data) => {
  data.data = {
    ...data.data,
    appCode: 3,
  }
  return requestFn(data)
}
/**
 * 获取用户列表
 */
export function chatWorkWorkbenchgetUserListAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/mkassist/workbench/getUserList',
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
    url: '/api/mkassist/workbench/getUserMessages',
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
    url: '/api/mkassist/workbench/getUserMessagesCurrent',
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
    url: '/api/mkassist/workbench/sendMessageToUser',
    data,
    returnOrigin: true,
  })
}
/**
 * 更新用户状态
 */
export function chatworkWorkbenchUpdateStatusAPI(data: unknown): Promise<unknown> {
  return request({
    url: '/api/mkassist/workbench/updateStatus',
    data,
    returnOrigin: true,
  })
}
/**
 * 结束会员
 */
export function chatworkWorkbenchStopManualAPI(data: unknown): Promise<unknown> {
  return request({
    url: '/api/mkassist/workbench/stopManual',
    data,
    returnOrigin: true,
  })
}
/**
 * 获取用户状态
 */
export function chatworkWorkbenchGetStatusAPI(data: unknown): Promise<unknown> {
  return request({
    url: '/api/mkassist/workbench/getManualInfoStatus',
    data,
    returnOrigin: true,
  })
}
// 获取用户信息
export function chatworkWorkbenchGetUserInfoAPI(data: unknown): Promise<unknown> {
  return request({
    url: '/api/mkassist/workbench/getUserInfo',
    data,
    returnOrigin: true,
  })
}
/**
 * 强制下线客服
 */
export function difyManualInfoForceOfflineAPI(data: unknown): Promise<unknown> {
  return request({
    url: '/api/mkassist/difyManualInfo/forceOffline',
    data,
    returnOrigin: true,
  })
}

/**
 * 根据会话ID查询手机号
 */
export function getMobileByConversationIdApi(data: any): Promise<unknown> {
  return request({
    url: '/api/mkassist/difyMessage/getMobileByConversationId',
    data,
    returnOrigin: true,
  })
}