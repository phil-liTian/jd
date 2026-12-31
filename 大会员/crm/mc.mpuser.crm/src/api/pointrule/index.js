import { request } from "@/utils/request";

// 积分上限规则管理 START
// 获取指定项目下的积分上限规则配置
export function getBonusLimits(data) {
    return request({
        url: "/bonuslimit/getlist/byproject",
        data
    });
}

// 编辑积分上限规则
export function updateBonusLimit(data) {
    return request({
        url: "/bonuslimit/update",
        data
    });
}
// 积分上限规则管理 END

// 退货退积分规则管理 START
// 获取指定项目下的积分上限规则配置
export function getReturnBonusRule(data) {
    return request({
        url: "/returnbonusrule/get/byproject",
        data
    });
}

// 编辑积分上限规则
export function updateReturnBonusRule(data) {
    return request({
        url: "/returnbonusrule/update",
        data
    });
}
// 退货退积分规则管理 END

// 消费积分规则管理 START
// 获取消费积分规则列表，支持分页
export function getBonusConsumeRulePage(data) {
    return request({
        url: "/bonusconsumerule/getpage",
        data
    });
}

// 删除指定消费积分规则
export function deleteBonusConsumeRule(data) {
    return request({
        url: "/bonusconsumerule/delete",
        data
    });
}

// 启用 指定消费积分规则
export function enableBonusConsumeRule(data) {
    return request({
        url: "/bonusconsumerule/enable",
        data
    });
}

// 禁用 指定消费积分规则
export function disableBonusConsumeRule(data) {
    return request({
        url: "/bonusconsumerule/disable",
        data
    });
}

// 获取一条指定的消费积分规则明细
export function getBonusConsumeRule(data) {
    return request({
        url: "/bonusconsumerule/getdetail",
        data
    });
}

// 获取生成积分规则得会员卡列表
export function getBonusRuleCardList(data) {
    return request({
        url: "/bonusconsumerule/getbonusrulecardlist",
        data
    });
}

// 获取生成积分规则的业态列表
export function getBonusRuleCategoryList(data) {
    return request({
        url: "/bonusconsumerule/getbonusrulecategorylist",
        data
    });
}

// 获取生成积分规则的商户列表
export function getBonusRuleShopList(data) {
    return request({
        url: "/bonusconsumerule/getbonusruleshoplist",
        data
    });
}

// 新增/修改 消费积分规则
export function createOrUpdateBonusRule(data) {
    return request({
        url: "/bonusconsumerule/createorupdate",
        data
    });
}
// 消费积分规则管理 END

// 消费积分活动规则管理 START
// 获取消费积分活动规则列表，支持分页
export function getBonusActivityRulePage(data) {
    return request({
        url: "/bonusactivityrule/getpage",
        data
    });
}

// 启用消费积分活动规则
export function enableBonusActivityRule(data) {
    return request({
        url: "/bonusactivityrule/enable",
        data
    });
}

// 禁用消费积分活动规则
export function disableBonusActivityRule(data) {
    return request({
        url: "/bonusactivityrule/disable",
        data
    });
}

// 删除消费积分活动规则
export function deleteBonusActivityRule(data) {
    return request({
        url: "/bonusactivityrule/delete",
        data
    });
}

// 消费积分活动规则加载业态和商户
export function getBonusActivityCategoriesShops(data) {
    return request({
        url: "/bonusactivityrule/getcategoriesshops",
        data
    });
}

// 查看消费积分活动规则
export function getBonusActivityRule(data) {
    return request({
        url: "/bonusactivityrule/getdetail/byid",
        data
    });
}

// 编辑消费积分活动规则
export function updateBonusActivityRule(data) {
    return request({
        url: "/bonusactivityrule/createorupdate",
        data
    });
}
// 消费积分活动规则管理 END

// 获取消费积分活动规则 全局配置
export function getBonusRuleSetting(data) {
    return request({
        url: "/bonusrulesetting/getdetail",
        data
    });
}

// 保存消费积分活动规则 全局配置
export function updateBonusRuleSetting(data) {
    return request({
        url: "/bonusrulesetting/createorupdate",
        data
    });
}

// 升级消费积分活动规则
export function upgradeBonusRuleSetting(data) {
    return request({
        url: "/bonusrulesetting/upgrade",
        data
    });
}
