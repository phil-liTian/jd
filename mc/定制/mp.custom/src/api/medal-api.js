import { request } from "@/utils/request";
const baseURL = process.env.VUE_APP_Medal

export function getMedalList(params, beforeReq) {
    return request({
        url: baseURL + "/medaluser/getMedalList",
        method: 'get',
        params,
        beforeReq
    });
}