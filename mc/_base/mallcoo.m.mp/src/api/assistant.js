/*
 * @Descripttion:
 * @Author: yangbinbin
 * @Date: 2024-03-06 14:38:04
 * @LastEditors: yangbinbin
 * @LastEditTime: 2024-03-27 16:20:04
 */
import { request_base } from "@/utils/request"
function request(postData) {
  // if (postData.data) {
  //   postData.data.mallId = 0
  // }
  // if (postData.params) {
  //   postData.params.mallId = 0
  // }
  return request_base(postData)
}
export function getKfInfo(data = {}) {
  return request({
    url: "/api/assistant//mg/kfAccount/getKfInfo",
    data,
  })
}
export function updateKfState(data = {}) {
  return request({
    url: "/api/assistant//mg/kfState/updateKfState",
    data,
  })
}
export function getChatList(data = {}) {
  return request({
    url: "/api/assistant//mg/kfReception/getList",
    data,
  })
}
export function getChatKfListApi(data = {}) {
  return request_base({
    url: "/api/assistant/kfReception/getList",
    data,
  })
}
export function getCount(data = {}) {
  return request({
    url: "/api/assistant//mg/kfReception/getCount",
    method: "GET",
    params: data,
  })
}
export function imLoginToGroup(data = {}) {
  return request({
    url: "/api/assistant//mg/imLoginToGroup",
    data,
  })
}
export function endChat(data = {}) {
  return request({
    url: "/api/assistant//mg/kfReception/endChat",
    data,
  })
}
export function transferKf(data = {}) {
  return request({
    url: "/api/assistant//mg/kfReception",
    data,
  })
}
export function getFunctionConfig(data = {}) {
  return request({
    url: "/api/assistant//mg/getFunctionConfig",
    method: "GET",
    params: data,
  })
}
export function dequeue(data = {}) {
  return request({
    url: "/api/assistant//mg/dequeue",
    data,
  })
}
export function conversationRead(data = {}) {
  return request({
    url: "/api/assistant//mg/kfSession/conversationRead",
    data,
  })
}
export function stopKfReception(data = {}) {
  return request({
    url: "/api/assistant//mg/stopKfReception",
    data,
  })
}
export function getMiniProgramQrCodeUrl(data = {}) {
  return request({
    url: "/api/assistant//mg/getMiniProgramQrCodeUrl",
    data,
  })
}
// 获取客服会话列表
export function getSessionList(data = {}) {
  return request({
    url: "/api/assistant//mg/kfSession/getSessionList",
    data,
  })
}
// 获取聊天记录详情
export function getChatHistoryList(data = {}) {
  return request({
    url: "/api/assistant//mg/kfSession/getChatList",
    data,
  })
}
// 获取客户信息
export function getUserInfoDetail(data = {}) {
  return request({
    url: "/api/assistant//mg/customer/getDetail",
    method: "GET",
    params: data,
  })
}
// 设置客户备注
export function updateMemo(data = {}) {
  return request({
    url: "/api/assistant//mg/customer/updateMemo",
    data,
  })
}
// 获取客服列表
export function getUserList(data = {}) {
  return request({
    url: "/api/assistant//mg/kfAccount/getList",
    data,
  })
}
// 获取客服聊天插件列表
export function getKfPluginList(data = {}) {
  return request({
    url: "/api/assistant//mg/kfPlugin/getList",
    data,
  })
}
/**
 * 获取客服详情
 * @param {*} data
 * @returns
 */
export function getAssistantDetailAPI(data = {}) {
  return request({
    url: "/api/assistant/mg/kfAccount/getKfInfo",
    data,
  })
}
/**
 * 修改客服名称
 * @param {*} data
 * @returns
 */
export function updateKfNameAPI(data = {}) {
  return request({
    url: "/api/assistant/mg/kfAccount/updateKfName",
    data,
  })
}
/**
 * 修改欢迎语
 * @param {*} data
 * @returns
 */
export function updateKfWelcomeAPI(data = {}) {
  return request({
    url: "/api/assistant/mg/kfAccount/updateKfWelcome",
    data,
  })
}
/**
 * 修改接待时间
 * @param {*} data
 * @returns
 */
export function updateKfReceptionTimeAPI(data = {}) {
  return request({
    url: "/api/assistant/mg/kfAccount/updateKfReceptionTime",
    data,
  })
}
/**
 * 修改头像
 * @param {*} data
 * @returns
 */
export function updateKfAvataAPI(data = {}) {
  return request({
    url: "/api/assistant/mg/kfAccount/updateKfHeadImg",
    data,
  })
}
/**
 * 修改分流规则
 * @param {*} data
 * @returns
 */
export function updateKfServiceRuleAPI(data = {}) {
  return request({
    url: "/api/assistant/mg/kfAccount/updateKfServiceRule",
    data,
  })
}
/**
 * 修改最多可接待
 * @param {*} data
 * @returns
 */
export function updateKfMaxServiceCountAPI(data = {}) {
  return request({
    url: "/api/assistant/mg/kfAccount/updateKfMaxServiceCount",
    data,
  })
}
/**
 * 获取客服配置列表接口个人
 * @param {*} data
 * @returns
 */
export function getAssistantConfigListAPI(data = {}) {
  return request({
    url: "/api/assistant/mg/kfQuickReply/getList",
    data,
  })
}
/**
 * 获取客服配置列表接口企业
 * @param {*} data
 * @returns
 */
export function getCompanyAssistantConfigListAPI(data = {}) {
  return request({
    url: "/api/assistant/mg/kfQuickReply/getListWithQY",
    data,
  })
}
/**
 * 保存客服快捷回复配置
 * @param {*} data
 * @returns
 */
export function addAndEditorKFQuickReplyAPI(data = {}) {
  return request({
    url: "/api/assistant/mg/kfQuickReply/save",
    data,
  })
}
/**
 * 删除客服快捷回复配置
 * @param {*} data
 * @returns
 */
export function deleteKFQuickReplyAPI(data = {}) {
  return request({
    url: "/api/assistant/mg/kfQuickReply/delete",
    data,
  })
}
/**
 * 获取某一个ID客服快捷回复配置
 * @param {*} data
 * @returns
 */
export function getKFQuickReplyDataByIDAPI(data = {}) {
  return request({
    url: "/api/assistant/mg/kfQuickReply/get",
    data,
  })
}
/**
 * 快捷回复顺序修改
 * @param {*} data
 * @returns
 */
export function uploadQuickReplySortAPI(data = {}) {
  return request({
    url: "/api/assistant/mg/kfQuickReply/changeSort",
    data,
  })
}
// 获取公共设施列表
export function pubGetModule(data) {
  return request({
    url: process.env.VUE_APP_M_API + "/api/content/Common/GetModule",
    data,
  })
}
// 获取mallId
export function getPubMallId() {
  return request({
    url: "/api/pmsn/account/get/curr",
  })
}
// 获取ai建议回复
export function aiReplyApi(data) {
  return request_base({
    url: "/api/assistant/mg/kfSession/aiReply",
    data,
  })
}
// 采纳ai回复
export function acceptAiReplyApi(data) {
  return request_base({
    url: "/api/assistant/mg/kfSession/acceptAiReply",
    data,
  })
}
// 获取短链
export function getShortUrlApi(data) {
  return request_base({
    url: "/api/assistant/mg/common/getShortUrl",
    data,
  })
}
// 发送给客户
export function sendTouserApi(data) {
  return request_base({
    url: "/api/assistant/mg/message/send",
    data,
  })
}
// 发送给客户
export function getMessageHistoryApi(data) {
  return request_base({
    url: "/api/assistant//message/getHistory",
    data,
  })
}
// 客服转接
export function kfTransferApi(data) {
  return request_base({
    url: "/api/assistant//kfReception/transfer",
    data,
  })
}
// 批量转接
export function kfBatchTransferApi(data) {
  return request_base({
    url: "/api/assistant//kfReception/batchTransfer",
    data,
  })
}
// 获取坐席列表（下拉使用）
export function getKfDownListApi(data) {
  return request_base({
    url: "/api/assistant//kfAccount/getDownList",
    data,
  })
}
