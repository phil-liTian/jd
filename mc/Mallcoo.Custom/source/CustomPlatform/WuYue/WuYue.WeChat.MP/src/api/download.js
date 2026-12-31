import request from '@/utils/request'

export function downloadcenter(data) {
    return request({
        url: 'download/center',
        data: data
    })
}

export function download(data) {
    return request({
        url: 'download/getdownload',
        data: data
    })
}

//下载
export function exportdownload(action, data) {
    return request({
        url: action + 'download',
        data: data
    })
}