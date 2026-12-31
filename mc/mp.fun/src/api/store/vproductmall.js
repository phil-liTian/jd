import { request } from '@/utils/request'
//默认为post请求，重新定义请求方式需在request中定义： method: '请求方式'

export function getPageListApi(data) {
  return request({
    url: '/Store/V1/vproductmall/getPageList',
    data,
  })
}
export function addApi(data) {
  return request({
    url: '/Store/V1/vproductmall/add',
    data,
  })
}
export function delApi(data) {
  return request({
    url: '/Store/V1/vproductmall/delete',
    data,
  })
}
export function updateApi(data) {
  return request({
    url: '/Store/V1/vproductmall/update',
    data,
  })
}

export function getByIdApi(data) {
  return request({
    url: '/Store/V1/vproductmall/GetByID',
    data,
  })
}
export function getVproductMallByIdApi(data) {
  return request({
    url: '/Store/V1/vproductmall/GetByID',
    data,
  })
}
export function updateChangStockApi(data) {
  return request({
    url: '/Store/V1/vproductmall/updatestock',
    data,
  })
}
export function getRecordApi(data) {
  return request({
    url: '/Store/V1/vproductmall/GetVStockHistoryPageList',
    data,
  })
}
