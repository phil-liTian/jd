import { request } from "@/utils/request";
import { e, exp } from "mathjs/lib/entry/pureFunctionsAny.generated";
import { fn } from "moment";
const baseUrl = process.env.VUE_APP_CustomV3;

export function getRelegationRecord(data) {
  return request({
    url: baseUrl + "/XTD/getRelegationRecord",
    data
  });
}

export function addRelegationRecord(data) {
  return request({
    url: baseUrl + "/xtd/addRelegationRecord",
    data
  });
}

export function submitApprovalVoucher(data) {
  return request({
    url: baseUrl + "/xtd/submitApprovalVoucher",
    data
  });
}

export function executeRelegation(data) {
  return request({
    url: baseUrl + "/xtd/executeRelegation",
    data
  });
}

export function getRelegationRecordLogs(data) {
  return request({
    url: baseUrl + "/xtd/getRelegationRecordLogs",
    data
  });
}

export function getRelegationDetailed(data) {
  return request({
    url: baseUrl + "/XTD/getRelegationDetailed",
    data
  });
}

export function batchUpdateMemberCardLevel(data) {
  return request({
    url: baseUrl + "/XTD/BatchUpdateMemberCardLevel",
    data
  });
}

export function executeBatchUpdateMemberCardLevel(data) {
  return request({
    url: baseUrl + "/XTD/ExecuteBatchUpdateMemberCardLevel",
    data
  });
}

export function getUpdateCardLevelRecord(data) {
  return request({
    url: baseUrl + "/XTD/GetUpdateCardLevelRecord",
    data
  });
}

export function getUpdateCardLevelRecordLogs(data) {
  return request({
    url: baseUrl + "/XTD/GetUpdateCardLevelRecordLogs",
    data
  });
}

export function getMemberCardConfig(data) {
  return request({
    url: baseUrl + "/XTD/GetMemberCardConfig",
    data
  });
}

export function getAllMemberTag(data) {
  return request({
    url: baseUrl + "/XTD/GetAllMemberTag",
    data
  });
}

export function updateMemberCardLevel(data) {
  return request({
    url: baseUrl + "/XTD/UpdateMemberCardLevel",
    data
  });
}

export function getDonationProjectList(data) {
  return request({
    url: baseUrl + "/XTD/GreenIntegral/GetDonationProjectList",
    data
  });
}

export function updateDonationProject(data) {
  debugger;
  return request({
    url: baseUrl + "/XTD/GreenIntegral/UpdateDonationProject",
    data
  });
}

export function getDonationProject(data) {
  return request({
    url: baseUrl + "/XTD/GreenIntegral/GetDonationProject",
    data
  });
}

export function getConventionShopList(data) {
  return request({
    url: baseUrl + "/XTD/GreenIntegral/GetConventionShopList",
    data
  });
}

export function addGreenConventionShop(data) {
  return request({
    url: baseUrl + "/XTD/GreenIntegral/addGreenConventionShop",
    data
  });
}

export function updateGreenConventionShopStatus(data) {
  return request({
    url: baseUrl + "/XTD/GreenIntegral/UpdateGreenConventionShopStatus",
    data
  });
}

export function getGreenConventionShop(data) {
  return request({
    url: baseUrl + "/XTD/GreenIntegral/GetGreenConventionShop",
    data
  });
}

export function updateGreenConventionShop(data) {
  return request({
    url: baseUrl + "/XTD/GreenIntegral/UpdateGreenConventionShop",
    data
  });
}

export function updateGreenComponentConfig(data) {
  return request({
    url: baseUrl + "/XTD/GreenIntegral/UpdateGreenComponentConfig",
    data
  });
}

export function getGreenComponentConfig(data) {
  return request({
    url: baseUrl + "/XTD/GreenIntegral/GetGreenComponentConfig",
    data
  });
}

export function updateGreenIntegralExchangeRule(data) {
  return request({
    url: baseUrl + "/XTD/GreenIntegral/UpdateGreenIntegralExchangeRule",
    data
  });
}

export function getGreenIntegralExchangeRule(data) {
  return request({
    url: baseUrl + "/XTD/GreenIntegral/GetGreenIntegralExchangeRule",
    data
  });
}

export function getGreenIntegralRuleList(data) {
  return request({
    url: baseUrl + "/XTD/GreenIntegral/GetGreenIntegralRuleList",
    data
  });
}

export function getGreenIntegralRule(data) {
  return request({
    url: baseUrl + "/XTD/GreenIntegral/GetGreenIntegralRule",
    data
  });
}

export function updateGreenIntegralRule(data) {
  return request({
    url: baseUrl + "/XTD/GreenIntegral/UpdateGreenIntegralRule",
    data
  });
}

export function getMallCategoryList(data) {
  return request({
    url: baseUrl + "/XTD/getMallCategoryList",
    data
  });
}

export function updateGreenIntegralRuleStatus(data) {
  return request({
    url: baseUrl + "/XTD/GreenIntegral/UpdateGreenIntegralRuleStatus",
    data
  });
}

export function updateDonationProjectStatus(data) {
  return request({
    url: baseUrl + "/XTD/GreenIntegral/UpdateDonationProjectStatus",
    data
  });
}

export function getDonationRecordList(data) {
  return request({
    url: baseUrl + "/XTD/GreenIntegral/GetDonationRecordList",
    data
  });
}

export function getUserConsumeRecord(data) {
  return request({
    url: baseUrl + "/XTD/GreenIntegral/GetUserConsumeRecord",
    data
  });
}

export function getGreenIntegralChangeRecord(data) {
  return request({
    url: baseUrl + "/XTD/GreenIntegral/GetGreenIntegralChangeRecord",
    data
  });
}

export function getGreenConventionShopIds(data) {
  return request({
    url: baseUrl + "/XTD/GreenIntegral/GetGreenConventionShopIds",
    data
  });
}

export function getGreenIntegralRuleShops(data) {
  return request({
    url: baseUrl + "/XTD/GreenIntegral/GetGreenIntegralRuleShops",
    data
  });
}

export function getGreenIntegralRuleCommercialTypes(data) {
  return request({
    url: baseUrl + "/XTD/GreenIntegral/GetGreenIntegralRuleCommercialTypes",
    data
  });
}

export function getGreenMemberQuestList(data) {
  return request({
    url: baseUrl + "/XTD/GreenIntegral/GetGreenMemberQuestList",
    data
  });
}

export function getGreenMemberQuest(data) {
  return request({
    url: baseUrl + "/XTD/GreenIntegral/GetGreenMemberQuest",
    data
  });
}

export function updateGreenMemberQuest(data) {
  return request({
    url: baseUrl + "/XTD/GreenIntegral/UpdateGreenMemberQuest",
    data
  });
}

export function updateGreenMemberQuestStatus(data) {
  return request({
    url: baseUrl + "/XTD/GreenIntegral/UpdateGreenMemberQuestStatus",
    data
  });
}

export function getGreenMemberQuestRecord(data) {
  return request({
    url: baseUrl + "/XTD/GreenIntegral/GetGreenMemberQuestRecord",
    data
  });
}

export function getAmountExchangeRule(data) {
  return request({
    url: baseUrl + "/XTD/GreenIntegral/GetAmountExchangeRule",
    data
  });
}

export function updateAmountExchangeRule(data) {
  return request({
    url: baseUrl + "/XTD/GreenIntegral/UpdateAmountExchangeRule",
    data
  });
}

export function getInviteNewConfig(data) {
  return request({
    url: baseUrl + "/XTD/StyleInviteNew/GetInviteNewConfig",
    data
  });
}

export function updateInviteNewConfig(data) {
  return request({
    url: baseUrl + "/XTD/StyleInviteNew/UpdateInviteNewConfig",
    data
  });
}

export function getInviteNewActivityList(data) {
  return request({
    url: baseUrl + "/XTD/StyleInviteNew/GetInviteNewActivityList",
    data
  });
}

export function updateInviteNewActivity(data) {
  return request({
    url: baseUrl + "/XTD/StyleInviteNew/UpdateInviteNewActivity",
    data
  });
}

export function updateInviteNewActivityStatus(data) {
  return request({
    url: baseUrl + "/XTD/StyleInviteNew/UpdateInviteNewActivityStatus",
    data
  });
}

export function getInviteNewActivity(data) {
  return request({
    url: baseUrl + "/XTD/StyleInviteNew/GetInviteNewActivity",
    data
  });
}

export function getInviteNewActivityCouponList(data) {
  return request({
    url: baseUrl + "/XTD/StyleInviteNew/GetInviteNewActivityCouponList",
    data
  });
}

export function updateInviteNewActivityCoupon(data) {
  return request({
    url: baseUrl + "/XTD/StyleInviteNew/UpdateInviteNewActivityCoupon",
    data
  });
}

export function addInviteNewActivityCoupon(data) {
  return request({
    url: baseUrl + "/XTD/StyleInviteNew/AddInviteNewActivityCoupon",
    data
  });
}

export function getShopInfo(data) {
  return request({
    url: baseUrl + "/XTD/StyleInviteNew/GetShopInfo",
    data
  });
}

export function getInviteNewActivityCoupon(data) {
  return request({
    url: baseUrl + "/XTD/StyleInviteNew/GetInviteNewActivityCoupon",
    data
  });
}

export function updateInviteNewActivityCouponStatus(data) {
  return request({
    url: baseUrl + "/XTD/StyleInviteNew/UpdateInviteNewActivityCouponStatus",
    data
  });
}

export function getInviteNewRecordList(data) {
  return request({
    url: baseUrl + "/XTD/StyleInviteNew/GetInviteNewRecordList",
    data
  });
}

export function exportGreenIntegralChangeRecord(data) {
  return request({
    url: baseUrl + "/XTD/GreenIntegral/Export/GreenIntegralChangeRecord",
    data
  });
}

export function getGreenUserPage(data) {
  return request({
    url: baseUrl + "/XTD/GreenIntegral/GetGreenUserPage",
    data
  });
}

export function getGreenUser(data) {
  return request({
    url: baseUrl + "/XTD/GreenIntegral/GetGreenUser",
    data
  });
}

export function modifyIntegral(data) {
  return request({
    url: baseUrl + "/XTD/GreenIntegral/modify",
    data
  });
}

export function importEmployee(data) {
  return request({
    url: baseUrl + "/XTD/Employee/Import",
    data
  });
}

export function getEmployeePage(data) {
  return request({
    url: baseUrl + "/XTD/Employee/GetEmployeePage",
    data
  });
}

export function getEmployeeReceiveCouponRecordPage(data) {
  return request({
    url: baseUrl + "/XTD/Employee/GetEmployeeReceiveCouponRecordPage",
    data
  });
}

export function deleteEmployee(data) {
  return request({
    url: baseUrl + "/XTD/Employee/Delete",
    data
  });
}

export function GetActivityRecordList(data) {
  return request({
    url: baseUrl + "/XTD/LangTing/GetActivityRecordList",
    data
  });
}

//创智天地  商户落位
/** 查看地图配置 */
export function GetMerchantMapConfig(data) {
  return request({
    url: baseUrl + "/CZTD/GetMerchantMapConfig",
    data
  });
}
/** 保存地图配置 */
export function SaveMerchantMapConfig(data) {
  return request({
    url: baseUrl + "/CZTD/SaveMerchantMapConfig",
    data
  });
}
/** 查询商户配置 */
export function GetMerchantPositionList(data) {
  return request({
    url: baseUrl + "/CZTD/GetMerchantPositionList",
    data
  });
}
/** 查询商户配置详情 */
export function GetMerchantPositionDetail(data) {
  return request({
    url: baseUrl + "/CZTD/GetMerchantPositionDetail",
    data
  });
}
/** 修改商户配置状态 */
export function ChangeMerchantPositionStatus(data) {
  return request({
    url: baseUrl + "/CZTD/ChangeMerchantPositionStatus",
    data
  });
}
/** 保存商户配置 */
export function SaveMerchantPositionDetail(data) {
  return request({
    url: baseUrl + "/CZTD/SaveMerchantPositionDetail",
    data
  });
}

/** ==================== 新天地-服务管理 ==================== */
/** 查询服务分类列表 */
export function getXtdServiceList(data) {
  return request({
    url: baseUrl + "/XTD/Service/GetServiceList",
    data
  });
}
/** 查询服务列表 */
export function getXtdSubServiceList(data) {
  return request({
    url: baseUrl + "/XTD/Service/GetSubServiceList",
    data
  });
}
/** 新建/编辑服务分类 */
export function saveXtdService(data) {
  return request({
    url: baseUrl + "/XTD/Service/SaveService",
    data
  });
}
/** 新建/编辑服务 */
export function saveXtdSubService(data) {
  return request({
    url: baseUrl + "/XTD/Service/SaveSubService",
    data
  });
}
/** 删除服务 */
export function deleteXtdService(data) {
  return request({
    url: baseUrl + "/XTD/Service/DeleteService",
    data
  });
}
/** 切换服务启用/禁用 */
export function changeXtdServiceStatus(data) {
  return request({
    url: baseUrl + "/XTD/Service/ChangeServiceStatus",
    data
  });
}
/** 切换服务分类"置顶横图" */
export function changeXtdServiceTop(data) {
  return request({
    url: baseUrl + "/XTD/Service/ChangeServiceTop",
    data
  });
}
/** 拖拽排序 */
export function sortXtdService(data) {
  return request({
    url: baseUrl + "/XTD/Service/SortService",
    data
  });
}
/** 单独修改权重（sortOrder） */
export function updateXtdServiceSortOrder(data) {
  return request({
    url: baseUrl + "/XTD/Service/UpdateSortOrder",
    data
  });
}

// 绑定车牌相关API
export function getXtdBindCarList(data) {
  return request({
    url: baseUrl + "/XTD/BindCar/GetBindCarList",
    data
  });
}

export function xtdBindCar(data) {
  console.log(data, "data");
  return request({
    url: baseUrl + "/XTD/BindCar/Bind",
    data
  });
}

export function xtdUnBindCar(data) {
  return request({
    url: baseUrl + "/XTD/BindCar/Unbind",
    data
  });
}

export function getXtdBindCarSetting(data) {
  return request({
    url: baseUrl + "/XTD/BindCar/GetSetting",
    data
  });
}

export function updateXtdBindCarSetting(data) {
  return request({
    url: baseUrl + "/XTD/BindCar/UpdateSetting",
    data
  });
}

export function getAuditRecordPageList(data) {
  return request({
    url: baseUrl + "/XTD/HJ/GetAuditRecordPageList",
    data
  });
}

export function updateAuditRecord(data) {
  return request({
    url: baseUrl + "/XTD/HJ/UpdateAuditRecord",
    data
  });
}

// XTD 内容管理 - 内容配置 CRUD
export function saveContentConfig(data) {
  return request({
    url: baseUrl + "/XTD/ContentConfig/Save",
    data
  });
}

export function getContentConfigList(data) {
  return request({
    url: baseUrl + "/XTD/ContentConfig/GetList",
    data
  });
}

export function getContentConfig(data) {
  return request({
    url: baseUrl + "/XTD/ContentConfig/Get",
    data
  });
}

export function deleteContentConfig(data) {
  return request({
    url: baseUrl + "/XTD/ContentConfig/Delete",
    data
  });
}

// XTD 内容管理 - 二级分类列表（文章二级分类）
export function getSubCategoryList(data) {
  return request({
    url: baseUrl + "/XTD/Article/GetSubCategoryList",
    data
  });
}

// 车场首页配置
export function updateParkHomeConfig(data) {
  return request({
    url: baseUrl + "/XTD/UpdateParkHomeConfig",
    data
  });
}

export function getParkHomeConfig(data) {
  return request({
    url: baseUrl + "/XTD/GetParkHomeConfig",
    data
  });
}

// 社区巴士配置（C端可按商场查询）
export function getCommunityBusConfig(data) {
  return request({
    url: baseUrl + "/XTD/GetCommunityBusConfig",
    data
  });
}

export function updateCommunityBusConfig(data) {
  return request({
    url: baseUrl + "/XTD/UpdateCommunityBusConfig",
    data
  });
}

// 商户定制相关API
export function getShopExtraFieldPageList(data) {
  return request({
    url: baseUrl + "/XTD/Shop/GetShopExtraFieldPageList",
    data
  });
}

export function getShopExtraField(data) {
  return request({
    url: baseUrl + "/XTD/Shop/GetShopExtraField",
    data
  });
}

export function updateShopExtraField(data) {
  return request({
    url: baseUrl + "/XTD/Shop/UpdateShopExtraField",
    data
  });
}

export function deleteShopExtraField(data) {
  return request({
    url: baseUrl + "/XTD/Shop/DeleteShopExtraField",
    data
  });
}

// 批量导入商户品牌Banner图片（zip）
export function importBrandBannerImages(data) {
  return request({
    url: baseUrl + "/XTD/Shop/ImportBrandBannerImages",
    data
  });
}

// 批量导入商户推荐菜（zip）
export function importRecommendDishes(data) {
  return request({
    url: baseUrl + "/XTD/Shop/ImportRecommendDishes",
    data
  });
}

// 批量导入商户餐饮标签（zip）
export function importCateringTags(data) {
  return request({
    url: baseUrl + "/XTD/Shop/ImportCateringTags",
    data
  });
}

// 批量导入商户信息 - ShopExtraField（Excel，含开业时间/是否含包厢预定等）
export function importShopExtraField(data) {
  return request({
    url: baseUrl + "/XTD/Shop/ImportShopExtraField",
    data
  });
}

// 同步商户数据
export function syncShopData(data) {
  return request({
    url: baseUrl + "/XTD/Shop/SyncShopData",
    data
  });
}

/** ==================== 鏂板ぉ鍦?鍋滆溅鍦洪厤缃?==================== */
/** 鏌ヨ鍋滆溅鍦洪厤缃垎椤靛垪琛?*/
export function getParkExtendPageList(data) {
  return request({
    url: baseUrl + "/XTD/Park/GetParkExtendPageList",
    data
  });
}
/** 鑾峰彇鍋滆溅鍦洪厤缃鎯?*/
export function getParkExtend(data) {
  return request({
    url: baseUrl + "/XTD/Park/GetParkExtend",
    data
  });
}
/** 鏂板鎴栫紪杈戝仠杞﹀満閰嶇疆 */
export function saveParkExtend(data) {
  return request({
    url: baseUrl + "/XTD/Park/SaveParkExtend",
    data
  });
}
/** 璋冩暣鍋滆溅鍦虹姸鎬侊紙鍚敤/绂佺敤锛?*/
export function updateParkExtendStatus(data) {
  return request({
    url: baseUrl + "/XTD/Park/UpdateParkExtendStatus",
    data
  });
}

/** ==================== 一级业态分类管理 ==================== */
/** 获取一级业态分类列表（含商户数量与增值服务清单） */
export function getShopCategoryList(data) {
  return request({
    url: baseUrl + "/XTD/Shop/GetShopCategoryList",
    data
  });
}
/** 更新一级业态分类的增值服务清单 */
export function updateShopCategory(data) {
  return request({
    url: baseUrl + "/XTD/Shop/UpdateShopCategory",
    data
  });
}
/** 批量导入一级业态增值服务（Excel） */
export function importShopCategoryValueServices(data) {
  return request({
    url: baseUrl + "/XTD/Shop/ImportShopCategoryValueServices",
    data
  });
}

/** ==================== 住宅积分转化 ==================== */
/** 获取住宅积分转化规则 */
export function getExchangePointsRule(data) {
  return request({
    url: baseUrl + "/XTD/ExchangePoints/ExchangeRuleDetail",
    data
  });
}
/** 更新住宅积分转化规则 */
export function updateExchangePointsRule(data) {
  return request({
    url: baseUrl + "/XTD/ExchangePoints/UpdateExchangeRule",
    data
  });
}
/** 住宅积分转化记录分页查询 */
export function getExchangePointsRecordList(data) {
  return request({
    url: baseUrl + "/XTD/ExchangePoints/ExchangeRecordList",
    data
  });
}
/** 住宅积分转化记录导出 */
export function exportExchangePointsRecord(data) {
  return request({
    url: baseUrl + "/XTD/ExchangePoints/ExchangeRecordExport",
    data
  });
}
