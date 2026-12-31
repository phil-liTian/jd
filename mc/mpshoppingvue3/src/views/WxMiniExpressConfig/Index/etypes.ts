// 物流渠道配置项
export interface ExpressConfigItem {
  ID: number
  MallID: number
  ShopID: number
  DeliveryID: string
  DeliveryName: string
  BizID: string
  BizPwd?: string
  BindTime: string
  Updator: string
  Status: number // 0:禁用 1:正常 -1:删除
}

// 物流公司列表项
export interface ExpressCompanyItem {
  DeliveryId: string
  DeliveryName: string
}

// 打印员列表项
export interface PrinterItem {
  MallID: number
  ShopID: number
  Name: string
  Mobile: string
}

// 表单数据
export interface ExpressConfigForm {
  id: number
  mallId: number
  shopId: number
  deliveryID: string
  deliveryName: string
  bizID: string
  bizPwd: string
}

// 打印员表单数据
export interface PrinterForm {
  name: string
  mobile: string
  mallId: number
  shopId: number
}

// 列表查询参数
export interface ListQueryParams {
  mallId: number
  shopId: number
  pageIndex: number
  pageSize: number
}