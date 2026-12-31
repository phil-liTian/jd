import request from '@/utils/request'

// 用户信息
export function userInfo(params) {
    return request({ url: '/mall/userinfo', data: params })
}

// 商场列表
export function mallList(params) {
    return request({ url: '/mall/AllMallList', data: params })
}

// 商户列表
export function shopList(params) {
    return request({ url: '/mall/ShopList', data: params })
}

// 营收指标
export function targetList(params) {
    return request({ url: '/park/targetlist', data: params })
}
