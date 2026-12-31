import { request } from '@/utils/request'
//猫管家
export function getOrderDetail(data = {}) {
  return request({
    url: '/shopping/CustomOrder/GetOrderDetail',
    data,
  })
}

export function startPickUp(data = {}) {
  return request({
    url: '/shopping/MgCustom/StartPickUp',
    data,
  })
}

export function finishPickUp(data = {}) {
  return request({
    url: '/shopping/MgCustom/FinishPickUp',
    data,
  })
}

export function finishSingleCustom(data = {}) {
  return request({
    url: '/shopping/MgCustom/FinishSingleCustom',
    data,
  })
}

export function finishAllCustom(data = {}) {
  return request({
    url: '/shopping/MgCustom/FinishAllCustom',
    data,
  })
}

export function startDeposit(data = {}) {
  return request({
    url: '/shopping/MgCustom/StartDeposit',
    data,
  })
}

export function getDispatchList(data = {}) {
  return request({
    url: '/shopping/CustomOrder/GetDispatchList',
    data,
  })
}

export function getRenewOrder(data = {}) {
  return request({
    url: '/shopping/CustomOrder/GetRenewOrder',
    data,
  })
}

export function getCustomOrderList(data = {}) {
  return request({
    url: '/shopping/MgCustom/GetCustomOrderList',
    data,
  })
}

export function rennewOrderDeposit(data = {}) {
  return request({
    url: '/shopping/CustomOrder/RennewOrderDeposit',
    data,
  })
}
