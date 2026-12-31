import instance from './instance'

export const getUnReadMessageCount = (data, options) => instance('api/msg2/notifyMessage/getUnReadMessageCount', data, false, {
  isShowLoading: typeof options?.isShowLoading === 'boolean' ? options?.isShowLoading: true,
})
export const getMessageList = (data, options) => instance('api/msg2/notifyMessage/getMessageList', data, false, {
  isShowLoading: typeof options?.isShowLoading === 'boolean' ? options?.isShowLoading: true,
})
