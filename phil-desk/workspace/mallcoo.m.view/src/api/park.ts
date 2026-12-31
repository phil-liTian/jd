import request from '@/utils/request'

// 获取享道出行配置数据
export function GetConfigInfo(data: any): Promise<unknown> {
  return request({
    url: 'api/park/SaicMobility/GetConfigInfo',
    data,
  })
}

// 获取用户类型，1：新，2：老
export function GetFirstOrder(data: any): Promise<unknown> {
  return request({
    url: 'api/park/SaicMobility/GetFirstOrder',
    data,
    cancelAuth: true,
  })
}

// 领取享道优惠
export function GetCoupon(data: any): Promise<unknown> {
  return request({
    url: 'api/park/SaicMobility/GetCoupon',
    data,
  })
}

// 获取openId
export function GetOpenId(data: any): Promise<unknown> {
  return request({
    url: 'api/park/Config/GetOpenId',
    data,
  })
}
