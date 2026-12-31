/*
 * @Author: JoyCode Agent
 * @Date: 2025-11-18
 * @Description: 消息相关接口
 */
import instance from './instance'
export const getMall = function (data) {
  return instance('api/home/Mall/Get', data, false, {
    mallIdKey: 'ID',
  })
}