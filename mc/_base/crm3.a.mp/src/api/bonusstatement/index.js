import { request } from "@/utils/request";

// 获取结算单元列表
export function getBonusStatementUnitList(data) {
    return request({
        url: "/bonusstatement/getStatementUnitList",
        data,
    });
}
// 保存结算单元
export function saveStatementUnit(data) {
    return request({
        url: "/bonusstatement/saveStatementUnit",
        data,
    });
}
// 删除结算单元
export function delStatementUnit(data) {
    return request({
        url: "/bonusstatement/delStatementUnit",
        data,
    });
}
// 获取项目以及商户列表
export function getProjectAndShopList(params) {
    return request({
        url: "/shop/bonuspool/list",
        params,
        method: "get",
    });
}
// 获取项目下商户列表
export function getShopListByProject(data) {
    return request({
        url: "/bonusstatement/getShopList",
        data,
    });
}

// 获取积分结算单列表
export function getBonusStatementList(data) {
    return request({
        url: "/bonusstatement/getBonusStatementList",
        data,
    });
}

// 全局配置保存
export function saveGlobalConfig(data) {
    return request({
        url: "/bonusstatement/saveGlobalConfig",
        data,
    });
}

// 获取全局配置
export function getGlobalConfig(data) {
    return request({
        url: "/bonusstatement/getGlobalConfig",
        data,
    });
}

// 积分结算单重新计算
export function reCalculteBonusStatement(data) {
    return request({
        url: "/bonusstatement/reCalculteBonusStatement",
        data,
    });
}
// 保存结算单位分摊比例配置
export function saveStatementUnitRateConfig(data) {
    return request({
        url: "/bonusstatement/saveStatementUnitRateConfig",
        data,
    });
}

// 积分结算单导出
export function exportExcelsBonusStatement(data) {
    return request({
        url: "/bonusstatement/exportExcelsBonusStatement",
        data,
    });
}

// 集团是否可以使用积分结算功能
export function isUsable(params) {
    return request({
        url: "/bonusstatement/isUsable",
        method: "get",
        params
    });
}
