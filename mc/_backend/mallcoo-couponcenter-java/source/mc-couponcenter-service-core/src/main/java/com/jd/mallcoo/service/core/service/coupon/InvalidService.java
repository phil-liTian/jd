package com.jd.mallcoo.service.core.service.coupon;

import java.lang.reflect.Field;
import java.time.LocalDateTime;
import java.util.*;
import java.util.stream.Collectors;

import com.fasterxml.jackson.core.type.TypeReference;
import com.jd.mallcoo.common.component.CouponApiUrl;
import com.jd.mallcoo.common.component.HttpCommon;
import com.jd.mallcoo.common.utils.JsonUtil;
import com.jd.mallcoo.enums.CommonEnum;
import com.jd.mallcoo.enums.basic.PlatformType;
import com.jd.mallcoo.enums.basic.SupportAbility;
import com.jd.mallcoo.enums.basic.UseCouponState;
import com.jd.mallcoo.enums.info.CouponChangeType;
import com.jd.mallcoo.pojo.basic.PlatformConfig;
import com.jd.mallcoo.pojo.info.CardVoucherInfo;
import com.jd.mallcoo.pojo.info.CouponLifeCycle;
import com.jd.mallcoo.pojo.rule.CouponRule;
import com.jd.mallcoo.service.contract.APIClientCode;
import com.jd.mallcoo.service.contract.APIResponse;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.model.CancelByBusinessIDModel;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param.CancelByBusinessIDParam;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param.CancelByVCodesParam;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param.CheckCancelByBusinessIDParam;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param.CheckCancelByBusinessIDsParam;
import com.jd.mallcoo.service.core.objmapping.CouponMapping;
import com.jd.mallcoo.service.core.repository.basic.PlatformConfigRepository;
import com.jd.mallcoo.service.core.repository.coupon.CardVoucherInfoRepository;
import com.jd.mallcoo.service.core.repository.coupon.CouponLifeCycleRepository;
import com.jd.mallcoo.service.core.repository.rule.CouponRuleRepository;
import com.jd.mallcoo.service.core.repository.rule.PutInCouponManageRepository;
import com.jd.mallcoo.service.inner.contract.v1.coupon.model.InnerCancelByBusinessIDModel;
import com.jd.mallcoo.service.inner.contract.v1.coupon.param.InnerCancelByBusinessIDParam;
import org.springframework.beans.factory.annotation.Autowired;

import org.springframework.core.ParameterizedTypeReference;
import org.springframework.stereotype.Service;

/**
 * 券作废 service
 */
@Service
public class InvalidService {

    @Autowired
    private HttpCommon httpCommon;
    /**
     * 券表 - 仓储
     */
    @Autowired
    private CardVoucherInfoRepository _couponRepo;

    /**
     * 券生命周期表 - 仓储
     */
    @Autowired
    private CouponLifeCycleRepository _couponLifeRepo;

    /**
     * 券投放表 - 仓储
     */
    @Autowired
    private PutInCouponManageRepository _picmRepo;

    /**
     * 券模板表 - 仓储
     */
    @Autowired
    private CouponRuleRepository _ruleRepo;

    /**
     * 券模块配置 仓储
     */
    @Autowired
    private PlatformConfigRepository _pConfigRepo;



    /**
     * 券领取撤销（券作废）【根据BusinessID（三级渠道ID）作废】
     * 注：有主操作结果（本次的整体流程结果），每张券也有自己的操作结果（每张券实际的操作结果）
     *
     * @param request 请求参数
     * @return 操作结果
     */
    public APIResponse<List<CancelByBusinessIDModel>> cancelByBusinessID(CancelByBusinessIDParam request) {
        APIResponse<List<CancelByBusinessIDModel>> response = new APIResponse<List<CancelByBusinessIDModel>>();

        // 基础参数校验
        if (request == null || request.getMallID() <= 0 || request.getBussinessID() == null || request.getBussinessID().trim().isEmpty()) {
            response.setCode(APIClientCode.ParamError.getCode());
            response.setMessage(APIClientCode.ParamError.getDesc());
            return response;
        }

        InnerCancelByBusinessIDParam cancelRequest = convertRequest(request);

        // 获取券数据及校验
        APIResponse<List<CardVoucherInfo>> checkCouponResponse = checkCouponInfo(cancelRequest);
        if (checkCouponResponse.getCode() != APIClientCode.Success.getCode()) {
            response.setCode(checkCouponResponse.getCode());
            response.setMessage(checkCouponResponse.getMessage());
            return response;
        }
        List<CardVoucherInfo> couponList = checkCouponResponse.getData();

        // 获取各模块的请求入参
        Map<PlatformType, InnerCancelByBusinessIDParam> modulRequestDic = getModulRequest(cancelRequest, couponList);

        // 调用各券模块接口
        // 操作成功的券信息集合
        List<CardVoucherInfo> successCouponList = new ArrayList<CardVoucherInfo>();

        response = callModul(CouponApiUrl.CancelByBusinessID_V1_Url, modulRequestDic, couponList, successCouponList);

        // 券中心冗余数据
        redundantData(cancelRequest, successCouponList);

        // 结果集ID转换
        responseIDConvert(response, couponList);

        return response;
    }

    /**
     * 券领取撤销（券作废）【根据券码集合批量作废】
     *
     * @param request 请求参数
     * @return 操作结果
     */
    public APIResponse<List<CancelByBusinessIDModel>> cancelByVCodes(CancelByVCodesParam request) {
        APIResponse<List<CancelByBusinessIDModel>> response = new APIResponse<List<CancelByBusinessIDModel>>();

        // 参数及基本数据校验
        if (request.getMallID() <= 0 || request.getVCodes() == null || request.getVCodes().size() == 0
                || request.getVCodes().stream().anyMatch(x -> x == null || x.trim().isEmpty())) {
            response.setCode(APIClientCode.ParamError.getCode());
            response.setMessage(APIClientCode.ParamError.getDesc());
            return response;
        }

        InnerCancelByBusinessIDParam cancelRequest = convertRequest(request);

        // 获取券数据及校验
        APIResponse<List<CardVoucherInfo>> checkCouponResponse = checkCouponInfo(cancelRequest);
        if (checkCouponResponse.getCode() != APIClientCode.Success.getCode()) {
            response.setCode(checkCouponResponse.getCode());
            response.setMessage(checkCouponResponse.getMessage());
            return response;
        }
        List<CardVoucherInfo> couponList = checkCouponResponse.getData();

        // 获取各模块的请求入参
        Map<PlatformType, InnerCancelByBusinessIDParam> modulRequestDic = getModulRequest(cancelRequest, couponList);

        // 调用各券模块接口
        // 操作成功的券信息集合
        List<CardVoucherInfo> successCouponList = new ArrayList<CardVoucherInfo>();

        response = callModul(CouponApiUrl.CancelByVCodes_V1_Url, modulRequestDic, couponList, successCouponList);

        // 券中心冗余数据
        redundantData(cancelRequest, successCouponList);

        // 结果集ID转换
        responseIDConvert(response, couponList);

        return response;
    }

    /**
     * 券作废检查【单BusinessID】
     *
     * @param request 请求参数
     * @return 检查结果
     */
    public APIResponse<List<CancelByBusinessIDModel>> checkCancelByBusinessID(CheckCancelByBusinessIDParam request) {
        APIResponse<List<CancelByBusinessIDModel>> response = new APIResponse<List<CancelByBusinessIDModel>>();

        // 基础参数校验
        if (request == null || request.getMallID() <= 0 || request.getBussinessID() == null || request.getBussinessID().trim().isEmpty()) {
            response.setCode(APIClientCode.ParamError.getCode());
            response.setMessage(APIClientCode.ParamError.getDesc());
            return response;
        }

        InnerCancelByBusinessIDParam cancelRequest = convertRequest(request);

        // 获取券数据及校验
        APIResponse<List<CardVoucherInfo>> checkCouponResponse = checkCouponInfo(cancelRequest);
        if (checkCouponResponse.getCode() != APIClientCode.Success.getCode()) {
            response.setCode(checkCouponResponse.getCode());
            response.setMessage(checkCouponResponse.getMessage());
            return response;
        }
        List<CardVoucherInfo> couponList = checkCouponResponse.getData();

        // 获取各模块的请求入参
        Map<PlatformType, InnerCancelByBusinessIDParam> modulRequestDic = getModulRequest(cancelRequest, couponList);

        // 调用各券模块接口
        // 操作成功的券信息集合
        List<CardVoucherInfo> successCouponList = new ArrayList<CardVoucherInfo>();
        response = callModul(CouponApiUrl.CheckCancelByBusinessID_V1_Url, modulRequestDic, couponList, successCouponList);

        // 结果集ID转换
        responseIDConvert(response, couponList);

        return response;
    }

    /**
     * 券作废检查【多BusinessID】
     *
     * @param request 请求参数
     * @return 作废检查结果
     */
    public APIResponse<List<CancelByBusinessIDModel>> checkCancelByBusinessIDs(CheckCancelByBusinessIDsParam request) {
        APIResponse<List<CancelByBusinessIDModel>> response = new APIResponse<List<CancelByBusinessIDModel>>();

        // 基础参数校验
        if (request == null || request.getMallID() <= 0 || request.getBussinessIDs() == null || request.getBussinessIDs().size() == 0) {
            response.setCode(APIClientCode.ParamError.getCode());
            response.setMessage(APIClientCode.ParamError.getDesc());
            return response;
        }

        InnerCancelByBusinessIDParam cancelRequest = convertRequest(request);

        // 获取券数据及校验
        APIResponse<List<CardVoucherInfo>> checkCouponResponse = checkCouponInfo(cancelRequest);
        if (checkCouponResponse.getCode() != APIClientCode.Success.getCode()) {
            response.setCode(checkCouponResponse.getCode());
            response.setMessage(checkCouponResponse.getMessage());
            return response;
        }
        List<CardVoucherInfo> couponList = checkCouponResponse.getData();

        // 获取各模块的请求入参
        Map<PlatformType, InnerCancelByBusinessIDParam> modulRequestDic = getModulRequest(cancelRequest, couponList);

        // 调用各券模块接口
        // 操作成功的券信息集合
        List<CardVoucherInfo> successCouponList = new ArrayList<CardVoucherInfo>();
        response = callModul(CouponApiUrl.CheckCancelByBusinessIDs_V1_Url, modulRequestDic, couponList, successCouponList);

        // 结果集ID转换
        responseIDConvert(response, couponList);

        return response;
    }

    /**
     * 接口入参转换
     *
     * @param <TRequest> 接口入参类型
     * @param request 接口入参
     * @return InnerCancelByBusinessIDParam
     */
    private <TRequest> InnerCancelByBusinessIDParam convertRequest(TRequest request) {
        InnerCancelByBusinessIDParam cancelRequest = new InnerCancelByBusinessIDParam();

        // 使用反射获取 TRequest 的属性
        Field[] requestFields = request.getClass().getDeclaredFields();
        Field[] cancelRequestFields = InnerCancelByBusinessIDParam.class.getDeclaredFields();

        for (Field cancelField : cancelRequestFields) {
            Field requestField = Arrays.stream(requestFields)
                    .filter(f -> f.getName().equals(cancelField.getName()) && f.getType().equals(cancelField.getType()))
                    .findFirst()
                    .orElse(null);

            if (requestField != null) {
                try {
                    requestField.setAccessible(true);
                    cancelField.setAccessible(true);
                    cancelField.set(cancelRequest, requestField.get(request));
                } catch (IllegalAccessException e) {
                    // 处理异常
                    e.printStackTrace();
                }
            }
        }

        // 处理 BussinessIDs
        if (cancelRequest.getBussinessIDs() == null) {
            cancelRequest.setBussinessIDs(new ArrayList<>());
        }

        // 处理 BussinessID
        if (cancelRequest.getBussinessID() != null && !cancelRequest.getBussinessID().isEmpty()) {
            cancelRequest.getBussinessIDs().add(cancelRequest.getBussinessID());
        }

        return cancelRequest;
    }

    /**
     * 获取券数据信息并校验
     * @param request 接口入参
     * @return 券数据信息响应
     */
    private APIResponse<List<CardVoucherInfo>> checkCouponInfo(InnerCancelByBusinessIDParam request) {
        APIResponse<List<CardVoucherInfo>> response = new APIResponse<>();

        // 获取要作废的券信息集合
        List<CardVoucherInfo> couponList = _couponRepo.getListForCancel(request.getMallID(), request.getUID(), request.getBussinessIDs(), request.getVCodes());
        if (couponList == null || couponList.isEmpty()) {
            response.setCode(APIClientCode.DataIsNull.getCode());
            response.setMessage(APIClientCode.DataIsNull.getDesc() + "[05]");
            return response;
        }

        // 作废券的能力校验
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
     * 券作废相关能力校验
     *
     * @param couponList 券信息集合
     * @param isAllSuccess 是否要求全部成功
     * @return APIResponse
     */
    private APIResponse checkSupportAbility(List<CardVoucherInfo> couponList, boolean isAllSuccess) {
        APIResponse response = new APIResponse();

        // 获取券模块支持的能力
        List<PlatformConfig> pConfigList = _pConfigRepo.getListByPlatformTypes(couponList.stream()
                .map(CardVoucherInfo::getPlatformType)
                .collect(Collectors.toList()));

        // 1. 做券模块是否支持 作废 能力校验
        PlatformConfig notReceiveCancel = pConfigList.stream()
                .filter(x -> !x.getIncludeSupportList().contains(SupportAbility.ReceiveCancel.getCode()))
                .findFirst()
                .orElse(null);
        if (notReceiveCancel != null) {
            response.setCode(APIClientCode.NotSupportAbility.getCode());
            response.setMessage(String.format("%s(%s)（券作废）[1]",
                    APIClientCode.NotSupportAbility.getDesc(),
                    CommonEnum.getEnum(notReceiveCancel.getPlatformType(),PlatformType.class).getDesc()));
            return response;
        }

        // 2. 做全部成功的能力校验
        if (isAllSuccess) {
            // 1. 当一次至少发放两个券模块的券时，不能要求全部成功
            if (couponList.stream().map(CardVoucherInfo::getPlatformType).distinct().count() >= 2) {
                response.setCode(APIClientCode.NotSupportAbility.getCode());
                response.setMessage(APIClientCode.NotSupportAbility.getDesc() + "（全部成功）[2]");
                return response;
            }

            // 2. 当一次发送一个券模块的券时，则看该券模块是否支持全部成功
            PlatformConfig notReceiveCancelAllSuccess = pConfigList.stream()
                    .filter(x -> !x.getIncludeSupportList().contains(SupportAbility.ReceiveCancelAllSuccess.getCode()))
                    .findFirst()
                    .orElse(null);
            if (notReceiveCancelAllSuccess != null) {
                response.setCode(APIClientCode.NotSupportAbility.getCode());
                response.setMessage(String.format("%s(%s)（券作废全部成功）[1]",
                        APIClientCode.NotSupportAbility.getDesc(),
                        CommonEnum.getEnum(notReceiveCancelAllSuccess.getPlatformType(),PlatformType.class).getDesc()));
                return response;
            }
        }

        return response;
    }

    /**
     * 获取各券模块请求入参
     *
     * @param request   接口入参
     * @param couponList 要作废的券集合
     * @return 各券模块请求入参
     */
    private Map<PlatformType, InnerCancelByBusinessIDParam> getModulRequest(InnerCancelByBusinessIDParam request, List<CardVoucherInfo> couponList) {
        Map<PlatformType, InnerCancelByBusinessIDParam> modulRequestMap = new HashMap<>();

        Map<Integer, List<CardVoucherInfo>> couponMap = couponList.stream()
                .collect(Collectors.groupingBy(CardVoucherInfo::getPlatformType));

        for (Map.Entry<Integer, List<CardVoucherInfo>> entry : couponMap.entrySet()) {
            InnerCancelByBusinessIDParam modulRequest = CouponMapping.INSTANCE.mapInnerCancelByBusinessIDParam(request);
            // 注：实际作废时是单个BusinessID，所以无需拆分

            modulRequestMap.put(CommonEnum.getEnum(entry.getKey(),PlatformType.class), modulRequest);
        }

        return modulRequestMap;
    }

    /**
     * 调用各券模块接口
     *
     * @param cancelUrl 接口地址
     * @param modulRequestDic 券模块接口入参字典
     * @param couponList 需要处理的券信息集合
     * @param successCouponList 处理成功的券信息集合
     * @return 接口返回值
     */
    private APIResponse<List<CancelByBusinessIDModel>> callModul(String cancelUrl,
                                                                 Map<PlatformType, InnerCancelByBusinessIDParam> modulRequestDic,
                                                                 List<CardVoucherInfo> couponList, List<CardVoucherInfo> successCouponList) {
        APIResponse<List<CancelByBusinessIDModel>> response = new APIResponse<>();
        response.setData(new ArrayList<>());

        // 调用各券模块接口
        APIResponse<List<InnerCancelByBusinessIDModel>> modulResponse = null;
        for (Map.Entry<PlatformType, InnerCancelByBusinessIDParam> modulRequestKV : modulRequestDic.entrySet()) {
            try {
                String bodyString = httpCommon.modulInvoke(modulRequestKV.getKey().getCode(), cancelUrl, modulRequestKV.getValue());
                modulResponse = JsonUtil.string2Obj(bodyString, new TypeReference<APIResponse<List<InnerCancelByBusinessIDModel>>>() {
                });
                // 处理对券模块的调用结果
                disposeModulResponse(response, modulResponse, modulRequestKV, couponList, successCouponList);
            } catch (Exception ex) {
                // TODO
                // Raven.Rpc.Tracing.Helpers.TracingHelper.AddTraceLogsExtensions("CallModul Error", ex);

                if (response.getData().isEmpty()) {
                    response.setCode(APIClientCode.Failure.getCode());
                    response.setMessage(ex.getMessage());
                    return response;
                }
            }
        }

        // 处理总的调用结果
        // 只调用了一个券模块时，外层Code就是这个券模块返回的Code
        if (response.getData().isEmpty() || modulRequestDic.keySet().size() == 1) {
            response.setCode(modulResponse.getCode());
            response.setMessage(modulResponse.getMessage());
            return response;
        }

        return response;
    }

    /**
     * 处理对券模块调用的结果
     *
     * @param response 接口返回值
     * @param modulResponse 券模块返回值
     * @param modulRequestKV 券模块接口调用值
     * @param couponList 券信息集合
     * @param successCouponList 操作成功的券信息集合
     */
    private void disposeModulResponse(APIResponse<List<CancelByBusinessIDModel>> response,
                                      APIResponse<List<InnerCancelByBusinessIDModel>> modulResponse,
                                      Map.Entry<PlatformType, InnerCancelByBusinessIDParam> modulRequestKV,
                                      List<CardVoucherInfo> couponList,
                                      List<CardVoucherInfo> successCouponList) {
        if (modulResponse.getData() == null) {
            return;
        }

        for (InnerCancelByBusinessIDModel item : modulResponse.getData()) {
            if (modulRequestKV.getKey().getCode() != PlatformType.Mallcoo.getCode()) { // 猫酷券本身就是操作相同表，不需要额外处理
                // 调用成功的信息拼接
                if (item.getCode() == APIClientCode.Success.getCode()) {
                    CardVoucherInfo coupon = couponList.stream()
                            .filter(x -> x.getPlatformID()==item.getCVIID() && x.getPlatformType() == modulRequestKV.getKey().getCode())
                            .findFirst()
                            .orElse(null);

                    if (coupon != null) {
                        coupon.setUseState(item.getUseState());
                        successCouponList.add(coupon);
                    }
                }
            }

            // 接口返回实体拼接
            CancelByBusinessIDModel cbModel = CouponMapping.INSTANCE.mapInnerCancelByBusinessIDModelToCancelByBusinessIDModel(item);

            cbModel.setPlatformType(modulRequestKV.getKey().getCode());
            response.getData().add(cbModel);
        }
    }

    /**
     * 券中心冗余数据
     *
     * @param request 接口入参
     * @param successCouponList 操作成功的券集合
     */
    private void redundantData(InnerCancelByBusinessIDParam request, List<CardVoucherInfo> successCouponList) {
        if (successCouponList.isEmpty()) {
            return;
        }

        // 券生命周期集合
        List<CouponLifeCycle> couponLifeList = new ArrayList<>();
        for (CardVoucherInfo coupon : successCouponList) {
            // 变更券的作废状态
            _couponRepo.invalid(coupon.getId(),CommonEnum.getEnum(coupon.getUseState(), UseCouponState.class));

            // 创建券的生命周期
            CouponLifeCycle couponLife = new CouponLifeCycle();
            couponLife.setCardVoucherInfoID(coupon.getId());
            couponLife.setCardVoucherRuleID(coupon.getCardVoucherRuleID());
            couponLife.setChangeChannel(request.getChangeChannel());
            couponLife.setChangePeople(request.getChangePeople());
            couponLife.setUserID(coupon.getUserID());
            couponLife.setUserRefID(coupon.getUserRefID());
            couponLife.setChangePeopleID(request.getChangePeopleID());
            couponLife.setChangePlatform(request.getChangePlatform());
            couponLife.setChangeTime(LocalDateTime.now());
            couponLife.setChangeType(CouponChangeType.ReturnCoupon.getCode());
            couponLife.setMallID(request.getMallID());
            couponLife.setOperatMallID(request.getMallID());

            couponLifeList.add(couponLife);
        }
        _couponLifeRepo.insertBatch(couponLifeList);
    }

    /**
     * 结果集ID转换
     * @param response 接口返回值
     * @param couponList 需要操作的券信息集合
     */
    private void responseIDConvert(APIResponse<List<CancelByBusinessIDModel>> response, List<CardVoucherInfo> couponList) {
        if (response.getData() == null || response.getData().isEmpty()) {
            return;
        }

        long mallID = response.getData().get(0).getMallID();

        // 获取其对应的券模板ID
//        Map<Integer, List<Long>> ruleLookup = response.getData().stream()
//                .collect(Collectors.groupingBy(CancelByBusinessIDModel::getPlatformType,
//                        Collectors.mapping(CancelByBusinessIDModel::getCVRID, Collectors.toList())));
        //todo 与原先的差异较大需注意
        List<Integer> platFormTypes = response.getData().stream().map(t -> t.getPlatformType()).distinct().collect(Collectors.toList());
        List<Long> cviIds = response.getData().stream().map(t -> t.getCVIID()).collect(Collectors.toList());
        List<CouponRule> ruleList = _ruleRepo.getListByPlatformIDs(mallID, platFormTypes,cviIds);

        for (CancelByBusinessIDModel cbModel : response.getData()) {
            CardVoucherInfo coupon = couponList.stream()
                    .filter(x -> x.getPlatformID()==cbModel.getCVIID()
                            && x.getPlatformVCode().equals(cbModel.getVCode())
                            && x.getPlatformType() == cbModel.getPlatformType())
                    .findFirst()
                    .orElse(null);

            if (coupon != null) {
                cbModel.setCVIID(coupon.getId());
                cbModel.setVCode(coupon.getVCode());
            }

            CouponRule rule = ruleList.stream()
                    .filter(x -> x.getPlatformID()==cbModel.getCVRID()
                            && x.getPlatformType() == cbModel.getPlatformType())
                    .findFirst()
                    .orElse(null);

            if (rule != null) {
                cbModel.setCVRID(rule.getId());
            }
        }
    }
}


