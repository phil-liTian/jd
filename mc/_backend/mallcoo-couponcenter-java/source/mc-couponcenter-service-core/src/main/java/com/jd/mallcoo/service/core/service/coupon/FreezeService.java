package com.jd.mallcoo.service.core.service.coupon;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

import com.fasterxml.jackson.core.type.TypeReference;
import com.jd.mallcoo.common.component.CouponApiUrl;
import com.jd.mallcoo.common.component.HttpCommon;
import com.jd.mallcoo.common.utils.JsonUtil;
import com.jd.mallcoo.enums.CommonEnum;
import com.jd.mallcoo.enums.State;
import com.jd.mallcoo.enums.basic.PlatformType;
import com.jd.mallcoo.enums.basic.SupportAbility;
import com.jd.mallcoo.enums.info.CouponChangeType;
import com.jd.mallcoo.pojo.basic.PlatformConfig;
import com.jd.mallcoo.pojo.info.CardVoucherInfo;
import com.jd.mallcoo.pojo.info.CouponLifeCycle;
import com.jd.mallcoo.service.contract.APIClientCode;
import com.jd.mallcoo.service.contract.APIResponse;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param.FreezeAndThawParam;
import com.jd.mallcoo.service.contract.dto.v1.rule.model.GetDistributionForGroupRuleModel;
import com.jd.mallcoo.service.contract.dto.v2.operatingcoupon.entity.FreezeAndThawV2_Out;
import com.jd.mallcoo.service.contract.dto.v2.operatingcoupon.model.FreezeAndThawV2Model;
import com.jd.mallcoo.service.contract.dto.v2.operatingcoupon.param.FreezeAndThawV2Param;
import com.jd.mallcoo.service.core.objmapping.CouponMapping;
import com.jd.mallcoo.service.core.repository.basic.PlatformConfigRepository;
import com.jd.mallcoo.service.core.repository.coupon.CardVoucherInfoRepository;
import com.jd.mallcoo.service.core.repository.coupon.CouponLifeCycleRepository;
import com.jd.mallcoo.service.inner.contract.v2.coupon.entity.InnerFreezeAndThawV2_Out;
import com.jd.mallcoo.service.inner.contract.v2.coupon.model.InnerFreezeAndThawV2Model;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.core.ParameterizedTypeReference;
import org.springframework.stereotype.Service;


/**
 * 券 冻结/解冻 service
 */
@Service
public class FreezeService {

    @Autowired
    private CardVoucherInfoRepository couponRepo;

    @Autowired
    private CouponLifeCycleRepository couponLifeRepo;

    @Autowired
    private PlatformConfigRepository pConfigRepo;

    @Autowired
    private HttpCommon httpCommon;

    /**
     * 券冻结与解冻(恢复正常)【此接口执行的结果要么成功要么失败，不会存在部分成功的情况】
     */
    public APIResponse freezeAndThawAllSuccess(FreezeAndThawParam request) {
        FreezeAndThawV2Param v2Request = null;
        if (request != null) {
            v2Request = CouponMapping.INSTANCE.mapFreezeAndThawParamToFreezeAndThawV2Param(request);
            v2Request.setIsAllSuccess(true);
        }
        APIResponse<FreezeAndThawV2Model> ftResponse = freezeAndThawConduct(v2Request, 1);

        APIResponse response = new APIResponse();
        response.setCode(ftResponse.getCode());
        response.setMessage(ftResponse.getMessage());
        if (response.getCode() == APIClientCode.Success.getCode()) {
            FreezeAndThawV2_Out failOut = ftResponse.getData().getFreezeAndThawV2List().stream()
                    .filter(x -> x.getCode() != APIClientCode.Success.getCode() && x.getCode() != APIClientCode.CouponIsFreezeAndThaw.getCode())
                    .findFirst()
                    .orElse(null);
            if (failOut != null) {
                response.setCode(failOut.getCode());
                response.setMessage(failOut.getMessage());
            }
        }

        return response;
    }

    /**
     * 券冻结与解冻(恢复正常)【支持全部成功或部分成功】
     */
    public APIResponse<FreezeAndThawV2Model> freezeAndThaw(FreezeAndThawV2Param request) {
        return freezeAndThawConduct(request, 2);
    }

    /**
     * 券冻结与解冻(恢复正常)【支持部分成功】
     */
    private APIResponse<FreezeAndThawV2Model> freezeAndThawConduct(FreezeAndThawV2Param request, int version) {
        APIResponse<FreezeAndThawV2Model> response = new APIResponse<>();

        if (request == null || request.getMallID() <= 0 || (request.getCouponID() <= 0 && (request.getBussinessID() == null || request.getBussinessID().trim().isEmpty()))) {
            response.setCode(APIClientCode.ParamError.getCode());
            response.setMessage(APIClientCode.ParamError.getDesc());
            return response;
        }

        APIResponse<List<CardVoucherInfo>> checkCouponResponse = checkCouponInfo(request);
        if (checkCouponResponse.getCode() != APIClientCode.Success.getCode()) {
            response.setCode(checkCouponResponse.getCode());
            response.setMessage(checkCouponResponse.getMessage());
            return response;
        }
        List<CardVoucherInfo> couponList = checkCouponResponse.getData();

        Map<PlatformType, FreezeAndThawV2Param> modulRequestDic = getModulRequest(request, couponList);

        response = callModul(request, modulRequestDic, couponList, version);

        responseIDConvert(response, couponList);

        return response;
    }

    /**
     * 券信息获取及验证
     * @param request
     * @return
     */
    private APIResponse<List<CardVoucherInfo>> checkCouponInfo(FreezeAndThawV2Param request) {
        APIResponse<List<CardVoucherInfo>> response = new APIResponse<>();

        List<CardVoucherInfo> couponList = couponRepo.getListByIDOrBusinessID(request.getMallID(), request.getUserID(), request.getBussinessID(), request.getCouponID());
        if (couponList == null || couponList.isEmpty()) {
            response.setCode(APIClientCode.DataError.getCode());
            response.setMessage(APIClientCode.DataError.getDesc() + "[05]");
            return response;
        }

        APIResponse checkSAResponse = checkSupportAbility(couponList, request.getIsAllSuccess());
        if (checkSAResponse.getCode() != APIClientCode.Success.getCode()) {
            response.setCode(checkSAResponse.getCode());
            response.setMessage(checkSAResponse.getMessage());
            return response;
        }

        response.setData(couponList);
        return response;
    }

    /**
     * 冻结/解冻 能力校验
     * @param couponList
     * @param isAllSuccess
     * @return
     */
    private APIResponse checkSupportAbility(List<CardVoucherInfo> couponList, boolean isAllSuccess) {
        APIResponse response = new APIResponse();

        if (couponList.stream().map(CardVoucherInfo::getPlatformType).distinct().count() >= 2 && isAllSuccess) {
            response.setCode(APIClientCode.NotSupportAbility.getCode());
            response.setMessage(APIClientCode.NotSupportAbility.getDesc() + "（全部成功）[1]");
            return response;
        }

        PlatformConfig pConfig = pConfigRepo.getByPlatformType(CommonEnum.getEnum(couponList.get(0).getPlatformType(), PlatformType.class));

        boolean canFree = pConfig.getIncludeSupportList().contains(SupportAbility.Freeze.getCode());
        if (!canFree) {
            response.setCode(APIClientCode.NotSupportAbility.getCode());
            response.setMessage(String.format("%s不支持券冻结/解冻【%d】", CommonEnum.getEnum(pConfig.getPlatformType(), PlatformType.class).getDesc(), response.getCode()));
            return response;
        }

        boolean canFreeIsAllSuccess = pConfig.getIncludeSupportList().contains(SupportAbility.FreezeAllSuccess.getCode());
        if (!canFreeIsAllSuccess) {
            response.setCode(APIClientCode.NotSupportAbility.getCode());
            response.setMessage(String.format("%s不支持全部成功【%d】", CommonEnum.getEnum(pConfig.getPlatformType(), PlatformType.class).getDesc(), response.getCode()));
            return response;
        }

        return response;
    }

    /**
     * 获取各模块请求入参
     * @param request
     * @param couponList
     * @return
     */
    private Map<PlatformType, FreezeAndThawV2Param> getModulRequest(FreezeAndThawV2Param request, List<CardVoucherInfo> couponList) {
        Map<PlatformType, FreezeAndThawV2Param> modulRequestDic = new HashMap<>();

        Map<Integer, List<CardVoucherInfo>> couponLookup = couponList.stream()
                .collect(Collectors.groupingBy(CardVoucherInfo::getPlatformType));

        for (Map.Entry<Integer, List<CardVoucherInfo>> entry : couponLookup.entrySet()) {
            FreezeAndThawV2Param modulRequest = CouponMapping.INSTANCE.mapFreezeAndThawV2Param(request);
            if (modulRequest.getCouponID() > 0) {
                modulRequest.setCouponID(entry.getValue().get(0).getPlatformID());
            }

            modulRequestDic.put(CommonEnum.getEnum(entry.getKey(), PlatformType.class), modulRequest);
        }

        return modulRequestDic;
    }

    /**
     * 调用各券模块接口
     * @param request
     * @param modulRequestDic
     * @param couponList
     * @param version
     * @return
     */
    private APIResponse<FreezeAndThawV2Model> callModul(FreezeAndThawV2Param request,
                                                        Map<PlatformType, FreezeAndThawV2Param> modulRequestDic, List<CardVoucherInfo> couponList, int version) {
        APIResponse<FreezeAndThawV2Model> response = new APIResponse<>();
        response.setData(new FreezeAndThawV2Model());
        response.getData().setFreezeAndThawV2List(new ArrayList<>());

        List<CardVoucherInfo> successCouponList = new ArrayList<>();

        APIResponse<InnerFreezeAndThawV2Model> modulResponse = null;
        for (Map.Entry<PlatformType, FreezeAndThawV2Param> modulRequestKV : modulRequestDic.entrySet()) {
            try {
                String freezeAndThawUrl = getFreezeAndThawUrl(version);
                String bodyString = httpCommon.modulInvoke(modulRequestKV.getKey().getCode(), freezeAndThawUrl, request);
                modulResponse = JsonUtil.string2Obj(bodyString, new TypeReference<APIResponse<InnerFreezeAndThawV2Model>>() {
                });

                disposeModulResponse(response, modulRequestKV, modulResponse, couponList, successCouponList);
            } catch (Exception ex) {
                if (response.getData().getFreezeAndThawV2List().isEmpty()) {
                    response.setCode(APIClientCode.Failure.getCode());
                    response.setMessage(ex.getMessage());
                    return response;
                }
            }
        }

        if (response.getData().getFreezeAndThawV2List().isEmpty() || modulRequestDic.size() == 1) {
            response.setCode(modulResponse.getCode());
            response.setMessage(modulResponse.getMessage());
            return response;
        }

        boolean isAllSuccess = response.getData().getFreezeAndThawV2List().stream()
                .allMatch(x -> x.getCode() == APIClientCode.Success.getCode());
        response.getData().setIsSuccess(isAllSuccess);

        redundantData(request, successCouponList);

        return response;
    }

    private String getFreezeAndThawUrl(int version) {
        switch (version) {
            case 1:
                return CouponApiUrl.FreezeAndThaw_V1_Url;
            case 2:
                return CouponApiUrl.FreezeAndThaw_V2_Url;
            default:
                return "";
        }
    }

    /**
     * 处理对券模块调用的结果
     * @param response
     * @param modulRequestKV
     * @param modulResponse
     * @param couponList
     * @param successCouponList
     */
    private void disposeModulResponse(APIResponse<FreezeAndThawV2Model> response, Map.Entry<PlatformType, FreezeAndThawV2Param> modulRequestKV,
                                      APIResponse<InnerFreezeAndThawV2Model> modulResponse, List<CardVoucherInfo> couponList, List<CardVoucherInfo> successCouponList) {
        if (modulResponse.getData() == null || modulResponse.getData().getFreezeAndThawV2List() == null) {
            return;
        }

        for (InnerFreezeAndThawV2_Out item : modulResponse.getData().getFreezeAndThawV2List()) {
            if (modulRequestKV.getKey() != PlatformType.Mallcoo) {
                if (item.getCode() == APIClientCode.Success.getCode()) {
                    CardVoucherInfo coupon = couponList.stream()
                            .filter(x -> x.getPlatformID() == item.getCouponID() && x.getPlatformType() == modulRequestKV.getKey().getCode())
                            .findFirst()
                            .orElse(null);
                    if (coupon != null) {
                        coupon.setState(item.getState());
                        successCouponList.add(coupon);

                        couponRepo.freezeAndThaw(coupon.getId(), coupon.getState());
                    }
                }
            }

            FreezeAndThawV2_Out ftOut = CouponMapping.INSTANCE.mapInnerFreezeAndThawV2OutToFreezeAndThawV2Out(item);
            ftOut.setPlatformType(modulRequestKV.getKey().getCode());
            response.getData().getFreezeAndThawV2List().add(ftOut);
            response.getData().setIsSuccess(modulResponse.getData().getIsSuccess());
        }
    }

    /**
     * 券中心冗余数据
     * @param request
     * @param successCouponList
     */
    private void redundantData(FreezeAndThawV2Param request, List<CardVoucherInfo> successCouponList) {
        if (successCouponList.isEmpty()) {
            return;
        }

        List<CouponLifeCycle> couponLifeList = new ArrayList<>();
        for (CardVoucherInfo coupon : successCouponList) {
            CouponLifeCycle couponLife = new CouponLifeCycle();
            couponLife.setCardVoucherInfoID(coupon.getId());
            couponLife.setCardVoucherRuleID(coupon.getCardVoucherRuleID());
            couponLife.setChangeChannel(request.getChangeChannel());
            couponLife.setChangePeople(request.getChangePeople());
            couponLife.setChangePeopleID(request.getChangePeopleID());
            couponLife.setChangePlatform(request.getChangePlatform());
            couponLife.setChangeTime(LocalDateTime.now());
            couponLife.setChangeType(coupon.getState() == State.Freezed.getCode() ? CouponChangeType.Freezed.getCode() : CouponChangeType.Restore.getCode());
            couponLife.setMallID(request.getMallID());
            couponLife.setOperatMallID(request.getMallID());
            couponLife.setUserID(coupon.getUserID());
            couponLife.setUserRefID(coupon.getUserRefID());
            couponLifeList.add(couponLife);
        }

        couponLifeRepo.insertBatch(couponLifeList);
    }

    /**
     * 结果集ID转换
     *
     * @param response  接口返回值
     * @param couponList 券信息集合
     */
    private void responseIDConvert(APIResponse<FreezeAndThawV2Model> response, List<CardVoucherInfo> couponList) {
        if (response.getCode() != APIClientCode.Success.getCode() || response.getData() == null ||
                response.getData().getFreezeAndThawV2List() == null ||
                response.getData().getFreezeAndThawV2List().isEmpty()) {
            return;
        }

        for (FreezeAndThawV2_Out ftOut : response.getData().getFreezeAndThawV2List()) {
            // 券ID及券码转换
            CardVoucherInfo coupon = couponList.stream()
                    .filter(x -> x.getPlatformID()==ftOut.getCouponID() && x.getPlatformType() == ftOut.getPlatformType())
                    .findFirst()
                    .orElse(null);

            if (coupon != null) {
                ftOut.setCouponID(coupon.getId());
                ftOut.setVCode(coupon.getVCode());
            }
        }
    }
}
