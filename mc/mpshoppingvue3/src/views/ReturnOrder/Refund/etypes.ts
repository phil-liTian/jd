// 手动退款相关类型定义

// 退款表单
export interface RefundForm {
  orderNo: string
  orderDetailId: string
  qty: number
  reason: string
}

// 订单商品信息
export interface OrderProduct {
  OrderDetailId: string
  ProductName: string
  ProductSpecCode: string
  PropertyValueNames: string
  Qty: number
}