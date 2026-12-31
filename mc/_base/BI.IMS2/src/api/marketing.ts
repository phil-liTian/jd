import request from '@/utils/request'

export function getCategoryList(data) {
  return request({
    url: '/api/ims/marketingPlanGroup/getCategoryList',
    method: 'post',
    data,
    extraData: { showLoading: false },
  })
}

// 新增修改分类
export function addOrEditCategory(data) {
  return request({
    url: '/api/ims/marketingPlanGroup/addOrEditCategory',
    method: 'post',
    data,
  })
}

// 删除分类
export function deleteCategory(data) {
  return request({
    url: '/api/ims/marketingPlanGroup/deleteCategory',
    method: 'post',
    data,
  })
}

// 获取计划列表
export function getPlanGroupList(data) {
  return request({
    url: '/api/ims/marketingPlanGroup/getPlanGroupList',
    method: 'post',
    data,
    extraData: { showLoading: false },
  })
}

//  获取计划详情
export function getPlanGroupDetail(data) {
  return request({
    url: '/api/ims/marketingPlanGroup/getPlanGroupDetail',
    method: 'post',
    data,
  })
}

//  新增,修改计划
export function addOrEditPlan(data) {
  return request({
    url: '/api/ims/marketingPlanGroup/addOrEditPlan',
    method: 'post',
    data,
  })
}

//  删除计划
export function deletePlan(data) {
  return request({
    url: '/api/ims/marketingPlanGroup/deletePlan',
    method: 'post',
    data,
  })
}

// 获取计划模板列表
export function getPlanTemplateList(data) {
  return request({
    url: '/api/ims/marketingPlanGroup/getPlanTemplateList',
    method: 'post',
    data,
    extraData: { showLoading: false },
  })
}

// 保存计划模板
export function savePlanTemplate(data) {
  return request({
    url: '/api/ims/marketingPlanGroup/savePlanTemplate',
    method: 'post',
    data,
  })
}
// 删除计划模板
export function deletePlanTemplate(data) {
  return request({
    url: '/api/ims/marketingPlanGroup/deletePlanTemplate',
    method: 'post',
    data,
  })
}

// 获取标签
export function getTagList() {
  return request({
    url: '/api/ims/marketingPlanGroup/getTagList',
    method: 'get',
  })
}

// 查询标签人数
export function queryTargetTagsCount(data) {
  return request({
    url: '/api/ims/marketingPlanGroup/queryTargetTagsCount',
    method: 'post',
    data,
    extraData: { showLoading: false },
  })
}

// 获取属性数据
export function getMarketingEventData() {
  return request({
    url: '/api/ims/marketingPlanGroup/getMarketingEventData',
    method: 'get',
    extraData: { showLoading: false },
  })
}

// 模糊查询
export function postMEPropOptions(data: any) {
  return request({
    url: '/api/ims/marketingPlanGroup/GetMEPropOptions',
    method: 'post',
    data,
    extraData: { showLoading: false },
  })
}

// 模糊查询检测
export function checkMEPropOptions(data: any) {
  return request({
    url: '/api/ims/marketingPlanGroup/CheckMEPropOptions',
    method: 'post',
    data,
    extraData: { showLoading: false },
  })
}


// 事件规则数据
export function getMarketingEventSunUIData(params: any) {
  return request({
    url: '/api/ims/marketingPlanGroup/getEventSumUIData',
    method: 'get',
    params,
  })
}

// 获取计划ID
export function getNextPlanID() {
  return request({
    url: '/api/ims/marketingPlanGroup/getNextPlanID',
    method: 'get',
  })
}

// 营销事件管理

// 事件分类列表
export function getEventTypeList() {
  return request({
    url: '/api/ims/eventConfig/getEventTypeList',
    method: 'get',
    extraData: { showLoading: false },
  })
}

// 根据分类和关键字查询事件列表
export function getEventListByType(data: any) {
  return request({
    url: '/api/ims/eventConfig/getEventListByType',
    method: 'post',
    data,
  })
}

// 查询营销事件配置列表
export function getEventConfigPageList(data: any) {
  return request({
    url: '/api/ims/eventConfig/getEventConfigPageList',
    method: 'post',
    data,
    extraData: { showLoading: false },
  })
}

// 查询营销事件详情(编辑&复制)
export function getEventConfig(data: any) {
  return request({
    url: '/api/ims/eventConfig/getEventConfig',
    method: 'post',
    data,
  })
}

// 保存营销事件详情、累计详情
export function saveEventConfigAndExtendsJsonData(data: any) {
  return request({
    url: '/api/ims/eventConfig/saveEventConfigAndExtendsJsonData',
    method: 'post',
    data,
  })
}

// 保存营销事件详情、累计详情
export function saveEventConfig(data: any) {
  return request({
    url: '/api/ims/eventConfig/saveEventConfig',
    method: 'post',
    data,
  })
}

// 事件属性字段字典
export function getEventPropDict(params: any) {
  return request({
    url: '/api/ims/eventConfig/getEventPropDict',
    method: 'post',
    params,
  })
}

// 保存事件属性字段字典
export function saveEventPropDict(data: any) {
  return request({
    url: '/api/ims/eventConfig/saveEventPropDict',
    method: 'post',
    data,
  })
}

// 隐藏和展示字段字典
export function deleteOrRecoverEventConfigs(data: any) {
  return request({
    url: '/api/ims/eventConfig/deleteOrRecoverEventConfigs',
    method: 'post',
    data,
  })
}

// 根据分类和关键字查询事件列表
export function getMedalOptions(params: any) {
  return request({
    url: '/api/ims/marketingPlanGroup/getMedalOptions',
    method: 'get',
    params,
  })
}

// 立即推送
export function executeMPlan(data: any) {
  return request({
    url: '/api/ims/marketingPlanGroup/executeMPlan',
    method: 'post',
    data,
  })
}

// 立即停止
export function endMPlan(data: any) {
  return request({
    url: '/api/ims/marketingPlanGroup/endPlan',
    method: 'post',
    data,
  })
}

// 批量修改计划分类
export function updatePlanCategory(data: any) {
  return request({
    url: '/api/ims/marketingPlanGroup/updatePlanCategory',
    method: 'post',
    data,
  })
}

// 创建副本 (复制计划详情)
export function copyPlanGroupDetail(data: any) {
  return request({
    url: '/api/ims/marketingPlanGroup/copyPlanGroupDetail',
    method: 'post',
    data,
  })
}

// 使用模板（获取模板详情）
export function planTemplateDetail(params: any) {
  return request({
    url: '/api/ims/marketingPlanGroup/getPlanTemplateDetail',
    method: 'get',
    params,
  })
}

// 启用禁用自动营销计划
export function enableAutoPlan(data: any) {
  return request({
    url: '/api/ims/marketingPlanGroup/enableAutoPlan',
    method: 'post',
    data,
  })
}

// 营销统计-各节点
export function getGuidsSummary(data: any) {
  return request({
    url: '/api/ims/marketingPlanGroup/getGuidsSummary',
    method: 'post',
    data,
    extraData: { showLoading: false },
  })
}

// 券相关操作

// 添加券
export function addCoupon(data: any) {
  return request({
    url: '/api/ims/marketingPlanGroup/addCoupon',
    method: 'post',
    data,
  })
}

// 删除券
export function deleteCoupons(data: any) {
  return request({
    url: '/api/ims/marketingPlanGroup/deleteCoupons',
    method: 'post',
    data,
  })
}

// 移动券
export function moveCoupons(data: any) {
  return request({
    url: '/api/ims/marketingPlanGroup/moveCoupons',
    method: 'post',
    data,
  })
}

// 更改每人发券张数
export function putCoupons(data: any) {
  return request({
    url: '/api/ims/marketingPlanGroup/putCoupons',
    method: 'post',
    data,
  })
}

// 更改发券规则
export function ruleCoupons(data: any) {
  return request({
    url: '/api/ims/marketingPlanGroup/ruleCoupons',
    method: 'post',
    data,
  })
}

// 更新券 （剩余量）
export function updateCoupons(data: any) {
  return request({
    url: '/api/ims/marketingPlanGroup/updateCoupons',
    method: 'post',
    data,
  })
}

// 更新券 随机发放概率
export function updateCouponsWeight(data: any) {
  return request({
    url: '/api/ims/marketingPlanGroup/updateCouponsWeight',
    method: 'post',
    data,
  })
}

// 修改券库存预警值
export function preservationWar(data: any) {
  return request({
    url: '/api/ims/marketingPlanGroup/preservationWar',
    method: 'post',
    data,
  })
}

// 获取实时库存
export function getCouponsStock(data: any) {
  return request({
    url: '/api/ims/marketingPlanGroup/getCouponsStock',
    method: 'post',
    data,
  })
}

// 获取团购列表
export function getTuanList(params: any) {
  return request({
    url: '/api/ims/marketingPlanGroup/getTuanList',
    method: 'get',
    params,
    extraData: { showLoading: false },
  })
}

// 获取勋章列表
export function getMedalList(params: any) {
  return request({
    url: '/api/ims/marketingPlanGroup/getMedalList',
    method: 'get',
    params,
    extraData: { showLoading: false },
  })
}

// 获取满赠列表
export function getIncentiveList(params: any) {
  return request({
    url: '/api/ims/marketingPlanGroup/getIncentiveList',
    method: 'get',
    params,
    extraData: { showLoading: false },
  })
}
/**
 * 获取营销日志 单次/循环
 * @param params
 * @returns
 */
export function getMarketingLogsList(data: any) {
  return request({
    url: '/api/ims/marketingPlanGroup/timeMarketLogList',
    method: 'post',
    data,
    extraData: { showLoading: false },
  })
}

/**
 * 获取计划摘要信息
 * @param params
 * @returns
 */
export function getMarketingPlanGroupgetPlanBriefInfoList(data: any) {
  return request({
    url: '/api/ims/marketingPlanGroup/getPlanBriefInfo',
    method: 'post',
    data,
    extraData: { showLoading: false },
  })
}
/**
 * 导出资源推送明细
 * @param params
 * @returns
 */
export function exportPushResultDetail(data: any) {
  return request({
    url: '/api/ims/marketingPlanGroup/exportPushResultDetail',
    method: 'post',
    data,
  })
}
/**
 * 券数据接口
 * @param params
 * @returns
 */
export function getCouponSummary(data: any) {
  return request({
    url: '/api/ims/marketingPlanGroup/getCouponSummary',
    method: 'post',
    data,
    extraData: { showLoading: false },
  })
}
/**
 * 营销统计-延展消费分析全览
 * @param params
 * @returns
 */
export function getConsumeExtends(data: any) {
  return request({
    url: '/api/ims/marketingPlanGroup/getConsumeExtends',
    method: 'post',
    data,
    extraData: { showLoading: false },
  })
}
/**
 * 导出发送权益
 * @param params
 * @returns
 */
export function exportSendRights(data: any) {
  return request({
    url: '/api/ims/marketingPlanGroup/exportSendRights',
    method: 'post',
    data,
  })
}
/**
 * 导出发送消息
 * @param params
 * @returns
 */
export function exportSendMsgs(data: any) {
  return request({
    url: '/api/ims/marketingPlanGroup/exportSendMsgs',
    method: 'post',
    data,
  })
}

/**
 * 导出券
 * @param params
 * @returns
 */
export function exportCouponCon(data: any) {
  return request({
    url: '/api/ims/marketingPlanGroup/exportCouponCon',
    method: 'post',
    data,
  })
}
/**
 * 营销统计-权益
 * @param params
 * @returns
 */
export function getEquitySendList(data: any) {
  return request({
    url: '/api/ims/marketingPlanGroup/getSendRightsSummary',
    method: 'post',
    data,
    extraData: { showLoading: false },
  })
}
/**
 * 营销统计-消息
 * @param params
 * @returns
 */
export function getPushMessageList(data: any, url: string) {
  return request({
    url: '/api/ims/marketingPlanGroup/' + url,
    method: 'post',
    data,
    extraData: { showLoading: false },
  })
}
/**
 * 分群列表数据
 * @param params
 * @returns
 */
export function getSegmentList(params: any) {
  return request({
    url: '/api/ims/marketingPlanGroup/getSegmentList',
    method: 'get',
    params,
  })
}
/**
 * 分群查询人数
 * @param params
 * @returns
 */
export function getSegmentCount(params: any) {
  return request({
    url: '/api/ims/marketingPlanGroup/getSegmentCount',
    method: 'get',
    params,
    extraData: { showLoading: false },
  })
}
/**
 * 分群查询人数
 * @param params
 * @returns
 */
export function getSegmentCountWithBlack(data: any) {
  return request({
    url: '/api/ims/marketingPlanGroup/getSegmentCountWithBlack',
    method: 'post',
    data,
    extraData: { showLoading: false },
  })
}
/**
 * 营销计划列表日历格式
 * @param params
 * @returns
 */
export function getMarketingPlanListCanlendarAPI(data: any) {
  return request({
    url: '/api/ims/marketingPlanGroup/getPlanGroupListForCalendar',
    method: 'post',
    data,
    extraData: { showLoading: false },
  })
}
/**
 * 营销统计明细
 * @param params
 * @returns
 */
export function getStatisticsDetailList(data: any) {
  return request({
    url: '/api/ims/marketingPlanGroup/pushResultDetailGetList',
    method: 'post',
    data,
    extraData: { showLoading: false },
  })
}
/**
 * 时间营销
 * @param params
 * @returns
 */
export function getSeeMarketLogListAPI(data: any) {
  return request({
    url: '/api/ims/marketingPlanGroup/seeMarketLogList',
    method: 'post',
    data,
    extraData: { showLoading: false },
  })
}
// 新增运营计划
export function addOrEditNotice(data: any) {
  return request({
    url: '/api/ims/marketingPlanGroup/addOrEditNotice',
    method: 'post',
    data,
  })
}
// 删除运营计划
export function deleteNotice(data: any) {
  return request({
    url: '/api/ims/marketingPlanGroup/deleteNotice',
    method: 'post',
    data,
  })
}
// 启用、禁用运营计划
export function enableNotice(data: any) {
  return request({
    url: '/api/ims/marketingPlanGroup/enableNotice',
    method: 'post',
    data,
  })
}
// 消息2.0 优先获取运营计划ID
export function getNextNoticeID() {
  return request({
    url: '/api/ims/marketingPlanGroup/getNextNoticeID',
    method: 'get',
  })
}
// 运营计划详情
export function getNoticeDetail(data: any) {
  return request({
    url: '/api/ims/marketingPlanGroup/getNoticeDetail',
    method: 'post',
    data,
    extraData: { showLoading: false },
  })
}
//  运营计划列表
export function getNoticeList(data: any) {
  return request({
    url: '/api/ims/marketingPlanGroup/getNoticeList',
    method: 'post',
    data,
    extraData: { showLoading: false },
  })
}
// 运营计划消息
export function getNoticeSendMessageSummary(data: any) {
  return request({
    url: '/api/ims/marketingPlanGroup/getNoticeSendMessageSummary',
    method: 'post',
    data,
    extraData: { showLoading: false },
  })
}
// 运营计划简要信息
export function getNoticeBriefInfo(data: any) {
  return request({
    url: '/api/ims/marketingPlanGroup/getNoticeBriefInfo',
    method: 'post',
    data,
    extraData: { showLoading: false },
  })
}
// 运营计划营销日志
export function seeMarketNoticeLogList(data: any) {
  return request({
    url: '/api/ims/marketingPlanGroup/seeMarketNoticeLogList',
    method: 'post',
    data,
    extraData: { showLoading: false },
  })
}

// 获取模板场景分类列表
export function getPlanTempCategories(params: any) {
  return request({
    url: '/api/ims/marketingPlanGroup/getPlanTempCategories',
    method: 'get',
    params,
    extraData: { showLoading: false },
  })
}

// 计划精简下拉列表
export function getSimplePlanGroupList(data: any) {
  return request({
    url: '/api/ims/marketingPlanGroup/getSimplePlanGroupList',
    method: 'post',
    data,
    extraData: { showLoading: false },
  })
}


// 更新消息组件信息
export function updatePlanMsg(data: any) {
  return request({
    url: '/api/ims/marketingPlanGroup/updatePlanMsg',
    method: 'post',
    data,
    extraData: { showLoading: false },
  })
}

// 用户属性管理

// 获取用户属性配置
export function getUserPropConfig(data: any) {
  return request({
    url: '/api/ims/eventConfig/getUserPropConfig',
    method: 'post',
    data,
    extraData: { showLoading: false },
  })
}

// 获取用户属性集合
export function getUserPropList(data: any) {
  return request({
    url: '/api/ims/eventConfig/getUserPropList',
    method: 'post',
    data,
    extraData: { showLoading: false },
  })
}

 // 保存用户属性字段字典
export function saveUserPropDict(data: any) {
  return request({
    url: '/api/ims/eventConfig/saveUserPropDict',
    method: 'post',
    data,
    extraData: { showLoading: false },
  })
}

 // 获取套餐大礼包列表
export function getGiftBagList(params: any) {
  return request({
    url: '/api/ims/marketingPlanGroup/getGiftBagList',
    method: 'get',
    params,
    extraData: { showLoading: false },
  })
}