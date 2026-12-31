/*
 * @Author: your name
 * @Date: 2022-03-01 15:26:45
 * @LastEditTime: 2022-03-01 15:39:17
 * @LastEditors: Please set LastEditors
 * @Description: 打开koroFileHeader查看配置 进行设置: https://github.com/OBKoro1/koro1FileHeader/wiki/%E9%85%8D%E7%BD%AE
 * @FilePath: \Weapp.Custom\custom\吾悦月租车\extra\apis\shop\index.ts
 */

import { ApiRes } from 'custom/吾悦月租车/@types/apiRes'
import instance from '../instance'

const uris = {
  GroupMalls: 'api/custom/XCWY/GroupMalls',
}

export const GroupMalls = function():Promise<ApiRes<unknown>> {
  return instance(uris.GroupMalls, { groupId: getApp().globalData.groupId }, true)
}