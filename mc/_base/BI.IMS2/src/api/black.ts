import request from '@/utils/request'

export function getBlackConfig() {
  return request({
    url: '/api/ims/black/getBlackConfig',
    method: 'get',
    extraData: { showLoading: false },
  })
}

// 新增修改分类
export function saveBlackConfig(data: any) {
  return request({
    url: '/api/ims/black/saveBlackConfig',
    method: 'post',
    data,
  })
}