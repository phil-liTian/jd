import { request } from '@/utils/request'
//默认为post请求，重新定义请求方式需在request中定义： method: '请求方式'

export function getPageListApi(data) {
  return request({
    url: '/Store/V1/vproduct/getPageList',
    method: 'post',
    data,
  })
}

export function getVproductListApi(data) {
  return request({
    url: '/Store/V1/vproduct/getList',
    method: 'post',
    data,
  })
}
export function addApi(data) {
    return request({
      url: '/Store/V1/vproduct/add',
      method: 'post',
      data,
    })
  }
  export function delApi(data) {
    return request({
      url: '/Store/V1/vproduct/delete',
      method: 'post',
      data,
    })
  }
  export function updateApi(data) {
    return request({
      url: '/Store/V1/vproduct/update',
      method: 'post',
      data,
    })
  }

  export function getByIdApi(data) {
    return request({
      url: '/Store/V1/vproduct/GetByID',
      method: 'post',
      data,
    })
  }



