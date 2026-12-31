import { request, request_risk } from '@/utils/request';
import { uploadFile } from '@/utils/index';

//查询集团项目基础信息
export function getBaseSettings(params) {
  return request({
    url: "/setting/organizeproject",
    method: "get",
    params,
  });
}

//查询异常积分待审核数量
export function getRiskBonusCount(params) {
  return request_risk({
    url: "/riskbonusaudit/count",
    method: "get",
    params,
  });
}

//查询异常用户待审核数量
export function getRiskUserCount(params) {
  return request_risk({
    url: "/riskuseraudithistory/count",
    method: "get",
    params,
  });
}

//获取特殊名单用户列表
export function getRiskUserRecord(data) {
  return request_risk({
    url: "/riskuserrecord/page",
    method: "post",
    data,
  });
}

//调整黑白名单
export function updateUserRecord(data) {
  return request_risk({
    url: "/riskuserrecord/update",
    method: "post",
    data,
  });
}

//添加黑白名单
export function addUserRecord(data) {
  return request_risk({
    url: "/riskuserrecord/insert",
    method: "post",
    data,
  });
}

//获取特殊名单标记历史
export function getRiskUserHistory(data) {
  return request_risk({
    url: "/riskuserhistory/page",
    method: "post",
    data,
  });
}

//分页查询特殊名单用户列表-导出
export function exportRiskRecord(data) {
  return request_risk({
    url: "/riskuserrecord/export",
    method: "post",
    data,
  });
}

//导入特殊名单
export function uploadriskrecord(data) {
  return uploadFile('/riskuserrecord/upload',data);
}

//移除特殊名单
export function removeriskrecord(data) {
  return uploadFile('/riskuserrecord/uploadRemove',data);
}

//获取异常用户审核列表
export function getRiskUserAudit(data) {
  return request_risk({
    url: "/riskuseraudithistory/page",
    method: "post",
    data,
  });
}

//异常用户审核
export function delRiskUserAudit(data) {
  return request_risk({
    url: "/riskuseraudithistory/audit",
    method: "post",
    data,
  });
}

//根据手机号查询用户简要信息
export function getUserSimple(params) {
  return request_risk({
    url: "/user/simple",
    method: "get",
    params,
  });
}
