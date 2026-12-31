import { request } from "@/utils/request";

// 查询集团下业务池列表
export function getGrouppoolsList(data) {
  return request({
    url: "/businesspools/base/group",
    method: "get",
    params: data
  });
}

// 查询集团下的会员池以及会员池的会员等级配置
export function getCardListByGroup(data) {
  return request({
    url: "/membercardconfig/bygroupid",
    method: "get",
    params: data
  });
}

// 分页查询等级变更记录（用户或会员）
export function getLevelChangeList(data) {
  return request({
    url: "/graderecord/page",
    method: "post",
    data,
  });
}

// 分页查询积分变更记录
export function getBonusChangeList(data) {
  return request({
    url: "/bonushistoryuser/page",
    method: "post",
    data,
  });
}

// 分页查询积分对账单记录
export function getOrderloglist(data) {
  return request({
    url: "/crmreportformsexport/page",
    method: "post",
    data,
  });
}

// 分页查询即将清零积分预结算
export function getPointloglist(data) {
  return request({
    url: "/crmreportformsexport/clearprecomputationbonus/page",
    method: "post",
    data,
  });
}

// 生成积分对账单
export function postGrouplog(data) {
  return request({
    url: "/crmreportformsexport/bonusstatement/insert",
    method: "post",
    data,
  });
}

// 生成积分清零预计算报表
export function postPointlog(data) {
  return request({
    url: "/crmreportformsexport/clearprecomputationbonus/insert",
    method: "post",
    data,
  });
}

// 导出积分变更记录列表
export function downloadLogs(data) {
  return request({
    url: "/download/bonushistories",
    method: "post",
    data,
  });
}
// 导出升降级记录列表-集团
export function exportGroupGradeRecords(data) {
  return request({
    url: "/graderecord/group/export",
    data,
  });
}
// 导出升降级记录列表-项目
export function exportProjectGradeRecords(data) {
  return request({
    url: "/graderecord/project/export",
    data,
  });
}
// 导出积分变更记录列表-集团
export function exportGroupBonusHistoryUsers(data) {
  return request({
    url: "/bonushistoryuser/group/export",
    data,
  });
}
// 导出积分变更记录列表-项目
export function exportProjectBonusHistoryUsers(data) {
  return request({
    url: "/bonushistoryuser/project/export",
    data,
  });
}
// 导出退货退积分记录列表-集团
export function exportGroupReturnBonusHistorys(data) {
  return request({
    url: "/returnbonushistory/group/export",
    data,
  });
}
// 获取项目列表
export function getProjectList(params) {
    return request({
        url: "/project/baselist/bygroup",
        params,
        method: "get",
    }).then(res => {
        return res;
    }).catch(err => {
        console.error('API: getProjectList 错误:', err);
        throw err;
    });
}
// 分页查询项目规则汇总
export function getProjectRuleSummaryList(data) {
  return request({
    url: "/projectRuleSummary/list",
    method: "post",
    data,
  });
}
// 新增项目规则汇总
export function addProjectRuleSummary(data) {
    return request({
        url: "/projectRuleSummary/add",
        method: "post",
        data,
    });
}
// 编辑项目规则汇总
export function editProjectRuleSummary(data) {
    return request({
        url: "/projectRuleSummary/edit",
        method: "post",
        data,
    });
}
// 删除项目规则汇总
export function deleteProjectRuleSummary(data) {
    return request({
        url: "/projectRuleSummary/delete",
        method: "post",
        data,
    });
}
