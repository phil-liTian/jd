import request_auth from '@/utils/request_auth'
const api = '/api/gift/'
export function getRefundOrderPageList(data: any): Promise<unknown> {
  return request_auth({
    url: api + 'RefundOrder/GetRefundOrderPageList',
    data,
  })
}

export function getLogsByOrderId(data: any): Promise<unknown> {
  return request_auth({
    url: api + 'RefundOrder/GetLogsByOrderId',
    data,
  })
}

export function getOrderItem(data: any): Promise<unknown> {
  return request_auth({
    url: api + 'RefundOrder/GetOrderItem',
    data,
  })
}

export function refundRecordExport(data: any): Promise<unknown> {
  return request_auth({
    url: api + 'RefundOrder/RefundRecordExport',
    data,
  })
}


export function auditRefund(data: any): Promise<unknown> {
  return request_auth({
    url: api + 'RefundOrder/AuditRefund',
    data,
  })
}

export function batchAuditRefund(data: any): Promise<unknown> {
  return request_auth({
    url: api + 'RefundOrder/BatchAuditRefund',
    data,
  })
}

export function markStatus(data: any): Promise<unknown> {
  return request_auth({
    url: api + 'RefundOrder/MarkStatus',
    data,
  })
}
