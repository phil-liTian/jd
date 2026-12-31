import { request_service } from '@/utils/request'
const appsrc = '/api/msg2'
const docsrc = '/api/docs'

export function getMiniAppList(data: object): Promise<any> {
  return request_service({
    url: appsrc + '/channel/getMiniAppList',
    data,
  })
}

export function getRelatedList(data: object): Promise<any> {
  return request_service({
    url: docsrc + '/docinfos/related/list ',
    data,
  })
}
