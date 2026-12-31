import request from '@/utils/request'
// 获取列表
export function getProjectGroupToMallList() {
  return request({
    url: '/projectGroupToMall/list',
    method: 'get',
  })
}

// 数据源更新
export function putProjectGroupToMall(data: any) {
  return request({
    url: '/projectGroupToMall',
    method: 'put',
    data,
  })
}
