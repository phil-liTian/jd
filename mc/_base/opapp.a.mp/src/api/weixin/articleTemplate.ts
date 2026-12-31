import request, { requestGet } from '@/utils/request'

export function get(mallId: any, id: any): Promise<unknown> {
  return requestGet('/weixin/articleTemplate/get?mallId=' + mallId + '&id=' + id)
}

export function getList(mallId: any, pageIndex: any, pageSize: any): Promise<unknown> {
  return requestGet('/weixin/articleTemplate/getList?mallId=' + mallId + '&pageIndex=' + pageIndex + '&pageSize=' + pageSize)
}

export function create(data: any): Promise<unknown> {
  return request({
    url: '/weixin/articleTemplate/create',
    data,
  })
}

export function del(mallId: any, id: any): Promise<unknown> {
  return request({
    url: '/weixin/articleTemplate/del?mallId=' + mallId + '&id=' + id,
  })
}

export function Sysfunction(data: any): Promise<unknown> {
  return request({
    baseURL: '/api/mp',
    url: '/Sysfunction/CommonSysfunction',
    data,
  })
}

export function SysfunctionList(data: any): Promise<unknown> {
  return request({
    baseURL: '/api/mp',
    url: '/Sysfunction/SysfunctionList',
    data,
  })
}

export function GetSysfuncCategoryList(data: any): Promise<unknown> {
  return request({
    baseURL: '/api/mp',
    url: '/Sysfunction/GetSysfuncCategoryList',
    data,
  })
}
