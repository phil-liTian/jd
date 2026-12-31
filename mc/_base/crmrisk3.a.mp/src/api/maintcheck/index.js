import { request } from "@/utils/request";

// 销控检查
export function maintCheck(data) {
    return request({
        url: "/maint/check",
        method: "post",
        data
    });
}