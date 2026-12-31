import request from '@/utils/request'

export function mallshoplist(data) {
    return request({
        url: 'mall/mallshopList',
        data: data
    })
}

export function searchshoplist(data) {
    return request({
        url: 'mall/SearchShopList',
        data: data
    })
}

export function categoryList(data) {
    return request({
        url: 'mall/categoryList',
        data: data
    })
}


export function salesanalysis(data) {
    return request({
        url: 'ShopDisAnalysis/SalesAnalysis',
        data: data
    })
}

export function contractanalysis(data) {
    return request({
        url: 'ShopDisAnalysis/ContractAnalysis',
        data: data
    })
}

export function distributeanalysis(data) {
    return request({
        url: 'ShopLeaseAnalysis/DistributeAnalysis',
        data: data
    })
}

export function defendList(data) {
    return request({
        url: 'ShopLeaseAnalysis/DefendList',
        data: data
    })
}

export function syncBIShop(data) {
    return request({
        url: 'ShopLeaseAnalysis/SyncBIShop',
        data: data
    })
}

export function updateshop(data) {
    return request({
        url: 'ShopLeaseAnalysis/UpdateShop',
        data: data
    })
}

export function deleteshop(data) {
    return request({
        url: 'ShopLeaseAnalysis/deleteshop',
        data: data
    })
}

export function shopdownload(data) {
    return request({
        url: 'ShopLeaseAnalysis/shopdownload',
        data: data
    })
}





export function reportdaytemporary(data) {
    return request({
        url: 'bi/reportdaytemporary',
        data: data
    })
}
export function reportmonthtemporary(data) {
    return request({
        url: 'bi/reportmonthtemporary',
        data: data
    })
}

export function reportdaystable(data) {
    return request({
        url: 'bi/reportdaystable',
        data: data
    })
}
export function reportmonthstable(data) {
    return request({
        url: 'bi/reportmonthstable',
        data: data
    })
}

export function revenuestatistics(data) {
    return request({
        url: 'bi/revenuestatistics',
        data: data
    })
}

export function revenuestructure(data) {
    return request({
        url: 'bi/revenuestructure',
        data: data
    })
}

export function indicatorstatistics(data) {
    return request({
        url: 'bi/indicatorstatistics',
        data: data
    })
}

export function revenueonlineandoffline(data) {
    return request({
        url: 'bi/revenueonlineandoffline',
        data: data
    })
}

export function revenuetemporarydetail(data) {
    return request({
        url: 'bi/revenuetemporarydetail',
        data: data
    })
}

export function revenuestabledetail(data) {
    return request({
        url: 'bi/revenuestabledetail',
        data: data
    })
}


// 停车时长
export function parkingtime(params) {
    return request({ url: 'bi/parkingtime', data: params })
}

// 车流统计
export function parkingstream(params) {
    return request({ url: 'bi/parkingstream', data: params })
}

//下载
export function exportdownload(action, data) {
    return request({
        url: 'bi/' + action + 'download',
        data: data
    })
}