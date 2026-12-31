import { request_pms as request } from "@/utils/request";

// BI项目组下拉列表
export function getSelectedList(data) {
  return request({
    url: "/project/apply/getSelectedList",
    method: "post",
    data
  });
}

// 查询BI项目开通列表
export function getList(data) {
  return request({
    url: "/project/apply/getList",
    method: "post",
    data
  });
}

// 查询工单详情
export function queryProjectDetail(data) {
  return request({
    url: "project/apply/projectDetailQuery",
    method: "post",
    data
  });
}

// 提交工单
export function applyProject(data) {
  return request({
    url: "project/apply/commit",
    method: "post",
    data
  });
}

// 审核
export function approvalProject(data) {
  return request({
    url: "project/apply/approve",
    method: "post",
    data
  });
}

// 查询工单详情V2
export function queryProjectDetailV2(data) {
  return request({
    url: "project/apply/projectDetailQueryV2",
    method: "post",
    data
  });
}

// 更新BI项目组信息
export function updateProjectInfo(data) {
  return request({
    url: "project/update",
    method: "post",
    data
  });
}

// 更新BI项目组信息
export function bindMall(data) {
  return request({
    url: "project/bindMall",
    method: "post",
    data
  });
}

// 重新开通
export function reTry(id) {
  return request({
    url: "project/apply/reTry?id=" + id,
    method: "post"
  });
}

// 校验项目是否同一集团
export function checkSameGroup(data) {
  return request({
    url: "project/apply/checkSameGroup",
    method: "post",
    data
  });
}

export function getCmsUserList(data) {
  return request({
    url: "service/getCmsUserList",
    method: "post",
    data
  });
}

export function getArea(data) {
  return request({
    url: "service/getBasicData",
    method: "post",
    data
  });
}

// BI项目组下拉列表--招商
export function getSimpleSelectedList(data) {
  return request({
    url: "/simple/project/getSelectedList",
    method: "post",
    data
  });
}
