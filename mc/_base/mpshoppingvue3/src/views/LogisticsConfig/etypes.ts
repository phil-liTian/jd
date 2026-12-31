export interface ExpressCompany {
  ID: number
  CompanyName: string
  CompanyCode: string
  WxDeliveryID?: string
  WxDeliveryName?: string
}

export interface SaveExpressCompanysRequest {
  id?: string
  companyName: string
  companyCode: string
  wxDeliveryID: string
  wxDeliveryName: string
  isAdd: boolean
}
