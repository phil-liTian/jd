import request, { requestGet } from '@/utils/request'

export function get(mallId: any, id: any): Promise<unknown> {
  return requestGet('/weixin/menu/get?mallId=' + mallId + '&id=' + id)
}

export function getList(data: any): Promise<unknown> {
  return request({
    url: '/weixin/menu/getList',
    data,
  })
}

export function save(data: any): Promise<unknown> {
  return request({
    url: '/weixin/menu/save',
    data,
  })
}

export function publish(mallId: any, id: any): Promise<unknown> {
  return request({
    url: '/weixin/menu/publish?mallId=' + mallId + '&id=' + id,
  })
}

export function del(mallId: any, id: any): Promise<unknown> {
  return request({
    url: '/weixin/menu/del?mallId=' + mallId + '&id=' + id,
  })
}

export function getSysRefPhoto(mallId: any, refId: any, sysFunctionType: any): Promise<unknown> {
  return requestGet('/weixin/menu/getSysRefPhoto?mallId=' + mallId + '&refId=' + refId + '&sysFunctionType=' + sysFunctionType)
}

export function getMallMiniPrograms(mallId: any): Promise<unknown> {
  return requestGet('/weixin/menu/getMallMiniPrograms?mallId=' + mallId)
}