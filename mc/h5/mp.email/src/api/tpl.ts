import request from '@/utils/request'
import { LocationQueryValue } from 'vue-router'
const api = '/api/email'

/**
 * @Author: fdb
 * @Date: 2022-01-17 11:38:41
 * @Desc: 模板列表
 * @Params: 模板列表
 */
interface TplList {
  title?: number | string
  pageIndex: number
  pageSize: number
}
export function getPublicTemplateList(data: TplList): Promise<unknown> {
  return request({
    url: api + '/template/getPublicTemplateList',
    data,
  })
}

/**
 * @Author: fdb
 * @Date: 2022-01-17 15:15:53
 * @Desc:获取模板详情
 * @Params:获取模板详情
 */
interface TplDetail {
  id: LocationQueryValue | LocationQueryValue[]
}
export function getPublicTemplate(data: TplDetail): Promise<unknown> {
  return request({
    url: api + '/template/getPublicTemplate',
    data,
  })
}

/**
 * @Author: fdb
 * @Date: 2022-01-17 15:51:23
 * @Desc: 添加修改模板
 * @Params: 添加修改模板
 */
export function templateAdd(data: TplDetail): Promise<unknown> {
  return request({
    url: api + '/template/templateAdd',
    data,
  })
}
