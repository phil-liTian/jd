import { request } from "@/utils/request";


// 获取维保计划列表
export function getMaintPlanPageList(data) {
    return request({
        url: "/maint/plan/getList",
        method: "post",
        data
    });
}

// 获取生效中的维保计划列表（不分页）
export function getEffectMaintPlanList(data) {
    return request({
        url: "/maint/plan/getEffectList",
        method: "post",
        data
    });
}

// 获取详细信息
export function getMaintPlanDetail(data) {
    return request({
        url: "/maint/plan/getDetail",
        method: "post",
        data
    });
}

// 查询一个订单明细下的维保计划列表
export function getMaintPlanListByOrder(data) {
    return request({
        url: "/maint/plan/getByOrderId",
        method: "post",
        data
    });
}



// 新增维保计划
export function addMaintPlan(data) {
    return request({
        url: "/maint/plan/add",
        method: "post",
        data
    });
}

// 更新维保计划数据
export function updateMaintPlan(data) {
    return request({
        url: "/maint/plan/update",
        method: "post",
        data
    });
}

// 维保计划延期
export function delayMaintPlan(data) {
    return request({
        url: "/maint/plan/delay",
        method: "post",
        data
    });
}

// 维保计划回款
export function payMaintPlan(data) {
    return request({
        url: "/maint/plan/pay",
        method: "post",
        data
    });
}

// 维保计划删除
export function deleteMaintPlan(data) {
    return request({
        url: "/maint/plan/delete",
        method: "post",
        data
    });
}
// 维保计划导出
export function exportMaintPlanList(data) {
    return request({
        url: "/maint/plan/exportMaintPlanList",
        method: "post",
        data
    });
}
