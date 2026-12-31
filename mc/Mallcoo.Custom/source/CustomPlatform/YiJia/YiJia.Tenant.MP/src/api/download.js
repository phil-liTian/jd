import request from '@/utils/request'

export function downloadcenter(data) {
    return request({
        url: 'download/center',
        data: data
    })
}

export function download(data) {
    return request({
        url: 'download/file',
        data: data
    })
}

