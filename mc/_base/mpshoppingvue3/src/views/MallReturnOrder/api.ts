import request from '@/utils/request'
import type {
  SearchForm,
  RejectForm,
  ApproveForm,
  DeliveredForm,
  ReturnOrderListResponse
} from './etypes'

/**
 * POST /api/shopping/ReturnOrder/Search
 * 获取退单列表
 * @param data 搜索条件
 */
export function getReturnOrderListAPI(data: SearchForm): Promise<any> {
  return request({
    url: '/api/shopping/ReturnOrder/Search',
    method: 'post',
    data
  })
}

/**
 * POST /api/shopping/ReturnOrder/Approve_Mall
 * 审核通过退单
 * @param data 审核表单数据（id/mallId/isForce/shopAddressID 通过 query 传递）
 */
export function approveReturnOrderAPI(data: ApproveForm): Promise<any> {
  return request({
    url: `/api/shopping/ReturnOrder/Approve_Mall?id=${data.id}&mallId=${data.mallId}&isForce=${data.isForce}&shopAddressID=${data.shopAddressID ?? 0}`,
    method: 'post',
  })
}

/**
 * POST /api/shopping/ReturnOrder/Delivered_Mall/{id}
 * 确认退款
 * @param id 退单ID
 * @param mallId 商场ID
 */
export function deliveredReturnOrderAPI(id: number, mallId: number): Promise<any> {
  return request({
    url: `/api/shopping/ReturnOrder/Delivered_Mall/${id}?mallID=${mallId}`,
    method: 'post'
  })
}

/**
 * POST /api/shopping/ReturnOrder/ApproveReset/{id}
 * 重置审核
 * @param id 退单ID
 * @param mallId 商场ID
 */
export function approveResetReturnOrderAPI(id: number, mallId: number): Promise<any> {
  return request({
    url: `/api/shopping/ReturnOrder/ApproveReset/${id}?mallId=${mallId}`,
    method: 'post'
  })
}

/**
 * POST /api/shopping/ReturnOrder/Reject_Mall/{id}
 * 驳回退单申请
 * @param id 退单ID
 * @param mallId 商场ID
 * @param reason 驳回原因
 */
export function rejectReturnOrderAPI(id: number, mallId: number, reason: string): Promise<any> {
  return request({
    url: `/api/shopping/ReturnOrder/Reject_Mall/${id}?mallId=${mallId}&reason=${reason}`,
    method: 'post',
    data: {
      mallID: mallId,
      reason
    }
  })
}

/**
 * POST /api/shopping/ReturnOrder/Return/{id}
 * 退款
 * @param id 退单ID
 */
export function returnOrderAPI(id: number): Promise<any> {
  return request({
    url: `/api/shopping/ReturnOrder/Return/${id}`,
    method: 'post'
  })
}

/**
 * POST /api/shopping/ReturnOrder/OrderExport
 * 导出退单列表
 * @param data 搜索条件
 */
export function exportReturnOrderAPI(data: SearchForm): Promise<any> {
  return request({
    url: '/api/shopping/ReturnOrder/OrderExport',
    method: 'post',
    data
  })
}