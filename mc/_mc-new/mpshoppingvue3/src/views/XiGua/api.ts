import request from '@/utils/request'

export function getXiGuaCouponAPI(data: any) {
  return request({
    url: '/api/shopping/XiGua/GetCoupon',
    method: 'post',
    data,
  })
}

export function saveXiGuaCouponAPI(data: any) {
  return request({
    url: '/api/shopping/XiGua/SaveCoupon',
    method: 'post',
    data,
  })
}

export function getShopPickUpAPI(data: any) {
  return request({
    url: '/api/shopping/XiGua/GetShopPickUp',
    method: 'post',
    data,
  })
}
