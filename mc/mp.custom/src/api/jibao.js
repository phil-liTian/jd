import {
    request
} from "@/utils/request";
const baseUrlV3 = process.env.VUE_APP_CustomV3

export function TaskGetResult(data) {
    return request({
        url: baseUrlV3 + "/JiBao/TaskGetResult",
        data,
    });
}
export function WeChatStepResult(data) {
    return request({
        url: baseUrlV3 + "/JiBao/WeChatStepResult",
        data,
    });
}
export function NewEnergyResult(data) {
    return request({
        url: baseUrlV3 + "/JiBao/NewEnergyResult",
        data,
    });
}
export function CarbonBonusAwardResult(data) {
    return request({
        url: baseUrlV3 + "/JiBao/CarbonBonusAwardResult",
        data,
    });
}
export function BrowseReceiveResult(data) {
    return request({
        url: baseUrlV3 + "/JiBao/BrowseReceiveResult",
        data,
    });
}

