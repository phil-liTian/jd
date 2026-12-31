import request from '@/utils/request'
import type {
  SearchForm,
  RejectForm,
  OrderRemarkForm,
  RefundForm,
  ReturnOrderProduct,
  PageResponse
} from './etypes'

/** 获取退单列表 */
export function ReturnOrderIndexAPI(data: SearchForm): Promise<any> {
  return request({ url: '/api/shopping/ReturnOrder/Search', method: 'post', data })
}

// ─── 审核通过 ───────────────────────────────────────────────────────────────────

/** 审核通过（普通/Shop）→ Controller: ReturnOrder/Approve */
export function ReturnOrderApproveAPI(data: { id: number; mallId: number; isForce: boolean; shopAddressID?: number; mgroupId?: number }): Promise<any> {
  return request({ url: `/api/shopping/ReturnOrder/Approve?id=${data.id}&mallId=${data.mallId}&isForce=${data.isForce}&shopAddressID=${
    data.shopAddressID }&mgroupId=${data.mgroupId}`, method: 'post', data })
}

/** 审核通过（PCL）→ Controller: ReturnOrder/ApprovePCL */
export function ReturnOrderApproveForPCLAPI(data: { id: number; mallId: number; isForce: boolean; shopAddressID?: number }): Promise<any> {
  return request({ url: `/api/shopping/ReturnOrder/ApprovePCL?id=${data.id}&mallId=${data.mallId}&isForce=${data.isForce}&shopAddressID=${data.shopAddressID}`, method: 'post', data })
}

/** 审核通过（集团）→ Controller: PCL/ReturnOrder/ApproveForGroup */
export function ReturnOrderApproveForGroupAPI(data: { id: number; mallId: number; isForce: boolean; mgroupId?: number; shopAddressID?: number }): Promise<any> {
  return request({ url: '/api/shopping/PCL/ReturnOrder/ApproveForGroup', method: 'post', data })
}

// ─── 确认退款 ────────────────────────────────────────────────────────────────────

/** 确认退款（普通/Shop）→ Controller: ReturnOrder/Delivered */
export function ReturnOrderDeliveredAPI(data: { id: number; mallId: number; mgroupId?: number }): Promise<any> {
  return request({ url: `/api/shopping/ReturnOrder/Delivered/${data.id}?mallId=${data.mallId}`, method: 'post', data })
}

/** 确认退款（PCL）→ Controller: ReturnOrder/DeliveredPCL */
export function ReturnOrderDeliveredForPCLAPI(data: { id: number; mallId: number }): Promise<any> {
  return request({ url: `/api/shopping/ReturnOrder/DeliveredPCL/${data.id}?mallId=${data.mallId}`, method: 'post', data })
}

/** 确认退款（集团）→ Controller: PCL/ReturnOrder/DeliveredGroup */
export function ReturnOrderDeliveredForGroupAPI(data: { id: number; mgroupId?: number }): Promise<any> {
  return request({ url: `/api/shopping/PCL/ReturnOrder/DeliveredGroup/${data.id}?mgroupId=${data.mgroupId}`, method: 'post', data })
}

// ─── 审核驳回 ────────────────────────────────────────────────────────────────────

/** 驳回退单（普通/Shop）→ Controller: ReturnOrder/Reject */
export function ReturnOrderRejectAPI(data: RejectForm): Promise<any> {
  return request({ url: `/api/shopping/ReturnOrder/Reject/${data.returnid}?mallId=${data.mallId}&reason=${encodeURIComponent(data.reason)}&mgroupId=${
    data.mgroupId }`, method: 'post', data })
}

/** 驳回退单（PCL）→ Controller: ReturnOrder/RejectPCL */
export function ReturnOrderRejectForPCLAPI(data: RejectForm): Promise<any> {
  return request({ url: `/api/shopping/ReturnOrder/RejectPCL/${data.returnid}?mallId=${data.mallId}&reason=${encodeURIComponent(
    data.reason) }`, method: 'post', data })
}

/** 驳回退单（集团）→ Controller: PCL/ReturnOrder/RejectGroup */
export function ReturnOrderRejectForGroupAPI(data: RejectForm): Promise<any> {
  return request({ url: `/api/shopping/PCL/ReturnOrder/RejectGroup/${data.returnid}?mgroupId=${data.mgroupId}&reason=${encodeURIComponent(
    data.reason) }`, method: 'post', data })
}

// ─── 退款重试 ────────────────────────────────────────────────────────────────────

/** 退款重试（普通/Shop）→ Controller: ReturnOrder/ReDelivered */
export function ReturnOrderReDeliveredAPI(data: { id: number; mallId: number; mgroupId?: number }): Promise<any> {
  return request({ url: `/api/shopping/ReturnOrder/ReDelivered/${data.id}?mallId=${data.mallId}`, method: 'post', data })
}

/** 退款重试（PCL）→ Controller: ReturnOrder/ReDeliveredPCL */
export function ReturnOrderReDeliveredForPCLAPI(data: { id: number; mallId: number }): Promise<any> {
  return request({ url: '/api/shopping/ReturnOrder/ReDeliveredPCL', method: 'post', data })
}

/** 退款重试（集团）→ Controller: PCL/ReturnOrder/ReDeliveredGroup */
export function ReturnOrderReDeliveredForGroupAPI(data: { id: number; mgroupId?: number }): Promise<any> {
  return request({ url: '/api/shopping/PCL/ReturnOrder/ReDeliveredGroup', method: 'post', data })
}

// ─── 线下退款标记 ────────────────────────────────────────────────────────────────

/** 线下退款标记（普通/Shop）→ Controller: ReturnOrder/RefundRemark */
export function ReturnOrderOrderRemarkAPI(data: OrderRemarkForm): Promise<any> {
  return request({ url: '/api/shopping/ReturnOrder/RefundRemark', method: 'post', data })
}

/** 线下退款标记（PCL）→ Controller: ReturnOrder/RefundRemarkPCL */
export function ReturnOrderRefundRemarkForPCLAPI(data: OrderRemarkForm): Promise<any> {
  return request({ url: '/api/shopping/ReturnOrder/RefundRemarkPCL', method: 'post', data })
}

/** 线下退款标记（集团）→ Controller: PCL/ReturnOrder/RefundRemarkGroup */
export function ReturnOrderRefundRemarkForGroupAPI(data: OrderRemarkForm): Promise<any> {
  return request({ url: '/api/shopping/PCL/ReturnOrder/RefundRemarkGroup', method: 'post', data })
}

// ─── 获取退款标记 ────────────────────────────────────────────────────────────────

/** 获取退款标记（普通/Shop）→ Controller: ReturnOrder/GetRefundRemark */
export function ReturnOrderGetOrderRemarkAPI(data: { returnOrderId: number; groupId?: number }): Promise<any> {
  return request({ url: '/api/shopping/ReturnOrder/GetRefundRemark', method: 'get', params: data })
}

/** 获取退款标记（PCL）→ Controller: ReturnOrder/GetRefundRemarkPCL */
export function ReturnOrderGetOrderRemarkForPCLAPI(data: { returnOrderId: number }): Promise<any> {
  return request({ url: '/api/shopping/ReturnOrder/GetRefundRemarkPCL', method: 'get', params: data })
}

/** 获取退款标记（集团）→ Controller: ReturnOrder/GetRefundRemarkGroup */
export function ReturnOrderGetOrderRemarkForGroupAPI(data: { returnOrderId: number; mgroupId?: number }): Promise<any> {
  return request({ url: '/api/shopping/ReturnOrder/GetRefundRemarkGroup', method: 'get', params: data })
}

// ─── 其他接口 ────────────────────────────────────────────────────────────────────

/** 手动退款 */
export function ReturnOrderRefundByHandAPI(data: RefundForm): Promise<any> {
  return request({ url: '/api/shopping/ReturnOrder/RefundByHand', method: 'post', data })
}

/** 获取订单商品列表 */
export function ReturnOrderGetOrderProductAPI(data: { orderNo: string }): Promise<any> {
  return request({ url: '/api/shopping/ReturnOrder/GetOrderProduct', method: 'post', data })
}

/** 退运费 */
export function ReturnOrderRefundPostFeeAPI(data: RefundForm): Promise<any> {
  return request({ url: '/api/shopping/ReturnOrder/RefundPostFee', method: 'post', data })
}

/** 导出退单（普通） */
export function ReturnOrderExportAPI(data: SearchForm): Promise<any> {
  return request({ url: '/api/shopping/ReturnOrder/OrderExport', method: 'post', data })
}

/** 导出退单（PCL） */
export function ReturnOrderPCLExportAPI(data: SearchForm): Promise<any> {
  return request({ url: '/api/shopping/ReturnOrder/PCLExport', method: 'post', data })
}

/** 导出退单（集团） */
export function PCLReturnOrderGroupExportAPI(data: SearchForm): Promise<any> {
  return request({ url: '/api/shopping/PCL/ReturnOrder/GroupExport', method: 'post', data })
}

/** 获取商场列表 */
export function OrderGetMallsAPI(data: any): Promise<unknown> {
  return request({ url: '/api/shopping/Order/GetOpenedMalls', method: 'post', data })
}

/** 获取商铺列表 */
export function MallShopGetShopsAPI(data: any): Promise<unknown> {
  return request({ url: '/api/shopping/MallShop/GetShops', method: 'get', params: data })
}

/** 获取商户地址列表 */
export function ReturnOrderGetShopAddressListAPI(data: { mallID: number; shopID: number; groupId?: number }): Promise<any> {
  return request({ url: '/api/shopping/ShopAddress/Search', method: 'post', data: { MallID: data.mallID, ShopID: data.shopID, PageSize: 999 } })
}