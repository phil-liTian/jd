import { request } from "@/utils/request";
const baseUrlv3 = process.env.VUE_APP_CustomV3

export function GetGiftPackageConfig(data) {
    return request({
        url: baseUrlv3 + "/CDDYC/GetGiftPackageConfig",
        data,
    });
}

export function SaveGiftPackageConfig(data) {
    return request({
        url: baseUrlv3 + "/CDDYC/SaveGiftPackageConfig",
        data,
    });
}

