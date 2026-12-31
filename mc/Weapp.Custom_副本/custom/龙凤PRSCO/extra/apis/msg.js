/*
 * @Author: JoyCode Agent
 * @Date: 2025-11-18
 * @Description: 消息相关接口
 */
import instance from './instance'
const api = require('../../utils/config/api')
const uris = {
  getUnreadMessageCount: `${api.ApiRoutUrl_Msg2}notifyMessage/getUnReadMessageCount`,
}

/**
 * @describe: 获取未读消息数量
 * @params: data - 请求参数，mallId 会自动添加
 * @return: Promise
 */
export const getUnreadMessageCount = function (data) {
  return instance(uris.getUnreadMessageCount, data, false, {
    mallIdKey: 'mallId',
  })
}