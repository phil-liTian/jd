// 抖音拓展点配置相关类型
export interface TiktokSetTemplateRequest {
  mallId: string
  solutionId: string
  operator: string
  releaseReason: string
  open_ability_impl_list?: any[]
}

export interface TiktokBuildTemplateRequest {
  mallId: string
  solutionId: string
  operator: string
  releaseReason: string
}

export interface TiktokDeployTemplateRequest {
  mallId: string
  solutionId: string
  operator: string
  releaseReason: string
  publishId: string
}