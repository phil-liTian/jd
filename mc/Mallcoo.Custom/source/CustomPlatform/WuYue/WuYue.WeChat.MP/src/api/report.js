import request from '@/utils/request'
export function reportdaytemporary(data) {
    return request({
        url: 'bi/reportdaytemporary',
        data: data
    })
}