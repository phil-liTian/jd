import { request } from '@/utils/request'

export function requestGetProjectList(data) {
  return request({
    url: '/project/getList',
    method: 'post',
    data,
  })
}

export default {
  requestGetProjectList,
}
