/**
 * 物流公司
 */
export interface ExpressCompany {
  /** ID */
  ID: number
  /** 快递公司名称 */
  CompanyName: string
  /** 快递公司编号 */
  CompanyCode: string
  /** 微信运力Id */
  WxDeliveryID?: string
  /** 微信运力名称 */
  WxDeliveryName?: string
  /** 创建时间 */
  CreateTime: string
}

/**
 * 保存物流公司请求
 */
export interface SaveExpressCompanyRequest {
  /** ID */
  id: string
  /** 快递公司名称 */
  companyName: string
  /** 快递公司编号 */
  companyCode: string
  /** 微信运力Id */
  wxDeliveryID: string
  /** 微信运力名称 */
  wxDeliveryName: string
  /** 是否禁用 */
  isDisabled: boolean
  /** 是否新增 */
  isAdd: boolean
}

/**
 * 微信运力数据
 */
export interface WxDeliveryCapacity {
  /** 运力Id */
  delivery_id: string
  /** 运力名称 */
  delivery_name: string
  /** 运力编码 */
  delivery_code?: string
}

/**
 * 微信运力列表响应
 */
export interface WxDeliveryCapacityResponse {
  /** 运力列表 */
  delivery_list: WxDeliveryCapacity[]
}