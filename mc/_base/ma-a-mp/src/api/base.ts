import request from '@/utils/request'

// 基础信息
export function getBaseInfo(params) {
  return request({
    url: '/api/ims/home/getBaseInfo',
    method: 'get',
    params,
    extraData: { showLoading: false, ...params },
  })
}

// 获取全局消息
export function getNewNotice() {
  return request({
    url: '/api/ims/home/getNewNotice',
    method: 'get',
    extraData: { showLoading: false },
  })
}

// 项目列表
export function getProjectList(params: any) {
  return request({
    url: '/api/ims/v3/home/getProjectList',
    method: 'get',
    params,
    extraData: { showLoading: false },
  })
}

// 执行api
export function executeApi(data: any) {
  let obj = {}
  if (data.method === 'post') {
    obj.data = data.data
  } else {
    obj.params = data.data
  }
  return request({
    url: data.url,
    method: data.method,
    ...obj,
    extraData: { showLoading: false },
  })
}
