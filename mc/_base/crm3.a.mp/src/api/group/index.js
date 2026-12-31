import { request } from "@/utils/request";

// 获取集团列表
export function getGroups(data) {
  return request({
    url: "/organizes/page",
    data,
    method: "post",
  });
}

// 创建集团
export function addGroup(data) {
  return request({
    url: "/organize/insert",
    data,
  });
}

// 获取集团详情信息
export function getGroupDetail(params) {
  return request({
    url: "/organize",
    params,
    method: "get",
  });
}

// 编辑更新集团
export function updateGroup(data) {
  return request({
    url: "/organize/update",
    data,
  });
}

// 获取集团下的业务池
export function getGroupBusinessPool(params) {
  return request({
    url: "/businesspools/group",
    params,
    method: "get",
  });
}

// 获取业务池详细信息
export function getPoolDetail(params) {
  return request({
    url: "/businesspool",
    params,
    method: "get",
  });
}

// 获取业务池可选择的包含项目
export function getPoolProjects(params) {
  return request({
    url: "/project/baselist/bygroup/exclude",
    params,
    method: "get",
  });
}

// 编辑更新业务池信息
export function updatePool(data) {
  return request({
    url: "/businesspool/update",
    data,
  });
}

// 查询所有项目
export function getAllProjects(params) {
  return request({
    url: "/project/baselist/all",
    params,
    method: "get",
  });
}

// 业务池管理列表
export function getPools(data) {
  return request({
    url: "/businesspools/page",
    data,
  });
}

// 添加业务池
export function addPool(data) {
  return request({
    url: "/businesspool/insert",
    data,
  });
}

// 获取开放平台配置列表
export function getOpenConfig(data) {
  return request({
    url: "/openconfig/page",
    data,
  });
}

// 新增开放平台配置
export function addOpenConfig(data) {
  return request({
    url: "/openconfig/insert",
    data,
  });
}

// 编辑更新开放平台配置
export function updateOpenConfig(data) {
  return request({
    url: "/openconfig/update",
    data,
  });
}

// 查看开放平台配置
export function viewOpenConfig(params) {
  return request({
    url: "/openconfig",
    params,
    method: "get",
  });
}

// 冻结开放平台配置
export function frozenOpenConfig(params) {
  return request({
    url: "/openconfig/disable",
    params,
    method: "get",
  });
}

// 启用开放平台配置
export function unfreezeOpenConfig(params) {
  return request({
    url: "/openconfig/enable",
    params,
    method: "get",
  });
}

// 获取短信通道设置列表
export function getSmsChannel(data) {
  return request({
    url: "/smssenderconfig/page",
    data,
  });
}

// 禁用短信配置
export function frozenSmsChannel(params) {
  return request({
    url: "/smssenderconfig/disable",
    params,
    method: "get",
  });
}

// 启用短信配置
export function unfreezeSmsChannel(params) {
  return request({
    url: "/smssenderconfig/enable",
    params,
    method: "get",
  });
}

// 新增短信通道
export function addSmsChannel(data) {
  return request({
    url: "/smssenderconfig/insert",
    data,
  });
}

// 编辑更新短信通道
export function updateSmsChannel(data) {
  return request({
    url: "/smssenderconfig/update",
    data,
  });
}

// 查看开短信通道
export function viewSmsChannel(params) {
  return request({
    url: "/smssenderconfig",
    params,
    method: "get",
  });
}

// 查询所有集团列表
export function getAllGroups(){
  return request({
    url: "/organize/all",
    method: "get",
  });
}
