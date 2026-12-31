/**
 * 商品标签项
 */
export interface LabelItem {
  ID: number
  Name: string
  CreateTime: string
  Status: number
  Photos?: number[]
}

/**
 * 图片素材项
 */
export interface SourceItem {
  ID: number
  Url: string
  IsDefault: boolean
  RID: number
}

/**
 * 保存标签表单
 */
export interface SaveLabelForm {
  Id: number
  Name: string
  Photos: number[]
  MallId: number
  Type: number // 标签类型：商品标签=1，服务标签=2
}

/**
 * 删除素材请求
 */
export interface DelSourcesRequest {
  mallId: number
  PhotoIds: number[]
}