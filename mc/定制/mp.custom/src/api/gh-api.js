import { request } from "@/utils/request";
const baseUrlV3 = process.env.VUE_APP_CustomV3

export function getOwnerList(data) {
    return request({
        url: baseUrlV3 + "/GH/GetOwnerList",
        data,
    });
}

export function importOwner(data) {
    return request({
        url: baseUrlV3 + "/GH/ImportOwner",
        data,
    });
}

export function updateOwner(data) {
    return request({
        url: baseUrlV3 + "/GH/UpdateOwner",
        data,
    });
}

export function exportOwner(data){
    return request({
        url: baseUrlV3 + "/GH/ExportOwner",
        data,
    });  
}

export function updateOwnerStatus(data){
    return request({
        url: baseUrlV3 + "/GH/UpdateOwnerStatus",
        data,
    });  
}

export function getInviteRecordList(data){
    return request({
        url: baseUrlV3 + "/GH/GetInviteRecordList",
        data,
    });  
}


export function GetOrderList(data){
    return request({
        url: baseUrlV3 + "/GHTicket/GetOrderList",
        data,
    });  
}


export function GetReturnOrderList(data){
    return request({
        url: baseUrlV3 + "/GHTicket/GetReturnOrderList",
        data,
    });  
}




export function getGreenConventionShopList(data){
    return request({
        url: baseUrlV3 + "/GH/GetGreenConventionShopList",
        data,
    });  
}

