import request from '@/utils/request'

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
export function parkingtimebymall(params) {
    return request({ url: 'bi/parkingtimebymall', data: params })
}

// 车流统计
export function parkingstream(params) {
    return request({ url: 'bi/parkingstream', data: params })
}
export function parkingstreambymall(params) {
    return request({ url: 'bi/parkingstreambymall', data: params })
}

//下载
export function exportdownload(action, data) {
    return request({
        url: 'bi/' + action + 'download',
        data: data
    })
}