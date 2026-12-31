import { request } from '@/utils/request';

// 会员成长值（账户）列表
export function getAccounts(data) {
  return request({
    url: "/gv/account/list",
    method: "post",
    data,
  });
}

// 会员成长值（账户）列表导出 - 集团层
export function exportAccounts(data) {
  return request({
    url: "/gv/account/export",
    data
  });
}

// 会员成长值（账户）列表导出 - 项目层
export function exportProjectAccounts(data) {
  return request({
    url: "/gv/project/accountExport",
    data
  });
}

// 成长值明细列表
export function getHistorys(data) {
  return request({
    url: "/gv/history/list",
    method: "post",
    data,
  });
}

// 会员等级进度查询
export function getPreupdeList(data) {
  return request({
    url: "/gv/preupde/list",
    method: "post",
    data,
  });
}

// 会员等级进度导出-集团层
export function exportPreupdeList(data) {
  return request({
    url: "/gv/preupde/export",
    method: "post",
    data,
  });
}

// 会员等级进度导出-项目层
export function exportProjectPreupdeList(data) {
  return request({
    url: "/gv/project/preupdeExport",
    method: "post",
    data,
  });
}


// 通过会员池ID获取会员卡信息
export function getMemberCardLevel(data) {
  return request({
    url: "/membercardconfig/bypoolid",
    method: "get",
    params: data
  });
}

// 成长值明细-集团层导出
export function exportGroupHistory(data) {
  return request({
    url: "/gv/group/historyExport",
    data
  });
}

// 成长值明细-项目层导出
export function exportProjectHistory(data) {
  return request({
    url: "/gv/project/historyExport",
    data
  });
}

// 用户成长值列表（用户详情页）
export function getUserHistorys(data) {
  return request({
    url: "/gv/userHistory/list",
    method: "post",
    data,
  });
}