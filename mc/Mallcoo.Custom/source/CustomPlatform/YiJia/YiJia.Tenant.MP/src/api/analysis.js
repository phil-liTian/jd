import request from '@/utils/request'

export function pdanalysis(data) {
    return request({
        url: 'analysis/pdanalysis',
        data: data
    })
}

export function singelshopanalysis(data) {
    return request({
        url: 'analysis/singelshopanalysis',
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


//下载
export function exportdownload(action, data) {
    return request({
        url: 'bi/' + action + 'download',
        data: data
    })
}