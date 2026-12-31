import request from '@/utils/request'

/**
 * 获取商场消息推送配置
 */
export function getMessageConfig(data: { mallId: number }): Promise<any> {
  return request({
    url: `/api/shopping/MallConfig/GetMessageConfig?mallId=${data.mallId}`,
    method: 'post',
    data,
  })
}

/**
 * 保存商场消息推送配置
 */
export function saveMessageConfig(data: any): Promise<any> {
  return request({
    url: '/api/shopping/MallConfig/SaveMessageConfig',
    method: 'post',
    data,
  })
}