import request from '@/utils/request'

// 用户信息
export function userInfo(params) {
    return request({ url: '/mall/userinfo', data: params })
}

// 全部商场列表
export function allMallList(params) {
    return request({ url: '/mall/allmalllist', data: params })
}

// 商场列表
export function mallList(params) {
    return request({ url: '/mall/malllist', data: params })
}

export function wymalllist(params) {
    return request({ url: '/mall/wymalllist', data: params })
}

export function saveMall(params) {
    return request({ url: '/mall/savemall', data: params })
}

export function getMall(params) {
    return request({ url: '/mall/getmall', data: params })
}

// 公众号信息
export function allAppList(params) {
    return request({ url: '/wechat/allapplist', data: params })
}

//用户信息
export function allUserList(params) {
    return request({ url: '/UserRegisterDaily/alluserlist', data: params })
}
//图文信息
export function allArticleList(params) {
    return request({ url: '/WeChatArticle/allarticlelist', data: params })
}
export function allSourceChannelList(params) {
    return request({ url: '/WeChatSourceChannel/allsourcechannellist', data: params })
}