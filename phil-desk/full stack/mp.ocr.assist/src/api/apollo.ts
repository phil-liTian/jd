import request from '@/utils/request2'

// 获取Apollo配置列表
export function getApolloConfigs(data: any) {
  return request({
    url: '/mc/apollo/config',
    method: 'post',
    data
  })
}

// 更新Apollo配置
export function updateApolloConfig(data: any) {
  return request({
    url: '/mc/apollo/config/update',
    method: 'post',
    data
  })
}