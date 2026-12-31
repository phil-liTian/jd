import { requestV2 } from "@/utils/request";
const baseUrlv3 = process.env.VUE_APP_CustomV3


export function SearchAutoEventConfig(data) {
    return requestV2({
        url: baseUrlv3 + "/MQEvent/SearchAutoEventConfig",
        data,
    });
}
export function EditEventConfig(data) {
    return requestV2({
        url: baseUrlv3 + "/MQEvent/EditEventConfig",
        data,
    });
}
export function SubscribeOrCancel(data) {
    return requestV2({
        url: baseUrlv3 + "/MQEvent/SubscribeOrCancel",
        data,
    });
}