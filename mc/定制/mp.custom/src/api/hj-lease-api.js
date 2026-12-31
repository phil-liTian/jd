import { request } from "@/utils/request";
const baseUrl = process.env.VUE_APP_CustomV3

//查询租借物品列表
export function GetLeaseItemList(data) {
    return request({
        url: baseUrl + "/HJLease/GetLeaseItemList",
        data,
    });
}
//获取物品详情
export function GetLeaseItemDetail(data) {
    return request({
        url: baseUrl + "/HJLease/GetLeaseItemDetail",
        data,
    });
}
//修改物品状态
export function ChangeLeaseItemStatus(data){
    return request({
        url: baseUrl + "/HJLease/ChangeLeaseItemStatus",
        data,
    });
}
//保存/更新物品详情
export function UpdateLeaseItem(data){
    return request({
        url: baseUrl + "/HJLease/UpdateLeaseItem",
        data,
    });
}

//获取租借订单列表
export function GetLeaseOrderList(data) {
    return request({
        url: baseUrl + "/HJLease/GetLeaseOrderList",
        data,
    });
}

//管理员-操作物品遗失
export function LossByAdmin(data){
    return request({
        url: baseUrl + "/HJLease/LossByAdmin",
        data,
    });
}

//管理员-操作订单归还完结
export function RemandByAdmin(data){
    return request({
        url: baseUrl + "/HJLease/RemandByAdmin",
        data,
    });
}

//获取订单日志
export function GetLeaseOrderLogs(data){
    return request({
        url: baseUrl + "/HJLease/GetLeaseOrderLogs",
        data,
    });
}


