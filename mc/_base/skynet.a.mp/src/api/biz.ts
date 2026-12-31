import request from '@/utils/request'

export function getList() {
  return request({
    url: '/biz/list',
    method: 'get',
  })
}

export function updateBiz(data: any) {
  return request({
    url: '/biz',
    method: 'put',
    data,
  })
}
