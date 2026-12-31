import { request } from '@/utils/request'

export function requestGetPageUser(params) {
  return request({
    url: '/account/getPageUser',
    method: 'post',
    data: params,
  })
}

export default {
  requestGetPageUser,
}
