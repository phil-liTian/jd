import { request } from '@/utils/request'

export function getShopList(data) {
  return request({
    url: '/api/mallcoopay/MPDiscountInfo/GetShopList',
    method: 'post',
    data,
  })
}

export function getOrderList(data) {
  return request({
    url: '/api/mallcoopay/MPMallcooPay/GetOrderList',
    method: 'post',
    data,
  })
}

export function getOrderList2(data) {
  return request({
    url: '/api/mallcoopay/MPMallcooPay/GetTotalFreeAmountSum',
    method: 'post',
    data,
  })
}

export function getOrderInfo(data) {
  return request({
    url: '/api/mallcoopay/MPMallcooPay/GetOrderInfo',
    method: 'post',
    data,
  })
}

export function getCouponRightsSet(data) {
  return request({
    url: '/api/mallcoopay/MPDiscountInfo/GetCouponRightsSet',
    method: 'post',
    data,
  })
}

export function editCouponRightsSet(data) {
  return request({
    url: '/api/mallcoopay/MPDiscountInfo/EditCouponRightsSet',
    method: 'post',
    data,
  })
}

export function getBonusRightsSet(data) {
  return request({
    url: '/api/mallcoopay/MPDiscountInfo/GetBonusRightsSet',
    method: 'post',
    data,
  })
}

export function editBonusRightsSet(data) {
  return request({
    url: '/api/mallcoopay/MPDiscountInfo/EditBonusRightsSet',
    method: 'post',
    data,
  })
}

export function editBonusRightsSetTime(data) {
  return request({
    url: '/api/mallcoopay/MPDiscountInfo/EditBonusRightsSetTime',
    method: 'post',
    data,
  })
}

export function getMemberRightsSet(data) {
  return request({
    url: '/api/mallcoopay/MPDiscountInfo/GetMemberRightsSet',
    method: 'post',
    data,
  })
}

export function editMemberRightsSet(data) {
  return request({
    url: '/api/mallcoopay/MPDiscountInfo/EditMemberRightsSet',
    method: 'post',
    data,
  })
}

export function editMemberRightsSetTime(data) {
  return request({
    url: '/api/mallcoopay/MPDiscountInfo/EditMemberRightsSetTime',
    method: 'post',
    data,
  })
}

export function getDiscountRightsSet(data) {
  return request({
    url: '/api/mallcoopay/MPDiscountInfo/GetDiscountRightsSet',
    method: 'post',
    data,
  })
}

export function setDiscountRightsSet(data) {
  return request({
    url: '/api/mallcoopay/MPDiscountInfo/SetDiscountRightsSet',
    method: 'post',
    data,
  })
}

export function getDiscountSet(data) {
  return request({
    url: '/api/mallcoopay/MPDiscountInfo/GetDiscountSet',
    method: 'post',
    data,
  })
}

export function setDiscountSet(data) {
  return request({
    url: '/api/mallcoopay/MPDiscountInfo/SetDiscountSet',
    method: 'post',
    data,
  })
}

export function resetFixedUsedLimit(data) {
  return request({
    url: '/api/mallcoopay/MPDiscountInfo/ResetFixedUsedLimit',
    method: 'post',
    data,
  })
}

export function getPayShopList(data) {
  return request({
    url: '/api/mallcoopay/MPayShop/GetMPayShopListInfo',
    method: 'post',
    data,
  })
}

export function editMPayShopInfo(data) {
  return request({
    url: '/api/mallcoopay/MPayShop/EditMPayShopInfo',
    method: 'post',
    data,
  })
}

export function getAppIdList(data) {
  return request({
    url: '/api/mallcoopay/MPayShop/GetAppIdList',
    method: 'post',
    data,
  })
}

export function getBusinessDefault(data) {
  return request({
    url: '/api/mallcoopay/MPayShop/GetBusinessDefault',
    method: 'post',
    data,
  })
}

export function setBusinessDefaultApp(data) {
  return request({
    url: '/api/mallcoopay/MPayShop/SetBusinessDefaultApp',
    method: 'post',
    data,
  })
}

export function getCommonCode(data) {
  return request({
    url: '/api/mallcoopay/MPayShop/GetCommonCode',
    method: 'post',
    data,
  })
}

export function getRoleOfRefundPeriodSetting(data) {
  return request({
    url: '/api/mallcoopay/MPMallcooPay/GetRoleOfRefundPeriodSetting',
    method: 'post',
    data,
  })
}

export function getRefundConfig(data) {
  return request({
    url: '/api/mallcoopay/MPMallcooPay/GetRefundConfig',
    method: 'post',
    data,
  })
}

export function editRefundConfig(data) {
  return request({
    url: '/api/mallcoopay/MPMallcooPay/EditRefundConfig',
    method: 'post',
    data,
  })
}

export function getIncentConfig(data) {
  return request({
    url: '/api/mallcoopay/MPIncentOrder/GetIncentConfig',
    method: 'post',
    data,
  })
}

export function editIncentConfig(data) {
  return request({
    url: '/api/mallcoopay/MPIncentOrder/EditIncentConfig',
    method: 'post',
    data,
  })
}

export function getRoleOfIncentConfig(data) {
  return request({
    url: '/api/mallcoopay/MPIncentOrder/GetRoleOfIncentConfig',
    method: 'post',
    data,
  })
}

export function cancelIncentOrder(data) {
  return request({
    url: '/api/mallcoopay/MPIncentOrder/CancelIncentOrder',
    method: 'post',
    data,
  })
}

export function getIncentOrderList(data) {
  return request({
    url: '/api/mallcoopay/MPIncentOrder/GetOrderList',
    method: 'post',
    data,
  })
}

export function resetTime(data) {
  return request({
    url: '/api/mallcoopay/MPIncentOrder/ResetTime',
    method: 'post',
    data,
  })
}

// export function orderExport(data){
//   return request_ex({
//     url: '/api/mallcoopay/MPMallcooPay/OrderExport',
//     method: 'post',
//     data,
//   })
// }

// export function orderExport(data){
//   debugger
//   return request_ex({
//     url: `/api/mallcoopay/MPMallcooPay/OrderExport?MallID=${data.MallID}&ShopIDStr=${data.ShopIDList.join(',')}&StartTime=${data.StartTime}&EndTime=${data.EndTime}&BusinessType=${data.BusinessType || ''}&BuyType=${data.BuyType}&OrderTradeNo=${data.OrderTradeNo}&PaymentStatus=${data.PaymentStatus}&Mobile=${data.Mobile}&PayChannel=${data.PayChannel}&PaymentTradeNo=${data.PaymentTradeNo}&PayStatus=${data.PayStatus}&OrderRecordsStr=${data.OrderRecords}&LastID=${data.LastID}&Count=${data.Count}`,
//     method: 'get',
//   })
// }

export function orderExport(data) {
  return request({
    url: `/api/mallcoopay/MPMallcooPay/OrderExportNew?MallID=${data.MallID}&ShopIDStr=${data.ShopIDList.join(',')}&StartTime=${data.StartTime}&EndTime=${
      data.EndTime
    }&BusinessType=${data.BusinessType || ''}&BuyType=${data.BuyType}&OrderTradeNo=${data.OrderTradeNo}&PaymentStatus=${data.PaymentStatus}&Mobile=${
      data.Mobile
    }&PayChannel=${data.PayChannel}&PaymentTradeNo=${data.PaymentTradeNo}&PayStatus=${data.PayStatus}&OrderRecordsStr=${data.OrderRecords}&LastID=${
      data.LastID
    }&Count=${data.Count}${data.exportType ? '&exportType=' + data.exportType : ''}`,
    method: 'post',
    data,
  })
}

export function orderExportPDF(data) {
  return request({
    url: `/api/mallcoopay/MPMallcooPay/OrderExportPDF?MallID=${data.MallID}&ShopIDStr=${data.ShopIDList.join(',')}&StartTime=${data.StartTime}&EndTime=${
      data.EndTime
    }&BusinessType=${data.BusinessType || ''}&BuyType=${data.BuyType}&OrderTradeNo=${data.OrderTradeNo}&PaymentStatus=${data.PaymentStatus}&Mobile=${
      data.Mobile
    }&PayChannel=${data.PayChannel}&PaymentTradeNo=${data.PaymentTradeNo}&PayStatus=${data.PayStatus}&OrderRecordsStr=${data.OrderRecords}&LastID=${
      data.LastID
    }&Count=${data.Count}${data.exportType ? '&exportType=' + data.exportType : ''}`,
    method: 'post',
    data,
  })
}

export function getRandomRightsSet(data) {
  return request({
    url: '/api/mallcoopay/MPDiscountInfo/GetRandomReductionSet',
    method: 'post',
    data,
  })
}

export function editRandomRightsSet(data) {
  return request({
    url: '/api/mallcoopay/MPDiscountInfo/EditRandomReductionSet',
    method: 'post',
    data,
  })
}

export function editRandomReductionSetTime(data) {
  return request({
    url: '/api/mallcoopay/MPDiscountInfo/EditRandomReductionSetTime',
    method: 'post',
    data,
  })
}

export function getDZJMWCouponRightsSet(data) {
  return request({
    url: '/api/mallcoopay/MPDiscountDZ/GetCouponRightsSet',
    method: 'post',
    data,
  })
}

export function editDZJMWCouponRightsSet(data) {
  return request({
    url: '/api/mallcoopay/MPDiscountDZ/EditCouponRightsSet',
    method: 'post',
    data,
  })
}
export function getGoldGardenCouponRightsSet(data) {
  return request({
    url: '/api/mallcoopay/MPDiscountDZ/GetGoldGardenCouponRightsSet',
    method: 'post',
    data,
  })
}

export function editGoldGardenCouponRightsSet(data) {
  return request({
    url: '/api/mallcoopay/MPDiscountDZ/EditGoldGardenCouponRightsSet',
    method: 'post',
    data,
  })
}
export function getFullMinusRightsSet(data) {
  return request({
    url: '/api/mallcoopay/MPDiscountInfo/GetFullMinusRightSet',
    method: 'post',
    data,
  })
}

export function editFullMinusRightsSet(data) {
  return request({
    url: '/api/mallcoopay/MPDiscountInfo/EditFullMinusRightSet',
    method: 'post',
    data,
  })
}

export function editFullMinusBudget(data) {
  return request({
    url: '/api/mallcoopay/MPDiscountInfo/EditFullMinusBudget',
    method: 'post',
    data,
  })
}

export function editFullMinusRightSetTime(data) {
  return request({
    url: '/api/mallcoopay/MPDiscountInfo/EditFullMinusRightSetTime',
    method: 'post',
    data,
  })
}

export function getReductionCouponRightsSet(data) {
  return request({
    url: '/api/mallcoopay/MPDiscountInfo/GetReductionCouponRightsSet',
    method: 'post',
    data,
  })
}

export function editReductionCouponRightsSet(data) {
  return request({
    url: '/api/mallcoopay/MPDiscountInfo/EditReductionCouponRightsSet',
    method: 'post',
    data,
  })
}

export function getAliPayMallSetInfo(data) {
  return request({
    url: '/api/mallcoopay/MPayShop/GetAliPayMallSetInfo',
    method: 'post',
    data,
  })
}

export function editAliPayMallSetInfo(data) {
  return request({
    url: '/api/mallcoopay/MPayShop/EditAliPayMallSetInfo',
    method: 'post',
    data,
  })
}
