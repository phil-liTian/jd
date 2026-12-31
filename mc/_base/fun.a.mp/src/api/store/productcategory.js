import { request } from '@/utils/request'

export function addApi(data) {
  return request({
    url: '/Store/V1/ProductCategory/Add',
    data,
  })
}

export function updateApi(data) {
  return request({
    url: '/Store/V1/ProductCategory/update',
    data,
  })
}
export function delApi(data) {
  return request({
    url: '/Store/V1/ProductCategory/delete',
    data,
  })
}

export function getTreeListApi(data) {
  return request({
    url: '/Store/V1/ProductCategory/GetList',
    data,
  })
}
export function getByIDApi(data) {
  return request({
    url: '/Store/V1/ProductCategory/getByID',
    data,
  })
}

export function getPageListApi(data) {
  return request({
    url: '/Store/V1/ProductCategory/getPageList',
    data,
  })
}
