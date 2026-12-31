import { request } from "@/utils/request";
const baseUrlV3 = process.env.VUE_APP_CustomV3

export function CouponChannelList(data) {
    return request({
        url: baseUrlV3 + "/RewardConfig/CouponChannelList",
        data,
    });
}
export function CouponChannelBRList(data) {
    return request({
        url: baseUrlV3 + "/RewardConfig/CouponChannelBRList",
        data,
    });
}
export function SaveCouponChannel(data) {
    return request({
        url: baseUrlV3 + "/RewardConfig/SaveCouponChannel",
        data,
    });
}

export function searchRewardList(data) {
    return request({
        url: baseUrlV3 + "/RewardConfig/searchRewardList",
        data,
    });
}
export function saveRewardConfig(data) {
    return request({
        url: baseUrlV3 + "/RewardConfig/saveRewardConfig",
        data,
    });
}
export function changeStatus(data) {
    return request({
        url: baseUrlV3 + "/RewardConfig/changeStatus",
        data,
    });
}
export function searchReward(data) {
    return request({
        url: baseUrlV3 + "/RewardConfig/searchReward",
        data,
    });
}
export function searchRewardBRList(data) {
    return request({
        url: baseUrlV3 + "/RewardConfig/searchRewardBRList",
        data,
    });
}
export function RewardConfigList(data) {
    return request({
        url: baseUrlV3 + "/RewardConfig/RewardConfigList",
        data,
    });
}