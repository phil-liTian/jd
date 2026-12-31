import request from '@/utils/request'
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