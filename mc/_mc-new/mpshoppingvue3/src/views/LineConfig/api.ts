import request from '@/utils/request'

/**
 * POST /api/shopping/LineConfig/ListView
 * 获取产线配置列表
 * @param params - 请求参数
 * @returns Promise
 */
export function LineConfigListViewAPI(params: {
  MallID: number
  PageIndex: number
  PageSize: number
}): Promise<unknown> {
  return request({
    url: '/api/shopping/LineConfig/ListView',
    method: 'post',
    data: params
  })
}

/**
 * POST /api/shopping/LineConfig/ChangeStatus
 * 变更产线状态
 * @param data - 请求数据
 * @returns Promise
 */
export function LineConfigChangeStatusAPI(data: {
  MallID: number
  LineID: number
  LineStatus: number
  ChangeStatus: number
}): Promise<unknown> {
  return request({
    url: '/api/shopping/LineConfig/ChangeStatus',
    method: 'post',
    data
  })
}

/**
 * POST /api/shopping/LineConfig/SavePrintProgram
 * 保存产线配置
 * @param data - 请求数据
 * @returns Promise
 */
export function LineConfigSavePrintProgramAPI(data: {
  mallId: number
  id: string
  no: string
  name: string
  areaNo: string
  workShopType: string
}): Promise<unknown> {
  return request({
    url: '/api/shopping/LineConfig/SavePrintProgram',
    method: 'post',
    data
  })
}

/**
 * POST /api/shopping/LineConfig/SaveWorkShopConfig
 * 保存车间配置
 * @param data - 请求数据
 * @returns Promise
 */
export function LineConfigSaveWorkShopConfigAPI(data: {
  mallId: number
  logisticyType: string
  printAct: boolean
  actLink: string
  workShopType: string
  sender: string
  senderMobile: string
  sendAddress: string
}): Promise<unknown> {
  return request({
    url: '/api/shopping/LineConfig/SaveWorkShopConfig',
    method: 'post',
    data
  })
}

/**
 * POST /api/shopping/LineConfig/GetWorkShopConfig
 * 获取车间配置
 * @param data - 请求数据
 * @returns Promise
 */
export function LineConfigGetWorkShopConfigAPI(data: {
  MallID: number
  WorkShopType: string
}): Promise<unknown> {
  return request({
    url: '/api/shopping/LineConfig/GetWorkShopConfig',
    method: 'post',
    data
  })
}