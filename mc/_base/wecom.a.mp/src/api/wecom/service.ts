import request from '@/utils/request'
const api = '/api/enterprisewx'

// 获取RSA公钥私钥
export function getRSASecretApi(data: any): Promise<unknown> {
  return request({
    url: api + '/service/getRSASecret',
    params: data,
    method: 'get',
  })
}

// 查询数据字典
export function getBasicDataApi(data: any): Promise<unknown> {
  return request({
    url: api + '/service/getBasicData',
    data,
  })
}

// 获取卡等级列表
export function getUserCardTypeListApi(data: any): Promise<unknown> {
  return request({
    url: api + '/service/user/getMemberCardConfig',
    data,
  })
}
