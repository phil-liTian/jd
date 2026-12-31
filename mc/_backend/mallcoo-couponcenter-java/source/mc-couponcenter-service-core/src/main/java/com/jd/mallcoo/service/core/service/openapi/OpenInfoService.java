package com.jd.mallcoo.service.core.service.openapi;

import cn.hutool.system.UserInfo;
import com.jd.mallcoo.common.business.CouponBusiness;
import com.jd.mallcoo.common.serviceclientcode.ClientCode_OpenAPI;
import com.jd.mallcoo.common.utils.Tuple;
import com.jd.mallcoo.enums.CommonEnum;
import com.jd.mallcoo.enums.basic.CardVoucherType;
import com.jd.mallcoo.enums.basic.UseCouponState;
import com.jd.mallcoo.pojo.custom.MallConfigByCoupon;
import com.jd.mallcoo.pojo.info.CardVoucherInfo;
import com.jd.mallcoo.pojo.info.CouponAffiliate;
import com.jd.mallcoo.pojo.rule.VerificationRule;
import com.jd.mallcoo.service.contract.APIClientCode;
import com.jd.mallcoo.service.contract.APIResponse;
import com.jd.mallcoo.service.contract.OpenAPIResponse;
import com.jd.mallcoo.service.contract.dto.v1.openapi.entity.CouponPageByUID_Out;
import com.jd.mallcoo.service.contract.dto.v1.openapi.entity.GetCouponByUserAndShop_CouponInfo;
import com.jd.mallcoo.service.contract.dto.v1.openapi.entity.GetCouponInfoByUseState_Out;
import com.jd.mallcoo.service.contract.dto.v1.openapi.model.*;
import com.jd.mallcoo.service.contract.dto.v1.openapi.param.*;
import com.jd.mallcoo.service.core.objmapping.CouponMapping;
import com.jd.mallcoo.service.core.repository.coupon.*;
import com.jd.mallcoo.service.core.repository.custom.*;
import com.jd.mallcoo.service.core.repository.rule.*;
import com.jd.mallcoo.service.core.service.coupon.CouponInfoService;
import com.jd.mallcoo.service.core.service.coupon.MyCouponService;
import com.jd.mallcoo.service.core.service.othersys.UserService;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.*;
import java.util.stream.Collectors;
import java.time.LocalDateTime;
import java.time.LocalTime;
import java.util.concurrent.CompletableFuture;


/**
 * 开放平台 查询信息service
 */
@Service
public class OpenInfoService {

    // 服务注入

    /**
     * 券模板 仓储
     */
    @Autowired
    private CouponRuleRepository couponRuleRepo;

    /**
     * 券 仓储
     */
    @Autowired
    private CardVoucherInfoRepository couponRepo;

    /**
     * 券附属信息 仓储
     */
    @Autowired
    private CouponAffiliateRepository couponAffiliateRepo;

    /**
     * 我的券service
     */
    @Autowired
    private MyCouponService myCouponService;

    /**
     * 开放平台券码service
     */
    @Autowired
    private OpenVCodeService openVCodeService;

    /**
     * 券信息service
     */
    @Autowired
    private CouponInfoService couponInfoService;

    /**
     * 核销商户仓储
     */
    @Autowired
    private VerificationRuleRepository verificationRuleRepo;

    /**
     * 用户service
     */
    @Autowired
    private UserService userService;

    /**
     * 查券商场集合配置表-定制接口使用 仓储
     */
    @Autowired
    private MallConfigByCouponRepository mallConfigByCouponRepo;

    // 获取当前用户在特点商户下的券列表接口【第三方平台专用】

    /**
     * 获取当前用户在特点商户下可以核销的券列表接口【第三方平台专用】
     */
    public OpenAPIResponse<GetCouponByUserAndShopModel> getCouponByUserAndShop(GetCouponByUserAndShopParam param) {
        OpenAPIResponse<GetCouponByUserAndShopModel> result = new OpenAPIResponse<>();
        if (param.getMallID() < 1 || param.getMinID() < 0 || param.getPageSize() < 1 || param.getUserID() < 1) {
            result.setCode(ClientCode_OpenAPI.ParameterError.getCode());
            result.setMessage(ClientCode_OpenAPI.ParameterError.getDesc());
            return result;
        }

        // 获取当前用户下状态正常的券
        GetCouponListByShopParam gclbsRequest = CouponMapping.INSTANCE.mapGetCouponListByShopParamToGetCouponListByShopParam(param);
        // 此处只查可用券
        gclbsRequest.setUseStateList(Arrays.asList(UseCouponState.Normal.getCode()));
        var getCouponListByShopResult = getCouponListByShop(gclbsRequest, null);
        if (getCouponListByShopResult.getCode() != ClientCode_OpenAPI.Success.getCode()) {
            result.setCode(getCouponListByShopResult.getCode());
            result.setMessage(getCouponListByShopResult.getMessage());
            return result;
        }
        List<CardVoucherInfo> couponList = getCouponListByShopResult.getData().getItem1();
        result.setData(new GetCouponByUserAndShopModel());
        result.getData().setCount((int) getCouponListByShopResult.getData().getItem2());

        // 获取其对应的附属信息
        List<CouponAffiliate> allCouponAffiliateList = couponAffiliateRepo.getListByCouponIDs(couponList.stream().map(CardVoucherInfo::getId).collect(Collectors.toList()));
        if (allCouponAffiliateList == null || allCouponAffiliateList.isEmpty()) {
            result.setCode(ClientCode_OpenAPI.DataIsNull.getCode());
            result.setMessage(ClientCode_OpenAPI.DataIsNull.getDesc());
            return result;
        }
        Map<Long, CouponAffiliate> allCouponAffiliateDic = allCouponAffiliateList.stream()
                .collect(Collectors.toMap(CouponAffiliate::getCouponID, ca -> ca));

        // 拼接结果集
        for (CardVoucherInfo item : couponList) {
            if (!allCouponAffiliateDic.containsKey(item.getId())) {
                continue;
            }
            CouponAffiliate couponAffiliate = allCouponAffiliateDic.get(item.getId());

            GetCouponByUserAndShop_CouponInfo model = new GetCouponByUserAndShop_CouponInfo();
            model.setCouponID(item.getId());
            model.setCouponName(couponAffiliate.getName());
            model.setCouponRuleNo(couponAffiliate.getCouponCenterRuleNo());
            model.setCouponSubtitle(couponAffiliate.getSubtitle());
            model.setCouponType(couponAffiliate.getType());
            model.setDPTList(CouponMapping.INSTANCE.mapDailyPartTimeModels(couponAffiliate.getDPTList()));
            model.setEnableTime(item.getEnableTime());
            model.setOverdueTime(item.getOverdueTime());
            model.setPartTimeList(couponAffiliate.getPartTimeList());
            model.setVCode(CouponBusiness.getVCodeByShowType(item.getVCode(), couponAffiliate.getShowType()));
            model.setCouponDesc(CouponBusiness.generateCouponDesc(CommonEnum.getEnum(couponAffiliate.getType(), CardVoucherType.class), couponAffiliate.getDiscountAmount(), couponAffiliate.getInsteadMoney(), couponAffiliate.getInsteadTime(),
                    couponAffiliate.getDeductible(), couponAffiliate.getReduceMoney(), couponAffiliate.getExchangeInfo(), couponAffiliate.getYouHuiInfo(), couponAffiliate.getDesc()));
            model.setDeductible(couponAffiliate.getDeductible() == null ? 0 : couponAffiliate.getDeductible().doubleValue());
            model.setDiscountAmount(couponAffiliate.getDiscountAmount() == null ? 0 : couponAffiliate.getDiscountAmount().doubleValue());
            model.setExchangeInfo(couponAffiliate.getExchangeInfo());
            model.setInsteadMoney(couponAffiliate.getInsteadMoney());
            model.setInsteadTime(couponAffiliate.getInsteadTime());
            model.setPromotionInfo(couponAffiliate.getYouHuiInfo());
            model.setReduceMoney(couponAffiliate.getReduceMoney() == null ? 0 : couponAffiliate.getReduceMoney().doubleValue());
            result.getData().getCouponInfoList().add(model);
        }

        return result;
    }

    /**
     * 获取当前用户在特点商户下指定使用状态的券列表接口【第三方平台专用】
     *
     * @param param 参数
     * @param mallIDList 一批商场ID
     * @return 券列表响应
     */
    public OpenAPIResponse<GetCouponByUseStateModel> getCouponByUseState(GetCouponByUseStateParam param, List<Long> mallIDList) {
        OpenAPIResponse<GetCouponByUseStateModel> result = new OpenAPIResponse<>();

        // 基础入参校验
        if (param == null || param.getMallID() < 1 || param.getMinID() < 0 || param.getPageSize() < 1
                || (StringUtils.isBlank(param.getMobile()) && StringUtils.isBlank(param.getMallCardNo()))
                || param.getUseStateList() == null || param.getUseStateList().isEmpty()) {
            result.setCode(ClientCode_OpenAPI.ParameterError.getCode());
            result.setMessage(ClientCode_OpenAPI.ParameterError.getDesc());
            return result;
        }

        var userResponse = userService.getUser(param.getMallID(), param.getMobile(), param.getInternationalMobileCode(), param.getMallCardNo());
        if (userResponse.getCode() != APIClientCode.Success.getCode()) {
            result.setCode(userResponse.getCode());
            result.setMessage(userResponse.getMessage());
            return result;
        }

        // 获取当前用户下指定状态的券
        GetCouponListByShopParam gclbsRequest = CouponMapping.INSTANCE.mapGetCouponListByShopParamToGetCouponListByShopParam(param);
        gclbsRequest.setUserID(userResponse.getData().getUserID());
        OpenAPIResponse<Tuple<List<CardVoucherInfo>, Integer>> getCouponListByShopResult = getCouponListByShop(gclbsRequest, mallIDList);
        if (getCouponListByShopResult.getCode() != ClientCode_OpenAPI.Success.getCode()) {
            result.setCode(getCouponListByShopResult.getCode());
            result.setMessage(getCouponListByShopResult.getMessage());
            return result;
        }

        List<CardVoucherInfo> couponList = getCouponListByShopResult.getData().getItem1();
        result.setData(new GetCouponByUseStateModel());
        result.getData().setCount(getCouponListByShopResult.getData().getItem2());

        // 获取其对应的附属信息
        List<CouponAffiliate> allCouponAffiliateList = couponAffiliateRepo.getListByCouponIDs(couponList.stream().map(CardVoucherInfo::getId).collect(Collectors.toList()));
        if (allCouponAffiliateList == null || allCouponAffiliateList.isEmpty()) {
            result.setCode(ClientCode_OpenAPI.DataIsNull.getCode());
            result.setMessage(ClientCode_OpenAPI.DataIsNull.getDesc());
            return result;
        }
        Map<Long, CouponAffiliate> allCouponAffiliateDic = allCouponAffiliateList.stream()
                .collect(Collectors.toMap(CouponAffiliate::getCouponID, ca -> ca));

        // 拼接结果集
        for (CardVoucherInfo item : couponList) {
            if (!allCouponAffiliateDic.containsKey(item.getId())) {
                continue;
            }
            CouponAffiliate couponAffiliate = allCouponAffiliateDic.get(item.getId());

            GetCouponInfoByUseState_Out model = getCouponInfoByUseStateModel(item, couponAffiliate);
            result.getData().getCouponInfoList().add(model);
        }

        return result;
    }


    /**
     * 获取当前用户在特点商户下指定使用状态和指定一批商场下的券列表接口【第三方平台专用】
     *
     * @param param 请求参数
     * @return 券列表响应
     */
    public OpenAPIResponse<GetCouponByUseStateModel> getCouponByUseStateAndMalls(GetCouponByUseStateParam param) {
        MallConfigByCoupon mcbc = mallConfigByCouponRepo.getByMall(param.getMallID());
        if (mcbc == null) {
            OpenAPIResponse<GetCouponByUseStateModel> response = new OpenAPIResponse<>();
            return response.setFail(ClientCode_OpenAPI.DataIsNull, "未获取到对应配置数据");
        }

        return getCouponByUseState(param, mcbc.getMallIDList());
    }

    /**
     * 拼接用户券信息实体
     * @param coupon 券信息
     * @param couponAffiliate 券附属信息
     * @return 用户券信息实体
     */
    private GetCouponInfoByUseState_Out getCouponInfoByUseStateModel(CardVoucherInfo coupon, CouponAffiliate couponAffiliate) {
        GetCouponInfoByUseState_Out model = new GetCouponInfoByUseState_Out();
        model.setMallID(coupon.getMallID());
        model.setUseTime(coupon.getOperatorTime());
        model.setCouponID(coupon.getId());
        model.setCouponName(couponAffiliate.getName());
        model.setCouponRuleNo(couponAffiliate.getCouponCenterRuleNo());
        model.setCouponSubtitle(couponAffiliate.getSubtitle());
        model.setCouponType((int) couponAffiliate.getType());
        model.setDPTList(CouponMapping.INSTANCE.mapDailyPartTimeModels(couponAffiliate.getDPTList()));
        model.setEnableTime(coupon.getEnableTime());
        model.setOverdueTime(coupon.getOverdueTime());
        model.setReceiveTime(coupon.getReceiveTime());
        model.setPartTimeList(couponAffiliate.getPartTimeList());
        model.setVCode(CouponBusiness.getVCodeByShowType(coupon.getVCode(), couponAffiliate.getShowType()));
        model.setCouponDesc(CouponBusiness.generateCouponDesc(CommonEnum.getEnum(couponAffiliate.getType(),CardVoucherType.class), couponAffiliate.getDiscountAmount(), couponAffiliate.getInsteadMoney(), couponAffiliate.getInsteadTime(),
                couponAffiliate.getDeductible(), couponAffiliate.getReduceMoney(), couponAffiliate.getExchangeInfo(), couponAffiliate.getYouHuiInfo(), couponAffiliate.getDesc()));
        model.setDeductible(couponAffiliate.getDeductible() == null ? 0 : couponAffiliate.getDeductible().doubleValue());
        model.setDiscountAmount(couponAffiliate.getDiscountAmount() == null ? 0 : couponAffiliate.getDiscountAmount().doubleValue());
        model.setExchangeInfo(couponAffiliate.getExchangeInfo());
        model.setInsteadMoney(couponAffiliate.getInsteadMoney());
        model.setInsteadTime(couponAffiliate.getInsteadTime());
        model.setPromotionInfo(couponAffiliate.getYouHuiInfo());
        model.setReduceMoney(couponAffiliate.getReduceMoney() == null ? 0 : couponAffiliate.getReduceMoney().doubleValue());

        model.setUseState(coupon.getUseState());

        return model;
    }

    /**
     * 获取指定用户下的指定状态的券集合
     *
     * @param param      接口入参
     * @param mallIDList 一批商场ID
     * @return 券集合和总数量
     */
    private OpenAPIResponse<Tuple<List<CardVoucherInfo>, Integer>> getCouponListByShop(GetCouponListByShopParam param, List<Long> mallIDList) {
        OpenAPIResponse<Tuple<List<CardVoucherInfo>, Integer>> result = new OpenAPIResponse<>();

        List<CardVoucherInfo> allCouponList = couponRepo.getByUserList(param, mallIDList);
        if (allCouponList == null || allCouponList.isEmpty()) {
            result.setCode(ClientCode_OpenAPI.DataIsNull.getCode());
            result.setMessage(ClientCode_OpenAPI.DataIsNull.getDesc());
            return result;
        }

        // 如果传入核销商户，则需要根据核销商户做限制，如果没传，则不限制
        List<CardVoucherInfo> couponList = allCouponList;
        if (param.getShopID() > 0) {
            // 获取其对应的核销商户信息
            List<VerificationRule> vrList = verificationRuleRepo.getListByVersionIDsAndShopID(
                    allCouponList.stream().map(CardVoucherInfo::getVerifiRuleVersionID).collect(Collectors.toList()),
                    param.getShopID());
            couponList = allCouponList.stream()
                    .filter(x -> vrList.stream().map(VerificationRule::getId).collect(Collectors.toList()).contains(x.getVerifiRuleVersionID()))
                    .collect(Collectors.toList());
            if (couponList == null || couponList.isEmpty()) {
                result.setCode(ClientCode_OpenAPI.DataIsNull.getCode());
                result.setMessage(ClientCode_OpenAPI.DataIsNull.getDesc());
                return result;
            }
        }

        // 获取当前查询条件下的总数量
        long totalCount = couponRepo.getByUserListCount(param, mallIDList);
        if (param.getShopID() > 0) {    // 表示还要根据核销商户再做过滤
            totalCount = couponList.size();
        }

        List<CardVoucherInfo> pageCouponList = couponList.stream().sorted((a, b) -> Long.compare(a.getId(), b.getId())).limit(param.getPageSize()).collect(Collectors.toList());
        result.setData(new Tuple<>(pageCouponList, (int) totalCount));
        return result;
    }

    /**
     * 根据UID查询该用户所有指定的券（分页）【第三方平台专用】
     *
     * @param request 请求参数
     * @param couponMaxPageSize 每批次最大获取数据量
     * @return 券信息列表
     */
    public OpenAPIResponse<CouponPageByUIDModel> couponPageByUID(CouponPageByUIDParam request, int couponMaxPageSize) {
        com.jd.mallcoo.service.contract.dto.v1.querycoupon.param.CouponPageByUIDParam param = CouponMapping.INSTANCE.mapOpenApiCouponPageByUIDParamToCouponPageByUIDParam(request);
        var rawResult = myCouponService.couponPageByUID(param, couponMaxPageSize);

        OpenAPIResponse<CouponPageByUIDModel> result = CouponMapping.INSTANCE.mapApiCouponPageByUIDModelToOpenAPIApiCouponPageByUIDModel(rawResult);

        // 开放平台处理卡券VCode
        if (result.getData() != null && result.getData().getCouponPageByUIDList() != null && !result.getData().getCouponPageByUIDList().isEmpty()) {
            for (CouponPageByUID_Out item : result.getData().getCouponPageByUIDList()) {
                item.setVCode(CouponBusiness.getVCodeByShowType(item.getVCode(), item.getShowType()));
            }
        }

        return result;
    }

    /**
     * 根据CouponID或VCode获取指定券的明细【第三方平台专用】
     * @param request 请求参数
     * @return 券明细信息
     */
    public OpenAPIResponse<CouponByIDOrVCodeModel> couponByIDOrVCode(CouponByIDOrVCodeParam request) {
        OpenAPIResponse<CouponByIDOrVCodeModel> result = new OpenAPIResponse<>();

        // 兼容第三方券展示类型的没有前缀的VCode
        if (request.getVCode() != null && !request.getVCode().isEmpty()) {
            try {
                var cvi = openVCodeService.getCVIInfo(request.getMallID(), request.getVCode());
                if (cvi != null) {
                    request.setVCode(cvi.getVCode());
                }
            } catch (Exception e) {
                // 处理异常
            }
        }

        try {
            var _param = CouponMapping.INSTANCE.toOpenApiCouponByIDOrVCodeParamToCouponByIDOrVCodeParam(request);
            var rawResult = couponInfoService.couponByIDOrVCode(_param);
            result = CouponMapping.INSTANCE.mapApiCouponByIDOrVCodeModelToOpenApiCouponByIDOrVCodeModel(rawResult);

            // 开放平台处理卡券VCode
            if (result.getData() != null) {
                result.getData().setVCode(CouponBusiness.getVCodeByShowType(result.getData().getVCode(), result.getData().getShowType()));
            }
        } catch (Exception e) {
            result.setCode(ClientCode_OpenAPI.Fail.getCode());
            result.setMessage("系统错误");
        }

        return result;
    }

}
