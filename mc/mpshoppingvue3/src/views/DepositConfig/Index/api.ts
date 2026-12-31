import request from '@/utils/request'

/**
 * GET /api/shopping/MallProduct/GetShops/{mallID}?excludeDel={excludeDel}&includeGroup={includeGroup}
 * 获取商场下商户列表
 */
export function MallProductGetShopsAPI(mallID: number, excludeDel: boolean, includeGroup: boolean): Promise<unknown> {
  return request({
    url: `/api/shopping/MallProduct/GetShops/${mallID}?excludeDel=${excludeDel}&includeGroup=${includeGroup}`,
    method: 'get',
  })
}

/**
 * POST /api/shopping/DepositConfig/GetList
 * 获取寄存配置列表
 */
export function DepositConfigGetListAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/DepositConfig/GetList',
    method: 'post',
    data,
  })
}

/**
 * POST /api/shopping/DepositConfig/GetOne
 * 获取单个寄存配置
 */
export function DepositConfigGetOneAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/DepositConfig/GetOne',
    method: 'post',
    data,
  })
}

/**
 * POST /api/shopping/DepositConfig/Save
 * 保存寄存配置
 */
export function DepositConfigSaveAPI(data: any): Promise<unknown> {
  return request({
    url: '/api/shopping/DepositConfig/Save',
    method: 'post',
    data,
  })
}

/**
 * POST /api/shopping/DepositConfig/SaveExpressWay
 * 保存快递方式
 * @param id - 配置ID
 * @param expressWay - 快递方式
 * @param mallID - 商场ID
 */
export function DepositConfigSaveExpressWayAPI(id: number, expressWay: number, mallID: number): Promise<unknown> {
  return request({
    url: `/api/shopping/DepositConfig/SaveExpressWay`,
    method: 'post',
    data: { id, expressWay, mallID },
  })
}

/**
 * POST /api/shopping/DepositConfig/Recommend
 * 设置厂长推荐
 */
export function DepositConfigRecommendAPI(data: {
  mallId: number
  shopId: number
  depositConfigId: number
  uniqueID: string
}): Promise<unknown> {
  return request({
    url: '/api/shopping/DepositConfig/Recommend',
    method: 'post',
    data,
  })
}

/**
 * POST /api/shopping/DepositConfig/CancelRecommend
 * 取消厂长推荐
 */
export function DepositConfigCancelRecommendAPI(data: {
  mallId: number
  shopId: number
  depositConfigId: number
  uniqueID: string
}): Promise<unknown> {
  return request({
    url: '/api/shopping/DepositConfig/CancelRecommend',
    method: 'post',
    data,
  })
}
