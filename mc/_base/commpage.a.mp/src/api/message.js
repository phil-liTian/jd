import { request, request_system, request_sys, request_msg } from "@/utils/request";
import qs from "qs";
import config from "@/utils/config";
const appsrc = "/api/msg2";
//post
//获取小程序
export function getMiniAppList (data) {
  return request({
    url: appsrc + "/channel/getMiniAppList",
    data
  });
}

//获取服务类目
export function getCategorySet (data) {
  return request({
    url: appsrc + "/template/getCategorySet",
    data
  });
}

//获取小程序订阅里的我的模板
export function getMiniPriTemp (data) {
  return request({
    url: appsrc + "/template/getMiniPriTemp",
    data
  });
}

//获取订阅消息里的模板
export function getPubTemplateTitleList (data) {
  return request({
    url: appsrc + "/template/getPubTemplateTitleList",
    data
  });
}

//获取模板消息里的模板
export function getAllPrivateTemplate (data) {
  return request({
    url: appsrc + "/template/getAllPrivateTemplate",
    data
  });
}

//获取基础参数
export function getBaseEventArgs () {
  return request({
    url: appsrc + "/arg/getBaseEventArgs"
  });
}

//获取业务参数
export function getArgByEventId (data) {
  return request({
    url: appsrc + "/arg/getArgByEventId",
    data
  });
}

//获取订阅号单个模板内容
export function getPubTemplateKeyWordsById (data) {
  return request({
    url: appsrc + "/template/getPubTemplateKeyWordsById",
    data
  });
}

//获取公众号（模板消息）单个模板内容
export function getSinglePrivateTemplate (data) {
  return request({
    url: appsrc + "/template/getSinglePrivateTemplate",
    data
  });
}

//获取所有渠道
export function getChannels (data) {
  return request({
    url: appsrc + "/channel/getChannels",
    data
  });
}

//获取业务事件
export function getModuleEventByMall (data) {
  return request({
    url: appsrc + "/sendConfig/getModuleEventByMall",
    data
  });
}

//保存事件模板
export function saveSendConfig (data) {
  return request({
    url: appsrc + "/sendConfig/saveSendConfig",
    data
  });
}

//获取事件模板
export function getEventAllConfig (data) {
  return request({
    url: appsrc + "/sendConfig/getEventAllConfig",
    data
  });
}

//获取系统跳转功能默认选项值
export function getBizEventConfig (data) {
  return request({
    url: appsrc + "/bizEventConfig/getBizEventConfig",
    data
  });
}

//刷新私有模板缓存
export function refreshPriTempList (data) {
  return request({
    url: appsrc + "/redisOperation/refreshPriTempList",
    data
  });
}

//获取系统跳转组件返回的url（短信模板）
export function getSysfunctionUrlByObj (data) {
  return request_system({
    url: "/api/mp/Sysfunction/GetSysfunctionUrlByObj",
    data
  });
}

//获取短信短链接
export function GetShortUrl (data) {
  return request_msg({
    url: "/api/CommonToolApi/GetShortUrl",
    data: qs.stringify(data),
    baseURL: config.msgApi
  });
}

//获取模板相关数量
export function getMiniPriTempCount (data) {
  return request({
    url: appsrc + "/template/getMiniPriTempCount",
    data
  });
}

//获取系统跳转组件初始化值得data={resIDList:[186491]}
export function GetSysfunctionResList (data) {
  return request_sys({
    url: "/sysfunction/GetSysfunctionResList",
    data
  });
}

//获取系统跳转功能组件得sysfuntionid
export function UpdateSysfunctionRes (data) {
  return request_sys({
    url: "/sysfunction/UpdateSysfunctionRes",
    data
  });
}

//获取当前可以使用的事件
export function getUsefulEvent (data) {
  return request({
    url: appsrc + "/InitiativePush/getUsefulEvent",
    data
  });
}