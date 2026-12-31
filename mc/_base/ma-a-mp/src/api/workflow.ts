import request from '@/utils/request'

export const workflowAPI = {
  get(id) {
    return request({
      params: { id: id },
      url: '/api/workflow/get',
      method: 'get'
    })
  },
  get1(id) {
    return request({
      params: { id: id },
      url: '/api/workflow1/get',
      method: 'get'
    })
  }
}
