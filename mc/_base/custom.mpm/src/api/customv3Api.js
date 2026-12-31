import { request } from "@/utils/request";
import config from "@/utils/config";
const baseUrlv3 = config.customV3


export function CustomV3request(data,url) {
    return request({
        url: baseUrlv3 + url,
        data,
    });
}