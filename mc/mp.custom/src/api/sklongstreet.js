import {
    request
} from "@/utils/request";
const baseUrlV3 = process.env.VUE_APP_CustomV3

export function saveSKMarketingActivitiesConfig(data) {
    return request({
        url: baseUrlV3 + "/SKLongStreet/saveSKMarketingActivitiesConfig",
        data,
    });
}

export function delSKMarketingActivitiesConfig(data) {
    return request({
        url: baseUrlV3 + "/SKLongStreet/delSKMarketingActivitiesConfig",
        data,
    });
}

export function sKMarketingActivitiesConfigList(data) {
    return request({
        url: baseUrlV3 + "/SKLongStreet/sKMarketingActivitiesConfigList",
        data,
    });
}

export function sKLongReceiveRecordsList(data) {
    return request({
        url: baseUrlV3 + "/SKLongStreet/sKLongReceiveRecordsList",
        data,
    });
}

export function changeStartTime(data) {
    return request({
        url: baseUrlV3 + "/SKLongStreet/changeStartTime",
        data,
    });
}
export function changeStatus(data) {
    return request({
        url: baseUrlV3 + "/SKLongStreet/changeStatus",
        data,
    });
}