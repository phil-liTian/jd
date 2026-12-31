import { request } from '@/utils/request'

export function addApi(data) {
    return request({
        url: '/Store/V1/prize/Add',
        data,
    })
}


export function getPageListApi(data) {
    return request({
        url: '/Store/V1/prize/getPageList',
        data,
    })
}

