import { requestV2 } from "@/utils/request";
import store from "@/store";
const baseUrlv3 = process.env.VUE_APP_CustomV3;
//分页查询小票活动列表
export function receiptPage(data) {
  return requestV2({
    url: baseUrlv3 + "/receipt/page",
    data
  });
}
//新增/编辑小票活动
export function receiptSave(data) {
  return requestV2({
    url: baseUrlv3 + "/receipt/save",
    data
  });
}
//根据ID查询小票活动详情
export function receiptDetail(data) {
  return requestV2({
    url: baseUrlv3 + "/receipt/detail",
    data
  });
}
//启用、禁用、删除小票活动
export function updateStatus(data) {
  return requestV2({
    url: baseUrlv3 + "/receipt/updateStatus",
    data
  });
}
// 更新剩余量
export function updateRemainCount(data) {
  return requestV2({
    url: baseUrlv3 + "/receipt/updateRemainCount",
    data
  });
}
//分页查询消费小票列表
export function receiptList(data) {
  return requestV2({
    url: baseUrlv3 + "/receipt/receiptList",
    data
  });
}

//导出消费小票列表
export function exportReceiptList(data = {}) {
  return requestV2({
    url: baseUrlv3 + "/receipt/exportReceiptList",
    data
  });
}

//录入小票
export function saveReceipt(data) {
  return requestV2({
    url: baseUrlv3 + "/receipt/saveReceipt",
    data
  });
}

//查询用户信息
export function queryUser(data) {
  return requestV2({
    url: baseUrlv3 + "/receipt/queryUser",
    data
  });
}

//提交 小票录入
export function batchEdit(data) {
  return requestV2({
    url: baseUrlv3 + "/receipt/batchEdit",
    data
  });
}

//删除保存失败的消费小票
export function deleteFailedReceipt(data) {
  return requestV2({
    url: baseUrlv3 + "/receipt/deleteFailedReceipt",
    data
  });
}

//获取小票计划列表
export function getReceiptPlanList(data) {
  return requestV2({
    url: baseUrlv3 + "/receipt/getReceiptPlanList",
    data
  });
}

//批量获取小票营销结果
export function getReceiptMarketingResult(data) {
  return requestV2({
    url: baseUrlv3 + "/receipt/getReceiptMarketingResult",
    data
  });
}

//根据录入ID查询小票列表
export function getReceiptByEnterId(data) {
  return requestV2({
    url: baseUrlv3 + "/receipt/getReceiptByEnterId",
    data
  });
}
//查询营销结果
export function getReceiptMarketingResultByEnterID(data) {
  return requestV2({
    url: baseUrlv3 + "/receipt/getReceiptMarketingResultByEnterID",
    data
  });
}
//分页查询礼宾台列表
export function conciergePage(data) {
  return requestV2({
    url: baseUrlv3 + "/receipt/concierge/getPager",
    data
  });
}

// 查询礼宾台列表
export function conciergeList(data) {
  return requestV2({
    url: baseUrlv3 + "/receipt/concierge/list",
    data
  });
}

//新增/编辑礼宾台
export function conciergeSave(data) {
  return requestV2({
    url: baseUrlv3 + "/receipt/concierge/save",
    data
  });
}

//启用、禁用、删除礼宾台
export function conciergeUpdateStatus(data) {
  return requestV2({
    url: baseUrlv3 + "/receipt/concierge/updateStatus",
    data
  });
}

// 查询全局配置
export function getGlobalConfig(data) {
  return requestV2({
    url: baseUrlv3 + "/receipt/globalConfig/get",
    data
  });
}

// 保存、编辑全局配置
export function saveGlobalConfig(data) {
  return requestV2({
    url: baseUrlv3 + "/receipt/globalConfig/save",
    data
  });
}

// 选择商户
export function getShopList(data) {
  return requestV2({
    url: "/api/home/shop/getSimList",
    data
  });
}

// MA模糊查询
export function postMEPropOptions(data) {
  return requestV2({
    url: "/api/ims/marketingPlanGroup/GetMEPropOptions",
    data,
    headers: {
      projectid: process.env.VUE_APP_IFS_MA_PROJECTID
    }
  });
}

// MA模糊查询检测
export function checkMEPropOptions(data) {
  return requestV2({
    url: "/api/ims/marketingPlanGroup/CheckMEPropOptions",
    data,
    headers: {
      projectid: process.env.VUE_APP_IFS_MA_PROJECTID
    }
  });
}

// MA模糊查询检测
export function getMarketingEventData() {
  return requestV2({
    url: "/api/ims/marketingPlanGroup/getMarketingEventData",
    method: "get",
    headers: {
      projectid: process.env.VUE_APP_IFS_MA_PROJECTID
    }
  });
}
// 获取活动下拉
export function receiptGetList(data) {
  return requestV2({
    url: baseUrlv3 + "/receipt/getList",
    data
  });
}
// 查询小票累计消费金额
export function receiptAmount(data = {}) {
  return requestV2({
    url: baseUrlv3 + "/receipt/receiptAmount",
    data
  });
}
//分页查询活动分类列表
export function classifyGetPager(data = {}) {
  return requestV2({
    url: baseUrlv3 + "/receipt/classify/getPager",
    data
  });
}
//新增活动分类
export function classSave(data = {}) {
  return requestV2({
    url: baseUrlv3 + "/receipt/classify/save",
    data
  });
}

//启用/禁用活动分类
export function classifyUpdateStatus(data = {}) {
  return requestV2({
    url: baseUrlv3 + "/receipt/classify/updateStatus",
    data
  });
}
//查询活动分类列表
export function classifyList(data = {}) {
  return requestV2({
    url: baseUrlv3 + "/receipt/classify/list",
    data
  });
}
// 查询当前有效的小票活动（排除指定活动ID）
export function getValidList(data = {}) {
  return requestV2({
    url: baseUrlv3 + "/receipt/getValidList",
    data
  });
}
