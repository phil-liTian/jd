import { request } from "@/utils/request";

// 创建积分对账单报表
export function addBonusStatementReport(data) {
    return request({
        url: "/crmreportformsexport/bonusstatement/insert",
        data,
        method: "post",
    });
}

// 创建积分清零预计算报表
export function addBonusClearReport(data) {
    return request({
        url: "/crmreportformsexport/bonuspreclearing/insert",
        data,
        method: "post",
    });
}

// 创建用户预清零记录报表
export function addUserPreClearBonusReport(data){
    return request({
        url: "/crmreportformsexport/userpreclearbonus/insert",
        data,
        method: "post",
    });
}

// 查询积分对账单列表
export function getBonusStatementList(data) {
    return request({
        url: "/crmreportformsexport/page",
        data,
        method: "post",
    });
}

// 询即将清零积分预结算列表
export function getBonusClearList(data) {
    return request({
        url: "/crmreportformsexport/bonuspreclearing/page",
        data,
        method: "post",
    });
}

// 分页查询用户积分清零预计算报表
export function getUserPreClearBonusList(data) {
    return request({
        url: "/crmreportformsexport/userpreclearbonus/page",
        data,
        method: "post",
    });
}

// 创建积分对账单导出任务
export function addBonusStatementExportTask(data) {
    return request({
        url: "/exporttask/bonusstatement/insert",
        data,
        method: "post",
    });
}

// 创建积分清零预计算导出任务
export function addBonusPreClearingExportTask(data) {
    return request({
        url: "/exporttask/bonuspreclearing/insert",
        data,
        method: "post",
    });
}

// 新增用户积分清零预计算报表导出任务
export function addUserPreClearBonusExportTask(data) {
    return request({
        url: "/exporttask/userpreclearbonus/insert",
        data,
        method: "post",
    });
}