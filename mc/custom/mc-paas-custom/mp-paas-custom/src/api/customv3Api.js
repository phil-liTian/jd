import request from "@/utils/request";
const baseUrlv3 = "/api/paas-custom"


export function CustomV3request(data,url) {
    return request({
        url: baseUrlv3 + url,
        data,
    });
}