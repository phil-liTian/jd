import request from '@/utils/request'

// pos start
/**
 * 退货补偿单列表
 * @param data 
 * @returns 
 */
export function compensateOrderList(data: any): Promise<unknown> {
  return request({
    url: `/api/paas-custom/pos/compensateOrderList`,
    data
  })
}

/**
 * POS券核销订单列表
 * @param data 
 * @returns 
 */
export function couponVerificationOrderList(data: any): Promise<unknown> {
  return request({
    url: `/api/paas-custom/pos/couponVerificationOrderList`,
    data
  })
}

/**
 * POS券核销订单导出
 * @param data 
 * @returns 
 */
export function exportCouponVerificationOrderList(data: any): Promise<unknown> {
  return request({
    url: `/api/paas-custom/pos/exportCouponVerificationOrderList`,
    data
  })
}


/**
 * POS券核销规则列表
 * @param data 
 * @returns 
 */
export function couponVerificationRuleList(data: any): Promise<unknown> {
  return request({
    url: `/api/paas-custom/pos/couponVerificationRuleList`,
    data
  })
}

export function addCouponVerificationRule(data: any): Promise<unknown> {
  return request({
    url: `/api/paas-custom/pos/addCouponVerificationRule`,
    data
  })
}

export function getCouponVerificationRule(data: any): Promise<unknown> {
  return request({
    url: `/api/paas-custom/pos/getCouponVerificationRule`,
    data
  })
}


/**
 * 退货补偿单日志列表
 * @param data 
 * @returns 
 */
export function compensateOrderLogList(data: any): Promise<unknown> {
  return request({
    url: `/api/paas-custom/pos/compensateOrderLogList`,
    data
  })
}

/**
 * 退货补偿单详情
 * @param data 
 * @returns 
 */
export function compensateOrderDetail(data: any): Promise<unknown> {
  return request({
    url: `/api/paas-custom/pos/compensateOrderDetail`,
    data
  })
}

/**
 * 撤销退货补偿
 * @param data 
 * @returns 
 */
export function cancelCompensateOrder(data: any): Promise<unknown> {
  return request({
    url: `/api/paas-custom/pos/cancelCompensateOrder`,
    data
  })
}

/**
 * 消费单检索
 * @param data 
 * @returns 
 */
export function searchConsumeOrders(data: any): Promise<unknown> {
  return request({
    url: `/api/paas-custom/pos/searchConsumeOrders`,
    data
  })
}

/**
 * 根据消费单查询满赠权益、积分账户额度、积分抵现
 * @param data 
 * @returns 
 */
export function searchRightsByTrade(data: any): Promise<unknown> {
  return request({
    url: `/api/paas-custom/pos/searchRightsByTrade`,
    data
  })
}

/**
 * 创建退货补偿单
 * @param data 
 * @returns 
 */
export function createCompensateOrder(data: any): Promise<unknown> {
  return request({
    url: `/api/paas-custom/pos/createCompensateOrder`,
    data
  })
}
// pos end
