import { request } from "@/utils/request";
const baseUrlV3 = process.env.VUE_APP_CustomV3

export function getOwnerList(data) {
    return request({
        url: baseUrlV3 + "/HuaXi/GetOwnerList",
        data,
    });
}

export function importOwner(data) {
    return request({
        url: baseUrlV3 + "/HuaXi/ImportOwner",
        data,
    });
}

export function updateOwner(data) {
    return request({
        url: baseUrlV3 + "/HuaXi/UpdateOwner",
        data,
    });
}

export function exportOwner(data){
    return request({
        url: baseUrlV3 + "/HuaXi/ExportOwner",
        data,
    });  
}

export function updateOwnerStatus(data){
    return request({
        url: baseUrlV3 + "/HuaXi/UpdateOwnerStatus",
        data,
    });  
}