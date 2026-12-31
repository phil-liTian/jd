import { request_ad } from '@/utils/request'
//广告列表
export function getAdList(data = {}) {
  return request_ad({
    url: 'AdSystem/GetAdList',
    data,
  })
}
//广告详情
export function getAdCagegory(data = {}) {
  return request_ad({
    url: 'AdSystem/GetCategory',
    data,
  })
}
//确认页
export function adApply(data = {}) {
  return request_ad({
    url: 'AdSystem/AdApply',
    data,
  })
}
//获取时间段
export function getTimes(data = {}) {
  return request_ad({
    url: 'AdSystem/GetHourPrice',
    data,
  })
}

//获取日期
export function getDays(data = {}) {
  return request_ad({
    url: 'AdSystem/GetDatePrice',
    data,
  })
}
//获取价格
export function CalcPrice(data = {}) {
  return request_ad({
    url: 'AdSystem/CalcPrice',
    data,
  })
}

export function getAdDetails(data = {}) {
  return request_ad({
    url: 'AdSystem/getAdDetails',
    data,
  })
}

//我的订单
export function getMyOrder(data = {}) {
  return request_ad({
    url: 'AdSystem/MyOrder',
    data,
  })
}

//订单详情
export function getOrderDetail(data = {}) {
  return request_ad({
    url: 'AdSystem/GetAdOrderDetail',
    data,
  })
}

//汇款信息
export function getSwiftInfo(data = {}) {
  return request_ad({
    url: 'AdSystem/SwiftInfo',
    data,
  })
}

//提交汇款订单
export function ReSubmit(data = {}) {
  return request_ad({
    url: 'AdSystem/RemitUploadSubmit',
    data,
  })
}

//取消订单
export function CancelSubmit(data = {}) {
  return request_ad({
    url: 'AdSystem/CancelOrder',
    data,
  })
}

//提交资料上传
export function DataUpload(data) {
  return request_ad({
    url: 'AdSystem/DataUploadSubmit',
    method: 'post',
    data,
  })
}

//获取资料上传信息
export function GetDataUploadInfo(data) {
  return request_ad({
    url: 'AdSystem/DataUploadInfo',
    method: 'post',
    data,
  })
}