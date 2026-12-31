import { request } from '@/utils/request'

export function addApi(data) {
  return request({
    url: '/Store/V1/Product/Add',
    data,
  })
}
export function updateShelfApi(data) {
  return request({
    url: '/Store/V1/Product/UpdateShelf',
    data,
  })
}
export function updateChangStockApi(data) {
  return request({
    url: '/Store/V1/Product/updateChangStock',
    data,
  })
}
  
export function updateApi(data) {
  return request({
    url: '/Store/V1/Product/update',
    data,
  })
}
export function delApi(data) {
  return request({
    url: '/Store/V1/Product/delete',
    data,
  })
}

export function getByIDApi(data) {
  return request({
    url: '/Store/V1/Product/getByID',
    data,
  })
}
export function getProductByIDApi(data) {
  return request({
    url: '/Store/V1/Product/getByID',
    data,
  })
}

export function getPageListApi(data) {
  return request({
    url: '/Store/V1/Product/getPageList',
    data,
  })
}

export function getPageHistoryListApi(data) {
  return request({
    url: '/Store/V1/ProductHistory/getPageList',
    data,
  })
}

