import { request } from "@/utils/request";
const appsrc = "/api/msg2";

export function saveAntiSpamRule(data) {
  return request({
    url: appsrc + "/antispam/saveAntiSpamRule",
    data
  });
}

export function getAntiSpamRule() {
  return request({
    url: appsrc + "/antispam/getAntiSpamRule",
  });
}

//保存事件模板
export function saveSendConfig(data) {
  return request({
    url: appsrc + "/sendConfig/saveSendConfig",
    data
  });
}

//获取所有渠道
export function getChannels(data) {
  return request({
    url: appsrc + "/channel/getChannels",
    data
  });
}

//获取业务事件
export function getModuleEventByMall(data) {
  return request({
    url: appsrc + "/sendConfig/getModuleEventByMall",
    data
  });
}
//获取业务事件模板配置
export function getModuleEventRecord(data) {
  return request({
    url: appsrc + "/sendConfig/getModuleEventRecord",
    data
  });
}

//删除业务事件
export function deleteEventAllTemp(data) {
  return request({
    url: appsrc + "/sendConfig/deleteEventAllTemp",
    data
  });
}

//获取所有节点
export function getAll(data) {
  return request({
    url: appsrc + "/node/getAll",
    data
  });
}

//获取节点事件列表
export function getNodeEventList(data) {
  return request({
    url: appsrc + "/node/getNodeEventList",
    data
  });
}

//获取所有节点
export function getModules(data) {
  return request({
    url: appsrc + "/module/getModules",
    data
  });
}

//保存节点事件
export function saveNodeEvent(data) {
  return request({
    url: appsrc + "/node/saveNodeEvent",
    data
  });
}

//获取事件
export function getEventsByModuleId(data) {
  return request({
    url: appsrc + "/sendConfig/getEventsByModuleId",
    data
  });
}

//获取节点配置
export function getNodeConfig(data) {
  return request({
    url: appsrc + "/node/getNodeConfig",
    data
  });
}

//获取消息发送记录
export function getSendRecordPage(data) {
  return request({
    url: appsrc + "/record/getSendRecordPage",
    data
  });
}

//获取发送详情
export function getSendDetailPage(data) {
  return request({
    url: appsrc + "/record/getSendDetailPage",
    data
  });
}

//获取项目列表
export function getAllMallList(data) {
  return request({
    url: appsrc + "/template/getAllMallList",
    data
  });
}

//获取业务列表
export function getAllModules(data) {
  return request({
    url: appsrc + "/module/getAllModules",
    data
  });
}

//添加业务
export function addBizModule(data) {
  return request({
    url: appsrc + "/module/addBizModule",
    data
  });
}
//编辑业务
export function updateBizModule(data) {
  return request({
    url: appsrc + "/module/updateBizModule",
    data
  });
}

//获取事件参数管理列表
export function getEvents(data) {
  return request({
    url: appsrc + "/event/getEvents",
    data
  });
}

//新增和修改事件参数管理列表
export function saveBizEventConfig(data) {
  return request({
    url: appsrc + "/bizEventConfig/saveBizEventConfig",
    data
  });
}

//事件参数管理列表的删除
export function saveEvent(data) {
  return request({
    url: appsrc + "/event/saveEvent",
    data
  });
}

//查询事件详情
export function getBizEventAllConfig(data) {
  return request({
    url: appsrc + "/bizEventConfig/getBizEventAllConfig",
    data
  });
}

//查询节点列表
export function mpGetNode(data) {
  return request({
    url: appsrc + "/node/mpGetNode",
    data
  });
}

//查询业务下的事件列表
export function getEventsByModuleIdMp(data) {
  return request({
    url: appsrc + "/sendConfig/getEventsByModuleIdMp",
    data
  });
}

//新增订阅节点
export function saveNodeInfo(data) {
  return request({
    url: appsrc + "/node/saveNodeInfo",
    data
  });
}

//查询节点详细信息
export function getNodeInfo(data) {
  return request({
    url: appsrc + "/node/getNodeInfo",
    data
  });
}

//删除节点
export function deleteNodeInfo(data) {
  return request({
    url: appsrc + "/node/deleteNodeInfo",
    data
  });
}

//导出发送详情
export function exportSendDetail(data) {
  return request({
    url: appsrc + "/record/exportSendDetail",
    data
  });
}

export function getResNewUrl(data) {
  return request({
    url: appsrc + "/common/getFunctionUrl",
    data
  });
}