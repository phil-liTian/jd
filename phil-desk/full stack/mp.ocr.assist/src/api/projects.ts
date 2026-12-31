import request from '@/utils/request'
import request1 from '@/utils/request1'
import request2 from '@/utils/request2'
import { uploadFile } from '@/utils/img'
import config from '@/utils/config'

export function getSimList(data: any) {
  return request({
    url: '/public/getReceiptShopSimpleList',
    data,
  })
}

export function getjumpConsumeUrl(data: any) {
  return request2({
    url: '/public/jumpConsumeUrl',
    data,
  })
}

export function uploadExcel(data: any) {
  return uploadFile(data, `${config.baseApi}/photobonus/mall/shopConfig/uploadShopExcel`)
}

export function uploadOrderExcel(data: any, mallId: any) {
  return uploadFile(data, `${config.baseApi}/photobonus/mall/audit/uploadOrderExcel?mallId=${mallId}`)
}

export function uploadShopsExcel(data: any, mallIds: any) {
  return uploadFile(data, `${config.baseApi}/photobonus/mc/custom/rule/uploadShopExcel?mallIdList=${encodeURIComponent(mallIds)}`)
}


export function preUrl() {
  const isMall = location.search.includes('mallID') || location.search.includes('mallId')
  const pre = isMall ? '/mall' : '/mc'
  return pre
}

export function getMallList(data: any) {
  return request({
    url: '/mc/mallConfig/getList',
    data,
  })
}

export function getByMall(data: any) {
  return request({
    url: '/mc/mallConfig/getByMall',
    data,
  })
}

export function getOrderList(data: any) {
  return request({
    url: '/mc/order/getList',
    data,
  })
}

export function downloadOrderList(data: any) {
  return request({
    url: preUrl() + '/order/downloadOrderList',
    data,
  })
}

export function downloadShopConfigList(data: any) {
  return request({
    url: '/mall/shopConfig/downloadShopConfigList',
    data,
  })
}

export function getOrderDetailList(data: any) {
  return request({
    url: '/mc/orderDetail/getList',
    data,
  })
}

export function downLoadOrderDetailList(data: any) {
  return request({
    url: preUrl() + '/orderDetail/downLoadOrderDetailList',
    data,
  })
}

export function downLoadOrderList(data: any) {
  return request({
    url: preUrl() + '/audit/downLoadOrderList',
    data,
  })
}

export function getAiIdentifyList(data: any) {
  return request({
    url: '/mc/aiIdentifyForm/getList',
    data,
  })
}

export function downLoadAIList(data: any) {
  return request({
    url: preUrl() + '/aiIdentifyForm/downLoadAIList',
    data,
  })
}

export function getManualIdentifyFormList(data: any) {
  return request({
    url: preUrl() + '/manualIdentifyForm/getList',
    data,
  })
}

export function downLoadManualList(data: any) {
  return request({
    url: preUrl() + '/manualIdentifyForm/downLoadManualList',
    data,
  })
}

export function downLoadReviseList(data: any) {
  return request({
    url: '/mall/revise/export',
    data,
  })
}

export function getOpList(data: any) {
  return request({
    url: '/mc/manualIdentifyForm/getOpList',
    data,
  })
}

export function getShopConfigList(data: any) {
  return request({
    url: '/mall/shopConfig/getList',
    data,
  })
}

export function getMallOrderList(data: any) {
  return request({
    url: '/mall/order/getList',
    data,
  })
}

export function getMallOrderDetailList(data: any) {
  return request({
    url: '/mall/orderDetail/getList',
    data,
  })
}

export function getMallaiIdentifyFormList(data: any) {
  return request({
    url: '/mall/aiIdentifyForm/getList',
    data,
  })
}

export function getMallmanualIdentifyFormList(data: any) {
  return request({
    url: '/mall/manualIdentifyForm/getList',
    data,
  })
}

export function getShopSimpleList(data: any) {
  return request({
    url: '/public/getShopSimpleList',
    data,
  })
}

export function getManuaItemList(data: any) {
  return request({
    url: '/mc/manualIdentifyForm/getItemList',
    data,
  })
}

export function downLoadManuaItemlList(data: any) {
  return request({
    url: '/mc/manualIdentifyForm/downLoadManuaItemlList',
    data,
  })
}

export function batchUpdateOpenAIIdentify(data: any) {
  return request({
    url: '/mall/shopConfig/batchUpdateOpenAIIdentify',
    data,
  })
}

export function batchBlockShopManualConfig(data: any) {
  return request({
    url: '/mall/shopConfig/batchBlockShopManualConfig',
    data,
  })
}

export function batchCheckBillStatus(data: any) {
  return request({
    url: '/mall/shopConfig/batchCheckBillStatus',
    data,
  })
}

export function getOne(step: number | string, mallId: any, formId: any, manualFormItemId: any, nextOne: boolean, manualFormId: any) {
  let params = 'getOne'
  if (step == 2) params = 'getReOne'
  let data: any = {}
  if (mallId) data.mallId = mallId
  if (formId) data.manualFormId = formId
  if (manualFormItemId) data.manualFormItemId = manualFormItemId
  if (nextOne) {
    data.nextOne = true
    data.manualFormId = manualFormId
  }
  return request2({
    url: preUrl() + '/identify/' + params,
    data,
  })
}

export function assignToMall(data: any, mallId: any) {
  let url = '/mc/identify/assignToMall'
  if (mallId) url = '/mall/identify/assignToMc'
  return request2({
    url,
    data,
  })
}

export function operate(data: any, step: any) {
  let url = 'operate'
  if (step == 2) url = 'reoperate'
  return request2({
    url: preUrl() + '/identify/operate',
    data,
  })
}

export function getGroupSimpleList(data: any) {
  return request({
    url: '/public/getGroupSimpleList',
    data,
  })
}

export function getMallSimpleList(data: any) {
  return request({
    url: '/public/getMallSimpleList',
    data,
  })
}

export function getPmsProducts(data: any) {
  return request({
    url: '/public/getPmsProducts',
    data,
  })
}

export function getRejectConfigList(data: any) {
  return request({
    url: '/public/getRejectConfigList',
    data,
  })
}

export function saveByMall(data: any) {
  return request({
    url: '/mall/mallConfig/saveByMall',
    data,
  })
}

export function getBaseByMall(data: any) {
  return request({
    url: '/mall/mallConfig/getByMall',
    data,
  })
}

export function saveOne(data: any) {
  return request({
    url: '/mall/manaulIdentifyConfig/baseConfig/saveOne',
    data,
  })
}

export function getRejectTableList(data: any) {
  return request({
    url: '/mall/manaulIdentifyConfig/rejectConfig/getList',
    data,
  })
}

export function saveRejectTableList(data: any) {
  return request({
    url: '/mall/manaulIdentifyConfig/rejectConfig/saveOne',
    data,
  })
}

export function getarByMall(data: any) {
  return request({
    url: '/mall/manaulIdentifyConfig/baseConfig/getByMall',
    data,
  })
}

export function deleteReject(data: any) {
  return request({
    url: '/mall/manaulIdentifyConfig/rejectConfig/deleteOne',
    data,
  })
}

export function updateShopManualConfig(data: any) {
  return request({
    url: '/mall/shopConfig/updateShopManualConfig',
    data,
  })
}

export function getByShopId(data: any) {
  return request({
    url: '/mall/shopConfig/getByShopId',
    data,
  })
}

export function getItemStatistics() {
  return request({
    url: '/mc/manualIdentifyForm/getManualStatistics',
  })
}

export function getManualStatistics(data: any) {
  return request({
    url: '/mall/manualIdentifyForm/getManualStatistics',
    data,
  })
}

export function getIdentifyDetail(data: any) {
  return request({
    url: preUrl() + '/manualIdentifyForm/getIdentifyDetail',
    data,
  })
}

export function intervene(data: any) {
  return request({
    url: '/mall/identify/intervene',
    data,
  })
}

export function getBIData(data: any) {
  return request({
    url: '/mall/order/BIData',
    data,
  })
}

export function addStopWord(data: any) {
  return request2({
    url: '/mc/mallConfig/addStopWord',
    data,
  })
}

export function getStopWordList(data: any) {
  return request2({
    url: '/mc/mallConfig/getStopWordList',
    data,
  })
}

export function getOneByManualFormId(data: any, reIdentify: boolean) {
  let urlstr = 'getOneByManualFormId'
  if (reIdentify) urlstr = 'getReOneByManualFormId'
  return request({
    url: '/mc/identify/' + urlstr,
    data,
  })
}

export function getAiTamperDetectByRefId(data: any) {
  return request({
    url: '/mall/aiIdentifyForm/getAiTamperDetectByRefId',
    data,
  })
}
/**
 *  商户列表导出示例票据
 * @param data
 * @returns
 */

export function getDownLoadShopSampleReceiptAPI(data: any) {
  return request({
    url: '/mall/shopConfig/downLoadShopSampleReceipt',
    data,
  })
}
/**
 *  获取用户列表
 * @param data
 * @returns
 */

export function getCmsUserListAPI(data: any) {
  return request({
    url: '/public/getCmsUserList',
    data,
  })
}

export function getRiskSiftForm(data: any) {
  return request({
    url: '/mall/riskSiftForm/getList',
    data,
  })
}

export function getRiskStatistics(data: any) {
  return request({
    url: '/mall/riskSiftForm/getStatistics',
    data,
  })
}

export function downLoadRiskList(data: any) {
  return request({
    url: '/mall/riskSiftForm/downLoadList',
    data,
  })
}

export function getOneToRiskSift(data: any) {
  return request({
    url: '/mall/riskSiftForm/getOneToRiskSift',
    data,
  })
}

export function riskOperate(data: any) {
  return request2({
    url: '/mall/riskSiftForm/operate',
    data,
  })
}

export function returnConsumeBonus(data: any) {
  return request2({
    url: '/mall/riskSiftForm/returnConsumeBonus',
    data,
  })
}

export function getMissionSimpleList(data: any) {
  return request({
    url: '/mall/audit/getMissionSimpleList',
    data,
  })
}

export function getMissionList(data: any) {
  return request({
    url: '/mall/audit/getMissionList',
    data,
  })
}

export function downLoadMissionList(data: any) {
  return request({
    url: '/mall/audit/downLoadMissionList',
    data,
  })
}

export function getCoverAuditData(data: any) {
  return request({
    url: '/mall/audit/getCoverAuditData',
    data,
  })
}

export function getShopStatisticsList(data: any) {
  return request({
    url: '/mall/audit/getShopStatisticsList',
    data,
  })
}

export function editMission(data: any) {
  return request({
    url: '/mall/audit/editMission',
    data,
  })
}

export function getMissionDetail(data: any) {
  return request({
    url: '/mall/audit/getMissionDetail',
    data,
  })
}

export function changeMissionStatus(data: any) {
  return request2({
    url: '/mall/audit/changeMissionStatus',
    data,
  })
}

export function getAuditOrderList(data: any) {
  return request({
    url: '/mall/audit/getOrderList',
    data,
  })
}

export function getOneToAudit(data: any) {
  return request2({
    url: '/mall/audit/getOneToAudit',
    data,
  })
}

export function getOrderDetail(data: any) {
  return request2({
    url: '/mall/audit/getOrderDetail',
    data,
  })
}

export function auditSubmit(data: any) {
  return request2({
    url: '/mall/audit/auditSubmit',
    data,
  })
}

export function getMissionVerdictStatistics(data: any) {
  return request({
    url: '/mall/audit/getMissionVerdictStatistics',
    data,
  })
}

export function downloadFile(data: any) {
  return request({
    url: '/public/downloadFile?downloadUrl=' + data,
    method: 'get',
    fulldata: true,
    responseType: "blob"
  })
}

export function removeExcelData(data: any) {
  return request2({
    url: '/mall/audit/removeExcelData',
    data,
  })
}

export function getRulesList(data: any) {
  return request({
    url: '/mc/custom/rule/list',
    data,
  })
}

export function upsertRules(data: any) {
  return request({
    url: '/mc/custom/rule/sort/upsert',
    data,
  })
}

export function getRuleSortList(data: any) {
  return request({
    url: '/mc/custom/rule/sort/detail',
    data,
  })
}

export function retryConsumeBonus(data: any) {
  return request({
    url: preUrl() + '/order/retryConsumeBonus',
    data,
  })
}

export function ruleUpsert(data: any) {
  return request({
    url: '/mc/custom/rule/upsert',
    data,
  })
}

export function ruleDetail(data: any) {
  return request({
    url: '/mc/custom/rule/detail',
    data,
  })
}

export function statusRule(data: any, t: number) {
  return request({
    url: `/mc/custom/rule/${t === 1 ? 'enable' : 'disable'}`,
    data,
  })
}

export function getReshotNotice(data: any) {
  return request({
    url: '/mall/reShot/notice',
    data,
  })
}

export function editReshotNotice(data: any) {
  return request({
    url: '/mall/reShot/notice/edit',
    data,
  })
}

export function getReshotList(data: any) {
  return request({
    url: '/mall/reShot/order/pageList',
    data,
  })
}

export function getReshotCount(data: any) {
  return request({
    url: '/mall/reShot/order/pending/count',
    data,
  })
}

export function exportReshot(data: any) {
  return request({
    url: '/mall/reShot/order/export',
    data,
  })
}

export function getConsumerUrl(data: any) {
  return request({
    url: '/mall/reShot/order/consumerUrl',
    data,
  })
}

export function getReDetails(data: any) {
  return request({
    url: '/mall/reShot/audit/detail',
    data,
  })
}

export function getoneDetails(data: any) {
  return request({
    url: '/mall/reShot/order/detail/random',
    data,
  })
}

export function auditOperate(data: any) {
  return request2({
    url: '/mall/reShot/audit/operate',
    data,
  })
}

export function getReviseList(data: any) {
  return request({
    url: '/mall/revise/pageList',
    data,
  })
}

export function reviseSubmit(data: any) {
  return request2({
    url: '/mall/revise/submit',
    data,
  })
}

export function reviseDetail(data: any) {
  return request2({
    url: '/mall/revise/detail',
    data,
  })
}

export function editPlugin(data: any) {
  return request({
    url: '/mall/thirdPluginConfig/edit',
    data,
  })
}

export function getPlugin(data: any) {
  return request({
    url: '/mall/thirdPluginConfig/getByMall',
    data,
  })
}

export function mallConfigLog(data: any) {
  return request({
    url: '/mall/shopConfig/log',
    data,
  })
}