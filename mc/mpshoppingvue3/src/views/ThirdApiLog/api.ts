import request from '@/utils/request'
import type { ThirdApiLogResponse } from './etypes'

/**
 * 获取第三方接口日志列表
 * POST /api/shopping/ThirdApiLog/GetList
 * @param data 查询参数
 * @returns Promise<ThirdApiLogResponse>
 */
export function getThirdApiLogListAPI(data: any): Promise<ThirdApiLogResponse> {
  return request({
    url: '/api/shopping/ThirdApiLog/GetList',
    method: 'post',
    data,
  })
}
