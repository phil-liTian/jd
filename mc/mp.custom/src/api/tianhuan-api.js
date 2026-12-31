import { requestV2 as request } from "@/utils/request";
const baseUrl = process.env.VUE_APP_CustomV3;

export function updateRightsSort(data) {
  return request({
    url: baseUrl + "/TH/XingdongRights/UpdateRightsSort",
    method: "post",
    data
  });
}

export function CradBackGroundList(data) {
  return request({
    url: baseUrl + "/TH/CradBackGroundList",
    method: "post",
    data
  });
}

export function SaveCradBackGround(data) {
  return request({
    url: baseUrl + "/TH/SaveCradBackGround",
    method: "post",
    data
  });
}

export function THPreferentialList(data) {
  return request({
    url: baseUrl + "/TH/THPreferentialList",
    method: "post",
    data
  });
}

export function savePreferential(data) {
  return request({
    url: baseUrl + "/TH/savePreferential",
    method: "post",
    data
  });
}

export function delPreferential(data) {
  return request({
    url: baseUrl + "/TH/delPreferential",
    method: "post",
    data
  });
}

export function giftList(data) {
  return request({
    url: baseUrl + "/TH/giftList",
    method: "post",
    data
  });
}

export function saveGift(data) {
  return request({
    url: baseUrl + "/TH/saveGift",
    method: "post",
    data
  });
}

export function delGift(data) {
  return request({
    url: baseUrl + "/TH/delGift",
    method: "post",
    data
  });
}

export function giftType(data) {
  return request({
    url: baseUrl + "/TH/giftType",
    method: "post",
    data
  });
}

export function saveTHGreenActive(data) {
  return request({
    url: baseUrl + "/THGreenActive/saveTHGreenActive",
    method: "post",
    data
  });
}

export function searchTHGreenActiveList(data) {
  return request({
    url: baseUrl + "/THGreenActive/searchTHGreenActiveList",
    method: "post",
    data
  });
}

export function searchTHGreenActive(data) {
  return request({
    url: baseUrl + "/THGreenActive/searchTHGreenActive",
    method: "post",
    data
  });
}

export function changeStatus(data) {
  return request({
    url: baseUrl + "/THGreenActive/changeStatus",
    method: "post",
    data
  });
}

export function GreenActiveRewardlist(data) {
  return request({
    url: baseUrl + "/THGreenActive/GreenActiveRewardlist",
    method: "post",
    data
  });
}

export function GreenCheckPointRecordlist(data) {
  return request({
    url: baseUrl + "/THGreenActive/GreenCheckPointRecordlist",
    method: "post",
    data
  });
}

//全民惠
export function getActivityCategoryPageList(data) {
  return request({
    url: baseUrl + "/TH/NationalCoupon/GetActivityCategoryPageList",
    method: "post",
    data
  });
}

export function updateActivityCategory(data) {
  return request({
    url: baseUrl + "/TH/NationalCoupon/UpdateActivityCategory",
    method: "post",
    data
  });
}

export function updateActivityCategoryStatus(data) {
  return request({
    url: baseUrl + "/TH/NationalCoupon/UpdateActivityCategoryStatus",
    method: "post",
    data
  });
}

export function getActivityPageList(data) {
  return request({
    url: baseUrl + "/TH/NationalCoupon/GetActivityPageList",
    method: "post",
    data
  });
}

export function updateActivity(data) {
  return request({
    url: baseUrl + "/TH/NationalCoupon/UpdateActivity",
    method: "post",
    data
  });
}

export function updateActivityStatus(data) {
  return request({
    url: baseUrl + "/TH/NationalCoupon/UpdateActivityStatus",
    method: "post",
    data
  });
}

export function getActivity(data) {
  return request({
    url: baseUrl + "/TH/NationalCoupon/GetActivity",
    method: "post",
    data
  });
}


export function getMallBITag(data) {
  return request({
    url: baseUrl + "/TH/NationalCoupon/GetMallBITag",
    method: "post",
    data
  });
}

export function getNationalCategoryBanner(data) {
  return request({
    url: baseUrl + "/TH/NationalCoupon/GetNationalCategoryBanner",
    method: "post",
    data
  });
}

export function updateNationalCategoryBanner(data) {
  return request({
    url: baseUrl + "/TH/NationalCoupon/UpdateNationalCategoryBanner",
    method: "post",
    data
  });
}

export function updateCategoryBannerStatus(data) {
  return request({
    url: baseUrl + "/TH/NationalCoupon/UpdateCategoryBannerStatus",
    method: "post",
    data
  });
}

export function getNationalActivityPutList(data) {
  return request({
    url: baseUrl + "/TH/NationalCoupon/GetNationalActivityPutList",
    method: "post",
    data
  });
}

export function activityPut(data) {
  return request({
    url: baseUrl + "/TH/NationalCoupon/ActivityPut",
    method: "post",
    data
  });
}

export function getActivitySelectPageList(data) {
  return request({
    url: baseUrl + "/TH/NationalCoupon/GetActivitySelectPageList",
    method: "post",
    data
  });
}

export function updateActivityPutStatus(data) {
  return request({
    url: baseUrl + "/TH/NationalCoupon/UpdateActivityPutStatus",
    method: "post",
    data
  });
}

export function getCategory(data) {
  return request({
    url: baseUrl + "/TH/NationalCoupon/GetCategory",
    method: "post",
    data
  });
}

export function updateStockCount(data){
  return request({
    url: baseUrl + "/TH/NationalCoupon/UpdateStockCount",
    method: "post",
    data
  });
}



export function updateBonus(data){
  return request({
    url: baseUrl + "/TH/NationalCoupon/UpdateBonus",
    method: "post",
    data
  });
}

export function updateRankCount(data){
   return request({
    url: baseUrl + "/TH/NationalCoupon/UpdateRankCount",
    method: "post",
    data
  });
}

export function getExchangeRecordPageList(data){
   return request({
    url: baseUrl + "/TH/NationalCoupon/GetExchangeRecordPageList",
    method: "post",
    data
  });
}

export function getExchangeRecordLogs(data){
   return request({
    url: baseUrl + "/TH/NationalCoupon/GetExchangeRecordLogs",
    method: "post",
    data
  });
}

export function getImportRecordPageList(data){
   return request({
    url: baseUrl + "/TH/NationalCoupon/GetImportRecordPageList",
    method: "post",
    data
  });
}

export function getStockRulePageList(data){
   return request({
    url: baseUrl + "/TH/NationalCoupon/GetStockRulePageList",
    method: "post",
    data
  });
}

export function getStockRule(data){
   return request({
    url: baseUrl + "/TH/NationalCoupon/GetStockRule",
    method: "post",
    data
  });
}


export function updateStockRule(data){
   return request({
    url: baseUrl + "/TH/NationalCoupon/UpdateStockRule",
    method: "post",
    data
  });
}

export function updateStockRuleStatus(data){
   return request({
    url: baseUrl + "/TH/NationalCoupon/UpdateStockRuleStatus",
    method: "post",
    data
  });
}

export function updateRemainStockCount(data){
 return request({
    url: baseUrl + "/TH/NationalCoupon/UpdateRemainStockCount",
    method: "post",
    data
  });

}

export function getXingdongActivityPageList(data){
 return request({
    url: baseUrl + "/TH/Xingdong/GetActivityPageList",
    method: "post",
    data
  });
}

export function getSelectXingdongActivityList(data){
   return request({
    url: baseUrl + "/TH/Xingdong/GetSelectActivityList",
    method: "post",
    data
  });
}

export function getXingdongActivity(data){
 return request({
    url: baseUrl + "/TH/Xingdong/GetActivity",
    method: "post",
    data
  });
}


export function updateXingdongActivity(data){
 return request({
    url: baseUrl + "/TH/Xingdong/updateActivity",
    method: "post",
    data
  });
}

export function getMedalListByMallID(data){
 return request({
    url: baseUrl + "/TH/Xingdong/GetMedalListByMallID",
    method: "post",
    data
  });
}

export function getXingdongRightsCategoryPageList(data){
  return request({
    url: baseUrl + "/TH/Xingdong/GetRightsCategoryPageList",
    method: "post",
    data
  });
}

export function updateXingdongRightsCategory(data){
  return request({
    url: baseUrl + "/TH/Xingdong/UpdateRightsCategory",
    method: "post",
    data
  });
}

export function getXingdongRightsCategory(data){
 return request({
    url: baseUrl + "/TH/Xingdong/GetRightsCategory",
    method: "post",
    data
  });
}

export function updateXingdongRightsCategoryStatus(data){
   return request({
    url: baseUrl + "/TH/Xingdong/UpdateRightsCategoryStatus",
    method: "post",
    data
  });
}

export function getXingdongRightsPageList(data){
 return request({
    url: baseUrl + "/TH/Xingdong/GetRightsPageList",
    method: "post",
    data
  });
}

export function updateXingdongRights(data){
 return request({
    url: baseUrl + "/TH/Xingdong/UpdateRights",
    method: "post",
    data
  });
}

export function updateXingdongActivityStatus(data){
 return request({
    url: baseUrl + "/TH/Xingdong/UpdateActivityStatus",
    method: "post",
    data
  });
}

export function updateXingdongRightsCategoryRank(data){
  return request({
    url: baseUrl + "/TH/Xingdong/UpdateRightsCategoryRank",
    method: "post",
    data
  });
}

export function updateXingdongRightsStatus(data){
    return request({
    url: baseUrl + "/TH/Xingdong/updateRightsStatus",
    method: "post",
    data
  });
}

/**
 * 获取型动计划兑换记录列表
 * @param data 入参
 * @return 兑换记录列表
 */
export function getXingdongExchangeRecordPageList(data) {
  return request({
    url: baseUrl + "/TH/Xingdong/GetExchangeRecordPageList",
    method: "post",
    data
  });
}

/**
 * 获取型动计划兑换记录日志
 * @param data 入参
 * @return 兑换记录日志
 */
export function getXingdongExchangeRecordLogs(data) {
  return request({
    url: baseUrl + "/TH/Xingdong/GetExchangeRecordLogs",
    method: "post",
    data
  });
}

/**
 * 获取型动计划权益详情
 */
export function getXingdongRights(data) {
  return request({
    url: baseUrl + "/TH/Xingdong/GetRights",
    method: "post",
    data
  });
}

/**
 * 修改权益投放量
 * @param data 修改权益投放量请求参数
 * @return 修改结果
 */
export function updateXingdongRightsStockCount(data) {
  return request({
    url: baseUrl + "/TH/Xingdong/UpdateRightsStockCount",
    method: "post",
    data
  });
}

export function updateXingdongRightsRank(data){
  return request({
    url: baseUrl + "/TH/Xingdong/UpdateRightsRank",
    method: "post",
    data
  });
}