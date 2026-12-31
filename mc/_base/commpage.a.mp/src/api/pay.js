import { request_pay, request_park } from "@/utils/request";
import qs from "qs";
import config from "@/utils/config";

//获取车场配置项目权益配置信息
export function getQualification(data) {
  return request_park({
    url: "/DiscountCore/GetQualification",
    data: qs.stringify(data),
    baseURL: config.parkApi
  });
}

//保存车场配置项目权益配置信息
export function SaveQualification(data) {
  return request_park({
    url: "/DiscountCore/SaveQualification",
    data: data,
    // data: qs.stringify(data),
    baseURL: config.parkApi
  });
}

//获取会员卡等级、付费会员卡等级、勋章
export function GetHighConfig(data) {
  return request_park({
    url: "/DiscountCore/GetHighConfig",
    data: qs.stringify(data),
    baseURL: config.parkApi
  });
}

//获取标题
export function GetQualificationTitle(data) {
  return request_park({
    url: "/DiscountCore/GetQualificationTitle",
    data: qs.stringify(data),
    baseURL: config.parkApi
  });
}

//获取基础配置信息
export function GetQualificationBaseInfo(data) {
  return request_park({
    url: "/DiscountCore/GetQualificationBaseInfo",
    data: qs.stringify(data),
    baseURL: config.parkApi
  });
}

// 定制优惠规则

//获取车场配置项目权益配置信息
export function GetQualificationTGL(data) {
  return request_park({
    url: "/DiscountCore/GetQualificationTGL",
    data: qs.stringify(data),
    baseURL: config.parkApi
  });
}

//保存车场配置项目权益配置信息
export function SaveQualificationTGL(data) {
  return request_park({
    url: "/DiscountCore/SaveQualificationTGL",
    data: qs.stringify(data),
    baseURL: config.parkApi
  });
}

//获取会员卡等级、付费会员卡等级、勋章 - 太古里
export function GetHighConfigTGL(data) {
  return request_park({
    url: "/DiscountCore/GetHighConfigTGL",
    data: qs.stringify(data),
    baseURL: config.parkApi
  });
}


//获取会员卡等级、付费会员卡等级、勋章 - 颐堤港
export function GetHighConfigYDG(data) {
  return request_park({
    url: "/DiscountCore/GetHighConfigYDG",
    data: qs.stringify(data),
    baseURL: config.parkApi
  });
}

// =================================================================

export function getShopList(data) {
  return request_pay({
    url: "/api/home/shop/getSimList",
    method: "post",
    data
  });
}

export function getOrderList(data) {
  return request_pay({
    url: "/api/mallcoopay/MPMallcooPay/GetOrderList",
    method: "post",
    data
  });
}

export function getOrderInfo(data) {
  return request_pay({
    url: "/api/mallcoopay/MPMallcooPay/GetOrderInfo",
    method: "post",
    data
  });
}

export function getCouponRightsSet(data) {
  return request_pay({
    url: "/api/mallcoopay/MPDiscountInfo/GetCouponRightsSet",
    method: "post",
    data
  });
}

export function editCouponRightsSet(data) {
  return request_pay({
    url: "/api/mallcoopay/MPDiscountInfo/EditCouponRightsSet",
    method: "post",
    data
  });
}

export function getBonusRightsSet(data) {
  return request_pay({
    url: "/api/mallcoopay/MPDiscountInfo/GetBonusRightsSet",
    method: "post",
    data
  });
}

export function editBonusRightsSet(data) {
  return request_pay({
    url: "/api/mallcoopay/MPDiscountInfo/EditBonusRightsSet",
    method: "post",
    data
  });
}

export function getMemberRightsSet(data) {
  return request_pay({
    url: "/api/mallcoopay/MPDiscountInfo/GetMemberRightsSet",
    method: "post",
    data
  });
}

export function editMemberRightsSet(data) {
  return request_pay({
    url: "/api/mallcoopay/MPDiscountInfo/EditMemberRightsSet",
    method: "post",
    data
  });
}

export function editMemberRightsSetTime(data) {
  return request_pay({
    url: "/api/mallcoopay/MPDiscountInfo/EditMemberRightsSetTime",
    method: "post",
    data
  });
}

export function getDiscountRightsSet(data) {
  return request_pay({
    url: "/api/mallcoopay/MPDiscountInfo/GetDiscountRightsSet",
    method: "post",
    data
  });
}

export function setDiscountRightsSet(data) {
  return request_pay({
    url: "/api/mallcoopay/MPDiscountInfo/SetDiscountRightsSet",
    method: "post",
    data
  });
}

export function getDiscountSet(data) {
  return request_pay({
    url: "/api/mallcoopay/MPDiscountInfo/GetDiscountSet",
    method: "post",
    data
  });
}

export function setDiscountSet(data) {
  return request_pay({
    url: "/api/mallcoopay/MPDiscountInfo/SetDiscountSet",
    method: "post",
    data
  });
}

export function getPayShopList(data) {
  return request_pay({
    url: "/api/mallcoopay/MPayShop/GetMPayShopListInfo",
    method: "post",
    data
  });
}

export function editMPayShopInfo(data) {
  return request_pay({
    url: "/api/mallcoopay/MPayShop/EditMPayShopInfo",
    method: "post",
    data
  });
}

export function getAppIdList(data) {
  return request_pay({
    url: "/api/mallcoopay/MPayShop/GetAppIdList",
    method: "post",
    data
  });
}

export function getBusinessDefault(data) {
  return request_pay({
    url: "/api/mallcoopay/MPayShop/GetBusinessDefault",
    method: "post",
    data
  });
}

export function setBusinessDefaultApp(data) {
  return request_pay({
    url: "/api/mallcoopay/MPayShop/SetBusinessDefaultApp",
    method: "post",
    data
  });
}

export function getCommonCode(data) {
  return request_pay({
    url: "/api/mallcoopay/MPayShop/GetCommonCode",
    method: "post",
    data
  });
}

export function getRoleOfRefundPeriodSetting(data) {
  return request_pay({
    url: "/api/mallcoopay/MPMallcooPay/GetRoleOfRefundPeriodSetting",
    method: "post",
    data
  });
}

export function getRefundConfig(data) {
  return request_pay({
    url: "/api/mallcoopay/MPMallcooPay/GetRefundConfig",
    method: "post",
    data
  });
}

export function editRefundConfig(data) {
  return request_pay({
    url: "/api/mallcoopay/MPMallcooPay/EditRefundConfig",
    method: "post",
    data
  });
}

export function getIncentConfig(data) {
  return request_pay({
    url: "/api/mallcoopay/MPIncentOrder/GetIncentConfig",
    method: "post",
    data
  });
}

export function editIncentConfig(data) {
  return request_pay({
    url: "/api/mallcoopay/MPIncentOrder/EditIncentConfig",
    method: "post",
    data
  });
}

export function getRoleOfIncentConfig(data) {
  return request_pay({
    url: "/api/mallcoopay/MPIncentOrder/GetRoleOfIncentConfig",
    method: "post",
    data
  });
}

export function cancelIncentOrder(data) {
  return request_pay({
    url: "/api/mallcoopay/MPIncentOrder/CancelIncentOrder",
    method: "post",
    data
  });
}

export function getIncentOrderList(data) {
  return request_pay({
    url: "/api/mallcoopay/MPIncentOrder/GetOrderList",
    method: "post",
    data
  });
}

export function resetTime(data) {
  return request_pay({
    url: "/api/mallcoopay/MPIncentOrder/ResetTime",
    method: "post",
    data
  });
}

// export function orderExport(data){
//   return request_pay_ex({
//     url: '/api/mallcoopay/MPMallcooPay/OrderExport',
//     method: 'post',
//     data,
//   })
// }

export function orderExport(data) {
  debugger;
  return request_pay_ex({
    url: `/api/mallcoopay/MPMallcooPay/OrderExport?MallID=${
      data.MallID
    }&ShopIDStr=${data.ShopIDList.join(",")}&StartTime=${data.StartTime}&EndTime=${
      data.EndTime
    }&BusinessType=${data.BusinessType || ""}&BuyType=${data.BuyType}&OrderTradeNo=${
      data.OrderTradeNo
    }&PaymentStatus=${data.PaymentStatus}&Mobile=${data.Mobile}&PayChannel=${
      data.PayChannel
    }&PaymentTradeNo=${data.PaymentTradeNo}&PayStatus=${data.PayStatus}&OrderRecordsStr=${
      data.OrderRecords
    }&LastID=${data.LastID}&Count=${data.Count}`,
    method: "get"
  });
}

export function getRandomRightsSet(data) {
  return request_pay({
    url: "/api/mallcoopay/MPDiscountInfo/GetRandomReductionSet",
    method: "post",
    data
  });
}

export function editRandomRightsSet(data) {
  return request_pay({
    url: "/api/mallcoopay/MPDiscountInfo/EditRandomReductionSet",
    method: "post",
    data
  });
}

export function editRandomReductionSetTime(data) {
  return request_pay({
    url: "/api/mallcoopay/MPDiscountInfo/EditRandomReductionSetTime",
    method: "post",
    data
  });
}

export function getDZJMWCouponRightsSet(data) {
  return request_pay({
    url: "/api/mallcoopay/MPDiscountDZ/GetCouponRightsSet",
    method: "post",
    data
  });
}

export function editDZJMWCouponRightsSet(data) {
  return request_pay({
    url: "/api/mallcoopay/MPDiscountDZ/EditCouponRightsSet",
    method: "post",
    data
  });
}
