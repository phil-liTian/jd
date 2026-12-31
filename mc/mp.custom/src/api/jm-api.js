import { request } from "@/utils/request";
const baseUrl = process.env.VUE_APP_CustomV3
export function getActivationTime(data) {
    return request({
        url: baseUrl + "/JM/getActivationTime",
        data,
    });
}

export function saveActivationTime(data) {
    return request({
        url: baseUrl + "/JM/saveActivationTime",
        data,
    });
}

export function bonusConvertRecord(data) {
    return request({
        url: baseUrl + "/JM/bonusConvertRecord",
        data,
    });
}

export function jmBounActionMappingList(data) {
    return request({
        url: baseUrl + "/JM/jmBounActionMappingList",
        data,
    });
}


export function saveBounActionMapping(data) {
    return request({
        url: baseUrl + "/JM/saveBounActionMapping",
        data,
    });
}

export function addBounActionMapping(data) {
    return request({
        url: baseUrl + "/JM/addBounActionMapping",
        data,
    });
}

export function ctegoryMappingList(data) {
    return request({
        url: baseUrl + "/JM/ctegoryMappingList",
        data,
    });
}

export function changeCtegoryMapping(data) {
    return request({
        url: baseUrl + "/JM/changeCtegoryMapping",
        data,
    });
}
export function delJMCategoryMap(data) {
    return request({
        url: baseUrl + "/JM/delJMCategoryMap",
        data,
    });
}