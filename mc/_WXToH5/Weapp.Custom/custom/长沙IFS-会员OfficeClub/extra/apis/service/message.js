import instance from '../instance'

const uris = {
  getMessageUri: 'api/home/Message/GetList',
  readMessageUri: 'api/home/App/ReadMessage',
  getNoticeFavoriteAndCheckinCount: 'api/user/user/GetNoticeFavoriteAndCheckinCount',
}

/**
 * @describe: 获取消息列表
 * @user: holmes
 * @date: 2021/10/13
 * @params:
 * @return:
 */

export const getMessageList = function(data) {
  return instance(uris.getMessageUri, data, false)
}
/**
 * @describe: 读message
 * @user: holmes
 * @date: 2021/10/14
 * @params:
 * @return:
 */

export const readMessage = function(data) {
  return instance(uris.readMessageUri, data, false)
}
/**
 * @describe: 读message
 * @user: holmes
 * @date: 2021/10/14
 * @params:
 * @return:
 */

export const getNoticeFavoriteAndCheckinCount = function(data) {
  return instance(uris.getNoticeFavoriteAndCheckinCount, data, false)
}
