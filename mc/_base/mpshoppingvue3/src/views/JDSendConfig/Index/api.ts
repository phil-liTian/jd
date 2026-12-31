import request from '@/utils/request'

/**
 * POST 添加或更新京东速配配置
 * @param data 配置数据
 * @returns 操作结果
 */
export function JDSendConfigAddUpdateAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/JDSendConfig/AddUpdate',
    method: 'post',
    data
  })
}

export function JDSendConfigGetAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/JDSendConfig/Get',
    method: 'get',
    params: data
  })
}