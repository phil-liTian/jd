import { request } from "@/utils/request";

// 会员客服台 START
// 查询会员客服台配置
export function getMSDConfig(data) {
    return request({
        url: "/msd/getConfig",
        data
    });
}

// 编辑会员客服台配置
export function updateMSDConfig(data) {
    return request({
        url: "/msd/uploadConfig",
        data
    });
}

// 用户会员查询
export function memberSearchMsd(data) {
    return request({
        url: "/msd/memberSearch",
        data
    });
}

// 注销日志查询
export function logOffSearchMsd(data) {
    return request({
        url: "/msd/logOffSearch",
        data
    });
}
// 会员客服台 END

