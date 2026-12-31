import request from '@/utils/request'
import type {
  ExpressConfigItem,
  ExpressCompanyItem,
  PrinterItem,
  ExpressConfigForm,
  PrinterForm,
  ListQueryParams,
} from './etypes'

const baseUrl = '/api/shopping/WxMiniExpressConfig'

/**
 * 获取物流渠道配置列表（商场级）
 */
export function getExpressConfigList(data: ListQueryParams): Promise<{
  Code: number
  Data: ExpressConfigItem[]
  Count: number
  Message: string
}> {
  return request({
    url: `${baseUrl}/GetList`,
    method: 'post',
    data,
  })
}

/**
 * 获取物流渠道配置列表（商户级）
 */
export function getExpressConfigListForShop(data: ListQueryParams): Promise<{
  Code: number
  Data: ExpressConfigItem[]
  Count: number
  Message: string
}> {
  return request({
    url: `${baseUrl}/GetListForShop`,
    method: 'post',
    data,
  })
}

/**
 * 获取物流公司列表
 */
export function getExpressCompany(params: { mallid: number; shopId: number }): Promise<{
  Code: number
  Data: ExpressCompanyItem[]
  Message: string
}> {
  return request({
    url: `${baseUrl}/GetExpressCompany?mallid=${params.mallid}&shopId=${params.shopId}`,
    method: 'post',
    data:params,
  })
}

/**
 * 保存物流渠道配置（商场级）
 */
export function saveExpressConfig(data: ExpressConfigForm): Promise<{
  Code: number
  Data: any
  Message: string
}> {
  return request({
    url: `${baseUrl}/SaveConfig`,
    method: 'post',
    data,
  })
}

/**
 * 保存物流渠道配置（商户级）
 */
export function saveExpressConfigForShop(data: ExpressConfigForm): Promise<{
  Code: number
  Data: any
  Message: string
}> {
  return request({
    url: `${baseUrl}/SaveConfigForShop`,
    method: 'post',
    data,
  })
}

/**
 * 更新物流渠道配置状态（商场级）
 */
export function updateExpressConfigStatus(data: {
  mallId: number
  shopId: number
  configID: number
  status: number
}): Promise<{
  Code: number
  Data: any
  Message: string
}> {
  return request({
    url: `${baseUrl}/UpdConfigStatus`,
    method: 'post',
    data,
  })
}

/**
 * 更新物流渠道配置状态（商户级）
 */
export function updateExpressConfigStatusForShop(data: {
  mallId: number
  shopId: number
  configID: number
  status: number
}): Promise<{
  Code: number
  Data: any
  Message: string
}> {
  return request({
    url: `${baseUrl}/UpdConfigStatusForShop`,
    method: 'post',
    data,
  })
}

/**
 * 获取打印员列表
 */
export function getPrinterList(params: {
  mallId: number
  shopId: number
}): Promise<{
  Code: number
  Data: PrinterItem[]
  Message: string
}> {
  return request({
    url: `${baseUrl}/GetPrinterList?mallID=${params.mallId}&shopID=${params.shopId}`,
    method: 'post',
    data: { mallId: params.mallId, shopId: params.shopId },
  })
}

export function bindPrinter(data: PrinterForm): Promise<{
  Code: number
  Data: any
  Message: string
}> {
  return request({
    url: `${baseUrl}/BindPrinter`,
    method: 'post',
    data: {
      MallID: data.mallId,
      ShopID: data.shopId,
      Name: data.name,
      Mobile: data.mobile,
    },
  })
}

export function unBindPrinter(data: PrinterItem): Promise<{
  Code: number
  Data: any
  Message: string
}> {
  return request({
    url: `${baseUrl}/UnBindPrinter`,
    method: 'post',
    data: {
      MallID: data.MallID,
      ShopID: data.ShopID,
      Name: data.Name,
      Mobile: data.Mobile,
    },
  })
}