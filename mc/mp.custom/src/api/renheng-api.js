import { requestV2,request } from "@/utils/request";
const baseUrlv3 = process.env.VUE_APP_CustomV3


export function getComponentConfig(data) {
    return requestV2({
        url: baseUrlv3 + "/RenHeng/GetComponentConfig",
        data,
    });
}
export function updateComponentConfig(data) {
    return requestV2({
        url: baseUrlv3 + "/RenHeng/UpdateComponentConfig",
        data,
    });
}

export function getCommunityInfoList(data) {
    return request({
        url: baseUrlv3 + "/RenHeng/GetCommunityInfoList",
        data,
    });
}

export function updateCommunityInfo(data) {
    return request({
        url: baseUrlv3 + "/RenHeng/UpdateCommunityInfo",
        data,
    });
}

export function batchImportCommunityInfo(data) {
    return request({
        url: baseUrlv3 + "/RenHeng/BatchImportCommunityInfo",
        data,
    });
}

export function deleteCommunityInfo(data){
    return request({
        url: baseUrlv3 + "/RenHeng/DeleteCommunityInfo",
        data,
    });
}