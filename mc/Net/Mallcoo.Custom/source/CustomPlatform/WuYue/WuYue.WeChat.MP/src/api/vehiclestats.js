import request from '@/utils/request'

// 进出场明细
export function eeList(params) {
    return request({ url: '/vehicle/eeList', data: params })
}

// 车牌修改记录
export function ccList(params) {
    return request({ url: '/vehicle/ccList', data: params })
}

// 异常放行记录
export function arList(params) {
    return request({ url: '/vehicle/arlist', data: params })
}

//下载
export function exportdownload(action, data) {
    return request({
        url: '/vehicle/' + action + 'download',
        data: data
    })
}