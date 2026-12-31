package com.jd.mallcoo.service.core.objmapping;

import com.jd.mallcoo.pojo.basic.CouponConfig;
import com.jd.mallcoo.pojo.entity.*;
import com.jd.mallcoo.pojo.entity.DailyPartTime;
import com.jd.mallcoo.pojo.entity.JoinMall;
import com.jd.mallcoo.pojo.entity.JoinShop;
import com.jd.mallcoo.pojo.entity.UseButton;
import com.jd.mallcoo.pojo.info.CardVoucherInfo;
import com.jd.mallcoo.pojo.info.CouponAffiliate;
import com.jd.mallcoo.pojo.info.CouponLifeCycle;
import com.jd.mallcoo.pojo.modul.CardVoucherRule;
import com.jd.mallcoo.pojo.rule.PutInCouponManage;
import com.jd.mallcoo.pojo.rule.VerificationRule;
import com.jd.mallcoo.pojo.taskz.SendCouponTask;
import com.jd.mallcoo.pojo.taskz.SendCouponTaskDetail;
import com.jd.mallcoo.pojo.taskz.UserExportTask;
import com.jd.mallcoo.service.contract.APIResponse;
import com.jd.mallcoo.service.contract.OpenAPIResponse;
import com.jd.mallcoo.service.contract.dto.v1.custom.entity.GetCouponListByRule_Out;
import com.jd.mallcoo.service.contract.dto.v1.lifecycle.entity.GetListByIDOrVCode_Out;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.entity.*;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.model.*;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param.*;
import com.jd.mallcoo.service.contract.dto.v1.putin.entity.PutInCouponEntity;
import com.jd.mallcoo.service.contract.dto.v1.putin.entity.PutInEntity;
import com.jd.mallcoo.service.contract.dto.v1.putin.model.GetPutListByIDsModel;
import com.jd.mallcoo.service.contract.dto.v1.putin.param.PutInCouponsParam;
import com.jd.mallcoo.service.contract.dto.v1.querycoupon.entity.*;
import com.jd.mallcoo.service.contract.dto.v1.querycoupon.model.*;
import com.jd.mallcoo.service.contract.dto.v1.querycoupon.param.CouponByIDOrVCodeParam;
import com.jd.mallcoo.service.contract.dto.v1.querycoupon.param.CouponPageByUIDParam;
import com.jd.mallcoo.service.contract.dto.v1.querycoupon.param.GetMyCouponListBaseParam;
import com.jd.mallcoo.service.contract.dto.v1.querycoupon.param.GetMyCouponListParam;
import com.jd.mallcoo.service.contract.dto.v1.querycvr.entity.CVRByMallIDAndIDs;
import com.jd.mallcoo.service.contract.dto.v1.rule.entity.FailVCode;
import com.jd.mallcoo.service.contract.dto.v1.rule.entity.JoinShop_Commercial;
import com.jd.mallcoo.service.contract.dto.v1.rule.entity.VCode;
import com.jd.mallcoo.service.contract.dto.v1.rule.model.*;
import com.jd.mallcoo.service.contract.dto.v1.rule.param.SaveVerificationRuleParam;
import com.jd.mallcoo.service.contract.dto.v1.rule.param.ThirdVCodeBatchAddParam;
import com.jd.mallcoo.service.contract.dto.v1.taskz.model.UserExportInfoModel;
import com.jd.mallcoo.service.contract.dto.v1.taskz.param.AddUserExportTaskParam;
import com.jd.mallcoo.service.contract.dto.v2.openapi.model.GetPutInCouponRuleManageModelV2;
import com.jd.mallcoo.service.contract.dto.v2.operatingcoupon.entity.FreezeAndThawV2_Out;
import com.jd.mallcoo.service.contract.dto.v2.operatingcoupon.model.FreezeAndThawV2Model;
import com.jd.mallcoo.service.contract.dto.v2.operatingcoupon.param.FreezeAndThawV2Param;
import com.jd.mallcoo.service.inner.contract.v1.coupon.entity.InnerCouponInfo_CancelVerifi_Out;
import com.jd.mallcoo.service.inner.contract.v1.coupon.entity.InnerGetRules_Out;
import com.jd.mallcoo.service.inner.contract.v1.coupon.entity.InnerUseCoupon_Out;
import com.jd.mallcoo.service.inner.contract.v1.coupon.model.InnerCancelByBusinessIDModel;
import com.jd.mallcoo.service.inner.contract.v1.coupon.model.InnerCancelVerifiModel;
import com.jd.mallcoo.service.inner.contract.v1.coupon.model.InnerGetCouponInfoModel;
import com.jd.mallcoo.service.inner.contract.v1.coupon.model.InnerSendCouponModel;
import com.jd.mallcoo.service.inner.contract.v1.coupon.param.InnerCancelByBusinessIDParam;
import com.jd.mallcoo.service.inner.contract.v1.put.entity.InnerPutIn_Out;
import com.jd.mallcoo.service.inner.contract.v1.put.model.PutInRuleModel;
import com.jd.mallcoo.service.inner.contract.v1.rule.model.InnerRuleInfoModel;
import com.jd.mallcoo.service.inner.contract.v2.coupon.entity.InnerFreezeAndThawV2_Out;
import org.mapstruct.Mapper;
import org.mapstruct.Mapping;
import org.mapstruct.Named;

import java.util.List;

import static org.mapstruct.factory.Mappers.getMapper;

/**
 * @author gelian
 * @date 2025/2/26
 */
@Mapper
public interface CouponMapping {
    CouponMapping INSTANCE = getMapper(CouponMapping.class);


    CouponConfigModel couponConfigToCouponConfigModel(CouponConfig rule);
    // 查获可用券
    GetRulesParam mapGetRulesParam(GetRulesParam source);

    SendCouponModel mapInnerSendCouponModelToSendCouponModel(InnerSendCouponModel source);

    // 公用
    JoinShop mapJoinShop(JoinShopDto source);
    List<JoinShop> mapJoinShops(List<JoinShopDto> source);
    JoinShopDto mapJoinShopModel(JoinShop source);
    List<JoinShopDto> mapJoinShopModels(List<JoinShop> source);

    JoinMall mapJoinMall(JoinMallDto source);
    List<JoinMall> mapJoinMalls(List<JoinMallDto> source);
    JoinMallDto mapJoinMallModel(JoinMall source);
    List<JoinMallDto> mapJoinMallModels(List<JoinMall> source);

    DailyPartTime mapDailyPartTime(DailyPartTimeDto source);
    List<DailyPartTime> mapDailyPartTimes(List<DailyPartTimeDto> source);
    DailyPartTimeDto mapDailyPartTimeModel(DailyPartTime source);
    List<DailyPartTimeDto> mapDailyPartTimeModels(List<DailyPartTime> source);

    RemarkNodeShow_Out mapRemarkNodeModel(com.jd.mallcoo.pojo.entity.RemarkNode source);
    com.jd.mallcoo.pojo.entity.RemarkNode mapRemarkNode(RemarkNodeShow_Out source);

    UseButtonDto mapUseButtonModel(UseButton source);
    UseButton mapUseButton(UseButtonDto source);

    JumpButtonDto mapJumpButtonModel(JumpButton source);
    JumpButton mapJumpButton(JumpButtonDto source);

    // 投放
    PutInCouponsParam mapPutInCouponsParam(PutInCouponsParam source);
    PutInCouponEntity mapPutInCouponEntity(PutInCouponEntity source);
    @Mapping(target = "id", source = "ID")
    PutInCouponManage mapPutInCouponEntityToPutInCouponManage(PutInCouponEntity source);

    @Mapping(target = "id", source = "putInID")
    PutInCouponManage mapInnerPutInOutToPutInCouponManage(InnerPutIn_Out source);

    PutInEntity mapInnerPutInOutToPutInEntity(InnerPutIn_Out source);

    @Mapping(target = "platformID", source = "id")
    @Mapping(target = "platformRuleNo", source = "ruleNo")
    PutInRuleModel mapCardVoucherRuleToPutInRuleModel(CardVoucherRule source);

    @Mapping(target = "putInID", source = "id")
    @Mapping(target = "cardVoucherRuleID", source = "couponCenterRuleID")
    PutInEntity mapPutInCouponManageToPutInEntity(PutInCouponManage source);

    // 发券
    SendCouponParam mapSendCouponParam(SendCouponParam source);
    SendCoupon_UserInfo mapSendCouponUserInfo(SendCoupon_UserInfo source);

    @Mapping(target = "platformID", source = "CVIID")
    @Mapping(target = "cardVoucherRuleID", source = "CVRID")
    @Mapping(target = "putInCouponManageID", source = "PICMID")
    @Mapping(target = "platformVCode", source = "VCode")
    CardVoucherInfo mapInnerSendCouponModelToCardVoucherInfo(InnerSendCouponModel source);

    @Mapping(target = "CVIID", source = "id")
    @Mapping(target = "CVRID", source = "couponCenterRuleID")
    @Mapping(target = "PICMID", source = "putInCouponManageID")
    SendCouponModel mapCardVoucherInfoToSendCouponModel(CardVoucherInfo source);

    CardVoucherInfo mapCardVoucherInfo(CardVoucherInfo source);
    GetRules_Out mapGetRulesOut(InnerGetRules_Out source);

    // 异步发券
    SendCouponTask mapSendCouponLineParamToSendCouponTask(SendCouponLineParam source);
    SendCouponTaskDetail mapSendCouponUserInfoToSendCouponTaskDetail(SendCoupon_UserInfo source);
    SendCoupon_UserInfo mapSendCouponUserInfoToSendCouponUserInfo(SendCoupon_UserInfo source);
    GetSendLineResultModel mapSendCouponTaskDetailToGetSendLineResultModel(SendCouponTaskDetail source);

    @Mapping(target = "CVIID", source = "id")
    @Mapping(target = "CVRID", source = "couponCenterRuleID")
    @Mapping(target = "PICMID", source = "putInCouponManageID")
    GetSendLineResultModel mapCardVoucherInfoToGetSendLineResultModel(CardVoucherInfo source);

    // 核销
    UseCoupon_Out mapUseCouponParamToUseCouponOut(UseCouponParam source);
    UseCoupon_Out mapInnerUseCouponOutToUseCouponOut(InnerUseCoupon_Out source);
    UseCouponParam mapUseCouponParam(UseCouponParam source);
    UseCoupon_Input mapUseCouponInput(UseCoupon_Input source);

    // 口令核销
    PasswordUseParam mapPasswordUseParam(PasswordUseParam source);

    // 冻结/解冻
    FreezeAndThawV2Param mapFreezeAndThawParamToFreezeAndThawV2Param(FreezeAndThawParam source);
    FreezeAndThawV2Param mapFreezeAndThawV2Param(FreezeAndThawV2Param source);
    FreezeAndThawV2_Out mapInnerFreezeAndThawV2OutToFreezeAndThawV2Out(InnerFreezeAndThawV2_Out source);

    // 作废相关
    InnerCancelByBusinessIDParam mapCancelByBusinessIDParamToInnerCancelByBusinessIDParam(CancelByBusinessIDParam source);
    InnerCancelByBusinessIDParam mapCheckCancelByBusinessIDParamToInnerCancelByBusinessIDParam(CheckCancelByBusinessIDParam source);
    InnerCancelByBusinessIDParam mapCheckCancelByBusinessIDsParamToInnerCancelByBusinessIDParam(CheckCancelByBusinessIDsParam source);
    InnerCancelByBusinessIDParam mapCancelByVCodesParamToInnerCancelByBusinessIDParam(CancelByVCodesParam source);
    InnerCancelByBusinessIDParam mapInnerCancelByBusinessIDParam(InnerCancelByBusinessIDParam source);
    CancelByBusinessIDModel mapInnerCancelByBusinessIDModelToCancelByBusinessIDModel(InnerCancelByBusinessIDModel source);

    // 券合并
    MergeParam mapMergeParam(MergeParam source);

    // 券领取
    ReceiveByVCodeParam mapReceiveByVCodeParam(ReceiveByVCodeParam source);

    // 券撤销核销 和 Check
    CouponInfo_CancelVerifiParam mapCouponInfoCancelVerifiParam(CouponInfo_CancelVerifiParam source);
    InnerCouponInfo_CancelVerifi_Out mapInnerCouponInfoCancelVerifiOut(InnerCouponInfo_CancelVerifi_Out source);
    @Named("mapInnerCouponInfoCancelVerifiOutToCouponInfoCancelVerifi")
    CouponInfo_CancelVerifi mapInnerCouponInfoCancelVerifiOutToCouponInfoCancelVerifi(InnerCouponInfo_CancelVerifi_Out source);
    @Named("mapInnerCouponInfoCancelVerifiOutListToCouponInfoCancelVerifiList")
    List<CouponInfo_CancelVerifi> mapInnerCouponInfoCancelVerifiOutListToCouponInfoCancelVerifiList(List<InnerCouponInfo_CancelVerifi_Out> source);
    @Named("mapInnerCouponInfoCancelVerifiOutToCouponInfoCancelVerifiCheck")
    CouponInfo_CancelVerifiCheck mapInnerCouponInfoCancelVerifiOutToCouponInfoCancelVerifiCheck(InnerCouponInfo_CancelVerifi_Out source);
    CancelVerifiModel mapInnerCancelVerifiModelToCancelVerifiModel(InnerCancelVerifiModel source);
    CancelVerifiCheckModel mapInnerCancelVerifiModelToCancelVerifiCheckModel(InnerCancelVerifiModel source);
    CancelVerifiParam mapCancelVerifiParam(CancelVerifiParam source);

    // 根据券ID或VCode获取其对应的所有生命周期的列表
    @Mapping(target = "ID", source = "id")
    GetListByIDOrVCode_Out mapCouponLifeCycleToGetListByIDOrVCodeOut(CouponLifeCycle source);

    // 我的券
    @Mapping(target = "ruleNo", source = "couponCenterRuleNo")
    GetMyCouponListModel mapCouponAffiliateToGetMyCouponListModel(CouponAffiliate source);

    GetMyCouponListParam mapGetMyCouponListBaseParamToGetMyCouponListParam(GetMyCouponListBaseParam source);

    // 获取单张券明细
    @Mapping(target = "couponRuleID", source = "couponCenterRuleID")
    @Mapping(target = "couponRuleNo", source = "couponCenterRuleNo")
    InnerGetCouponInfoModel mapCouponAffiliateToInnerGetCouponInfoModel(CouponAffiliate source);

    CouponByIDOrVCodeModel mapInnerGetCouponInfoModelToCouponByIDOrVCodeModel(InnerGetCouponInfoModel source);

    @Mapping(target = "cardVoucherInfoID", source = "couponID")
    @Mapping(target = "cardVoucherRuleID", source = "couponRuleID")
    @Mapping(target = "cardVoucherRuleName", source = "name")
    QuerySingleCouponModel mapInnerGetCouponInfoModelToQuerySingleCouponModel(InnerGetCouponInfoModel source);

    @Mapping(target = "cardVoucherRuleID", source = "couponRuleID")
    @Mapping(target = "ID", source = "couponID")
    GetCVIDetailByIDAndUserModel mapInnerGetCouponInfoModelToGetCVIDetailByIDAndUserModel(InnerGetCouponInfoModel source);

    // 获取投放信息
    @Mapping(target = "ID", source = "id")
    @Mapping(target = "cardVoucherRuleID", source = "couponCenterRuleID")
    GetPutListByIDsModel mapPutInCouponManageToGetPutListByIDsModel(PutInCouponManage source);
    List<GetPutListByIDsModel> mapPutInCouponManageListToGetPutListByIDsModelList(List<PutInCouponManage> source);

    // 获取卡券系统配置信息
    CouponConfigModel mapCouponConfig(CouponConfig source);

    // 开放平台接口相关

    // 获取投放的券模板信息
    @Mapping(target = "indateDesc", source = "validityDateDesc")
    GetPutInCouponRuleManageModelV2 mapInnerRuleInfoModelToGetPutInCouponRuleManageModelV2(InnerRuleInfoModel source);

    // 第三方券码相关
    ThirdVCodeBatchAddParam mapThirdVCodeBatchAddParam(com.jd.mallcoo.service.contract.dto.v1.openapi.param.ThirdVCodeBatchAddParam source);
    VCode mapVCodeModel(com.jd.mallcoo.service.contract.dto.v1.openapi.entity.VCode source);
    com.jd.mallcoo.service.contract.dto.v1.openapi.entity.VCode mapVCodeOpenApiModel(VCode source);
    FailVCode mapFailVCodeModel(com.jd.mallcoo.service.contract.dto.v1.openapi.entity.FailVCode source);
    com.jd.mallcoo.service.contract.dto.v1.openapi.entity.FailVCode mapFailVCodeOpenApiModel(FailVCode source);
    com.jd.mallcoo.service.contract.dto.v1.openapi.model.ThirdVCodeBatchAddModel mapThirdVCodeBatchAddModelOpenApi(ThirdVCodeBatchAddModel source);

    // 核销
    com.jd.mallcoo.service.contract.dto.v2.openapi.param.BatchUseCouponParam mapUseCouponParamToV2BatchUseCouponParam(com.jd.mallcoo.service.contract.dto.v1.openapi.param.UseCouponParam source);
    com.jd.mallcoo.service.contract.dto.v1.openapi.model.UseCouponModel mapV2BatchUseCouponModelToUseCouponModel(com.jd.mallcoo.service.contract.dto.v2.openapi.model.BatchUseCouponModel source);

    // 撤销核销
    CancelVerifiParam mapOpenApiCancelUseParamToCancelVerifiParam(com.jd.mallcoo.service.contract.dto.v1.openapi.param.CancelUseParam source);
    com.jd.mallcoo.service.contract.dto.v1.openapi.model.CancelUseModel mapCancelVerifiModelToOpenApiCancelUseModel(CancelVerifiModel source);

    // 券作废
    CancelByBusinessIDParam mapOpenApiCancelByBusinessIDParamToCancelByBusinessIDParam(com.jd.mallcoo.service.contract.dto.v1.openapi.param.CancelByBusinessIDParam source);
    com.jd.mallcoo.service.contract.dto.v1.openapi.model.CancelByBusinessIDModel mapCancelByBusinessIDModelToOpenApiCancelByBusinessIDModel(CancelByBusinessIDModel source);
    List<com.jd.mallcoo.service.contract.dto.v1.openapi.model.CancelByBusinessIDModel> mapCancelByBusinessIDModelListToOpenApiCancelByBusinessIDModelList(List<CancelByBusinessIDModel> source);

    // 根据UserID查询用户所有指定的券【组合条件、分页】
    CouponPageByUIDParam mapOpenApiCouponPageByUIDParamToCouponPageByUIDParam(com.jd.mallcoo.service.contract.dto.v1.openapi.param.CouponPageByUIDParam source);
    com.jd.mallcoo.service.contract.dto.v1.openapi.model.CouponPageByUIDModel mapCouponPageByUIDModelToCouponPageByUIDModelOpenApi(CouponPageByUIDModel source);
    com.jd.mallcoo.service.contract.dto.v1.openapi.entity.CouponPageByUID_Out mapCouponPageByUID_OutToCouponPageByUID_OutOpenApi(CouponPageByUID_Out source);
    OpenAPIResponse<com.jd.mallcoo.service.contract.dto.v1.openapi.model.CouponPageByUIDModel> mapApiCouponPageByUIDModelToOpenAPIApiCouponPageByUIDModel(APIResponse<CouponPageByUIDModel> source);

    // 获取指定用户的券
    com.jd.mallcoo.service.contract.dto.v1.openapi.param.GetCouponListByShopParam mapGetCouponListByShopParamToGetCouponListByShopParam(com.jd.mallcoo.service.contract.dto.v1.openapi.param.GetCouponByUserAndShopParam source);
    com.jd.mallcoo.service.contract.dto.v1.openapi.param.GetCouponListByShopParam mapGetCouponListByShopParamToGetCouponListByShopParam(com.jd.mallcoo.service.contract.dto.v1.openapi.param.GetCouponByUseStateParam source);

    // 获取券明细
    CouponByIDOrVCodeParam toOpenApiCouponByIDOrVCodeParamToCouponByIDOrVCodeParam(com.jd.mallcoo.service.contract.dto.v1.openapi.param.CouponByIDOrVCodeParam source);
    com.jd.mallcoo.service.contract.dto.v1.openapi.model.CouponByIDOrVCodeModel mapCouponByIDOrVCodeModelToOpenApiCouponByIDOrVCodeModel(CouponByIDOrVCodeModel source);
    OpenAPIResponse<com.jd.mallcoo.service.contract.dto.v1.openapi.model.CouponByIDOrVCodeModel> mapApiCouponByIDOrVCodeModelToOpenApiCouponByIDOrVCodeModel(APIResponse<CouponByIDOrVCodeModel> source);

    // 券 冻结/解冻
    FreezeAndThawV2Param mapOpenApiFreezeAndThawParamToFreezeAndThawV2Param(com.jd.mallcoo.service.contract.dto.v1.openapi.param.FreezeAndThawParam source);
    com.jd.mallcoo.service.contract.dto.v1.openapi.entity.FreezeAndThaw_Out mapFreezeAndThawV2_OutToFreezeAndThaw_Out(FreezeAndThawV2_Out source);
    @Mapping(target = "freezeAndThawList", source = "freezeAndThawV2List")
    com.jd.mallcoo.service.contract.dto.v1.openapi.model.FreezeAndThawModel mapFreezeAndThawV2ModelToOpenApiFreezeAndThawModel(FreezeAndThawV2Model source);
    OpenAPIResponse<com.jd.mallcoo.service.contract.dto.v1.openapi.model.FreezeAndThawModel> mapApiFreezeAndThawV2ModelToOpenApiFreezeAndThawModel(APIResponse<FreezeAndThawV2Model> source);

    // 根据 发券订单/券码 聚合发券信息
    @Mapping(target = "ruleNo", source = "couponCenterRuleNo")
    GetInfoGroupModel toGetInfoGroupModel(CouponAffiliate source);
    @Mapping(target = "couponID", source = "id")
    GetInfoGroupCoupon_Out toGetInfoGroupCoupon_Out(CardVoucherInfo source);

    // 获取投放的券模板基本信息列表
    @Mapping(target = "validityPeriod", source = "validityDateDesc")
    @Mapping(target = "couponRuleID", source = "ruleID")
    GetRuleByPutIDsModel toGetRuleByPutIDsModel(InnerRuleInfoModel source);

    // 获取券模板模板要展示的数据
    @Mapping(target = "validityPeriod", source = "validityDateDesc")
    CouponRuleTemplateModel toCouponRuleTemplateModel(InnerRuleInfoModel source);
    JoinShop_Commercial toJoinShop_Commercial(JoinShopDto source);

    // 获取某商场下用户指定的券
    @Mapping(target = "ID", source = "id")
    GetUserAppointCouponList_Lapp_Out toGetUserAppointCouponList_Lapp_Out(CardVoucherInfo source);

    // 保存券模板中推送的核销商户信息
    VerificationRule toVerificationRule(SaveVerificationRuleParam source);

    // 通过商场ID+券模板ID批量查询券模板接口
    @Mapping(target = "CVRID", source = "ruleID")
    CVRByMallIDAndIDs toCVRByMallIDAndIDs(InnerRuleInfoModel source);

    // 根据券模板ID集合获取其对应的券模板信息集合
    GetRuleListByIDsModel toGetRuleListByIDsModel(InnerRuleInfoModel source);

    // 根据券模板ID获取其对应的券模板详细信息
    GetRuleDetailByIDModel toGetRuleDetailByIDModel(InnerRuleInfoModel source);

    // 导出任务
    @Mapping(target = "ID", source = "id")
    UserExportInfoModel toUserExportInfoModel(UserExportTask source);
    List<UserExportInfoModel> toUserExportInfoModelList(List<UserExportTask> sourceList);
    UserExportTask mapAddUserExportTaskParamToUserExportTask(AddUserExportTaskParam source);

    // 定制
    @Mapping(target = "couponID", source = "id")
    @Mapping(target = "ruleID", source = "couponCenterRuleID")
    @Mapping(target = "sendTime", source = "createTime")
    GetCouponListByRule_Out toGetCouponListByRule_Out(CardVoucherInfo source);
}
