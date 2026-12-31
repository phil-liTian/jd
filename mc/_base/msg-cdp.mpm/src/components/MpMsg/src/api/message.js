import { request, request_system, request_sys, request_msg } from "../utils/request";
let appsrc = "/api/msg2";

const ori = location.origin

let baseURL = ori
let systemBaseURL = ori
let sysBaseURL = ori + "/api"

//可以走本地代理
if (process.env.NODE_ENV == "development") {
  baseURL = "";
  systemBaseURL = "/api";
  sysBaseURL = "/api";
}

if(process.env.VUE_APP_MP_api){
  appsrc = process.env.VUE_APP_MP_api +  "/api/msg2"
  baseURL = process.env.VUE_APP_MP_api
  systemBaseURL = process.env.VUE_APP_MP_api
  sysBaseURL = process.env.VUE_APP_MP_api + "/api"
}

//创建彩信模板
export function createMmsTemplate(data) {
  return request({
    baseURL,
    url: appsrc + "/mms/createMmsTemplate",
    data
  });
}

export function getMmsTemplates(data) {
  return request({
    baseURL,
    url: appsrc + "/mms/getMmsTemplates",
    data
  });
}
export function getMmsTemplate(data) {
  return request({
    baseURL,
    url: appsrc + "/mms/getMmsTemplate",
    data
  });
}
//post
//获取小程序
export function getMiniAppList(data) {
  return request({
    url: appsrc + "/channel/getMiniAppList",
    data
  });
}

export function getSmsAccountList(data) {
  return request({
    baseURL,
    url: appsrc + "/channel/getSmsAccountList",
    data
  });
}

//获取服务类目
export function getCategorySet(data) {
  return request({
    baseURL,
    url: appsrc + "/template/getCategorySet",
    data
  });
}

//获取小程序订阅里的我的模板
export function getMiniPriTemp(data) {
  return request({
    baseURL,
    url: appsrc + "/template/getMiniPriTemp",
    data
  });
}

//获取订阅消息里的模板
export function getPubTemplateTitleList(data) {
  return request({
    baseURL,
    url: appsrc + "/template/getPubTemplateTitleList",
    data
  });
}

//获取模板消息里的模板
export function getAllPrivateTemplate(data) {
  return request({
    baseURL,
    url: appsrc + "/template/getAllPrivateTemplate",
    data
  });
}

//获取基础参数
export function getBaseEventArgs(data) {
  return request({
    baseURL,
    url: appsrc + "/arg/getBaseEventArgs",
    data
  });
}

//获取业务参数
export function getArgByEventId(data) {
  return request({
    baseURL,
    url: appsrc + "/arg/getArgByEventId",
    data
  });
}

//获取订阅号单个模板内容
export function getPubTemplateKeyWordsById(data) {
  return request({
    baseURL,
    url: appsrc + "/template/getPubTemplateKeyWordsById",
    data
  });
}

//获取公众号（模板消息）单个模板内容
export function getSinglePrivateTemplate(data) {
  return request({
    baseURL,
    url: appsrc + "/template/getSinglePrivateTemplate",
    data
  });
}

//获取所有渠道
export function getChannels(data) {
  return request({
    baseURL,
    url: appsrc + "/channel/getChannels",
    data
  });
}

//获取业务事件
export function getModuleEventByMall(data) {
  return request({
    baseURL,
    url: appsrc + "/sendConfig/getModuleEventByMall",
    data
  });
}

//保存事件模板
export function saveSendConfig(data) {
  return request({
    baseURL,
    url: appsrc + "/sendConfig/saveSendConfig",
    data
  });
}

//获取事件模板
export function getEventAllConfig(data) {
  return request({
    baseURL,
    url: appsrc + "/sendConfig/getEventAllConfig",
    data
  });
}

//获取系统跳转功能默认选项值
export function getBizEventConfig(data) {
  return request({
    baseURL,
    url: appsrc + "/bizEventConfig/getBizEventConfig",
    data
  });
}

//刷新私有模板缓存
export function refreshPriTempList(data) {
  return request({
    baseURL,
    url: appsrc + "/redisOperation/refreshPriTempList",
    data
  });
}

//获取系统跳转组件返回的url（短信模板）
export function getSysfunctionUrlByObj(data) {
  return request_system({
    baseURL: systemBaseURL,
    url: "/api/mp/Sysfunction/GetSysfunctionUrlByObj",
    data
  });
}

export function GetShortUrl(data) {
  data.mallId = data.MallId
  return request_msg({
    baseURL,
    url: appsrc + "/common/getShortUrl",
    data,
  });
}

//获取模板相关数量
export function getMiniPriTempCount(data) {
  return request({
    baseURL,
    url: appsrc + "/template/getMiniPriTempCount",
    data
  });
}

//获取系统跳转组件初始化值得data={resIDList:[186491]}
export function GetSysfunctionResList(data) {
  return request_sys({
    baseURL: sysBaseURL,
    url: "/sysfunction/GetSysfunctionResList",
    data
  });
}

//获取系统跳转功能组件得sysfuntionid
export function UpdateSysfunctionRes(data) {
  return request_sys({
    baseURL: sysBaseURL,
    url: "/sysfunction/UpdateSysfunctionRes",
    data
  });
}

export function getBaseMsg(data) {
  return request({
    baseURL,
    url: appsrc + "/channelConfig/getBaseMsg",
    data
  });
}

export function mediaUploadForever(data) {
  return request({
    baseURL,
    url: appsrc + "/wxBatch/mediaUploadForever",
    data
  });
}

export function wxBatchTemplateUpload(data) {
  return request({
    baseURL,
    url: appsrc + "/wxBatch/wxBatchTemplateUpload",
    data
  });
}

export function mediaUploadTemp(data) {
  return request({
    baseURL,
    url: appsrc + "/wxBatch/mediaUploadTemp",
    data
  });
}

export function imageTextUpload(data) {
  return request({
    baseURL,
    url: appsrc + "/wxBatch/imageTextUpload",
    data
  });
}
