import { request } from "@/utils/request";
const baseUrl = process.env.VUE_APP_CustomV3;

//查询基础配置
export function GetGreenEnergyConfig(data) {
  return request({
    url: baseUrl + "/HJEnergy/GetGreenEnergyConfig",
    data
  });
}

//更新推广配置
export function UpdateExtendConfig(data) {
  return request({
    url: baseUrl + "/HJEnergy/UpdateExtendConfig",
    data
  });
}

//更新分享配置
export function UpdateShareConfig(data) {
  return request({
    url: baseUrl + "/HJEnergy/UpdateShareConfig",
    data
  });
}

//更新活动攻略
export function UpdateActivityGuide(data) {
  return request({
    url: baseUrl + "/HJEnergy/UpdateActivityGuide",
    data
  });
}

//更新基础规则
export function UpdateBaseConfig(data) {
  return request({
    url: baseUrl + "/HJEnergy/UpdateBaseConfig",
    data
  });
}

//更新皮肤配置
export function UpdateSkinConfig(data) {
  return request({
    url: baseUrl + "/HJEnergy/UpdateSkinConfig",
    data
  });
}
//更新树苗配置
export function UpdateSaplingConfig(data) {
  return request({
    url: baseUrl + "/HJEnergy/UpdateSaplingConfig",
    data
  });
}

//查询绿能任务列表
export function GetTaskList(data) {
  return request({
    url: baseUrl + "/HJEnergy/GetTaskList",
    data
  });
}

//查询绿能任务
export function GetTaskDetail(data) {
  return request({
    url: baseUrl + "/HJEnergy/GetTaskDetail",
    data
  });
}

//保存/更新任务详情
export function UpdateTaskDetail(data) {
  return request({
    url: baseUrl + "/HJEnergy/UpdateTaskDetail",
    data
  });
}

//修改任务状态
export function ChangeTaskStatus(data) {
  return request({
    url: baseUrl + "/HJEnergy/ChangeTaskStatus",
    data
  });
}

//更新联盟商户
export function UpdateEnergyShop(data) {
  return request({
    url: baseUrl + "/HJEnergy/UpdateEnergyShop",
    data
  });
}

//更新GPS半径管理
export function UpdateGPSConfig(data) {
  return request({
    url: baseUrl + "/HJEnergy/UpdateGPSConfig",
    data
  });
}

//查询任务进度列表
export function GetTaskProgressList(data) {
  return request({
    url: baseUrl + "/HJEnergy/GetTaskProgressList",
    data
  });
}

//查询任务进度明细
export function GetTaskProgressDetail(data) {
  return request({
    url: baseUrl + "/HJEnergy/GetTaskProgressDetail",
    data
  });
}

//审核任务
export function AuditTaskProgress(data) {
  return request({
    url: baseUrl + "/HJEnergy/AuditTaskProgress",
    data
  });
}

//查询审核任务列表
export function GetTaskAuditList(data) {
  return request({
    url: baseUrl + "/HJEnergy/GetTaskAuditList",
    data
  });
}

//查询兑换订单列表
export function GetExchangeOrderList(data) {
  return request({
    url: baseUrl + "/HJEnergy/GetExchangeOrderList",
    data
  });
}

//查询绿能明细列表
export function GetEnergyList(data) {
  return request({
    url: baseUrl + "/HJEnergy/GetEnergyList",
    data
  });
}

//查询碳明细列表
export function GetCarbonList(data) {
  return request({
    url: baseUrl + "/HJEnergy/GetCarbonList",
    data
  });
}

//发碳重试
export function CarbonRetry(data) {
  return request({
    url: baseUrl + "/HJEnergy/CarbonRetry",
    data
  });
}

//查询绿能账户列表
export function GetUserEnergyList(data) {
  return request({
    url: baseUrl + "/HJEnergy/GetUserEnergyList",
    data
  });
}

//更新扫码任务打卡点时间戳
export function UpdateTaskCheckInPoint(data) {
  return request({
    url: baseUrl + "/HJEnergy/UpdateTaskCheckInPoint",
    data
  });
}

//手动调整绿能
export function ModifyEnergyByID(data) {
  return request({
    url: baseUrl + "/HJEnergy/ModifyEnergyByID",
    data
  });
}

export function ExportUserEnergyListV2(data) {
  return request({
    url: baseUrl + "/HJEnergy/ExportUserEnergyListV2",
    data
  });
}
