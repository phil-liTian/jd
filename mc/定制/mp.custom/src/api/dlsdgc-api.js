import { request } from "@/utils/request";
const baseUrl = process.env.VUE_APP_Custom
const baseUrlv3 = process.env.VUE_APP_CustomV3

//获取积分换礼活动列表
export function GetGiftActivityList(data) {
    return request({
        url: baseUrlv3 + "/dlsdgc/GetGiftActivityList",
        data,
    });
}
//修改积分换礼活动状态 上线下线、删除
export function ChangeGiftActivityStatus(data) {
    return request({
        url: baseUrlv3 + "/dlsdgc/ChangeGiftActivityStatus",
        data,
    });
}

//获取积分换礼活动详情
export function GetGiftActivityDetail(data) {
    return request({
        url: baseUrlv3 + "/dlsdgc/GetGiftActivityDetail",
        data,
    });
}

//获取礼品券列表
export function GetGiftCouponList(data) {
    return request({
        url: baseUrlv3 + "/dlsdgc/GetGiftCouponList",
        data,
    });
}
//更新礼品信息
export function UpdateGiftInfo(data){
    return request({
        url:baseUrlv3 + "/dlsdgc/UpdateGiftInfo",
        data,
    })
}
//更新礼品券投放数量
export function UpdateGiftCouponPutInNum(data){
    return request({
        url:baseUrlv3 + "/dlsdgc/UpdateGiftCouponPutInNum",
        data,
    })
}
//删除礼品券
export function DeleteGiftCouponStatus(data){
    return request({
        url: baseUrlv3 + "/dlsdgc/DeleteGiftCouponStatus",
        data,
    })
}

//获取积分换礼 兑换订单
export function GetGiftExchangeOrderList(data) {
    return request({
        url: baseUrlv3 + "/dlsdgc/GetGiftExchangeOrderList",
        data,
    });
}

//保存 活动配置
export function SaveGiftActivityConfig(data) {
    return request({
        url: baseUrlv3 + "/dlsdgc/SaveGiftActivityConfig",
        data,
    });
}


//保存 礼品券配置
export function SaveGiftCouponInfo(data) {
    return request({
        url: baseUrlv3 + "/dlsdgc/SaveGiftCouponInfo",
        data,
    });
}
//获取订单日志
export function GetGiftExchangeOrderLogs(data){
    return request({
        url: baseUrlv3 + "/dlsdgc/GetGiftExchangeOrderLogs",
        data,
    });
}

//获取用户可兑换礼品
export function GetGiftCouponInfo(data){
    return request({
        url: baseUrlv3 + "/dlsdgc/GetGiftCouponInfo",
        data,
    });
}


//兑换并核销
export function DoExchangeGift(data){
    return request({
        url: baseUrlv3 + "/dlsdgc/DoExchangeGift",
        data,
    });
}

