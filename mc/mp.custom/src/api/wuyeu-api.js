import { request } from "@/utils/request";

const baseUrl = process.env.VUE_APP_Custom
export function GetHappinessRatingSystemConfig(data) {
    return request({
        url: baseUrl + "/WuyueHappiness/GetHappinessRatingSystemConfig",
        data,
    });
}

export function SaveHappinessConfig(data) {
    return request({
        url: baseUrl + "/WuyueHappiness/SaveHappinessConfig",
        data,
    });
}
export function GetHappinessValueConfig(data) {
    return request({
        url: baseUrl + "/WuyueHappiness/GetHappinessValueConfig",
        data,
    });
}
export function SaveHappinessValueConfig(data) {
    return request({
        url: baseUrl + "/WuyueHappiness/SaveHappinessValueConfig",
        data,
    });
}

export function GetHappinessValueRecord(data, beforeReq) {
    return request({
        url: baseUrl + "/WuyueHappiness/GetHappinessValueRecord",
        data,
        beforeReq
    });
}

export function MenberHappines(data, beforeReq) {
    return request({
        url: baseUrl + "/WuyueHappiness/MenberHappines",
        data,
        beforeReq
    });
}

export function AdjustHappinessValue(data, beforeReq) {
    return request({
        url: baseUrl + "/WuyueHappiness/AdjustHappinessValue",
        data,
        beforeReq
    });
}

export function GetHappinessRightsList(data) {
    return request({
        url: baseUrl + "/WuyueHappiness/GetHappinessRightsList",
        data,
    });
}

export function SaveHappinessRight(data) {
    return request({
        url: baseUrl + "/WuyueHappiness/SaveHappinessRight",
        data,
    });
}
export function GetHappinessRightsDetail(data) {
    return request({
        url: baseUrl + "/WuyueHappiness/GetHappinessRightsDetail",
        data,
    });
}
export function DelHappinessRight(data) {
    return request({
        url: baseUrl + "/WuyueHappiness/DelHappinessRight",
        data,
    });
}

export function SaveWYInterestTag(data) {
    return request({
        url: baseUrl + "/WYUserInterest/SaveWYInterestTag",
        data,
    });
}
export function WYInterestTagList(data) {
    return request({
        url: baseUrl + "/WYUserInterest/WYInterestTagList",
        data,
    });
}
export function DelWYInterestTag(data) {
    return request({
        url: baseUrl + "/WYUserInterest/DelWYInterestTag",
        data,
    });
}
export function WYInterestTagDropdown(data) {
    return request({
        url: baseUrl + "/WYUserInterest/WYInterestTagDropdown",
        data,
    });
}

export function SaveWYBanner(data) {
    return request({
        url: baseUrl + "/WYUserInterest/SaveWYBanner",
        data,
    });
}
export function DelWYBanner(data) {
    return request({
        url: baseUrl + "/WYUserInterest/DelWYBanner",
        data,
    });
}
export function WYBannerList(data) {
    return request({
        url: baseUrl + "/WYUserInterest/WYBannerList",
        data,
    });
}
export function WYUserInterestTagList(data) {
    return request({
        url: baseUrl + "/WYUserInterest/WYUserInterestTagList",
        data,
    });
}
export function WYUserInterestTagDownload(data) {
    return request({
        url: baseUrl + "/WYUserInterest/WYUserInterestTagDownload",
        data,
    });
}


export function getGatherConfigByMall(data) {
    return request({
        url: baseUrl + "/WYUserInterest/getGatherConfigByMall",
        data,
    });
}
export function SaveGatherConfig(data) {
    return request({
        url: baseUrl + "/WYUserInterest/SaveGatherConfig",
        data,
    });
}
export function MemberRightList(data) {
    return request({
        url: baseUrl + "/WuYueMemberRights/MemberRightList",
        data,
    });
}
export function SaveMemberRight(data) {
    return request({
        url: baseUrl + "/WuYueMemberRights/SaveMemberRight",
        data,
    });
}
export function ChangeMemberRightStatus(data) {
    return request({
        url: baseUrl + "/WuYueMemberRights/ChangeMemberRightStatus",
        data,
    });
}
export function DelMemberRight(data) {
    return request({
        url: baseUrl + "/WuYueMemberRights/DelMemberRight",
        data,
    });
}
export function MemberRightsDetail(data) {
    return request({
        url: baseUrl + "/WuYueMemberRights/MemberRightsDetail",
        data,
    });
}

export function GetDigitalCollectionList(data) {
    return request({
        url: baseUrl + "/WuyueNFT/DigitalCollectionList",
        data,
    });
}

export function SaveDigitalCollection(data) {
    return request({
        url: baseUrl + "/WuyueNFT/SaveDigitalCollection",
        data,
    });
}

export function DigitalCollectionDetail(data) {
    return request({
        url: baseUrl + "/WuyueNFT/DigitalCollectionDetail",
        data,
    });
}

export function UpdateDigitalCollectionStatus(data) {
    return request({
        url: baseUrl + "/WuyueNFT/UpdateDigitalCollectionStatus",
        data,
    });
}

export function ChangeDigitalCollectionCount(data) {
    return request({
        url: baseUrl + "/WuyueNFT/ChangeDigitalCollectionCount",
        data,
    });
}

export function PostDigitalConfig(data) {
    return request({
        url: baseUrl + "/WuyueNFT/PostDigitalConfig",
        data,
    });
}

export function DigitalConfigDetail(data) {
    return request({
        url: baseUrl + "/WuyueNFT/DigitalConfigDetail",
        data,
    });
}

export function DigitalCollectionOrderList(data) {
    return request({
        url: baseUrl + "/WuyueNFT/DigitalCollectionOrderList",
        data,
    });
}

export function OrderLogList(data) {
    return request({
        url: baseUrl + "/WuyueNFT/OrderLogList",
        data,
    });
}

export function IdentityUserList(data) {
    return request({
        url: baseUrl + "/WuyueNFT/IdentityUserList",
        data,
    });
}

export function OrderRefund(data) {
    return request({
        url: baseUrl + "/WuyueNFT/OrderRefund",
        data,
    });
}








export function GetReserveBasicConfig(data) {
    return request({
        url: baseUrl + "/ParkingReserve/ReserveBasicConfig",
        data,
    });
}

export function EditReserveBasicConfig(data) {
    return request({
        url: baseUrl + "/ParkingReserve/EditReserveBasicConfig",
        data,
    });
}

export function ReserveOrderList(data) {
    return request({
        url: baseUrl + "/ParkingReserve/ReserveOrderList",
        data,
    });
}

export function ReserveOrderLog(data) {
    return request({
        url: baseUrl + "/ParkingReserve/ReserveOrderLog",
        data,
    });
}

export function ReserveBlackList(data) {
    return request({
        url: baseUrl + "/ParkingReserve/ReserveBlackList",
        data,
    });
}


export function ReleaseBlack(data) {
    return request({
        url: baseUrl + "/ParkingReserve/ReleaseBlack",
        data,
    });
}


export function BreakList(data) {
    return request({
        url: baseUrl + "/ParkingReserve/BreakList",
        data,
    });
}

export function ReserveOrderListExport(data) {
    return request({
        url: baseUrl + "/ParkingReserve/ReserveOrderListExport",
        data,
    });
}


export function ReserveBlackListExport(data) {
    return request({
        url: baseUrl + "/ParkingReserve/ReserveBlackListExport",
        data,
    });
}

export function BreakListExport(data) {
    return request({
        url: baseUrl + "/ParkingReserve/BreakListExport",
        data,
    });
}

export function EmployeeList(data) {
    return request({
        url: baseUrl + "/WuYueEmployee/EmployeeList",
        data,
    });
}

export function SaveEmployee(data) {
    return request({
        url: baseUrl + "/WuYueEmployee/SaveEmployee",
        data,
    });
}

export function DelEmployee(data) {
    return request({
        url: baseUrl + "/WuYueEmployee/DelEmployee",
        data,
    });
}

export function GetEmployee(data) {
    return request({
        url: baseUrl + "/WuYueEmployee/GetEmployee",
        data,
    });
}


export function WhiteReserveOrderList(data) {
    return request({
        url: baseUrl + "/ParkingReserve/WhiteReserveOrderList",
        data,
    });
}

export function WhiteReserveOrderLog(data) {
    return request({
        url: baseUrl + "/ParkingReserve/WhiteReserveOrderLog",
        data,
    });
}

export function WhiteReserveOrderListExport(data) {
    return request({
        url: baseUrl + "/ParkingReserve/WhiteReserveOrderListExport",
        data,
    });
}

export function EditWhiteOrder(data) {
    return request({
        url: baseUrl + "/ParkingReserve/EditWhiteOrder",
        data,
    });
}

export function CancelReserve(data) {
    return request({
        url: baseUrl + "/ParkingReserve/CancelReserve",
        data,
    });
}

export function CancelReserveOrder(data) {
    return request({
        url: baseUrl + "/ParkingReserve/CancelReserveOrder",
        data,
    });
}


export function CancelReasons(data) {
    return request({
        url: baseUrl + "/ParkingReserve/CancelReasons",
        data,
    });
}



