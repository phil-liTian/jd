import { request } from "@/utils/request";
const baseUrl = process.env.VUE_APP_Custom
const baseUrlv3 = process.env.VUE_APP_CustomV3

export function GetBonusConfigByMallID(data) {
    return request({
        url: baseUrlv3 + "/hl/BonusConfig",
        data,
    });
}

export function UpdateBonusConfig(data) {
    return request({
        url: baseUrlv3 + "/hl/SaveBonusConfig",
        data,
    });
}


export function UpdateBonusBandConfig(data) {
    return request({
        url: baseUrlv3 + "/hl/SaveBonusBandConfig",
        data,
    });
}

// 商户
export function GetBlockFloorList(data) {
    return request({
        url: baseUrlv3 + "/hl/GetBlockFloorList",
        data,
    });
}
export function GetShopThemeTagList(data) {
    return request({
        url: baseUrlv3 + "/hl/GetShopThemeTagList",
        data,
    });
}
export function GetShopList(data) {
    return request({
        url: baseUrlv3 + "/hl/GetShopList",
        data,
    });
}
export function GetShopDetail(data) {
    return request({
        url: baseUrlv3 + "/hl/GetShopDetail",
        data,
    });
}

export function GetPinYin(data){
    return request({
        url: "/Service/GetPinYin?name=" + data,
    })
}

export function ChangeStatus(data) {
    return request({
        url: baseUrlv3 + "/hl/ChangeStatus",
        data,
    });
}

export function UpdateRank(data) {
    return request({
        url: baseUrlv3 + "/hl/UpdateRank",
        data,
    });
}
export function GetShopThemeTagPage(data) {
    return request({
        url: baseUrlv3 + "/hl/GetShopThemeTagPage",
        data,
    });
}
export function SaveShopThemeTag(data) {
    return request({
        url: baseUrlv3 + "/hl/SaveShopThemeTag",
        data,
    });
}
export function SaveShopThemeTagConfig(data) {
    return request({
        url: baseUrlv3 + "/hl/SaveShopThemeTagConfig",
        data,
    });
}
export function UpdateShopInfo(data) {
    return request({
        url: baseUrlv3 + "/hl/UpdateShopInfo",
        data,
    });
}
export function UpdateCategoryName(data) {
    return request({
        url: baseUrlv3 + "/hl/UpdateCategoryName",
        data,
    });
}

export function SyncShopData(data) {
    return request({
        url: baseUrlv3 + "/hl/SyncShopData",
        data,
    });
}

//奖赏
export function GetRewardDetailType(data) {
    return request({
        url: baseUrlv3 + "/hl/GetRewardDetailType",
        data,
    });
}
export function GetHomeMallTiers(data) {
    return request({
        url: baseUrlv3 + "/hl/GetHomeMallTiers",
        data,
    });
}

export function GetHomeMallTierList(data) {
    return request({
        url: baseUrlv3 + "/hl/GetHomeMallTierList",
        data,
    });
}

export function GetAppIDConfig(data) {
    return request({
        url: baseUrlv3 + "/hl/GetAppIDConfig",
        data,
    });
}
export function UpdateAppIDConfig(data) {
    return request({
        url: baseUrlv3 + "/hl/UpdateAppIDConfig",
        data,
    });
}

export function GetRewardList(data) {
    return request({
        url: baseUrlv3 + "/hl/GetRewardList",
        data,
    });
}
export function GetRewardDetail(data) {
    return request({
        url: baseUrlv3 + "/hl/GetRewardDetail",
        data,
    });
}
export function ChangeRewardStatus(data) {
    return request({
        url: baseUrlv3 + "/hl/ChangeRewardStatus",
        data,
    });
}
export function UpdateRewardInventory(data) {
    return request({
        url: baseUrlv3 + "/hl/UpdateRewardInventory",
        data,
    });
}
export function UpdateRewardInfo(data) {
    return request({
        url: baseUrlv3 + "/hl/UpdateRewardInfo",
        data,
    });
}