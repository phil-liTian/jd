import { request } from "@/utils/request";

export function getAlertConfigList(data) {
    return request({
        url: "/alert/getAlertConfigList",
        method: "post",
        data
    });
}


export function save(data) {
    return request({
        url: "/alert/save",
        method: "post",
        data
    });
}

export function del(data) {
    return request({
        url: "/alert/delete",
        method: "post",
        data
    });
}