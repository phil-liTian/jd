import { request } from "@/utils/request";
const baseUrl = process.env.VUE_APP_CustomV3
export function updateServiceRegisterConfig(data) {
    return request({
        url: baseUrl + "/HJ/UpdateServiceRegisterConfig",
        data,
    });
}

export function getServiceRegisterConfig(data) {
    return request({
        url: baseUrl + "/HJ/GetServiceRegisterConfig",
        data,
    });
}
export function getBroadcastRegistrationRecord(data){
    return request({
        url: baseUrl + "/HJ/GetBroadcastRegistrationRecord",
        data,
    });
}
export function updateBroadcastRegistrationRecordStatus(data){
    return request({
        url: baseUrl + "/HJ/UpdateBroadcastRegistrationRecordStatus",
        data,
    });
}

export function GetBroadcastRegistrationRecordLogs(data){
    return request({
        url: baseUrl + "/HJ/GetBroadcastRegistrationRecordLogs",
        data,
    });
}

export function getBroadcastRegistrationRecordPageList(data){
    return request({
        url:baseUrl+"/HJ/Page/GetBroadcastRegistrationRecord",
        data,
    })
}

export function getLostArticleRegistrationRecordPageList(data){
    return request({
        url:baseUrl+"/HJ/Page/GetLostArticleRegistrationRecord",
        data,
    })
}

export function lostAndFoundRegistration(data){
    return request({
        url:baseUrl+"/HJ/LostAndFoundRegistration",
        data,
    })
}

export function checkMember(data){
    return request({
        url:baseUrl+"/HJ/CheckMember",
        data,
    })
}

export function getLostArticleRegistrationRecord(data){
    return request({
        url:baseUrl+"/HJ/GetLostArticleRegistrationRecord",
        data,
    })
}

export function getLostArticleRegistrationRecordLogs(data){
    return request({
        url:baseUrl+"/HJ/GetLostArticleRegistrationRecordLogs",
        data,
    })
}

export function updateLostArticleRegistrationStatus(data){
    return request({
        url:baseUrl+"/HJ/Update/LostArticle/RegistrationStatus",
        data,
    })
}

export function updateLostArticleStatus(data){
    return request({
        url:baseUrl+"/HJ/Update/LostArticle/LostArticleStatus",
        data,
    })
}

export function batchCancelLostArticle(data){
    return request({
        url:baseUrl+"/HJ/Update/LostArticle/BatchCancelLostArticle",
        data,
    })
}

export function GetAggregationList(data) {
    return request({
        url: baseUrl + "/HJ/GetAggregationList",
        data,
    });
}


export function DeleteServiceAggregation(data) {
    return request({
        url: baseUrl + "/HJ/DeleteAggregationInfo",
        data,
    });
}

export function UpdateServiceRank(data) {
    return request({
        url: baseUrl + "/HJ/UpdateServiceRank",
        data,
    });
}

export function GetAggregationDetail(data) {
    return request({
        url: baseUrl + "/HJ/GetAggregationDetail",
        data,
    });
}


export function SaveServiceAggregation(data) {
    return request({
        url: baseUrl + "/HJ/SaveServiceAggregation",
        data,
    });
}


export function GetClassificationDetailList(data) {
    return request({
        url: baseUrl + "/HJ/GetClassificationDetailList",
        data,
    });
}


export function GetReceiveServiceConfig(data) {
    return request({
        url: baseUrl + "/HJ/GetReceiveServiceConfig",
        data,
    });
}


export function SaveReceiveServiceConfig(data) {
    return request({
        url: baseUrl + "/HJ/SaveReceiveServiceConfig",
        data,
    });
}

export function GetReceiveServiceItemList(data) {
    return request({
        url: baseUrl + "/HJ/GetReceiveServiceItemList",
        data,
    });
}

export function DeleteReceiveServiceItemInfo(data) {
    return request({
        url: baseUrl + "/HJ/DeleteReceiveServiceItemInfo",
        data,
    });
}
export function GetReceiveServiceItemInfoDetail(data) {
    return request({
        url: baseUrl + "/HJ/GetReceiveServiceItemInfoDetail",
        data,
    });
}


export function GetMemberCardConfig(data) {
    return request({
        url: baseUrl + "/HJ/GetMemberCardConfig",
        data,
    });
}


export function SaveReceiveServiceItemInfo(data) {
    return request({
        url: baseUrl + "/HJ/SaveReceiveServiceItemInfo",
        data,
    });
}


export function UpdateReceiveItemPutInNum(data) {
    return request({
        url: baseUrl + "/HJ/UpdateReceiveItemPutInNum",
        data,
    });
}


export function GetReceiveServiceItemOrderList(data) {
    return request({
        url: baseUrl + "/HJ/GetReceiveServiceItemOrderList",
        data,
    });
}



export function GetReceiveServiceItemOrderDetail(data) {
    return request({
        url: baseUrl + "/HJ/GetReceiveServiceItemOrderDetail",
        data,
    });
}

export function GetReceiveServiceItemOrderLogs(data) {
    return request({
        url: baseUrl + "/HJ/GetReceiveServiceItemOrderLogs",
        data,
    });
}

export function GetLabelPageList(data) {
    return request({
        url: baseUrl + "/HJ/AppComment/GetLabelPageList",
        data,
    });
}


export function UpdateLabel(data) {
    return request({
        url: baseUrl + "/HJ/AppComment/UpdateLabel",
        data,
    });
}

export function GetLabel(data) {
    return request({
        url: baseUrl + "/HJ/AppComment/GetLabel",
        data,
    });
}

export function UpdateRank(data) {
    return request({
        url: baseUrl + "/HJ/AppComment/UpdateRank",
        data,
    });
}

export function updateLabelStatus(data) {
    return request({
        url: baseUrl + "/HJ/AppComment/updateStatus",
        data,
    });
}

export function getAppCommentList(data){
    return request({
        url: baseUrl + "/HJ/AppComment/GetAppCommentList",
        data,
    });
}

export function getExportRecordList(data){
    return request({
        url: baseUrl + "/HJ/Export/GetExportRecordList",
        data,
    });
}

export function getServiceRegisterCategoryList(data){
    return request({
        url: baseUrl + "/HJ/Page/GetServiceRegisterCategory",
        data,
    });
}

export function getServiceRegisterCategory(data){
    return request({
        url: baseUrl + "/HJ/GetServiceRegisterCategory",
        data,
    });
}

export function updateServiceRegisterCategory(data){
    return request({
        url: baseUrl + "/HJ/Update/ServiceRegisterCategory",
        data,
    });
}


export function updateServiceRegisterCategoryStatus(data){
    return request({
        url: baseUrl + "/HJ/Update/ServiceRegisterCategory/Status",
        data,
    });
}


export function exportLostArticleRegistrationRecord(data){
    return request({
        url: baseUrl + "/HJ/Export/LostArticleRegistrationRecord",
        data,
    });
}


export function exportGetExportFieldList(data){
    return request({
        url: baseUrl + "/HJ/Export/getExportFieldList",
        data,
    });
}

export function getLostArticleRegistrationRecordByParameterCode(data){
    return request({
        url: baseUrl + "/HJ/GetLostArticleRegistrationRecord/ByParameterCode",
        data,
    });
}



export function getHJEmployee(data){
    return request({
        url: baseUrl + "/HJ/getHJEmployee",
        data,
    });
}
export function ApprovalHJEmployee(data){
    return request({
        url: baseUrl + "/HJ/ApprovalHJEmployee",
        data,
    });
}
export function getHJOfficeConfig(data){
    return request({
        url: baseUrl + "/HJ/getHJOfficeConfig",
        data,
    });
}
export function saveHJOfficeConfig(data){
    return request({
        url: baseUrl + "/HJ/saveHJOfficeConfig",
        data,
    });
}
export function delHJOfficeConfig(data){
    return request({
        url: baseUrl + "/HJ/delHJOfficeConfig",
        data,
    });
}
export function revokeAuthentication(data){
    return request({
        url: baseUrl + "/HJ/revokeAuthentication",
        data,
    });
}


//退订用户 打标签
export function GetUnsubscribeUserList(data){
    return request({
        url: baseUrl + "/HJ/GetUnsubscribeUserList",
        data,
    });
}
export function ExportHJEmployee(data){
    return request({
        url: baseUrl + "/HJ/ExportHJEmployee",
        data,
    });
}

// 商户图片管理
export function getMerchantList(data){
    return request({
        url: baseUrl + "/HJ/Merchant/GetMerchantList",
        data,
    });
}
export function saveMerchantImage(data){
    return request({
        url: baseUrl + "/HJ/Merchant/Image/Save",
        data,
    });
}
export function getMerchantImagePageList(data){
    return request({
        url: baseUrl + "/HJ/Merchant/Image/PageList",
        data,
    });
}
export function updateMerchantImageStatus(data){
    return request({
        url: baseUrl + "/HJ/Merchant/Image/UpdateStatus",
        data,
    });
}