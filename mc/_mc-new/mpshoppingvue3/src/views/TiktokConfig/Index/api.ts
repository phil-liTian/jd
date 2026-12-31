import request from '@/utils/request'
import type { TiktokSetTemplateRequest, TiktokBuildTemplateRequest, TiktokDeployTemplateRequest } from './etypes'

/**
 * 1. 配置开放能力
 */
export function setTemplate(data: TiktokSetTemplateRequest): Promise<unknown> {
  return request({
    url: '/api/shopping/TiktokSolution/SetTemplate',
    method: 'post',
    data,
  })
}

/**
 * 2. 构建开放能力接口
 */
export function buildTemplate(data: TiktokBuildTemplateRequest): Promise<unknown> {
  return request({
    url: '/api/shopping/TiktokSolution/BuildTemplate',
    method: 'post',
    data,
  })
}

/**
 * 3. 部署开放能力
 */
export function deployTemplate(data: TiktokDeployTemplateRequest): Promise<unknown> {
  return request({
    url: '/api/shopping/TiktokSolution/DeployTemplate',
    method: 'post',
    data,
  })
}