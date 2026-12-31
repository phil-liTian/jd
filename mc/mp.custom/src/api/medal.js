import { request } from "@/utils/request";
const baseUrl = process.env.VUE_APP_CustomV3
export function getMedalList(data) {
    return request({
        url: baseUrl + "/Medal/GetMedalList",
        data,
    });
}