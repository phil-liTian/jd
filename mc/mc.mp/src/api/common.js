import request from '@/utils/request_fnV2'
const baseUrlv3=process.env.VUE_APP_CustomV3
//获取商场列表
export function getmallList(params) {
    return request({
        url: baseUrlv3 + "/Common/getmallList",
        params,
        method: 'get',
    });
}

