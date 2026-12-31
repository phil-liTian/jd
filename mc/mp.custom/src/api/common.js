import { request } from "@/utils/request";
import qs from "qs";

const baseUrl = process.env.VUE_APP_Custom
const baseUrlV3 = process.env.VUE_APP_CustomV3
const VUE_APP_CustomV3 = process.env.VUE_APP_CustomV3

/** 通用定制接口 -- start **/
export function BatchOpenCardList(data) {
    return request({
        url: baseUrl + "/Member/BatchOpenCardList",
        data,
    });
}

export function ProcessOpenCard(data) {
    return request({
        url: baseUrl + "/Member/ProcessOpenCard",
        data,
    });
}

export function OpenCardLogList(data) {
    return request({
        url: baseUrl + "/Member/OpenCardLogList",
        data,
    });
}

export function DeleteOpenCard(data) {
    return request({
        url: baseUrl + "/Member/DeleteOpenCard",
        data,
    });
}

export function TagManageList(data) {
    return request({
        url: baseUrl + "/Member/TagManageList",
        data,
    });
}


export function TagChangeStatus(data) {
    return request({
        url: baseUrl + "/Member/TagChangeStatus",
        data,
    });
}


export function TagSaveOrEdit(data) {
    return request({
        url: baseUrl + "/Member/TagSaveOrEdit",
        data,
    });
}

export function TagDetail(data) {
    return request({
        url: baseUrl + "/Member/TagDetail",
        data,
    });
}

export function SearchTags(data) {
    return request({
        url: baseUrl + "/Member/SearchTags",
        data,
    });
}

export function TagShowConfigSaveOrEdit(data) {
    return request({
        url: baseUrl + "/Member/TagShowConfigSaveOrEdit",
        data,
    });
}

export function ShowConfigDetail(data) {
    return request({
        url: baseUrl + "/Member/ShowConfigDetail",
        data,
    });
}

export function SaveQrSettingConfigExt(data) {
    return request({
        url: baseUrl + "/Member/SaveQrSettingConfigExt",
        data,
    });
}

export function GetQrSettingConfigExt(data) {
    return request({
        url: baseUrl + "/Member/GetQrSettingConfigExt",
        data,
    });
}


export function GetCardTypeList(data) {
    return request({
        url: baseUrl + "/Member/GetCardTypeList",
        data,
    });
}

export function MemberCardConfig(data) {
    return request({
        url: baseUrlV3 + "/Common/MemberCardConfig",
        data,
    });
}
export function getCouponRules(data) {
    return request({
        url: baseUrlV3 + "/common/getCouponRules",
        data,
    });
}
export function searchUser(data) {
    return request({
        url: VUE_APP_CustomV3 + "/Common/searchUser",
        data,
    });
}

/** 通用定制接口 -- end **/

//一级业态
export function getMallCategoryList(data) {
    return request({
        url: baseUrlV3 + "/common/GetMallCategoryList",
        data,
    });
}
export function getMallCategoryListV2(data) {
    return request({
        url: baseUrlV3 + "/common/GetMallCategoryListV2",
        data,
    });
}

export function GetChannelDescriptions(data) {
    return request({
        url: baseUrlV3 + "/TrdChannel/GetChannelDescriptions",
        data,
    });
}

export function updateExchangeRule(data) {
    return request({
        url: baseUrlV3 + "/xgll/updateExchangeRule",
        data,
    });
}

export function GetMallMethodsConfigs(data) {
    return request({
        url: baseUrlV3 + "/TrdChannel/GetMallMethodsConfigs",
        data,
    });
}

export function exchangeRuleDetail(data) {
    return request({
        url: baseUrlV3 + "/xgll/exchangeRuleDetail",
        data,
    });
}

export function GetMallMethodsConfig(data) {
    return request({
        url: baseUrlV3 + "/TrdChannel/GetMallMethodsConfig",
        data,
    });
}

export function EditMallMethodsConfig(data) {
    return request({
        url: baseUrlV3 + "/TrdChannel/EditMallMethodsConfig",
        data,
    });
}

export function DelMallMethodsConfig(data) {
    return request({
        url: baseUrlV3 + "/TrdChannel/DelMallMethodsConfig",
        data,
    });
}

export function exchangeRecordList(data) {
    return request({
        url: baseUrlV3 + "/xgll/exchangeRecordList",
        data,
    });
}

export function exchangeRecordExport(data) {
    return request({
        url: baseUrlV3 + "/xgll/exchangeRecordExport",
        data,
    });
}


//获取积分换礼列表
export function getGiftList(data) {
    return request({
        url: baseUrlV3 + "/Common/GetGiftList",
        data,
    });
}

//获取活动列表
export function getActivityList(data) {
    return request({
        url: baseUrlV3 + "/Common/GetActivityList",
        data,
    });
}

//获取勋章列表
export function getMedalList(data) {
    return request({
        url: baseUrlV3 + "/Common/GetMedalList",
        data,
    });
}

//获取礼品分类
export function getGiftCategoryList(data) {
    return request({
        url: baseUrlV3 + "/Common/GetGiftCategoryList",
        data,
    });
}

//获取电商商品
export function getProductList(data) {
    return request({
        url: baseUrlV3 + "/Common/GetProductList",
        data,
    });
}

//获取电商分类
export function getShoppingParentCategoryList(data) {
    return request({
        url: baseUrlV3 + "/Common/Shopping/GetParentCategoryList",
        data,
    });
}

//获取商场列表
export function getmallList(params) {
    return request({
        url: baseUrlV3 + "/Common/getmallList",
        params,
        method: 'get',
    });
}

export function getCurrentUserMallList(params) {
    return request({
        url: baseUrlV3 + "/Common/getCurrentUserMallList",
        params,
        method: 'get',
    });
}



//来客地图授权
export function laikeMapAuth(params) {
    return request({
        url: baseUrlV3 + "/Common/laikeMapAuth",
        params
    });
}


export function getMedalListByMallID(data) {
    return request({
        url: baseUrlV3 + "/Common/getMedalListByMallID",
        data,
    });
}

//批量调整积分
export function getBonusChangeBatchList(params) {
    return request({
        url: baseUrlV3 + "/Member/getBonusChangeBatchList",
        data: params
    });
}

//批量调整积分
export function importBonusChangeData(params) {
    return request({
        url: baseUrlV3 + "/Member/importBonusChangeData",
        data:params
    });
}

//调整积分记录
export function getBonusChangeRecordList(params) {
    return request({
        url: baseUrlV3 + "/Member/getBonusChangeRecordList",
        data:params
    });
}

export function reChangeBonusChange(params) {
    return request({
        url: baseUrlV3 + "/Member/reChangeBonusChange",
        data:params
    });
}

export function getMemberCardConfig(data){
    return request({
        url: baseUrlV3 + "/Common/GetMemberCardConfig",
        data,
    });
}

export function getCustomPageList(data){
    return request({
        url: "/PageCustomized/GetCustomPageList",
        data,
    });
}

export function getActList(data){
    return request({
        url: "/api/hui/Customized/GetActList",
        data,
    });
}

export function getMallExtentionConfig(data){
    return request({
        url: baseUrlV3 + "/Common/GetMallExtentionConfig",
        data,
    });
}

export function addMallExtentionConfig(data){
    return request({
        url: baseUrlV3 + "/Common/AddMallExtentionConfig",
        data,
    });
}


export function getTuanCategorys(data){
    return request({
        url: baseUrlV3 + "/Common/Tuan/GetCategorys",
        data,
    });
}

// 文章分类（单层）：POST JSON，入参 { ParentID }（MallID 由 request 自动注入），
// 返回 { m:1, d:[{ ID, Title, ParentID }], e }。ParentID=0 取根层，>0 取该父级下子层。
export function getArticleCategoryList(data){
    return request({
        url: baseUrlV3 + "/Common/GetArticleCategoryList",
        data,
    });
}

// 积分换礼分类列表：POST JSON，返回 { d: [{ID, Name, ...}], m, c }
export function getGiftCategoryPageList(data){
    return request({
        url: "/api/gift/GiftCategory/GetCategoryPageList",
        data: Object.assign({ PageIndex: 1, PageSize: 1000 }, data),
    });
}

// 活动/优惠分类树（usedForType: 'Activity' | 'Promotion'）：返回 data[0].children
export function getPromotionCategoryTree(data){
    return request({
        url: "/a/hui/Promotion/GetPromotionCategoryList_JSTree",
        data,
        headers: { "Content-Type": "application/x-www-form-urlencoded" },
        beforeReq(opts) {
            opts.data = qs.stringify(opts.data)
        }
    });
}

export function getMallCardSetting(data){
    return request({
        url: baseUrlV3 + "/Common/MallCardSetting/GetMallCardSetting",
        data,
    });
}

export function getRegionListByParentID(data){
    return request({
        url: baseUrlV3 + "/Common/Region/GetRegionListByParentID",
        data,
    });
}

export function getMemberTagList(data){
    return request({
        url: baseUrlV3 + "/Common/User/GetMemberTagList",
        data,
    });
}

export function getGroupMallList(data){
    return request({
        url: baseUrlV3 + "/Common/Mall/GetGroupMallList",
        data,
    });
}

export function getMallInfo(data){
    return request({
        url: baseUrlV3 + "/Common/GetMallInfo",
        data,
    });
}

/** 查询商场服务模块列表（用于绑定服务） */
export function getModuleList(data){
    return request({
        url: baseUrlV3 + "/Common/GetModuleList",
        data,
    });
}

