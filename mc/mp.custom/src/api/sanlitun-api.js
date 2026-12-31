import { requestV2 } from "@/utils/request";
const baseUrlv3 = process.env.VUE_APP_CustomV3


export function medalConfigList(data) {
    return requestV2({
        url: baseUrlv3 + "/Sanlitun/medalConfigList",
        data,
    });
}
export function medalConfigDetail(data) {
    return requestV2({
        url: baseUrlv3 + "/Sanlitun/medalConfigDetail",
        data,
    });
}

export function delmedalConfig(data) {
    return requestV2({
        url: baseUrlv3 + "/Sanlitun/delmedalConfig",
        data,
    });
}
export function savemedalConfig(data) {
    return requestV2({
        url: baseUrlv3 + "/Sanlitun/savemedalConfig",
        data,
    });
}

export function allMedalIds(data) {
    return requestV2({
        url: baseUrlv3 + "/Sanlitun/allMedalIds",
        data,
    });
}
