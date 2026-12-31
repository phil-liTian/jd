import { request } from "@/utils/request";
const baseUrlv3 = process.env.VUE_APP_CustomV3

//获取 主卡配置
export function GetStoredCardConfigByMallID(data) {
    return request({
        url: baseUrlv3 + "/XingHe/GetStoredCardConfig",
        data,
    });
}

//保存提货卡配置
export function SaveStoredCardConfig(data) {
    return request({
        url: baseUrlv3 + "/XingHe/SaveStoredCardConfig",
        data,
    });
}

//获取提货卡列表
export function GetStoredCardList(data) {
    return request({
        url: baseUrlv3 + "/XingHe/GetStoredCardList",
        data,
    });
}

//更新提货卡权重
export function UpdateStoredCardRank(data) {
    return request({
        url: baseUrlv3 + "/XingHe/UpdateStoredCardRank",
        data,
    });
}

//修改提货卡状态
export function ChangeStoredCardStatus(data) {
    return request({
        url: baseUrlv3 + "/XingHe/ChangeStoredCardStatus",
        data,
    });
}

//复制提货卡
export function CopyStoredCardByID(data) {
    return request({
        url: baseUrlv3 + "/XingHe/CopyStoredCardByID",
        data,
    });
}

//批量上下架
export function UpdateStoredCardListStatus(data) {
    return request({
        url: baseUrlv3 + "/XingHe/UpdateStoredCardListStatus",
        data,
    });
}

//获取提货卡详情
export function GetStoredCardDetail(data) {
    return request({
        url: baseUrlv3 + "/XingHe/GetStoredCardDetail",
        data,
    });
}

//保存/更新提货卡详情
export function UpdateStoredCard(data) {
    return request({
        url: baseUrlv3 + "/XingHe/UpdateStoredCard",
        data,
    });
}


//获取提货卡订单列表
export function GetStoredCardOrderList(data) {
    return request({
        url: baseUrlv3 + "/XingHe/GetStoredCardOrderList",
        data,
    });
}

//导出提货卡订单列表
export function ExportStoredCardOrderListV2(data) {
    return request({
        url: baseUrlv3 + "/XingHe/ExportStoredCardOrderListV2",
        data,
    });
}


//管理员 退款
export function RefundByAdmin(data) {
    return request({
        url: baseUrlv3 + "/XingHe/RefundByAdmin",
        data,
    });
}


//获取提货卡订单日志
export function GetStoredCardOrderLogs(data) {
    return request({
        url: baseUrlv3 + "/XingHe/GetStoredCardOrderLogs",
        data,
    });
}
export function GetOrderDeductionLogs(data) {
    return request({
        url: baseUrlv3 + "/XingHe/GetOrderDeductionLogs",
        data,
    });
}
export function GetOrderRewardLogs(data) {
    return request({
        url: baseUrlv3 + "/XingHe/GetOrderRewardLogs",
        data,
    });
}




//获取提货卡退款单列表
export function GetStoredCardRefundOrderList(data) {
    return request({
        url: baseUrlv3 + "/XingHe/GetStoredCardRefundOrderList",
        data,
    });
}

//获取提货卡退款单日志
export function GetStoredCardRefundOrderLogs(data) {
    return request({
        url: baseUrlv3 + "/XingHe/GetStoredCardRefundOrderLogs",
        data,
    });
}

//查询发票配置
export function GetInvoicingConfig(data) {
    return request({
        url: baseUrlv3 + '/XingHe/GetInvoicingConfig',
        method: 'post',
        data,
    })
}
//保存发票配置
export function SaveInvoicingConfig(data) {
    return request({
        url: baseUrlv3 + '/XingHe/SaveInvoicingConfig',
        method: 'post',
        data,
    })
}



//获取提货卡奖励明细列表
export function GetStoredOrderRewardList(data) {
    return request({
        url: baseUrlv3 + "/XingHe/GetStoredOrderRewardList",
        data,
    });
}
