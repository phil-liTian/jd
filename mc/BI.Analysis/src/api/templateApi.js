import request from '@/utils/request'

//获取高级模板列表
export function getTemplate(data) {
  return request({
    url: '/template/dropdown',
    method: 'get',
    data,
  })
}

//高级模板查询
export function templateSearch(params, data) {
  return request({
    url: `/template/search`,
    data: data,
    method: 'post',
    params: params,
  })
}

//禁用模板 卡片编辑
export function getDisabledTemplate(id) {
  return request({
    url: '/template/dropdown/' + id,
    method: 'get',
  })
}

//卡片组合
export function getcombination() {
  return request({
    url: '/combination/metadata',
    method: 'get',
  })
}

// 获取异步模板列表
export function getOfflineTemplate(data) {
  return request({
    url: '/template/offline/dropdown',
    method: 'get',
    data,
  })
}
