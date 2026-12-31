/**
 * 基础接口模块
 * 包含小程序管理、模板管理、分析功能等基础接口
 */

import http from '@/utils/request.js';

// ====== 微信小程序相关接口 ======

/**
 * 获取小程序列表
 *
 * @param {Object} data - 请求参数
 * @param {number} [data.pageIndex=1] - 页码
 * @param {number} [data.pageSize=20] - 每页数量
 * @param {string} [data.name] - 小程序名称
 * @param {string} [data.appId] - 小程序AppID
 * @param {string} [data.version] - 线上版本
 * @param {string} [data.currentVersion] - 提交版本
 * @param {number} [data.currentState] - 当前状态
 * @param {number} [data.versionType] - 是否标准
 * @param {number} [data.mallId] - 项目ID
 * @returns {Promise<{m: number, d: {totalCount: number, items: Array}}, e: string}>} API响应
 */
async function getWxMiniApps(data) {
  return http.post('/WxMiniAppApi/GetWxMiniApps', data);
}

/**
 * 获取小程序详情
 *
 * @param {Object} data - 请求参数
 * @param {number} data.id - 小程序ID
 * @returns {Promise<{m: number, d: Object}, e: string}>} API响应
 */
async function getWxMiniApp(data) {
  return http.post('/WxMiniAppApi/GetWxMiniApp', data);
}

/**
 * 添加小程序
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: {id: number}, e: string}>} API响应
 */
async function addLiteApp(data) {
  return http.post('/WxMiniAppApi/AddLiteApp/', data);
}

/**
 * 修改小程序
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: {success: boolean}, e: string}>} API响应
 */
async function updateMiniApp(data) {
  return http.post('/WxMiniAppApi/UpdateMiniApp/', data);
}

/**
 * 删除小程序
 *
 * @param {Object} data - 请求参数
 * @param {number} data.id - 小程序ID
 * @returns {Promise<{m: number, d: {success: boolean}, e: string}>} API响应
 */
async function deleteMiniApp(data) {
  return http.post('/WxMiniAppApi/DeleteMiniApp/', data);
}

/**
 * 提交审核
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: {success: boolean}, e: string}>} API响应
 */
async function submitAudit(data) {
  return http.post('/WxMiniAppApi/SubmitAudit/', data);
}

/**
 * 提交体验版
 *
 * @param {Object} data - 请求参数
 * @param {Array} data.AppArray - 小程序数组
 * @returns {Promise<{m: number, d: {success: boolean}, e: string}>} API响应
 */
async function submitExp(data) {
  return http.post('/WxMiniAppApi/SubmitExp/', data);
}

/**
 * 发布小程序
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: {success: boolean}, e: string}>} API响应
 */
async function releaseLiteApp(data) {
  return http.post('/WxMiniAppApi/ReleaseLiteApp/', data);
}

/**
 * 刷新发布状态
 *
 * @param {Object} data - 请求参数
 * @param {number} data.id - 小程序ID
 * @returns {Promise<{m: number, d: Object}, e: string}>} API响应
 */
async function refreshLastState(data) {
  return http.post('/WxMiniAppApi/RefreshLastState/', data);
}

/**
 * 小程序回滚
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: {success: boolean}, e: string}>} API响应
 */
async function revert(data) {
  return http.post('/WxMiniAppApi/Revert/', data);
}

/**
 * 申请插件
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: {success: boolean}, e: string}>} API响应
 */
async function applyPlugin(data) {
  return http.post('/WxMiniAppApi/ApplyPlugin/', data);
}

/**
 * 升级插件
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: {success: boolean}, e: string}>} API响应
 */
async function upgradePlugin(data) {
  return http.post('/WxMiniAppApi/UpgradePlugin/', data);
}

/**
 * 获取小程序基础信息
 *
 * @param {Object} data - 请求参数
 * @param {string} data.AppId - 小程序AppID
 * @returns {Promise<{m: number, d: {nickname: string}, e: string}>} API响应
 */
async function getWxMiniAppBaseInfo(data) {
  return http.post('/WxMiniAppApi/GetWxMiniAppBaseInfo/', data);
}

/**
 * 获取已应用插件列表
 *
 * @param {Object} data - 请求参数
 * @param {string} data.AppId - 小程序AppID
 * @returns {Promise<{m: number, d: Array}, e: string}>} API响应
 */
async function getAppliedPluginList(data) {
  return http.post('/WxMiniAppApi/GetAppliedPluginList/', data);
}

/**
 * 获取小程序项目列表
 *
 * @param {Object} data - 请求参数
 * @param {number} data.mallId - 项目ID
 * @returns {Promise<{m: number, d: Array}, e: string}>} API响应
 */
async function getWxLiteAppMalls(data) {
  return http.post('/WxMiniAppApi/GetLiteAppMalls', data);
}

/**
 * 获取项目列表
 *
 * @param {Object} data - 请求参数
 * @param {number} data.mallId - 项目ID
 * @returns {Promise<{m: number, d: Array}, e: string}>} API响应
 */
async function getWxMallList(data) {
  return http.post('/WxMiniAppApi/getMallList', data);
}

/**
 * 获取自定义列表
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: Array}, e: string}>} API响应
 */
async function getLiteAppCustomList(data) {
  return http.post('/WxMiniAppApi/GetLiteAppCustomList/', data);
}

/**
 * 导出小程序列表
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: string}, e: string}>} API响应
 */
async function exportWxMiniApps(data) {
  return http.post('/WxMiniAppApi/ExportWxMiniApps/', data);
}

/**
 * 插件列表
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: Array}, e: string}>} API响应
 */
async function pluginList(data) {
  return http.post('/WxMiniAppApi/PluginList/', data);
}

/**
 * 小程序操作历史
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: Array}, e: string}>} API响应
 */
async function operatingHistory(data) {
  return http.post('/WxMiniAppApi/OperatingHistory/', data);
}

/**
 * 一键升级小程序
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: {success: boolean}, e: string}>} API响应
 */
async function oneClickUpgradeMiniApp(data) {
  return http.post('/WxMiniAppApi/OneClickUpgradeMiniApp/', data);
}

/**
 * 获取二维码规则
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: Array}, e: string}>} API响应
 */
async function getQrCodeRuleList(data) {
  return http.post('/WxMiniAppApi/GetQrCodeRuleList/', data);
}

/**
 * 修改可见性
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: {success: boolean}, e: string}>} API响应
 */
async function updateMiniAppVisibility(data) {
  return http.post('/WxMiniAppApi/UpdateMiniAppVisibility/', data);
}

/**
 * 撤销审核
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: {success: boolean}, e: string}>} API响应
 */
async function undoCodeAudit(data) {
  return http.post('/WxMiniAppApi/UndoCodeAudit/', data);
}

/**
 * 加急审核刷新状态
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: {success: boolean}, e: string}>} API响应
 */
async function speedupRefreshLastState(data) {
  return http.post('/WxMiniAppApi/SpeedupRefreshLastState/', data);
}

/**
 * 加急审核
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: {success: boolean}, e: string}>} API响应
 */
async function speedupAudit(data) {
  return http.post('/WxMiniAppApi/SpeedupAudit/', data);
}

// ====== 支付宝小程序相关接口 ======

/**
 * 获取支付宝小程序列表
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: {totalCount: number, items: Array}}, e: string}>} API响应
 */
async function getAliMiniApps(data) {
  return http.post('/AliMiniAppApi/GetAliMiniApps/', data);
}

/**
 * 获取支付宝小程序详情
 *
 * @param {Object} data - 请求参数
 * @param {number} data.id - 小程序ID
 * @returns {Promise<{m: number, d: Object}, e: string}>} API响应
 */
async function getAliMiniApp(data) {
  return http.post('/AliMiniAppApi/GetAliMiniApp/', data);
}

/**
 * 添加支付宝小程序
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: {id: number}, e: string}>} API响应
 */
async function addAliLiteApp(data) {
  return http.post('/AliMiniAppApi/AddLiteApp/', data);
}

/**
 * 修改支付宝小程序
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: {success: boolean}, e: string}>} API响应
 */
async function updateAliMiniApp(data) {
  return http.post('/AliMiniAppApi/UpdateMiniApp/', data);
}

/**
 * 删除支付宝小程序
 *
 * @param {Object} data - 请求参数
 * @param {number} data.id - 小程序ID
 * @returns {Promise<{m: number, d: {success: boolean}, e: string}>} API响应
 */
async function deleteAliMiniApp(data) {
  return http.post('/AliMiniAppApi/DeleteMiniApp/', data);
}

/**
 * 获取支付宝小程序基础信息
 *
 * @param {Object} data - 请求参数
 * @param {string} data.AppId - 小程序AppID
 * @returns {Promise<{m: number, d: {nickname: string}, e: string}>} API响应
 */
async function getAliMiniAppBaseInfo(data) {
  return http.post('/AliMiniAppApi/GetAliMiniAppBaseInfo/', data);
}

/**
 * 获取支付宝小程序项目列表
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: Array}, e: string}>} API响应
 */
async function getLiteAppMalls(data) {
  return http.post('/AliMiniAppApi/GetLiteAppMalls/', data);
}

/**
 * 导出支付宝小程序列表
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: string}, e: string}>} API响应
 */
async function exportAliMiniApps(data) {
  return http.post('/AliMiniAppApi/ExportAliMiniApps/', data);
}

/**
 * 删除支付宝小程序版本
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: {success: boolean}, e: string}>} API响应
 */
async function versionDelete(data) {
  return http.post('/AliMiniAppApi/VersionDelete/', data);
}

/**
 * 修改跳转属性
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: {success: boolean}, e: string}>} API响应
 */
async function updateJumpAttribute(data) {
  return http.post('/WxMiniAppApi/UpdateJumpAttribute/', data);
}

/**
 * 撤销审核
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: {success: boolean}, e: string}>} API响应
 */
async function undoAliCodeAudit(data) {
  return http.post('/AliMiniAppApi/UndoCodeAudit/', data);
}

/**
 * 提交体验版
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: {success: boolean}, e: string}>} API响应
 */
async function submitAliExp(data) {
  return http.post('/AliMiniAppApi/SubmitExp/', data);
}

/**
 * 提交构建
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: {success: boolean}, e: string}>} API响应
 */
async function submitBuild(data) {
  return http.post('/AliMiniAppApi/SubmitBuild/', data);
}

/**
 * 提交审核
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: {success: boolean}, e: string}>} API响应
 */
async function submitAliAudit(data) {
  return http.post('/AliMiniAppApi/SubmitAudit/', data);
}

/**
 * 设置二维码
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: {success: boolean}, e: string}>} API响应
 */
async function setQrCode(data) {
  return http.post('/AliMiniAppApi/SetQrCode/', data);
}
async function setWxMiniAppQrCode(data) {
  return http.post('/WxMiniAppApi/SetQrCode/', data);
}

/**
 * 回滚
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: {success: boolean}, e: string}>} API响应
 */
async function revertAli(data) {
  return http.post('/AliMiniAppApi/Revert/', data);
}

/**
 * 发布支付宝小程序
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: {success: boolean}, e: string}>} API响应
 */
async function releaseAliLiteApp(data) {
  return http.post('/AliMiniAppApi/ReleaseLiteApp/', data);
}

/**
 * 刷新审核状态
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: {success: boolean}, e: string}>} API响应
 */
async function refreshMiniAppAduitState(data) {
  return http.post('/AliMiniAppApi/RefreshMiniAppAduitState/', data);
}

/**
 * 刷新体验版
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: {success: boolean}, e: string}>} API响应
 */
async function refreshExp(data) {
  return http.post('/AliMiniAppApi/RefreshExp/', data);
}

/**
 * 刷新构建状态
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: {success: boolean}, e: string}>} API响应
 */
async function refreshBuildState(data) {
  return http.post('/AliMiniAppApi/RefreshBuildState/', data);
}

/**
 * 操作历史
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: Array}, e: string}>} API响应
 */
async function operatingHistoryAli(data) {
  return http.post('/AliMiniAppApi/OperatingHistory/', data);
}

/**
 * 授权小程序列表
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: Array}, e: string}>} API响应
 */
async function opLiteAppList(data) {
  return http.post('/AliMiniAppApi/Op_LiteAppList/', data);
}
async function opLiteWxAppList(data) {
  return http.post('/WxMiniAppApi/Op_LiteAppList', data);
}

/**
 * 获取二维码规则
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: Array}, e: string}>} API响应
 */
async function getQrCodeRuleListAli(data) {
  return http.post('/AliMiniAppApi/GetQrCodeRuleList/', data);
}

/**
 * 获取项目列表
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: Array}, e: string}>} API响应
 */
async function getMallList(data) {
  return http.post('/AliMiniAppApi/GetMallList/', data);
}

/**
 * 获取支付宝小程序版本列表
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: Array}, e: string}>} API响应
 */
async function getAliAppVersionList(data) {
  return http.post('/AliMiniAppApi/GetAliAppVersionList/', data);
}

/**
 * 退回开发
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: {success: boolean}, e: string}>} API响应
 */
async function auditedCancel(data) {
  return http.post('/AliMiniAppApi/AuditedCancel/', data);
}

// ====== 模板相关接口 ======

/**
 * 获取模板列表
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: {totalCount: number, items: Array}}, e: string}>} API响应
 */
async function getTemplateList(data) {
  return http.post('/TemplateApi/GetTemplateList/', data);
}

/**
 * 获取模板
 *
 * @param {Object} data - 请求参数
 * @param {number} data.id - 模板ID
 * @returns {Promise<{m: number, d: Object}, e: string}>} API响应
 */
async function getTemplate(data) {
  return http.post('/TemplateApi/GetTemplate/', data);
}

/**
 * 添加或修改模板
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: {id: number, success: boolean}, e: string}>} API响应
 */
async function addOrUpdateTemplate(data) {
  return http.post('/TemplateApi/AddOrUpdateTemplate/', data);
}

/**
 * 删除模板
 *
 * @param {Object} data - 请求参数
 * @param {number} data.id - 模板ID
 * @returns {Promise<{m: number, d: {success: boolean}, e: string}>} API响应
 */
async function deleteTemplate(data) {
  return http.post('/TemplateApi/DeleteTemplate/', data);
}

/**
 * 获取开放平台模板列表
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: Array}, e: string}>} API响应
 */
async function getOpTemplateList(data) {
  return http.post('/TemplateApi/GetOpTemplateList/', data);
}

/**
 * 删除开放平台模板
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: {success: boolean}, e: string}>} API响应
 */
async function deleteOPTemplate(data) {
  return http.post('/TemplateApi/DeleteOPTemplate/', data);
}

/**
 * 获取最新标准版模板
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: Object}, e: string}>} API响应
 */
async function getNewestTemplate(data) {
  return http.post('/TemplateApi/GetNewestTemplate/', data);
}

/**
 * 获取草稿列表
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: Array}, e: string}>} API响应
 */
async function getDraftList(data) {
  return http.post('/TemplateApi/GetDraftList/', data);
}

/**
 * 获取支付宝开放平台模板列表
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: Array}, e: string}>} API响应
 */
async function getAliOpTemplateList(data) {
  return http.post('/TemplateApi/GetAliOpTemplateList/', data);
}

/**
 * 获取支付宝草稿列表
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: Array}, e: string}>} API响应
 */
async function getAliDraftList(data) {
  return http.post('/TemplateApi/GetAliDraftList/', data);
}

/**
 * 草稿转模板
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: {id: number, success: boolean}, e: string}>} API响应
 */
async function addDraftToTemplate(data) {
  return http.post('/TemplateApi/AddDraftToTemplate/', data);
}

/**
 * 修改模板稳定性
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: {success: boolean}, e: string}>} API响应
 */
async function updateStabiityAttribute(data) {
  return http.post('/TemplateApi/UpdateStabiityAttribute/', data);
}

/**
 * 设置AES密钥
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: {success: boolean}, e: string}>} API响应
 */
async function setAesKey(data) {
  return http.post('/TemplateApi/SetAesKey/', data);
}

// ====== 云闪付小程序相关接口 ======

/**
 * 获取云闪付小程序列表
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: {totalCount: number, items: Array}}, e: string}>} API响应
 */
async function getYunshanfuMiniApps(data) {
  return http.post('/YunshanfuMiniAppApi/GetYunshanfuMiniApps/', data);
}

/**
 * 获取云闪付小程序详情
 *
 * @param {Object} data - 请求参数
 * @param {number} data.id - 小程序ID
 * @returns {Promise<{m: number, d: Object}, e: string}>} API响应
 */
async function getYunshanfuMiniApp(data) {
  return http.post('/YunshanfuMiniAppApi/GetYunshanfuMiniApp/', data);
}

/**
 * 导出云闪付小程序列表
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: string}, e: string}>} API响应
 */
async function exportYunshanfuMiniApps(data) {
  return http.post('/YunshanfuMiniAppApi/ExportYunshanfuMiniApps/', data);
}

/**
 * 删除云闪付小程序
 *
 * @param {Object} data - 请求参数
 * @param {number} data.id - 小程序ID
 * @returns {Promise<{m: number, d: {success: boolean}, e: string}>} API响应
 */
async function deleteYunshanfuMiniApp(data) {
  return http.post('/YunshanfuMiniAppApi/DeleteMiniApp/', data);
}

// ====== 二维码配置相关接口 ======

/**
 * 获取二维码配置列表
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: {totalCount: number, items: Array}}, e: string}>} API响应
 */
async function getQrCodeConfigList(data) {
  return http.post('/QRCodeConfigApi/GetQrCodeConfigList/', data);
}

/**
 * 获取通用码列表
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: Array}, e: string}>} API响应
 */
async function getUniversalCodeList(data) {
  return http.post('/QRCodeConfigApi/GetUniversalCodeList/', data);
}

/**
 * 设置平台通用码
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: {success: boolean}, e: string}>} API响应
 */
async function setCommonCode(data) {
  return http.post('/QRCodeConfigApi/SetCommonCode/', data);
}

/**
 * 设置平台通用码2.0
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: {success: boolean}, e: string}>} API响应
 */
async function setCommonCode2(data) {
  return http.post('/QRCodeConfigApi/SetCommonCode2/', data);
}

/**
 * 设置支付宝通用码
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: {success: boolean}, e: string}>} API响应
 */
async function setAliCommonCode(data) {
  return http.post('/QRCodeConfigApi/SetAliCommonCode/', data);
}

/**
 * 删除通用码
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: {success: boolean}, e: string}>} API响应
 */
async function delUniversalCode(data) {
  return http.post('/QRCodeConfigApi/DelUniversalCode/', data);
}

/**
 * 添加通用码
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: {success: boolean}, e: string}>} API响应
 */
async function updateMiniAppCode(data) {
  return http.post('/QRCodeConfigApi/UpdateMiniAppCode/', data);
}

/**
 * 获取小程序列表
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: Array}, e: string}>} API响应
 */
async function getMiniApps(data) {
  return http.post('/QRCodeConfigApi/GetMiniApps/', data);
}

// ====== 分析功能相关接口 ======

/**
 * 拉取访问分布数据
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: Array}, e: string}>} API响应
 */
async function pullVisitDistribution(data) {
  return http.post('/AnalysisApi/PullVisitDistribution/', data);
}

/**
 * 访问页面分析
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: Array}, e: string}>} API响应
 */
async function getVisitPage(data) {
  return http.post('/AnalysisApi/GetVisitPage/', data);
}

/**
 * 访问分布统计
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: Array}, e: string}>} API响应
 */
async function getVisitDistribution(data) {
  return http.post('/AnalysisApi/GetVisitDistribution/', data);
}

/**
 * 时间行为分析
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: Array}, e: string}>} API响应
 */
async function getTimeBehaiverAnalysis(data) {
  return http.post('/AnalysisApi/GetTimeBehaiverAnalysis/', data);
}

/**
 * 行为分析
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: Array}, e: string}>} API响应
 */
async function getBehaiverAnalysis(data) {
  return http.post('/AnalysisApi/GetBehaiverAnalysis/', data);
}

// ====== 会员/体验者管理相关接口 ======

/**
 * 微信体验者管理
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: {success: boolean}, e: string}>} API响应
 */
async function experienceManage(data) {
  return http.post('/MemberApi/ExperienceManage/', data);
}

/**
 * 查询体验者列表
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: {totalCount: number, items: Array}}, e: string}>} API响应
 */
async function experienceList(data) {
  return http.post('/MemberApi/ExperienceList/', data);
}

/**
 * 支付宝体验者管理
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: {success: boolean}, e: string}>} API响应
 */
async function aliExperienceManage(data) {
  return http.post('/MemberApi/AliExperienceManage/', data);
}

/**
 * 手动更新状态
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: {success: boolean}, e: string}>} API响应
 */
async function updateMiniAppState(data) {
  return http.get('/WxMiniAppApi/UpdateMiniAppState/', data);
}

/**
 * 获取月度统计数据
 *
 * @returns {Promise<{m: number, d: {MonthAuditTimes: number, MonthRestAuditTimes: number, MonthSpeedupAuditTimes: number, MonthRestSpeedupAuditTimes: number}, e: string}>} API响应
 */
async function getMonthStatisticData() {
  return http.post('/WxMiniAppApi/GetMonthStatisticData');
}

/**
 * 重置用户隐私保护指引
 *
 * @param {Object} data - 请求参数
 * @param {Array} data.AppArray - 小程序数组
 * @returns {Promise<{m: number, d: {success: boolean}, e: string}>} API响应
 */
async function resetUserPrivacy(data) {
  return http.post('/WxMiniAppApi/ResetUserPrivacy', data);
}

// ====== 隐私接口相关接口 ======

/**
 * 重新申请隐私接口能力
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: {success: boolean}, e: string}>} API响应
 */
async function privacyInterfaceApply(data) {
  return http.post('/PrivacyApi/PrivacyInterfaceApply/', data);
}

/**
 * 获取隐私接口申请情况
 *
 * @param {Object} data - 请求参数
 * @returns {Promise<{m: number, d: Object}, e: string}>} API响应
 */
async function getPrivacyInterfaceDetail(data) {
  return http.post('/PrivacyApi/GetPrivacyInterfaceDetail/', data);
}

export default {
  // 微信小程序相关
  getWxMiniApps,
  getWxMiniApp,
  addLiteApp,
  updateMiniApp,
  deleteMiniApp,
  submitAudit,
  submitExp,
  releaseLiteApp,
  refreshLastState,
  revert,
  applyPlugin,
  upgradePlugin,
  getWxMiniAppBaseInfo,
  getAppliedPluginList,
  getLiteAppMalls,
  getWxLiteAppMalls,
  getWxMallList,
  getLiteAppCustomList,
  exportWxMiniApps,
  pluginList,
  operatingHistory,
  oneClickUpgradeMiniApp,
  getQrCodeRuleList,
  updateMiniAppVisibility,
  undoCodeAudit,
  speedupRefreshLastState,
  speedupAudit,
  
  // 支付宝小程序相关
  getAliMiniApps,
  getAliMiniApp,
  addAliLiteApp,
  updateAliMiniApp,
  deleteAliMiniApp,
  getAliMiniAppBaseInfo,
  getLiteAppMalls,
  exportAliMiniApps,
  versionDelete,
  updateJumpAttribute,
  undoAliCodeAudit,
  submitAliExp,
  submitBuild,
  submitAliAudit,
  setQrCode,
  setWxMiniAppQrCode,
  revertAli,
  releaseAliLiteApp,
  refreshMiniAppAduitState,
  refreshExp,
  refreshBuildState,
  operatingHistoryAli,
  opLiteAppList,
  opLiteWxAppList,
  getQrCodeRuleListAli,
  getMallList,
  getAliAppVersionList,
  auditedCancel,
  
  // 模板相关
  getTemplateList,
  getTemplate,
  addOrUpdateTemplate,
  deleteTemplate,
  getOpTemplateList,
  deleteOPTemplate,
  getNewestTemplate,
  getDraftList,
  getAliOpTemplateList,
  getAliDraftList,
  addDraftToTemplate,
  updateStabiityAttribute,
  setAesKey,
  
  // 云闪付小程序相关
  getYunshanfuMiniApps,
  getYunshanfuMiniApp,
  exportYunshanfuMiniApps,
  deleteYunshanfuMiniApp,
  
  // 二维码配置相关
  getQrCodeConfigList,
  getUniversalCodeList,
  setCommonCode,
  setCommonCode2,
  setAliCommonCode,
  delUniversalCode,
  updateMiniAppCode,
  getMiniApps,
  
  // 分析功能相关
  pullVisitDistribution,
  getVisitPage,
  getVisitDistribution,
  getTimeBehaiverAnalysis,
  getBehaiverAnalysis,
  
  // 会员/体验者管理相关
  experienceManage,
  experienceList,
  aliExperienceManage,
  
  // 隐私接口相关
  privacyInterfaceApply,
  getPrivacyInterfaceDetail,
  
  // 其他
  updateMiniAppState,
  getMonthStatisticData,
  resetUserPrivacy
};