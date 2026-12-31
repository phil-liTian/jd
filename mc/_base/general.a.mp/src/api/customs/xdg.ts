import request from '@/utils/request'
const api = '/api/customv3/XDG'

// 查询券核销商户列表
export function xdgGetCouponMerchantListApi(data: any): Promise<unknown> {
  return request({
    url: api + '/CouponMerchantList',
    data,
    hiddenError: true,
  })
}

// 查询结算单券核销记录详情
export function xdgGetCouponRecordDetailApi(data: any): Promise<unknown> {
  return request({
    url: api + '/CouponRecordDetail',
    data,
  })
}

// 删除结算单配置
export function xdgDeleteSettlementApi(data: any): Promise<unknown> {
  return request({
    url: api + '/DeleteSettlement',
    data,
  })
}

// 导出券核销记录数据
export function xdgExportCouponRecordApi(data: any): Promise<unknown> {
  return request({
    url: api + '/ExportCouponRecord',
    data,
    hiddenError: true,

  })
}

// 新增/编辑结算单配置
export function xdgSaveSettlementConfigApi(data: any): Promise<unknown> {
  return request({
    url: api + '/SaveSettlementConfig',
    data,
  })
}

// 获取结算单详情
export function xdgGetSettlementDetailApi(data: any): Promise<unknown> {
  return request({
    url: api + '/SettlementDetail',
    data,
  })
}

// 分页获取结算单列表
export function xdgGetSettlementListApi(data: any): Promise<unknown> {
  return request({
    url: api + '/SettlementList',
    data,
  })
}

// 修改结算单状态
export function xdgUpdateSettlementStatusApi(data: any): Promise<unknown> {
  return request({
    url: api + '/UpdateSettlementStatus',
    data,
  })
}
// 修改结算单状态
export function xdgGetCouponSummationApi(data: any): Promise<unknown> {
  return request({
    url: api + '/CouponSummation',
    data,
    hiddenError: true,
  })
}