import { request } from "@/utils/request";


//积分上限规则管理 START
//获取指定项目下的积分上限规则配置
export function getInvitationList(data) {
    return request({
        url: "/invitation/page",
        data
    });
}

export function recordsPage(data) {
    return request({
        url: "/invitation/recordsPage",
        data
    });
}

// 新增or编辑冻结备注
export function saveOrUpdateInvitationList(data) {
  return request({
    url: "/invitation/saveOrUpdate",
    data
  });
}

// 配置卡级
export function configSetting(data) {
  return request({
    url: "/invitation/configSetting",
    data
  });
}

// 查询配置卡级
export function getSetting(data) {
  return request({
    url: "/invitation/getSetting",
    method: "get",
    params: data
  });
}

// 查询配置卡级
export function invitationAudit(data) {
  return request({
    url: "/invitation/audit",
    data
  });
}

// 新增or编辑冻结备注
export function invitationHistoryAudit(data) {
  return request({
    url: "/invitation/historyAudit",
    method: "get",
    params: data
  });
}

// 新增or编辑冻结备注
export function getMemberInvitation(data) {
  return request({
    url: "/invitation/getMember",
    method: "get",
    params: data
  });
}
// 导出
export function memberInvitationExport(data) {
  return request({
    url: "/invitation/export",
    data
  });
}
