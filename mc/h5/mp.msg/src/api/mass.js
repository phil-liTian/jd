import { request } from "@/utils/request";
const appsrc = "/api/msg2";

//获取任务列表
export function getTaskList(data) {
  return request({
    url: appsrc + "/InitiativePush/getTaskList",
    data
  });
}

//删除任务
export function deleteTask(data) {
  return request({
    url: appsrc + "/InitiativePush/deleteTask",
    data
  });
}

//获取当前可以使用的事件
export function getUsefulEvent(data) {
  return request({
    url: appsrc + "/InitiativePush/getUsefulEvent",
    data
  });
}

//保存主动推送任务
export function saveTask(data) {
  return request({
    url: appsrc + "/InitiativePush/saveTask",
    data
  });
}

//获取主动配置详情
export function getTaskDetail(data) {
  return request({
    url: appsrc + "/InitiativePush/getTaskDetail",
    data
  });
}

//获取卡等级
export function getCardLevelList(data) {
  return request({
    url: appsrc + "/common/getMallCardLevelList",
    data
  });
}

//解析execl数据
export function analysisExcelSave(data) {
  return request({
    url: appsrc + "/target/analysisExcelSave",
    data
  });
}

//获取订阅消息模板订阅人数
export function getEventAuthStatistics(data) {
  return request({
    url: appsrc + "/common/getEventAuthStatistics",
    data
  });
}
