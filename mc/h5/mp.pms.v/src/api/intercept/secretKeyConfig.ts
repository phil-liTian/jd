import request from '@/utils/request'

// 查询密钥配置列表分页
export function getSecretKeyListPage(data: any): Promise<unknown> {
  return request({
    url: '/api/liteappintercept/apifs/getListPage',
    data,
  })
}

// 查询指定密钥配置详情
export function getSecretKeyDetailById(data: any): Promise<unknown> {
  return request({
    url: '/api/liteappintercept/apifs/getDetailById',
    data,
  })
}

// 新增/编辑密钥配置
export function addOrUpdateSecretKey(data: any): Promise<unknown> {
  return request({
    url: '/api/liteappintercept/apifs/addorupdate',
    data,
  })
}

// 密钥配置上线
export function onlineSecretKey(data: any): Promise<unknown> {
  return request({
    url: '/api/liteappintercept/apifs/online',
    data,
  })
}

// 密钥配置下线
export function offlineSecretKey(data: any): Promise<unknown> {
  return request({
    url: '/api/liteappintercept/apifs/offline',
    data,
  })
}