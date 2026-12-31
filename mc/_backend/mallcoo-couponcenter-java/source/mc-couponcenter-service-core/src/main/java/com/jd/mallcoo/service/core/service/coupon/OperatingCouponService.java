package com.jd.mallcoo.service.core.service.coupon;

import com.fasterxml.jackson.core.type.TypeReference;
import com.jd.mallcoo.common.component.CouponApiUrl;
import com.jd.mallcoo.common.component.HttpCommon;
import com.jd.mallcoo.common.utils.JsonUtil;
import com.jd.mallcoo.enums.CommonEnum;
import com.jd.mallcoo.enums.basic.PlatformType;
import com.jd.mallcoo.enums.info.CouponChangeType;
import com.jd.mallcoo.pojo.info.CardVoucherInfo;
import com.jd.mallcoo.pojo.info.CouponLifeCycle;
import com.jd.mallcoo.service.contract.APIClientCode;
import com.jd.mallcoo.service.contract.APIResponse;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param.MergeParam;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param.ReceiveByVCodeParam;
import com.jd.mallcoo.service.core.objmapping.CouponMapping;
import com.jd.mallcoo.service.core.repository.coupon.CardVoucherInfoRepository;
import com.jd.mallcoo.service.core.repository.coupon.CouponLifeCycleRepository;
import com.jd.mallcoo.service.core.repository.rule.PutInCouponManageRepository;
import com.jd.mallcoo.service.inner.contract.v1.coupon.model.InnerMergeModel;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.core.ParameterizedTypeReference;
import org.springframework.stereotype.Service;
import org.springframework.web.client.RestTemplate;
import org.mapstruct.Mapper;

import java.time.LocalDateTime;
import java.time.LocalTime;
import java.util.*;
import java.util.stream.Collectors;


/**
 * 券操作 service
 */
@Service
public class OperatingCouponService {


    @Autowired
    private HttpCommon httpCommon;


    /**
     * 券表 - 仓储
     */
    @Autowired
    private CardVoucherInfoRepository couponRepo;

    /**
     * 券生命周期表 - 仓储
     */
    @Autowired
    private CouponLifeCycleRepository couponLifeRepo;

    /**
     * 券投放表 - 仓储
     */
    @Autowired
    private PutInCouponManageRepository picmRepo;

    // 券合并

    /**
     * 券合并
     *
     * @param request 接口入参
     * @return
     */
    public APIResponse<Integer> merge(MergeParam request) {
        APIResponse<Integer> response = new APIResponse<>();

        // 基础参数校验
        if (request == null || request.getMallID() <= 0 || request.getOldUserID() <= 0 || request.getNewUserID() <= 0) {
            response.setCode(APIClientCode.ParamError.getCode());
            response.setMessage(APIClientCode.ParamError.getDesc());
            return response;
        }

        // 券信息获取及校验
        List<CardVoucherInfo> couponList = couponRepo.getListByUserID(request.getMallID(), request.getOldUserID());
        if (couponList == null || couponList.isEmpty()) {
            // 该用户没有券信息时，直接返回成功
            response.setCode(APIClientCode.Success.getCode());
            response.setMessage(APIClientCode.Success.getDesc());
            return response;
        }
        // 注：针对 券合并 的使用场景，无需做是否支持合并的能力校验

        // 获取各模块请求入参
        Map<PlatformType, MergeParam> modulRequestMap = mergeGetModulRequest(request, couponList);

        // 调用各券模块
        response = mergeCallModul(modulRequestMap, couponList);

        return response;
    }

    /**
     * 获取各券模块请求入参
     *
     * @param request    接口入参
     * @param couponList 要处理的券信息列表
     * @return
     */
    private Map<PlatformType, MergeParam> mergeGetModulRequest(MergeParam request, List<CardVoucherInfo> couponList) {
        Map<PlatformType, MergeParam> modulRequestMap = new HashMap<>();

        Map<Integer, List<CardVoucherInfo>> couponMap = couponList.stream()
                .collect(Collectors.groupingBy(CardVoucherInfo::getPlatformType));

        for (Map.Entry<Integer, List<CardVoucherInfo>> entry : couponMap.entrySet()) {
            MergeParam modulRequest = CouponMapping.INSTANCE.mapMergeParam(request);
            modulRequestMap.put(CommonEnum.getEnum(entry.getKey(), PlatformType.class), modulRequest);
        }

        return modulRequestMap;
    }

    /**
     * 调用各券模块接口
     *
     * @param modulRequestMap 各券模块接口入参
     * @param couponList      要操作的券信息集合
     * @return
     */
    private APIResponse<Integer> mergeCallModul(Map<PlatformType, MergeParam> modulRequestMap, List<CardVoucherInfo> couponList) {
        APIResponse<Integer> response = new APIResponse<>();

        // 调用各券模块接口
        APIResponse<InnerMergeModel> modulResponse = null;
        for (Map.Entry<PlatformType, MergeParam> modulRequestEntry : modulRequestMap.entrySet()) {
            try {
                String bodyString = httpCommon.modulInvoke(modulRequestEntry.getKey().getCode(), CouponApiUrl.Merge_V1_Url, modulRequestEntry.getValue());
                modulResponse = JsonUtil.string2Obj(bodyString, new TypeReference<APIResponse<InnerMergeModel>>() {
                });

                // 券模块接口的回参结果处理
                mergeDisposeModulResponse(response, modulRequestEntry, modulResponse, couponList);
            } catch (Exception ex) {
                // TODO
                // Raven.Rpc.Tracing.Helpers.TracingHelper.AddTraceLogsExtensions("CallModul Error", ex);

                if (response.getData() <= 0) {
                    response.setCode(APIClientCode.Failure.getCode());
                    response.setMessage(ex.getMessage());
                    return response;
                }
            }
        }

        // 总调用结果处理
        // 只调用了一个券模块时，外层Code就是这个券模块返回的Code
        if (response.getData() == 0 || modulRequestMap.keySet().size() == 1) {
            response.setCode(modulResponse.getCode());
            response.setMessage(modulResponse.getMessage());
            return response;
        }

        return response;
    }

    /**
     * 对券模块的调用结果处理
     *
     * @param response          接口返回值
     * @param modulRequestEntry 券模块接口入参
     * @param modulResponse     券模块接口回参
     * @param couponList        要操作的券集合
     */
    private void mergeDisposeModulResponse(APIResponse<Integer> response, Map.Entry<PlatformType, MergeParam> modulRequestEntry,
                                           APIResponse<InnerMergeModel> modulResponse, List<CardVoucherInfo> couponList) {
        if (modulResponse.getCode() != APIClientCode.Success.getCode()) {
            return;
        }

        response.setData(response.getData() + modulResponse.getData().getCount());

        // 猫酷券会直接操作表，不需要再次操作
        if (modulRequestEntry.getKey() == PlatformType.Mallcoo) {
            return;
        }

        // 将合并成功的券信息在 券中心冗余 信息
        if (couponList == null || couponList.isEmpty()) {
            return;
        }
        List<CardVoucherInfo> platformCouponList = couponList.stream()
                .filter(x -> x.getPlatformType() == modulRequestEntry.getKey().getCode())
                .collect(Collectors.toList());

        List<Long> ids = platformCouponList.stream().map(CardVoucherInfo::getId).collect(Collectors.toList());
        // 券合并
        MergeParam param = modulRequestEntry.getValue();
        couponRepo.merge(param.getMallID(), ids, param.getOldUserID(), param.getNewUserID(), param.getNewUserRefID(),
                param.getUserName(), param.getNickName(), param.getCardNo(), param.getMobile());

        // 创建券生命周期
        List<CouponLifeCycle> couponLifeList = new ArrayList<>();
        for (CardVoucherInfo platformCoupon : platformCouponList) {
            CouponLifeCycle couponLife = new CouponLifeCycle();
            couponLife.setCardVoucherInfoID(platformCoupon.getId());
            couponLife.setCardVoucherRuleID(platformCoupon.getCardVoucherRuleID());
            couponLife.setChangeChannel(modulRequestEntry.getValue().getChangeChannel());
            couponLife.setChangePeople(modulRequestEntry.getValue().getChangePeople());
            couponLife.setChangePeopleID(modulRequestEntry.getValue().getChangePeopleID());
            couponLife.setChangePlatform(modulRequestEntry.getValue().getChangePlatform());
            couponLife.setChangeTime(LocalDateTime.now());
            couponLife.setChangeType(CouponChangeType.Merge.getCode());
            couponLife.setMallID(modulRequestEntry.getValue().getMallID());
            couponLife.setUserID(modulRequestEntry.getValue().getNewUserID());
            couponLife.setUserIdOld(modulRequestEntry.getValue().getOldUserID());
            couponLife.setUserRefID(modulResponse.getData().getNewUserRefID());
            couponLifeList.add(couponLife);
        }
        couponLifeRepo.insertBatch(couponLifeList);
    }


    /**
     * 领取指定券
     * @param request
     * @return
     */
    public APIResponse receiveByVCode(ReceiveByVCodeParam request) {
        APIResponse response = new APIResponse();

        // 基础入参校验
        if (request == null || request.getMallID() <= 0 || request.getVCodeList() == null || request.getVCodeList().isEmpty()) {
            response.setCode(APIClientCode.ParamError.getCode());
            response.setMessage(APIClientCode.ParamError.getDesc());
            return response;
        }

        // 券信息获取及校验
        List<CardVoucherInfo> couponList = couponRepo.getBasicListByVCodes(request.getMallID(), request.getVCodeList());
        if (couponList == null || couponList.isEmpty()) {
            // 该用户没有券信息时，直接返回成功
            response.setCode(APIClientCode.Success.getCode());
            response.setMessage(APIClientCode.Success.getDesc());
            return response;
        }
        // 注：针对 券领取 的使用场景，无需做是否支持领取的能力校验

        // 获取券模块调用入参
        Map<PlatformType, ReceiveByVCodeParam> modulRequestMap = receiveGetModulRequest(request, couponList);

        // 处理成功的券信息集合
        List<CardVoucherInfo> successCouponList = new ArrayList<>();
        // 调用各券模块
        response = receiveCallModul(modulRequestMap, couponList, successCouponList);

        // 券中心数据冗余
        receiveRedundantData(successCouponList);

        return response;
    }

    /**
     * 获取各券模块请求入参
     * @param request 接口入参
     * @param couponList 要处理的券信息列表
     * @return
     */
    private Map<PlatformType, ReceiveByVCodeParam> receiveGetModulRequest(ReceiveByVCodeParam request, List<CardVoucherInfo> couponList) {
        Map<PlatformType, ReceiveByVCodeParam> modulRequestMap = new HashMap<>();

        Map<Integer, List<CardVoucherInfo>> couponMap = couponList.stream()
                .collect(Collectors.groupingBy(CardVoucherInfo::getPlatformType));

        for (Map.Entry<Integer, List<CardVoucherInfo>> entry : couponMap.entrySet()) {
            ReceiveByVCodeParam modulRequest = CouponMapping.INSTANCE.mapReceiveByVCodeParam(request);
            modulRequest.setVCodeList(entry.getValue().stream()
                    .map(CardVoucherInfo::getPlatformVCode)
                    .collect(Collectors.toList()));
            modulRequestMap.put(CommonEnum.getEnum(entry.getKey(),PlatformType.class), modulRequest);
        }

        return modulRequestMap;
    }

    /**
     * 调用各券模块接口
     * @param modulRequestMap 各券模块接口入参
     * @param allCouponList 所有需要处理的券信息集合
     * @param successCouponList 处理成功的券信息集合
     * @return
     */
    private APIResponse receiveCallModul(Map<PlatformType, ReceiveByVCodeParam> modulRequestMap,
                                         List<CardVoucherInfo> allCouponList,
                                         List<CardVoucherInfo> successCouponList) {
        APIResponse response = new APIResponse();

        // 调用各券模块接口
        APIResponse modulResponse = null;
        for (Map.Entry<PlatformType, ReceiveByVCodeParam> modulRequestEntry : modulRequestMap.entrySet()) {
            try {
                String bodyString = httpCommon.modulInvoke(modulRequestEntry.getKey().getCode(), CouponApiUrl.ReceiveByVCode_V1_Url, modulRequestEntry.getValue());
                modulResponse = JsonUtil.string2Obj(bodyString, new TypeReference<APIResponse>() {
                });

                // 券模块接口的回参结果处理
                List<CardVoucherInfo> modulCouponList = receiveDisposeModulResponse(modulRequestEntry, modulResponse, allCouponList);
                // 猫酷券会直接操作表，不需要再额外操作一次
                if (modulRequestEntry.getKey() != PlatformType.Mallcoo && modulCouponList != null && !modulCouponList.isEmpty()) {
                    successCouponList.addAll(modulCouponList);
                }
            } catch (Exception ex) {
                // TODO: Add proper logging
                // Raven.Rpc.Tracing.Helpers.TracingHelper.AddTraceLogsExtensions("CallModul Error", ex);

                response.setCode(APIClientCode.Failure.getCode());
                response.setMessage(ex.getMessage());
                return response;
            }
        }

        // 总调用结果处理
        // 只调用了一个券模块时，外层Code就是这个券模块返回的Code
        if (modulRequestMap.size() == 1) {
            response.setCode(modulResponse.getCode());
            response.setMessage(modulResponse.getMessage());
            return response;
        }

        return response;
    }

    /**
     * 对券模块的调用结果处理
     * @param modulRequestEntry 券模块接口入参
     * @param modulResponse 券模块接口回参
     * @param couponList 需要处理的券信息集合
     * @return
     */
    private List<CardVoucherInfo> receiveDisposeModulResponse(Map.Entry<PlatformType, ReceiveByVCodeParam> modulRequestEntry,
                                                              APIResponse modulResponse,
                                                              List<CardVoucherInfo> couponList) {
        if (modulResponse.getCode() != APIClientCode.Success.getCode()) {
            return null;
        }

        return couponList.stream()
                .filter(x -> x.getMallID() == modulRequestEntry.getValue().getMallID()
                        && x.getPlatformType() == modulRequestEntry.getKey().getCode()
                        && modulRequestEntry.getValue().getVCodeList().contains(x.getPlatformVCode()))
                .collect(Collectors.toList());
    }

    /**
     * 券中心冗余数据处理
     * @param successCouponList 处理成功的券信息集合
     */
    private void receiveRedundantData(List<CardVoucherInfo> successCouponList) {
        if (successCouponList == null || successCouponList.isEmpty()) {
            return;
        }

        // 券领取（券中心冗余）
        List<Long> couponIDs = successCouponList.stream()
                .map(CardVoucherInfo::getId)
                .collect(Collectors.toList());
        couponRepo.receiveByVCode(couponIDs);
    }

}
