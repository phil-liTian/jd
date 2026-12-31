package com.jd.mallcoo.service.core.service.openapi;

import com.jd.mallcoo.common.apidto.ResponseModel;
import com.jd.mallcoo.common.apidto.mall.request.*;
import com.jd.mallcoo.common.apidto.mall.response.*;
import com.jd.mallcoo.common.business.CouponBusiness;
import com.jd.mallcoo.common.serviceclientcode.ClientCode_OpenAPI;
import com.jd.mallcoo.enums.CommonEnum;
import com.jd.mallcoo.enums.State;
import com.jd.mallcoo.enums.basic.*;
import com.jd.mallcoo.pojo.info.CardVoucherInfo;
import com.jd.mallcoo.pojo.info.CouponAffiliate;
import com.jd.mallcoo.pojo.rule.VerificationRule;
import com.jd.mallcoo.service.contract.APIClientCode;
import com.jd.mallcoo.service.contract.APIResponse;
import com.jd.mallcoo.service.contract.OpenAPIResponse;
import com.jd.mallcoo.service.contract.dto.v1.openapi.model.CancelByBusinessIDModel;
import com.jd.mallcoo.service.contract.dto.v1.openapi.model.CancelUseModel;
import com.jd.mallcoo.service.contract.dto.v1.openapi.model.FreezeAndThawModel;
import com.jd.mallcoo.service.contract.dto.v1.openapi.model.GetCouponByVCodeModel;
import com.jd.mallcoo.service.contract.dto.v1.openapi.param.CancelByBusinessIDParam;
import com.jd.mallcoo.service.contract.dto.v1.openapi.param.CancelUseParam;
import com.jd.mallcoo.service.contract.dto.v1.openapi.param.FreezeAndThawParam;
import com.jd.mallcoo.service.contract.dto.v1.openapi.param.GetCouponByVCodeParam;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.entity.CouponInfo_CancelVerifi;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.entity.UseCoupon_Input;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.entity.UseCoupon_Out;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.model.CancelVerifiModel;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.model.UseCouponModel;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param.CancelVerifiParam;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param.CouponInfo_CancelVerifiParam;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param.UseCouponParam;
import com.jd.mallcoo.service.contract.dto.v2.openapi.entity.BatchUseCoupon_In;
import com.jd.mallcoo.service.contract.dto.v2.openapi.entity.BatchUseCoupon_Out;
import com.jd.mallcoo.service.contract.dto.v2.openapi.model.BatchUseCouponModel;
import com.jd.mallcoo.service.contract.dto.v2.openapi.param.BatchUseCouponParam;
import com.jd.mallcoo.service.contract.dto.v2.operatingcoupon.entity.FreezeAndThawV2_Out;
import com.jd.mallcoo.service.contract.dto.v2.operatingcoupon.model.FreezeAndThawV2Model;
import com.jd.mallcoo.service.contract.dto.v2.operatingcoupon.param.FreezeAndThawV2Param;
import com.jd.mallcoo.service.core.client.MallClient;
import com.jd.mallcoo.service.core.objmapping.CouponMapping;
import com.jd.mallcoo.service.core.repository.coupon.CouponAffiliateRepository;
import com.jd.mallcoo.service.core.repository.rule.VerificationRuleRepository;
import com.jd.mallcoo.service.core.service.coupon.FreezeService;
import com.jd.mallcoo.service.core.service.coupon.InvalidService;
import com.jd.mallcoo.service.core.service.coupon.UseService;
import com.jd.mallcoo.service.core.service.othersys.MallService;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

@Service
public class OpenUseService {

    // 服务注入

    @Autowired
    private MallClient mallClient;

    @Autowired
    private MallService mallService;

    @Autowired
    private OpenVCodeService openVCodeService;

    @Autowired
    private UseService useService;

    @Autowired
    private InvalidService invalidService;

    @Autowired
    private FreezeService freezeService;

    @Autowired
    private CouponAffiliateRepository couponAffiliateRepo;

    @Autowired
    private VerificationRuleRepository verificationRuleRepo;

    // 券批量核销接口【第三方平台专用】【批量】
    public APIResponse<BatchUseCouponModel> batchUse(BatchUseCouponParam param, boolean canUseParkingTicket) throws Exception {
        APIResponse<BatchUseCouponModel> response = new APIResponse<>();

        // 参数校验
        if (param == null || param.getMallID() <= 0 || param.getUseInfoList() == null || param.getUseInfoList().isEmpty()) {
            response.setCode(APIClientCode.ParamError.getCode());
            response.setMessage(APIClientCode.ParamError.getDesc());
            return response;
        }

        List<CardVoucherInfo> cviList = openVCodeService.getCVIInfoList(param.getMallID(), param.getUseInfoList().stream().map(BatchUseCoupon_In::getVCode).collect(Collectors.toList()));
        if (cviList == null || cviList.isEmpty()) {
            response.setCode(APIClientCode.VCodeIsNullOrExpried.getCode());
            response.setMessage(APIClientCode.VCodeIsNullOrExpried.getDesc());
            return response;
        }

        // 当不支持使用停车券，且当前核销的是停车券类型时，禁止核销
        if (!canUseParkingTicket && cviList.stream().anyMatch(x -> x.getType() == CardVoucherType.ParkingTicket.getCode())) {
            response.setCode(APIClientCode.OpenAPICanNotUseParkingTicket.getCode());
            response.setMessage(APIClientCode.OpenAPICanNotUseParkingTicket.getDesc());
            return response;
        }

        // 核销方处理
        if (param.getVerification() != VerificationType.None.getCode() && cviList.stream().anyMatch(x -> x.getVerification() != param.getVerification())) {
            response.setCode(APIClientCode.ParamError.getCode());
            response.setMessage("传入核销方跟该券的核销方不一致，无法进行核销");
            return response;
        }
        if (cviList.stream().anyMatch(x -> x.getVerification() == VerificationType.ShopVerification.getCode()) && (param.getMcShopID() < 1 && (param.getCrmShopID() == null || param.getCrmShopID().isEmpty()))) {
            response.setCode(APIClientCode.VerificationShopNotEmpty.getCode());
            response.setMessage(APIClientCode.VerificationShopNotEmpty.getDesc());
            return response;
        }
        ResponseModel<ShopInfoModel> shop = null;
        if (cviList.stream().anyMatch(x -> x.getVerification() == VerificationType.ShopVerification.getCode()) && param.getMcShopID() < 1) {
            GetShopInfoRequest request = new GetShopInfoRequest();
            request.setMallID(param.getMallID());
            request.setShopCode(param.getCrmShopID());
            shop = mallClient.getShopInfo(request);
            if (shop.getCode() != 1 || shop.getData() == null) {
                response.setCode(APIClientCode.ShopCodeError.getCode());
                response.setMessage(APIClientCode.ShopCodeError.getDesc());
                return response;
            }
            param.setMcShopID(shop.getData().getShopID());
        }

        // 调用卡券统一的批量核销接口
        UseCouponParam useParam = new UseCouponParam();
        useParam.setChangeChannel(CouponChangeChannelV2.OpenPlatform.getCode());
        useParam.setChangePlatform(CouponChangePlatformV2.Web.getCode());
        useParam.setIsAllSuccess(param.getIsAllSuccess());
        useParam.setMallID(param.getMallID());
        useParam.setMallName(mallService.getMallName(param.getMallID()));
        useParam.setOperatorID(param.getOperatorID());
        useParam.setOperatorName(param.getOperatorName());
        useParam.setOrderNo(param.getOrderNo());
        useParam.setPOSID(param.getPOSID());
        useParam.setThirdOperator(param.getThirdOperator());
        useParam.setTradeSerialNo(param.getTradeSerialNo());
        useParam.setOrderAmount(param.getOrderAmount());
        useParam.setUseShopID(param.getMcShopID());

        if (useParam.getUseShopID() > 0) {
            useParam.setUseShopName(mallService.getShopName(param.getMallID(), param.getMcShopID()));
        }
        useParam.setUseInfoList(cviList.stream().map(cvi -> {
            UseCoupon_Input input = new UseCoupon_Input();
            input.setVCode(cvi.getVCode());
            return input;
        }).collect(Collectors.toList()));

        APIResponse<UseCouponModel> useResult = useService.useCoupon(useParam);

        // 卡券核销结果Code赋值
        response.setCode(useResult.getCode());
        response.setMessage(useResult.getMessage());

        // 结果集拼接
        response.setData(new BatchUseCouponModel());
        response.getData().setCrmShopID(param.getCrmShopID());
        response.getData().setDevShopID(param.getDevShopID());
        response.getData().setMcShopID(param.getMcShopID());
        response.getData().setOrderNo(param.getOrderNo());
        response.getData().setPOSID(param.getPOSID());
        response.getData().setThirdOperator(param.getThirdOperator());
        response.getData().setTradeSerialNo(param.getTradeSerialNo());
        response.getData().setOrderAmount(param.getOrderAmount());
        response.getData().setUseInfoList(new ArrayList<>());

        if (response.getCode() == APIClientCode.Success.getCode() || response.getCode() == APIClientCode.Used.getCode()) {
            for (UseCoupon_Out useInfo : useResult.getData().getUseInfoList()) {
                BatchUseCoupon_Out batchUse = new BatchUseCoupon_Out();
                batchUse.setCouponRuleNo(useInfo.getCVRNo());
                batchUse.setVCode(useInfo.getVCode());
                batchUse.setOperatorTime(useInfo.getOperatorTime());
                batchUse.setCode(useInfo.getCode());
                batchUse.setCodeMsg(useInfo.getCodeMsg());

                // 返回值的 VCode 处理（确保传入VCode与返回VCode一致）
                BatchUseCoupon_In rawVCode = param.getUseInfoList().stream()
                        .filter(x -> batchUse.getVCode().contains(x.getVCode()))
                        .findFirst()
                        .orElse(param.getUseInfoList().stream()
                                .filter(x -> x.getVCode().contains(batchUse.getVCode()))
                                .findFirst()
                                .orElse(null));
                if (rawVCode != null) {
                    batchUse.setVCode(rawVCode.getVCode());
                }

                response.getData().getUseInfoList().add(batchUse);
            }
        }

        return response;
    }


    /**
     * 券核销接口【第三方平台专用】【单张】
     *
     * @param param 参数
     * @param canUseParkingTicket 是否可以使用"停车券"类型的卡券（true：可以使用）
     * @return APIResponse<UseCouponModel>
     */
    public APIResponse<com.jd.mallcoo.service.contract.dto.v1.openapi.model.UseCouponModel> useCoupon(com.jd.mallcoo.service.contract.dto.v1.openapi.param.UseCouponParam param, boolean canUseParkingTicket) throws Exception {
        APIResponse<com.jd.mallcoo.service.contract.dto.v1.openapi.model.UseCouponModel> response = new APIResponse<>();
        if (param.getMallID() < 1 || param.getVCode() == null || param.getVCode().isEmpty()) {
            return response.setResponse(APIClientCode.ParamError);
        }

        BatchUseCouponParam batchRequest = CouponMapping.INSTANCE.mapUseCouponParamToV2BatchUseCouponParam(param);
        batchRequest.setUseInfoList(new ArrayList<BatchUseCoupon_In>() {{
            add(new BatchUseCoupon_In(param.getVCode()));
        }});
        var batchResponse = batchUse(batchRequest, canUseParkingTicket);

        // 结果集处理
        response.setCode(batchResponse.getCode());
        response.setMessage(batchResponse.getMessage());
        response.setData(CouponMapping.INSTANCE.mapV2BatchUseCouponModelToUseCouponModel(batchResponse.getData()));
        if ((response.getCode() == APIClientCode.Success.getCode() || response.getCode() == APIClientCode.Used.getCode())
                && batchResponse.getData() != null && batchResponse.getData().getUseInfoList() != null) {
            BatchUseCoupon_Out data = batchResponse.getData().getUseInfoList().get(0);
            response.getData().setVerification(param.getVerification());
            response.getData().setOperatorTime(data.getOperatorTime());
            response.setCode(data.getCode());
            response.setMessage(data.getCodeMsg());
        }
        return response;
    }

    /**
     * 通过券码获取券信息接口【第三方平台专用】
     *
     * @param param 参数
     * @param canUseParkingTicket 是否可以使用"停车券"类型的卡券（true：可以使用）
     * @return OpenAPIResponse<GetCouponByVCodeModel>
     */
    public OpenAPIResponse<GetCouponByVCodeModel> getCouponByVCode(GetCouponByVCodeParam param, boolean canUseParkingTicket) {
        OpenAPIResponse<GetCouponByVCodeModel> result = new OpenAPIResponse<>();

        // 必填判断
        if (param.getMallID() < 1 || param.getVCode() == null || param.getVCode().isEmpty()) {
            result.setCode(ClientCode_OpenAPI.ParameterError.getCode());
            result.setMessage(ClientCode_OpenAPI.ParameterError.getDesc());
            return result;
        }

        // 兼容没有前缀的VCode以及查询券是否存在
        CardVoucherInfo cvi = openVCodeService.getCVIInfo(param.getMallID(), param.getVCode());
        if (cvi == null) {
            result.setCode(ClientCode_OpenAPI.DataIsNull.getCode());
            result.setMessage(ClientCode_OpenAPI.DataIsNull.getDesc());
            return result;
        }

        // 当不支持使用停车券，且当前核销的是停车券类型时，禁止核销
        if (!canUseParkingTicket && cvi.getType() == CardVoucherType.ParkingTicket.getCode()) {
            result.setCode(APIClientCode.OpenAPICanNotUseParkingTicket.getCode());
            result.setMessage(APIClientCode.OpenAPICanNotUseParkingTicket.getDesc());
            return result;
        }

        // 查询券模板相关信息
        CouponAffiliate couponAffiliate = couponAffiliateRepo.getByCouponID(cvi.getId());
        if (couponAffiliate == null) {
            result.setCode(ClientCode_OpenAPI.DataError.getCode());
            result.setMessage(ClientCode_OpenAPI.DataError.getDesc());
            return result;
        }
        if (param.getShopID() > 0) {
            VerificationRule vr = verificationRuleRepo.getByVerisionID(cvi.getVerifiRuleVersionID());
            if (vr == null || vr.getJoinShopList() == null || vr.getJoinShopList().stream().noneMatch(x -> x.getID() == param.getShopID())) {
                result.setCode(ClientCode_OpenAPI.VerificationShopError.getCode());
                result.setMessage(ClientCode_OpenAPI.VerificationShopError.getDesc());
                return result;
            }
        }

        // 券使用业务检查
        if (!couponAffiliate.getIsAllApplyBusiness() && !couponAffiliate.getApplyChannelList().contains(CouponChangeChannelV2.OpenPlatform.getCode())) {
            result.setCode(ClientCode_OpenAPI.UseChangeChannelError.getCode());
            result.setMessage(ClientCode_OpenAPI.UseChangeChannelError.getDesc());
            return result;
        }

        // 判断券异常状态
        if ((cvi.getUseState() != UseCouponState.Used.getCode() && cvi.getUseState() != UseCouponState.Normal.getCode())
                || cvi.getOverdueTime().isBefore(LocalDateTime.now())
                || cvi.getReceiveState() != ReceiveState.Receive.getCode()
                || cvi.getState() != State.Normal.getCode()) {
            result.setCode(ClientCode_OpenAPI.NotVerification.getCode());
            result.setMessage(ClientCode_OpenAPI.NotVerification.getDesc());
            return result;
        }

        // 拼接返回参数
        result.setData(new GetCouponByVCodeModel());
        result.getData().setCouponID(cvi.getId());
        result.getData().setCouponName(couponAffiliate.getName());
        result.getData().setCouponRuleNo(couponAffiliate.getCouponCenterRuleNo());
        result.getData().setCouponSubtitle(couponAffiliate.getSubtitle());
        result.getData().setCouponType(couponAffiliate.getType());
        result.getData().setCouponDesc(CouponBusiness.generateCouponDesc(CommonEnum.getEnum(couponAffiliate.getType(), CardVoucherType.class), couponAffiliate.getDiscountAmount(),
                couponAffiliate.getInsteadMoney(), couponAffiliate.getInsteadTime(),
                couponAffiliate.getDeductible(), couponAffiliate.getReduceMoney(),
                couponAffiliate.getExchangeInfo(), couponAffiliate.getYouHuiInfo(),
                couponAffiliate.getDesc()));
        result.getData().setDeductible(couponAffiliate.getDeductible() == null ? 0 : couponAffiliate.getDeductible().doubleValue());
        result.getData().setDiscountAmount(couponAffiliate.getDiscountAmount() == null ? 0 : couponAffiliate.getDiscountAmount().doubleValue());
        result.getData().setDPTList(CouponMapping.INSTANCE.mapDailyPartTimeModels(couponAffiliate.getDPTList()));
        result.getData().setEnableTime(cvi.getEnableTime());
        result.getData().setExchangeInfo(couponAffiliate.getExchangeInfo());
        result.getData().setSingleCosts(couponAffiliate.getSingleCosts());
        result.getData().setSubsidy(couponAffiliate.getSubsidy());
        result.getData().setInsteadMoney(couponAffiliate.getInsteadMoney());
        result.getData().setInsteadTime(couponAffiliate.getInsteadTime());
        result.getData().setOverdueTime(cvi.getOverdueTime());
        result.getData().setPartTimeList(couponAffiliate.getPartTimeList());
        result.getData().setPromotionInfo(couponAffiliate.getYouHuiInfo());
        result.getData().setReduceMoney(couponAffiliate.getReduceMoney() == null ? 0 : couponAffiliate.getReduceMoney().doubleValue());
        result.getData().setMobile(cvi.getMobile());

        // 判断是否核销过
        if (cvi.getUseState() == UseCouponState.Used.getCode()) {
            result.getData().setUseState(1);
            result.getData().setUseTiem(cvi.getOperatorTime());
            result.getData().setUseTime(cvi.getOperatorTime());
            result.setCode(ClientCode_OpenAPI.Used.getCode());
            result.setMessage(ClientCode_OpenAPI.Used.getDesc());
            return result;
        }

        result.getData().setUseState(2);
        result.getData().setUseTiem(null);
        result.getData().setUseTime(null);
        return result;
    }

    /**
     * 核销撤销接口【第三方平台专用】
     * @param param
     * @return
     */
    public APIResponse<CancelUseModel> cancelUse(CancelUseParam param) throws Exception {
        APIResponse<CancelUseModel> response = new APIResponse<>();

        CancelVerifiParam _param = CouponMapping.INSTANCE.mapOpenApiCancelUseParamToCancelVerifiParam(param);
        _param.setChangeChannel(CouponChangeChannelV2.OpenPlatform.getCode());
        _param.setChangePlatform(CouponChangePlatformV2.Web.getCode());

        // 兼容没有前缀的第三方VCode
        if (_param.getCouponInfoList() != null && !_param.getCouponInfoList().isEmpty()) {
            List<CardVoucherInfo> couponList = openVCodeService.getCVIInfoList(param.getCouponInfoList().get(0).getMallID(),
                    param.getCouponInfoList().stream().map(CouponInfo_CancelVerifiParam::getVCode).collect(Collectors.toList()));
            if (couponList == null || couponList.isEmpty()) {
                response.setCode(APIClientCode.DataError.getCode());
                response.setMessage(APIClientCode.DataError.getDesc() + "【未获取到对应券信息】");
                return response;
            }
            for (CouponInfo_CancelVerifiParam item : _param.getCouponInfoList()) {
                CardVoucherInfo coupon = couponList.stream()
                        .filter(x -> x.getVCode().contains(item.getVCode()))
                        .findFirst()
                        .orElse(null);
                if (coupon != null) {
                    item.setVCode(coupon.getVCode());
                }
            }
        }

        APIResponse<CancelVerifiModel> rawResult = useService.cancelVerifi(_param);
        response.setCode(rawResult.getCode());
        response.setMessage(rawResult.getMessage());
        response.setData(CouponMapping.INSTANCE.mapCancelVerifiModelToOpenApiCancelUseModel(rawResult.getData()));

        // 开放平台特殊处理，如果是第三方展示类型的券码，则去掉前缀
        if (response.getData() != null && response.getData().getCouponInfoList() != null && !response.getData().getCouponInfoList().isEmpty()) {
            List<Long> couponIDs = response.getData().getCouponInfoList().stream()
                    .map(CouponInfo_CancelVerifi::getCVIID)
                    .collect(Collectors.toList());
            List<CouponAffiliate> couponAffiliateList = couponAffiliateRepo.getListByCouponIDs(couponIDs);
            if (couponAffiliateList != null && !couponAffiliateList.isEmpty()) {
                for (CouponInfo_CancelVerifi item : response.getData().getCouponInfoList()) {
                    CouponAffiliate couponAffiliate = couponAffiliateList.stream()
                            .filter(x -> x.getCouponID() == item.getCVIID())
                            .findFirst()
                            .orElse(null);
                    if (couponAffiliate != null) {
                        item.setVCode(CouponBusiness.getVCodeByShowType(item.getVCode(), couponAffiliate.getShowType()));
                    }
                }
            }
        }

        return response;
    }

    /**
     * 券领取撤销（券作废）【第三方平台专用】
     * @param request
     * @return
     */
    public OpenAPIResponse<List<CancelByBusinessIDModel>> cancelByBusinessID(CancelByBusinessIDParam request) {
        com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param.CancelByBusinessIDParam param = CouponMapping.INSTANCE.mapOpenApiCancelByBusinessIDParamToCancelByBusinessIDParam(request);
        param.setChangeChannel(CouponChangeChannelV2.OpenPlatform.getCode());
        param.setChangePlatform(CouponChangePlatformV2.Web.getCode());

        OpenAPIResponse<List<CancelByBusinessIDModel>> result = new OpenAPIResponse<>();

        var rawResult = invalidService.cancelByBusinessID(param);
        result.setCode(rawResult.getCode());
        result.setMessage(rawResult.getMessage());
        result.setData(CouponMapping.INSTANCE.mapCancelByBusinessIDModelListToOpenApiCancelByBusinessIDModelList(rawResult.getData()));

        // 返回的VCode做特殊处理（去掉前缀）
        if (result.getData() != null && !result.getData().isEmpty()) {
            List<Long> couponIDs = result.getData().stream().map(CancelByBusinessIDModel::getCVIID).collect(Collectors.toList());
            List<CouponAffiliate> couponAffiliateList = couponAffiliateRepo.getBaseListByCouponIDs(couponIDs);
            if (couponAffiliateList == null || couponAffiliateList.isEmpty()) {
                return result;
            }

            for (CancelByBusinessIDModel item : result.getData()) {
                CouponAffiliate couponAffiliate = couponAffiliateList.stream()
                        .filter(x -> x.getCouponID() == item.getCVIID())
                        .findFirst()
                        .orElse(null);

                if (couponAffiliate == null) {
                    continue;
                }
                item.setVCode(CouponBusiness.getVCodeByShowType(item.getVCode(), couponAffiliate.getShowType()));
            }
        }

        return result;
    }

    /**
     * 券 冻结/解冻接口【第三方平台专用】
     *
     * @param request 请求参数
     * @return 冻结/解冻结果
     */
    public OpenAPIResponse<FreezeAndThawModel> freezeAndThaw(FreezeAndThawParam request) {
        FreezeAndThawV2Param param = CouponMapping.INSTANCE.mapOpenApiFreezeAndThawParamToFreezeAndThawV2Param(request);
        param.setChangeChannel(CouponChangeChannelV2.OpenPlatform.getCode());
        param.setChangePlatform(CouponChangePlatformV2.Web.getCode());

        APIResponse<FreezeAndThawV2Model> rawResult = freezeService.freezeAndThaw(param);

        if (rawResult.getData() != null && rawResult.getData().getFreezeAndThawV2List() != null
                && !rawResult.getData().getFreezeAndThawV2List().isEmpty()) {
            List<Long> couponIDs = rawResult.getData().getFreezeAndThawV2List().stream()
                    .map(FreezeAndThawV2_Out::getCouponID)
                    .collect(Collectors.toList());

            List<CouponAffiliate> couponAffiliateList = couponAffiliateRepo.getBaseListByCouponIDs(couponIDs);

            if (couponAffiliateList != null && !couponAffiliateList.isEmpty()) {
                for (FreezeAndThawV2_Out item : rawResult.getData().getFreezeAndThawV2List()) {
                    CouponAffiliate couponAffiliate = couponAffiliateList.stream()
                            .filter(x -> x.getCouponID() == item.getCouponID())
                            .findFirst()
                            .orElse(null);

                    if (couponAffiliate != null) {
                        item.setVCode(CouponBusiness.getVCodeByShowType(item.getVCode(), couponAffiliate.getShowType()));
                    }
                }
            }
        }

        return CouponMapping.INSTANCE.mapApiFreezeAndThawV2ModelToOpenApiFreezeAndThawModel(rawResult);
    }
}
