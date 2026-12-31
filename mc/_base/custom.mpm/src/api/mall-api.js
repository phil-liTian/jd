import { request } from "@/utils/request";

export function GetSysfunctionUrlByObj(data) {
    return request({
        url: "/api/mp/Sysfunction/GetSysfunctionUrlByObj",
        data,
    });
}