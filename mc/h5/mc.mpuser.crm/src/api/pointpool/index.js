import { request } from "@/utils/request";

// 积分池管理 START
// 获取积分池可选择的包含项目
export function getPoolProjects(params) {
    return request({
        url: "/project/baselist/bygroup",
        params,
        method: "get"
    });
}

// 获取积分池列表
export function getBonusPoolPage(data) {
    return request({
        url: "/bonuspool/page",
        data
    });
}

// 获取积分池详情信息
export function getBonusPoolDetail(data) {
    return request({
        url: "/bonuspool/getdetail",
        data
    });
}
// 积分池管理 END

// 积分清零规则 START
// 查询指定积分池下的所有积分清零配置规则
export function getBonusClearRules(data) {
    return request({
        url: "/bonusclearrule/list",
        data
    });
}

// 删除指定积分清零规则
export function deleteBonusClearRule(data) {
    return request({
        url: "/bonusclearrule/delete",
        data,
    });
}

// 编辑积分清零规则
export function updateBonusClearRule(data) {
    return request({
        url: "/bonusclearrule/update",
        data
    });
}
// 积分清零规则 END

// 消费积分规则 START
// 获取指定积分池对应的消费积分规则配置信息
export function getBonusConfigDetail(data) {
    return request({
        url: "/bonusconfig/getdetail",
        data
    });
}

// 编辑消费积分规则
export function updateBonusConfig(data) {
    return request({
        url: "/bonusconfig/update",
        data
    });
}

// 编辑高级配置
export function updateAdancedSetting(data) {
    return request({
        url: "/adancedsetting/update",
        data
    });
}
// 消费积分规则 END

// 积分清零提醒规则 START
// 获取积分清零提醒规则信息
export function getBonusClearRemindDetail(data) {
    return request({
        url: "/bonusclearremind/getdetail",
        data
    });
}

// 编辑积分清零规则提醒配置
export function updateBonusClearRemind(data) {
    return request({
        url: "/bonusclearremind/update",
        data
    });
}
// 积分清零提醒规则 END
