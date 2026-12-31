import request from '@/utils/request_fnV2'
const baseUrlv3 = process.env.VUE_APP_CustomV3


export function CustomV3request(data,url) {
    return request({
        url: baseUrlv3 + url,
        data,
    });
}