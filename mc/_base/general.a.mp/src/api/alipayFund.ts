import request from '@/utils/request'
const api = '/api/alipaypvc/'

//获取基础配置接口
export function getBasicConfigAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'config/getMallConfig',
    data,
  })
}
//获取高级配置
export function getAdvanceConfigAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'config/getAdvanceConfig',
    data,
  })
}
//新增，编辑基础配置接口
export function basicConfigFixAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'config/saveMallConfig',
    data,
    showLoading: true,
  })
}
//新增，编辑高级配置接口
export function advanceConfigFixAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'config/saveAdvanceConfig',
    data,
    showLoading: true,
  })
}
//获取专用金分类列表
export function getCategoryListAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'category/getCategoryList',
    data,
    showLoading: true,
  })
}
//获取项目启用的专用金分类
export function getCategorysAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'category/getCategorys',
    data,
  })
}
//新增分类
export function addCategoryAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'category/saveCategory',
    data,
    showLoading: true,
  })
}
//修改分类状态
export function fixCategoryStatusAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'category/updateStateCategory',
    data,
    showLoading: true,
  })
}
//修改分类权重名称
export function fixCategoryPropsAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'category/updateCategory',
    data,
    showLoading: true,
  })
}
//获取专用金模板列表
export function getTemplateListAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'fundTemplate/getFundTemplateList',
    data,
    showLoading: true,
  })
}
//删除专用金模板
export function deleteTemplateAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'fundTemplate/delFundTemplate',
    data,
    showLoading: true,
  })
}
//修改模板名称权重
export function fixTemplatePropsAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'fundTemplate/updateFundTemplate',
    data,
  })
}
//修改模板状态
export function fixTemplateStatusAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'fundTemplate/updateStateFundTemplate',
    data,
  })
}
//获取模板
export function getTemplateAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'fundTemplate/getFundTemplate',
    data,
    showLoading: true,
  })
}
//新增/暂存 提交模板
export function saveTemplateAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'fundTemplate/saveFundTemplate',
    data,
    showLoading: true,
  })
}

/**
 * 导出制卡单列表
 */
export function exportGenerateCardListAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'fundTemplate/exportGenerateCardList',
    data,
    hiddenError: true,
  })
}

//获取专用金用户列表
export function getUserWalletListAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'userWallet/getUserWalletList',
    data,
    showLoading: true,
  })
}

//获取最新用户金额
export function getAmountAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'userWallet/getAmount',
    data,
  })
}

//账号信息列表
export function getDetailListAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'userWallet/getDetailList',
    data,
  })
}

//导出专用金用户列表
export function downloadUserWalletListAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'userWallet/downloadUserWalletList',
    data,
    hiddenError: true,
  })
}

//获取专用金明细列表
export function getUserInfoListAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'userInfo/getUserInfoList',
    data,
  })
}

//获取专用金明细
export function getFundDetail(data: any): Promise<unknown> {
  return request({
    url: api + 'userInfo/getFundDetail',
    data,
  })
}

//获取专用金明细消费记录
export function getUserConsumeRecordListAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'userInfo/getUserConsumeRecordList',
    data,
  })
}

//导出专用金明细列表
export function downloadFundUserInfoListAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'userInfo/downloadFundUserInfoList',
    data,
    hiddenError: true,
  })
}

//region 订单相关接口
//订单列表查询接口
export function getOrderList(data: any): Promise<unknown> {
  return request({
    url: api + 'order/getOrderList',
    data,
    showLoading: true,
  })
}
//订单详情接口
export function getOrderDetail(data: any): Promise<unknown> {
  return request({
    url: api + 'order/getBonusDetail',
    data,
  })
}
//订单日志查询接口
export function getOrderLogs(data: any): Promise<unknown> {
  return request({
    url: api + 'order/getOrderLogList',
    data,
  })
}
//订单强制退款校验接口
export function refundCheck(data: any): Promise<unknown> {
  return request({
    url: api + 'order/refundCheck',
    data,
  })
}
//订单强制退款接口
export function refund(data: any): Promise<unknown> {
  return request({
    url: api + 'order/refund',
    data,
  })
}
//订单导出专用金订单列表接口
export function downloadOrderList(data: any): Promise<unknown> {
  return request({
    url: api + 'order/downloadOrderList',
    data,
    hiddenError: true,
  })
}
//endregion
const sys_api = '/api/sysfunction/'

//获取系统跳转组件初始化值得data={resIDList:[186491]}
export function getSysfunctionResListApi(data: any): Promise<unknown> {
  return request({
    url: sys_api + 'GetSysfunctionResList',
    data,
  })
}

//获取系统跳转功能组件得sysfuntionid
export function updateSysfunctionResApi(data: any): Promise<unknown> {
  return request({
    url: sys_api + 'UpdateSysfunctionRes',
    data,
  })
}
/**
 *获取代充商户账号列表
 */
export function getConfigRechargeAccountAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'config/rechargeaccount/getList',
    data,
  })
}
//梯度券增量设置
export function updateCouponPutInApi(data: any): Promise<unknown> {
  return request({
    url: api + 'fundTemplate/updateCouponPutin',
    data,
  })
}
//模板列表奖励重置
export function resetRewardAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'fundTemplate/resetPerUserLimit',
    data,
  })
}
/**
 * 根据rechargeAccount 获取一条代充商户账号
 */
export function getRechargeAccountConfigAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'config/rechargeAccount/getOneById',
    data,
  })
}
/**
 *  查询账号余额
 */
export function getConfigAccountBalaceAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'config/rechargeAccount/getCurrentBalance',
    data,
  })
}
/**
 *  新建/编辑代充商户账号
 */
export function addOrEditorRechargeAccountAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'config/rechargeAccount/saveOne',
    data,
  })
}
/**
 *  授权生成二维码接口
 */
export function userAgreementSignCreateQRCodeAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'config/userAgreementSign',
    data,
  })
}
/**
 *  获取制卡单记录列表
 */
export function getGenerateCardListAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'fundTemplate/getGenerateCardList',
    data,
  })
}
/**
 *  获取制卡单记录列表
 */
export function alipayFundTemplateGetGenerateCardAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'fundTemplate/getGenerateCard',
    data,
  })
}
/**
 *  提交制卡单
 */
export function submitCardGenerateAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'fundTemplate/submitCardGenerate',
    data,
  })
}
/**
 *  查询投放记录
 */
export function getPutInRecordsListAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'putintargetuser/getPutInRecords',
    data,
  })
}
/**
 *  上传投放名单
 */
export function putintargetuserputInAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'putintargetuser/putIn',
    data,
  })
}
/**
 *  基础配置签名成功后会返回url 调用接口
 */
export function alipayAgreementSignNotifyAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'config/alipayAgreementSignNotify',
    data,
  })
}
/**
 * 更新商户代充面值对应库存投入
 */
export function alipayupdateBToCPutInAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'fundTemplate/updateBToCPutIn',
    data,
  })
}
/**
 * 调整商户代充库存时候获取面值详情
 */
export function alipayGetFaceValueInfoAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'fundTemplate/getFaceValueInfo',
    data,
  })
}

/**
 *  实体卡作废时候验证卡是否正确
 */
export function alipayCheckEntryCardStatusAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'order/getCardStatus',
    data,
  })
}
/**
 *  实体卡作废
 */
export function alipayEntryCardCancelAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'order/cancelCard',
    data,
  })
}
/**
 *  实体卡作废记录列表
 */
export function alipayGetCancelRecordListAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'order/getCancelRecordList',
    data,
  })
}
/**
 *  导出实体卡作废记录列表
 */
export function alipaydownloadCancelCardRecordListAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'order/downloadCancelCardRecordList',
    data,
    hiddenError: true,
  })
}
/**
 *  下载卡二维码
 */
export function alipayfundTemplateDownloadQRCdoeAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'fundTemplate/downloadQRCdoe',
    params: data,
    method: 'get',
  })
}
/**
 *  查询账户余额/本模板剩余投放总额
 */
export function alipaygetAccountCurrentBalanceAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'fundTemplate/getAccountCurrentBalance',
    data,
  })
}
/**
 * 获取nfc商户列表
 */
export function alipayGetNFCShopListAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'NFCShop/getNFCShopList',
    data,
  })
}
/**
 * 绑定nfc商户
 */
export function alipayGetBindMpShopInfoAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'NFCShop/bindMpShopInfo',
    data,
  })
}
/**
 * 删除nfc商户
 */
export function alipayDelNFCShopAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'NFCShop/delNFCShop',
    data,
  })
}
/**
 * 导出nfc商户
 */
export function alipayDownloadNFCShopListAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'NFCShop/downloadNFCShopList',
    data,
    hiddenError: true,
  })
}
/**
 * 同步nfc商户信息
 */
export function alipaySyncNFCShopAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'NFCShop/syncNFCShop',
    data,
  })
}
/**
 * 查看日志
 */
export function alipayGetNFCShopLogListAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'NFCShop/getNFCShopLogList',
    data,
  })
}

/**
 * 创建制卡单
 */
export function createCardGenerateAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'fundTemplate/createCardGenerate',
    method: 'POST',
    data,
  })
}

/**
 * x消费记录列表
 */
export function alipayGetUserConsumeRecordListV2API(data: any): Promise<unknown> {
  return request({
    url: api + 'userInfo/getUserConsumeRecordListV2',
    data,
  })
}
/**
 * 导出消费记录列表
 */
export function alipaydownloadFundConsumeListAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'userInfo/downloadFundConsumeList',
    data,
    hiddenError: true,
  })
}
/**
 * 获取专用金项目列表
 */
export function alipayGetFundMallListAPI(data: any): Promise<unknown> {
  return request({
    url: api + '/fundMall/list',
    method: 'POST',
    data,
  })
}

/**
 * 同步专用金项目信息
 */
export function alipaySyncFundMallAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'fundMall/syncFundMall',
    method: 'POST',
    data,
  })
}
/**
 *关联支付宝项目id专用金项目信息
 */
export function alipaycorrelateAPI(data: any): Promise<unknown> {
  return request({
    url: api + '/fundMall/correlate',
    data,
  })
}
/**
 *查询授权成功的列表
 */
 export function alipayGetAuthorizedListAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'config/getAuthorizedList',
    data,
  })
}
/**
 *修改授权主体信息
 */
 export function alipayupdateAuthorizedNameAPI(data: any): Promise<unknown> {
  return request({
    url: api + '/config/updateAuthorizedName',
    data,
  })
}
/**
 *判断项目是否开启集团模板
 */
 export function alipayGetGroupTemplateIsEnabledAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'config/getGroupTemplateIsEnabled',
    data,
  })
}
/**
 *同步专用金项目信息
 */
 export function alipayFundMallSyncFundMallAPI(data: any): Promise<unknown> {
  return request({
    url: api + 'fundMall/syncFundMall',
    data,
  })
}

