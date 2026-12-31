/**
 * 资质配置表单数据
 */
export interface QualifyFormData {
  mallID: number
  shopID: number
  IsOpen: boolean
  Desc: string
}

/**
 * 获取资质配置响应数据
 */
export interface GetQualifyConfigResponse {
  IsOpen: boolean
  Desc: string
}