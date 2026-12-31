/*
 * @Author: Do not edit
 * @Date: 2022-02-25 12:04:35
 * @LastEditors: lqiao
 * @LastEditTime: 2022-02-25 12:07:23
 * @FilePath: \Weapp.Custom\custom\吾悦月租车\extra\apis\invoicing\index.ts
 * @Description: 开票相关
 */

import { ApiRes } from 'custom/吾悦月租车/@types/apiRes'
import instance from '../instance'

const uris = {
  invoicing: 'api/customv3/WuYue/invoicing',
}

export const invoicing = function(data):Promise<ApiRes<unknown>> {
  return instance(uris.invoicing, data, false)
}