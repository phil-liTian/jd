import { request } from "@/utils/request";

const baseUrl = process.env.VUE_APP_CustomTools

export function LogList(data) {
    return request({
        url: baseUrl + "/Monitor/LogList",
        data,
    });
}

export function RealTimeReport(data) {
    return request({
        url: baseUrl + "/Monitor/RealTimeReport",
        data,
    });
}

export function ApiHealthList(data) {
    return request({
        url: baseUrl + "/Monitor/ApiHealthList",
        data,
    });
}

export function MethodRestore(data) {
    return request({
        url: baseUrl + "/Monitor/MethodRestore",
        data,
    });
}

export function MethodsForbidonOrRestore(data) {
    return request({
        url: baseUrl + "/Monitor/MethodsForbidonOrRestore",
        data,
    });
}
