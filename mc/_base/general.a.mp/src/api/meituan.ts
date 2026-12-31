import request from '@/utils/request'
const api = '/api/mtshop'

// 新建编辑
export function mtAddOrUpateConfigAPI(data: any): Promise<unknown> {
  return request({
    url: api + '/dealgroup/addOrUpdate',
    data,
    showLoading: true,
  })
}

// 根据ID获取指定团单详情
export function mtGettDetailByIDAPI(data: any): Promise<unknown> {
  return request({
    url: api + '/dealgroup/getDetail',
    data,
    showLoading: true,
  })
}

// 获取团单列表
export function mtGetListPageAPI(data: any): Promise<unknown> {
  return request({
    url: api + '/dealgroup/getListPage',
    data,
    showLoading: true,
  })
}

/**
 * 团单下架
 * @param data
 * @returns
 */
export function mtDealgroupOfflineAPI(data: any): Promise<unknown> {
  return request({
    url: api + '/dealgroup/offline',
    data,
    showLoading: true,
  })
}

/**
 *团单上架
 * @param data
 * @returns
 */
export function mtDealgroupOnlineAPI(data: any): Promise<unknown> {
  return request({
    url: api + '/dealgroup/online',
    data,
    showLoading: true,
  })
}

/**
 *
 * @param data
 * @returns
 */
export function mtDealgroupUpdateStockAPI(data: any): Promise<unknown> {
  return request({
    url: api + '/dealgroup/updateStock',
    data,
    showLoading: true,
  })
}
/**
 *列表新增提交团单接口
 * @param data
 * @returns
 */
export function mtDealgroupsubmitAPI(data: any): Promise<unknown> {
  return request({
    url: api + '/dealgroup/submit',
    data,
    showLoading: true,
  })
}
/**
 *列表撤回团单审核接口
 * @param data
 * @returns
 */
export function mtDealgroupCancelAuditAPI(data: any): Promise<unknown> {
  return request({
    url: api + '/dealgroup/cancelAudit',
    data,
    showLoading: true,
  })
}
/**
 *项目下全量团单同步
 * @param data
 * @returns
 */
export function mtDealgroupsyncMallAPI(data: any): Promise<unknown> {
  return request({
    url: api + '/dealgroup/syncMall',
    data,
    showLoading: true,
  })
}
/**
 *获取指定订单对应的券基础信息 - 券弹窗
 * @param data
 * @returns
 */
export function mtOrderGetBaseListByOrderAPI(data: any): Promise<unknown> {
  return request({
    url: api + '/order/getBaseListByOrder',
    data,
    showLoading: true,
  })
}
/**
 *获取券明细列表
 * @param data
 * @returns
 */
export function mtOrderGetCouponListPageAPI(data: any): Promise<unknown> {
  return request({
    url: api + '/order/getCouponListPage',
    data,
    showLoading: true,
  })
}
/**
 *获取订单列表
 * @param data
 * @returns
 */
export function mtOrderGetOrderListPageAPI(data: any): Promise<unknown> {
  return request({
    url: api + '/order/getOrderListPage',
    data,
    showLoading: true,
  })
}
/**
 *获取指定退单对应的券基础信息 - 券弹窗
 * @param data
 * @returns
 */
export function mtOrderGetPopListByReturnOrderAPI(data: any): Promise<unknown> {
  return request({
    url: api + '/order/getPopListByReturnOrder',
    data,
    showLoading: true,
  })
}
/**
 *退单列表分页
 * @param data
 * @returns
 */
export function mtOrderGetReturnOrderListPageAPI(data: any): Promise<unknown> {
  return request({
    url: api + '/order/getReturnOrderListPage',
    data,
    showLoading: true,
  })
}

/**
 *券明细导出
 * @param data
 * @returns
 */
export function mtOrderCouponExportAPI(data: any): Promise<unknown> {
  return request({
    url: api + '/order/couponExport',
    data,
    hiddenError: true,
  })
}
/**
 *订单导出 接口
 * @param data
 * @returns
 */
export function mtOrderOrderExportAPI(data: any): Promise<unknown> {
  return request({
    url: api + '/order/orderExport',
    data,
    hiddenError: true,
  })
}
/**
 *退单导出excel 接口
 * @param data
 * @returns
 */
export function mtOrderReturnOrderExportAPI(data: any): Promise<unknown> {
  return request({
    url: api + '/order/returnOrderExport',
    data,
    hiddenError: true,
  })
}
/**
 *券生命周期
 * @param data
 * @returns
 */
export function mtgetLifeListByCouponAPI(data: any): Promise<unknown> {
  return request({
    url: api + '/order/getLifeListByCoupon',
    data,
    showLoading: true,
  })
}
/**
 *获取节假日信息
 * @param data
 * @returns
 */
export function mtgetHolidaysAPI(data: any): Promise<unknown> {
  return request({
    url: api + '/dealgroup/getWholeYearFestivals',
    data,
  })
}
/**
 *团单刷新接口
 * @param data
 * @returns
 */
export function mtDetalGroupSyncMall(data: any): Promise<unknown> {
  return request({
    url: api + '/dealgroup/syncMall',
    data,
    showLoading: true,
  })
}
/**
 *上传商户
 * @param data
 * @returns
 */
export function mtUploadJoinShopAPI(data: any): Promise<unknown> {
  return request({
    url: api + '/dealgroup/getJoinShopList',
    data,
    showLoading: true,
  })
}
/**
 *获取项目配置
 * @param data
 * @returns
 */
export function mtconfigGetConfigByMallAPI(data: any): Promise<unknown> {
  return request({
    url: api + '/config/getConfigByMall',
    data,
    showLoading: false,
  })
}
/**
 *获取项目配置
 * @param data
 * @returns
 */
export function mtconfigMallConfigUpdateAPI(data: any): Promise<unknown> {
  return request({
    url: api + '/config/mallConfigUpdate',
    data,
    showLoading: false,
  })
}
