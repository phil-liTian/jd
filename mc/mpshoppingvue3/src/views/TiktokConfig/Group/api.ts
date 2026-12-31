import request from '@/utils/request'
import type { TiktokAppletConfig } from './etypes'

/**
 * 保存集团抖音小程序配置
 */
export function saveConfigForGroup(data: TiktokAppletConfig): Promise<unknown> {
  return request({
    url: '/api/shopping/TiktokAppletConfig/SaveConfig',
    method: 'post',
    data,
  })
}