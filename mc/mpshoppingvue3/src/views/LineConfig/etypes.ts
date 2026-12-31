export interface LineConfigItem {
  ID: number
  Name: string
  WorkShopType: number | string
  No: string
  AreaNo: string
  Status: number
  UpdateTime: string
  Updator: string
}

export interface LineConfigForm {
  id: string
  name: string
  no: string
  areaNo: string
  workShopType: string
}

export interface WorkShopConfigForm {
  logisticyType: string
  printAct: boolean
  actLink: string
  workShopType: string
  sender: string
  senderMobile: string
  sendAddress: string
}

export interface LineConfigListParams {
  MallID: number
  PageIndex: number
  PageSize: number
}