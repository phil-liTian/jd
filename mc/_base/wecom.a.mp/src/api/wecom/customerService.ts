import request from '@/utils/request'
const api = '/api/enterprisewx'

// 新增客服账号
export function addKfApi(data: any): Promise<unknown> {
  return request({
    url: api + '/corpKf/add',
    data,
  })
}

// 查询客服配置
export function getKfConfigApi(data: any): Promise<unknown> {
  return request({
    url: api + '/corpKf/config',
    params: data,
    method: 'get',
  })
}

// 修改客服配置
export function updateKfConfigApi(data: any): Promise<unknown> {
  return request({
    url: api + '/corpKf/update',
    data,
  })
}

// 根据客服ID获取客服地址
export function getKfAddressApi(data: any): Promise<unknown> {
  return request({
    url: api + '/corpKf/getAddress',
    params: data,
    method: 'get',
  })
}

// 项目客服列表
export function getKfListApi(data: any): Promise<unknown> {
  return request({
    url: api + '/corpKf/list',
    data,
  })
}

// 下游商户客服列表
export function getKfChainListApi(data: any): Promise<unknown> {
  return request({
    url: api + '/corpKf/chain/list',
    data,
  })
}

// 接待员列表
export function getReceptionListApi(data: any): Promise<unknown> {
  return request({
    url: api + '/corpKf/receptionist',
    params: data,
    method: 'get',
  })
}

// 接待员列表
export function getShopDownListApi(data: any): Promise<unknown> {
  return request({
    url: api + '/corpKf/getShopDownList',
    params: data,
    method: 'get',
  })
}

// 添加客服图片
export function addKfImageApi(data: any): Promise<unknown> {
  return request({
    url: api + '/corpKf/addKfImage',
    data,
    headers: {
      'Content-Type': 'multipart/form-data',
    },
  })
}

// 导出客服
export function downloadKfListApi(data: any): Promise<unknown> {
  return request({
    url: api + '/corpKf/export',
    data,
    responseType: 'blob',
  })
}

// 删除客服
export function deleteKfApi(data: any): Promise<unknown> {
  return request({
    url: api + '/corpKf/delete',
    data,
  })
}