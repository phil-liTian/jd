package com.jd.mallcoo.service.core.service.coupon;

import java.time.LocalDateTime;
import java.util.*;
import java.util.stream.Collectors;

import com.fasterxml.jackson.core.type.TypeReference;
import com.jd.mallcoo.common.business.CouponBusiness;
import com.jd.mallcoo.common.component.CouponApiUrl;
import com.jd.mallcoo.common.component.HttpCommon;
import com.jd.mallcoo.common.utils.JsonUtil;
import com.jd.mallcoo.enums.CommonEnum;
import com.jd.mallcoo.enums.basic.PlatformType;
import com.jd.mallcoo.enums.basic.SupportAbility;
import com.jd.mallcoo.enums.basic.UseCouponState;
import com.jd.mallcoo.enums.basic.VerificationType;
import com.jd.mallcoo.enums.info.CouponChangeType;
import com.jd.mallcoo.enums.info.OperationMethod;
import com.jd.mallcoo.pojo.basic.PlatformConfig;
import com.jd.mallcoo.pojo.info.CardVoucherInfo;
import com.jd.mallcoo.pojo.info.CouponLifeCycle;
import com.jd.mallcoo.pojo.taskz.CouponExpiredNoticeTask;
import com.jd.mallcoo.pojo.taskz.CouponUserComplementTask;
import com.jd.mallcoo.service.contract.APIClientCode;
import com.jd.mallcoo.service.contract.APIResponse;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.entity.UseCoupon_Input;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.entity.UseCoupon_Out;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.model.CancelVerifiCheckModel;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.model.CancelVerifiModel;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.model.UseCouponModel;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param.CancelVerifiParam;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param.CouponInfo_CancelVerifiParam;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param.PasswordUseParam;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param.UseCouponParam;
import com.jd.mallcoo.service.core.objmapping.CouponMapping;
import com.jd.mallcoo.service.core.repository.basic.PlatformConfigRepository;
import com.jd.mallcoo.service.core.repository.coupon.CardVoucherInfoRepository;
import com.jd.mallcoo.service.core.repository.coupon.CouponLifeCycleRepository;
import com.jd.mallcoo.service.core.repository.rule.CouponRuleRepository;
import com.jd.mallcoo.service.core.repository.rule.PutInChannelRepository;
import com.jd.mallcoo.service.core.repository.taskz.CouponExpiredNoticeTaskRepository;
import com.jd.mallcoo.service.core.repository.taskz.CouponUserComplementTaskRepository;
import com.jd.mallcoo.service.core.service.statistics.StatisticsCountService;
import com.jd.mallcoo.service.core.service.taskz.TaskService;
import com.jd.mallcoo.service.inner.contract.v1.coupon.entity.InnerCouponInfo_CancelVerifi_Out;
import com.jd.mallcoo.service.inner.contract.v1.coupon.entity.InnerUseCoupon_Out;
import com.jd.mallcoo.service.inner.contract.v1.coupon.model.InnerCancelVerifiModel;
import com.jd.mallcoo.service.inner.contract.v1.coupon.model.InnerPasswordUseModel;
import com.jd.mallcoo.service.inner.contract.v1.coupon.model.InnerUseCouponModel;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.core.ParameterizedTypeReference;
import org.springframework.stereotype.Service;

/**
 * 核销service
 */
@Service
public class UseService {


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
     * 券模板 - 仓储
     */
    @Autowired
    private CouponRuleRepository ruleRepo;

    /**
     * 投放渠道 - 仓储
     */
    @Autowired
    private PutInChannelRepository picRepo;

    /**
     * 用户信息补全任务 - 仓储
     */
    @Autowired
    private CouponUserComplementTaskRepository userComplementTaskRepo;

    /**
     * 券已过期通知任务表 - 仓储
     */
    @Autowired
    private CouponExpiredNoticeTaskRepository expiredNoticeTaskRepo;

    /**
     * 统计 - service
     */
    @Autowired
    private StatisticsCountService statisticsService;

    /**
     * 券模块配置 仓储
     */
    @Autowired
    private PlatformConfigRepository pConfigRepo;

    /**
     * 任务service
     */
    @Autowired
    private TaskService taskService;

    /**
     * 券核销
     *
     * @param request 核销入参
     * @return
     */
    public APIResponse<UseCouponModel> useCoupon(UseCouponParam request) throws Exception{
        APIResponse<UseCouponModel> response = new APIResponse<>();

        // 基础参数校验
        if (request == null || request.getMallID() <= 0 || request.getUseInfoList() == null || request.getUseInfoList().isEmpty()) {
            response.setCode(APIClientCode.ParamError.getCode());
            response.setMessage(APIClientCode.ParamError.getDesc());
            return response;
        }

        // 获取券数据校验
        APIResponse<List<CardVoucherInfo>> checkCouponResponse = use_CheckCouponInfo(request);
        if (checkCouponResponse.getCode() != APIClientCode.Success.getCode()) {
            response.setCode(checkCouponResponse.getCode());
            response.setMessage(checkCouponResponse.getMessage());
            return response;
        }
        List<CardVoucherInfo> couponList = checkCouponResponse.getData();

        // 获取各券模块的请求入参
        Map<PlatformType, UseCouponParam> modulRequestDic = use_GetModulRequest(request, couponList);

        // 核销成功的券信息集合
        List<CardVoucherInfo> successCouponList = new ArrayList<>();

        // 调用各模块接口
        response = use_CallModul(modulRequestDic, couponList, successCouponList);

        // 券中心冗余数据
        use_RedundantData(successCouponList, true);

        // 结果集ID转换
        use_ResponseIDConvert(response, couponList);

        return response;
    }

    /**
     * 获取要核销的券相关信息并做基本校验
     *
     * @param request 核销入参
     * @return
     */
    private APIResponse<List<CardVoucherInfo>> use_CheckCouponInfo(UseCouponParam request) {
        APIResponse<List<CardVoucherInfo>> response = new APIResponse<>();

        List<String> vcodes = request.getUseInfoList().stream().map(UseCoupon_Input::getVCode).distinct().collect(Collectors.toList());
        List<CardVoucherInfo> couponList = couponRepo.getListForUse(request.getMallID(), vcodes);
        if (couponList == null || couponList.size() != vcodes.size()) {
            response.setCode(APIClientCode.ParamError_Use.getCode());
            response.setMessage(APIClientCode.ParamError_Use.getDesc() + "[05]");
            return response;
        }

        // 能力校验
        APIResponse checkResponse = use_CheckSupportAbility(request.getIsAllSuccess(), couponList);
        if (checkResponse.getCode() != APIClientCode.Success.getCode()) {
            response.setCode(checkResponse.getCode());
            response.setMessage(checkResponse.getMessage());
            return response;
        }

        response.setData(couponList);
        return response;
    }

    /**
     * 核销能力校验
     *
     * @param isAllSuccess 是否要求全部成功
     * @param couponList   需要操作的券集合
     * @return
     */
    private APIResponse use_CheckSupportAbility(boolean isAllSuccess, List<CardVoucherInfo> couponList) {
        APIResponse response = new APIResponse();

        // 1. 当一次至少核销两个券模块的券时，不支持全部成功
        if (couponList.stream().map(CardVoucherInfo::getPlatformType).distinct().count() > 1) {
            response.setCode(APIClientCode.NotSupportAbility.getCode());
            response.setMessage(String.format("多券平台不支持全部成功【%d】", response.getCode()));
            return response;
        }

        // 获取券模块支持的能力
        PlatformConfig pConfig = pConfigRepo.getByPlatformType(CommonEnum.getEnum(couponList.get(0).getPlatformType(), PlatformType.class));

        // 2. 当一次核销一个券模块时，则看该券模块是否支持核销
        int canUse = pConfig.getIncludeSupportList().stream()
                .filter(x -> x == SupportAbility.UseInterface.getCode())
                .findFirst()
                .orElse(SupportAbility.None.getCode());
        if (canUse == SupportAbility.None.getCode()) {
            response.setCode(APIClientCode.NotSupportAbility.getCode());
            response.setMessage(String.format("%s不支持接口核销【%d】", CommonEnum.getEnum(pConfig.getPlatformType(), PlatformType.class).getDesc(), response.getCode()));
            return response;
        }

        // 3. 当一次核销一个券模块时，则看该券模块是否支持全部成功
        if (isAllSuccess) {
            int useIsAllSuccess = pConfig.getIncludeSupportList().stream()
                    .filter(x -> x == SupportAbility.UseAllSuccess.getCode())
                    .findFirst()
                    .orElse(SupportAbility.None.getCode());
            if (useIsAllSuccess == SupportAbility.None.getCode()) {
                response.setCode(APIClientCode.NotSupportAbility.getCode());
                response.setMessage(String.format("%s不支持全部成功【%d】", CommonEnum.getEnum(pConfig.getPlatformType(), PlatformType.class).getDesc(), response.getCode()));
                return response;
            }
        }

        return response;
    }

    /**
     * 获取各模块请求入参
     *
     * @param request    核销入参
     * @param couponList 要核销的券信息集合
     * @return
     */
    private Map<PlatformType, UseCouponParam> use_GetModulRequest(UseCouponParam request, List<CardVoucherInfo> couponList) {
        Map<PlatformType, UseCouponParam> modulRequestDic = new HashMap<>();

        Map<Integer, List<CardVoucherInfo>> couponLookup = couponList.stream()
                .collect(Collectors.groupingBy(CardVoucherInfo::getPlatformType));
        for (Map.Entry<Integer, List<CardVoucherInfo>> entry : couponLookup.entrySet()) {
            UseCouponParam modulRequest = CouponMapping.INSTANCE.mapUseCouponParam(request);
            modulRequest.setUseInfoList(new ArrayList<>());
            // 将用户传入券码，换成平台自己的码传给各券模块
            modulRequest.getUseInfoList().addAll(entry.getValue().stream()
                    .map(x -> {
                        UseCoupon_Input input = new UseCoupon_Input();
                        input.setVCode(x.getPlatformVCode());
                        return input;
                    })
                    .collect(Collectors.toList()));

            modulRequestDic.put(CommonEnum.getEnum(entry.getKey(), PlatformType.class), modulRequest);
        }
        return modulRequestDic;
    }

    /**
     * 调用各券模块接口
     *
     * @param modulRequestDic   券模块请求入参
     * @param couponList        要核销券信息集合
     * @param successCouponList 核销成功的券信息集合
     * @return
     */
    private APIResponse<UseCouponModel> use_CallModul(Map<PlatformType, UseCouponParam> modulRequestDic, List<CardVoucherInfo> couponList,
                                                      List<CardVoucherInfo> successCouponList) {
        APIResponse<UseCouponModel> response = new APIResponse<>();
        response.setData(new UseCouponModel());
        response.getData().setUseInfoList(new ArrayList<>(couponList.size()));

        // 调用各券模块
        APIResponse<InnerUseCouponModel> modulResponse = null;
        for (Map.Entry<PlatformType, UseCouponParam> modulRequestKV : modulRequestDic.entrySet()) {
            try {
                String bodyString = httpCommon.modulInvoke(modulRequestKV.getKey().getCode(), CouponApiUrl.UseCoupon_V1_Url, modulRequestKV.getValue());
                modulResponse = JsonUtil.string2Obj(bodyString, new TypeReference<APIResponse<InnerUseCouponModel>>() {
                });
                // 对券模块接口的调用结果集进行处理
                use_DisposeModulResponse(response, modulRequestKV, modulResponse, couponList, successCouponList);
            } catch (Exception ex) {
                // TODO
                // Raven.Rpc.Tracing.Helpers.TracingHelper.AddTraceLogsExtensions("CallModul Error", ex);

                if (response.getData().getUseInfoList().isEmpty()) {
                    response.setCode(APIClientCode.Failure.getCode());
                    response.setMessage(ex.getMessage());
                    return response;
                }
            }
        }

        // 处理总的调用结果
        // 只调用了一个券模块时，外层Code就是这个券模块返回的Code
        if (response.getData().getUseInfoList().isEmpty() || modulRequestDic.keySet().size() == 1) {
            response.setCode(modulResponse.getCode());
            response.setMessage(modulResponse.getMessage());
            return response;
        }

        return response;
    }


    /**
     * 处理对券模块调用的结果
     *
     * @param response          核销返回结果
     * @param modulRequestKV    当前请求券模块接口的入参KeyValue
     * @param modulResponse     当前请求券模块接口的返回值
     * @param couponList        需要核销的券集合
     * @param successCouponList 核销成功的券信息集合
     */
    private void use_DisposeModulResponse(APIResponse<UseCouponModel> response,
                                          Map.Entry<PlatformType, UseCouponParam> modulRequestKV,
                                          APIResponse<InnerUseCouponModel> modulResponse,
                                          List<CardVoucherInfo> couponList,
                                          List<CardVoucherInfo> successCouponList) {
        response.getData().setMallID(modulRequestKV.getValue().getMallID());

        // 没有结果明细的，不做特殊处理
        if (modulResponse.getData() == null || modulResponse.getData().getUseInfoList() == null) {
            return;
        }

        for (InnerUseCoupon_Out item : modulResponse.getData().getUseInfoList()) {
            if (modulRequestKV.getKey() != PlatformType.Mallcoo) { // 猫酷券本身就是操作相同表，不需要额外处理
                // 调用成功的券信息拼接
                if (item.getCode() == APIClientCode.Success.getCode()) {
                    CardVoucherInfo coupon = couponList.stream()
                            .filter(x -> x.getPlatformVCode().equals(item.getVCode()) && x.getPlatformType() == modulRequestKV.getKey().getCode())
                            .findFirst()
                            .orElse(null);

                    if (coupon != null) {
                        coupon.setOperatorMallID(modulResponse.getData().getMallID());
                        coupon.setOperatorMallName(modulRequestKV.getValue().getMallName());
                        coupon.setOperatorShopID(item.getUseShopID());
                        coupon.setOperatorShopName(item.getUseShopName());
                        coupon.setOperatorID(item.getOperatorID());
                        coupon.setOperatorName(item.getOperatorName());
                        coupon.setOperatorTime(item.getOperatorTime());
                        coupon.setUseState(item.getUseState());
                        coupon.setVerificationSource(modulRequestKV.getValue().getChangeChannel());
                        coupon.setPOSID(item.getPOSID());
                        coupon.setTradeSerialNo(item.getTradeSerialNo());
                        coupon.setOrderNo(item.getOrderNo());
                        coupon.setThirdOperator(item.getThirdOperator());
                        coupon.setOrderAmount(item.getOrderAmount());

                        successCouponList.add(coupon);
                    }
                }
            }

            // 接口返回结果拼接
            UseCoupon_Out useOut = CouponMapping.INSTANCE.mapInnerUseCouponOutToUseCouponOut(item);
            useOut.setPlatformType(modulRequestKV.getKey().getCode());
            response.getData().getUseInfoList().add(useOut);
        }
    }

    /**
     * 核销成功后，券中心冗余数据
     *
     * @param successCouponList 核销成功的券信息集合
     * @param hasThirdNo        是否有第三方核销相关信息
     */
    private void use_RedundantData(List<CardVoucherInfo> successCouponList, boolean hasThirdNo) throws Exception{
        if (successCouponList.isEmpty()) {
            return;
        }

        // 将核销成功的信息保存进去
        for (CardVoucherInfo coupon : successCouponList) {
            // 将核销成功的券信息保存进去
            couponRepo.useAssign(coupon, hasThirdNo);
        }

        // 新增券状态变更记录及核销统计
        addLifeCycle(successCouponList);

        // 将状态变更需要通知的券保存到 券状态变更通知任务表 中
        taskService.saveCouponUseStateNotityTask(successCouponList, CouponChangeType.Use.getCode());
    }

    /**
     * 新增券状态变更记录及核销统计
     *
     * @param successCouponList 核销成功的券信息
     */
    private void addLifeCycle(List<CardVoucherInfo> successCouponList)  throws Exception{
        if (successCouponList == null || successCouponList.isEmpty()) {
            return;
        }

        List<CouponLifeCycle> couponLifeList = new ArrayList<>();
        List<CouponUserComplementTask> cuctList = new ArrayList<>();

        for (CardVoucherInfo coupon : successCouponList) {
            OperationMethod verifiType = CommonEnum.getEnum(coupon.getVerification(), OperationMethod.class); // 简单处理

            // 新增核销统计（V2）
            statisticsService.verifyStatisticsCount(coupon.getOperatorMallID(), coupon.getOperatorShopID(),
                    coupon.getCouponCenterRuleID(), coupon.getOperatorID(), coupon.getOperatorName(),
                    verifiType.getCode(), coupon.getPlatformType(),1);

            // 新增核销变更记录
            CouponLifeCycle couponLife = new CouponLifeCycle();
            couponLife.setCardVoucherInfoID(coupon.getId());
            couponLife.setCardVoucherRuleID(coupon.getCardVoucherRuleID());
            couponLife.setChangeChannel(coupon.getVerificationSource());
            couponLife.setChangePeopleID(coupon.getOperatorID());
            couponLife.setChangePeople(coupon.getOperatorName());
            couponLife.setUserID(coupon.getUserID());
            couponLife.setUserRefID(coupon.getUserRefID());
            couponLife.setChangePlatform(coupon.getOPType());
            couponLife.setChangeTime(coupon.getOperatorTime());
            couponLife.setChangeType(CouponChangeType.Use.getCode());
            couponLife.setMallID(coupon.getMallID());
            couponLife.setOperatMallID(coupon.getOperatorMallID());
            couponLife.setOperatMallName(coupon.getOperatorMallName());
            // 核销方记录
            couponLife.setOperationType(verifiType.getCode());
            couponLife.setShopID(coupon.getOperatorShopID());
            couponLifeList.add(couponLife);

            // 卡券用户信息补全任务
            // 没有会员卡号、手机号、昵称的卡券，需要再做补全
            if (StringUtils.isEmpty(coupon.getCardNo()) || StringUtils.isEmpty(coupon.getMobile()) || StringUtils.isEmpty(coupon.getNickName())) {
                cuctList.add(new CouponUserComplementTask(coupon.getMallID(), coupon.getId()));
            }
        }

        // 新增券生命周期
        couponLifeRepo.insertBatch(couponLifeList);
        // 新增卡券用户信息补全任务
        if (!cuctList.isEmpty()) {
            userComplementTaskRepo.insertBatch(cuctList);
        }
    }


    /**
     * 结果集ID转换
     *
     * @param response   核销结果
     * @param couponList 要核销的所有券信息集合
     */
    private void use_ResponseIDConvert(APIResponse<UseCouponModel> response, List<CardVoucherInfo> couponList) {
        if (response.getData() == null || response.getData().getUseInfoList() == null || response.getData().getUseInfoList().isEmpty()) {
            return;
        }

        for (UseCoupon_Out useInfo : response.getData().getUseInfoList()) {
            // 券码转换（券平台码换成券中心正在使用的码）
            CardVoucherInfo coupon = couponList.stream()
                    .filter(x -> x.getPlatformVCode().equals(useInfo.getVCode()) && x.getPlatformType() == useInfo.getPlatformType())
                    .findFirst()
                    .orElse(null);
            if (coupon != null) {
                useInfo.setVCode(coupon.getVCode());
                useInfo.setCVRID(coupon.getCouponCenterRuleID());
            }
        }
    }

    /**
     * 口令核销
     *
     * @param request 口令核销入参
     * @return APIResponse
     */
    public APIResponse passwordUse(PasswordUseParam request)  throws Exception{
        APIResponse response = new APIResponse();

        // 基础参数校验
        if (request == null || request.getMallID() <= 0 || request.getUserID() <= 0 ||
                StringUtils.isBlank(request.getPassword()) || StringUtils.isBlank(request.getVCode())) {
            response.setCode(APIClientCode.ParamError.getCode());
            response.setMessage(APIClientCode.ParamError.getDesc());
            return response;
        }

        // 获取券数据校验
        APIResponse<CardVoucherInfo> checkCouponResponse = puCheckCouponInfo(request);
        if (checkCouponResponse.getCode() != APIClientCode.Success.getCode()) {
            response.setCode(checkCouponResponse.getCode());
            response.setMessage(checkCouponResponse.getMessage());
            return response;
        }
        CardVoucherInfo coupon = checkCouponResponse.getData();

        // 获取券模块请求入参
        PasswordUseParam modulRequest = CouponMapping.INSTANCE.mapPasswordUseParam(request);
        // 将用户传入券码，换成平台自己的码传给各券模块
        modulRequest.setVCode(coupon.getPlatformVCode());
        Map.Entry<Integer, PasswordUseParam> modulRequestKV =
                new AbstractMap.SimpleEntry<>(coupon.getPlatformType(), modulRequest);

        response = puCallModul(modulRequestKV, coupon);

        return response;
    }


    /**
     * 获取要核销的券相关信息并做基本校验【口令核销接口专用】
     *
     * @param request 核销入参
     * @return APIResponse<CardVoucherInfo>
     */
    private APIResponse<CardVoucherInfo> puCheckCouponInfo(PasswordUseParam request) {
        APIResponse<CardVoucherInfo> response = new APIResponse<>();

        CardVoucherInfo coupon = couponRepo.getListForUse(request.getMallID(), List.of(request.getVCode()))
                .stream().findFirst().orElse(null);
        if (coupon == null) {
            response.setCode(APIClientCode.DataError.getCode());
            response.setMessage(APIClientCode.DataError.getDesc() + "[05]");
            return response;
        }

        // 券模块支持能力校验
        PlatformConfig pConfig = pConfigRepo.getByPlatformType(CommonEnum.getEnum(coupon.getPlatformType(), PlatformType.class));
        int canPasswordUse = pConfig.getIncludeSupportList().stream()
                .filter(x -> x == SupportAbility.UseInterface.getCode())
                .findFirst()
                .orElse(SupportAbility.None.getCode());
        if (canPasswordUse == SupportAbility.None.getCode()) {
            response.setCode(APIClientCode.NotSupportAbility.getCode());
            response.setMessage(String.format("%s不支持口令核销【%d】",
                    CommonEnum.getEnum(pConfig.getPlatformType(), PlatformType.class).getDesc(), APIClientCode.NotSupportAbility.getCode()));
            return response;
        }

        response.setData(coupon);
        return response;
    }

    /**
     * 调用券模块接口
     *
     * @param modulRequestKV 券模块接口入参键值对
     * @param coupon         券信息实体
     * @return APIResponse
     */
    private APIResponse puCallModul(Map.Entry<Integer, PasswordUseParam> modulRequestKV, CardVoucherInfo coupon)  throws Exception{
        APIResponse response = new APIResponse();

        // 调用券模块接口
        String bodyString = httpCommon.modulInvoke(modulRequestKV.getKey(), CouponApiUrl.PasswordUse_V1_Url, modulRequestKV.getValue());
        APIResponse<InnerPasswordUseModel> modulResponse = JsonUtil.string2Obj(bodyString, new TypeReference<APIResponse<InnerPasswordUseModel>>() {
        });

        // 券模块接口返回结果处理
        response.setCode(modulResponse.getCode());
        response.setMessage(modulResponse.getMessage());
        // 猫酷券会直接操作同一张表数据，所以不需要再额外冗余数据
        if (response.getCode() != APIClientCode.Success.getCode() ||
                modulRequestKV.getKey() == PlatformType.Mallcoo.getCode()) {
            return response;
        }
        coupon.setOperatorMallID(modulResponse.getData().getOperatorMallID());
        coupon.setOperatorMallName(modulResponse.getData().getOperatorMallName());
        coupon.setOperatorShopID(modulResponse.getData().getOperatorShopID());
        coupon.setOperatorShopName(modulResponse.getData().getOperatorShopName());
        coupon.setOperatorID(modulResponse.getData().getOperatorID());
        coupon.setOperatorName(modulResponse.getData().getOperatorName());
        coupon.setOperatorTime(modulResponse.getData().getOperatorTime());
        coupon.setVerificationSource(modulResponse.getData().getVerificationSource());
        coupon.setUseState(modulResponse.getData().getUseState());

        // 核销成功后券中心冗余数据
        use_RedundantData(List.of(coupon), false);

        return response;
    }

    /**
     * 券撤销核销
     *
     * @param request 接口入参
     * @return 撤销核销结果
     */
    public APIResponse<CancelVerifiModel> cancelVerifi(CancelVerifiParam request)  throws Exception{
        APIResponse<CancelVerifiModel> response = new APIResponse<>();

        // 基础参数校验
        if (request == null || request.getCouponInfoList() == null || request.getCouponInfoList().isEmpty()) {
            response.setCode(APIClientCode.ParamError.getCode());
            response.setMessage(APIClientCode.ParamError.getDesc());
            return response;
        }

        // 获取券信息并校验
        long mallID = request.getCouponInfoList().get(0).getMallID();
        List<String> vcodeList = request.getCouponInfoList().stream()
                .map(CouponInfo_CancelVerifiParam::getVCode)
                .collect(Collectors.toList());
        List<CardVoucherInfo> couponList = couponRepo.getBasicListByVCodes(mallID, vcodeList);
        if (couponList == null || couponList.isEmpty()) {
            response.setCode(APIClientCode.DataError.getCode());
            response.setMessage(APIClientCode.DataError.getDesc() + "[05]");
            return response;
        }

        // 获取各券模块接口的调用入参
        Map<Integer, CancelVerifiParam> modulRequestMap = cancelVerifi_GetModulRequest(request, couponList);

        // 操作成功的券集合
        List<CardVoucherInfo> successCouponList = new ArrayList<>();

        // 调用各券模块接口
        APIResponse<InnerCancelVerifiModel> innerResponse = cancelVerifi_CallModul(CouponApiUrl.CancelVerifi_V1_Url, modulRequestMap, couponList, successCouponList);

        // 券中心冗余数据
        cancelVerifi_RedundantData(request, successCouponList);

        // 将内部的接口返回值处理成对外的接口返回值
        response.setCode(innerResponse.getCode());
        response.setMessage(innerResponse.getMessage());
        response.setData(CouponMapping.INSTANCE.mapInnerCancelVerifiModelToCancelVerifiModel(innerResponse.getData()));

        return response;
    }

    /**
     * 获取各券模块请求入参
     *
     * @param request    接口入参
     * @param couponList 券信息集合
     * @return 各券模块请求入参
     */
    private Map<Integer, CancelVerifiParam> cancelVerifi_GetModulRequest(CancelVerifiParam request, List<CardVoucherInfo> couponList) {
        Map<Integer, CancelVerifiParam> modulRequestMap = new HashMap<>();

        Map<Integer, List<CardVoucherInfo>> couponMap = couponList.stream()
                .collect(Collectors.groupingBy(CardVoucherInfo::getPlatformType));

        for (Map.Entry<Integer, List<CardVoucherInfo>> entry : couponMap.entrySet()) {
            CancelVerifiParam modulRequest = CouponMapping.INSTANCE.mapCancelVerifiParam(request);
            modulRequest.setCouponInfoList(new ArrayList<>());
            for (CardVoucherInfo coupon : entry.getValue()) {
                CouponInfo_CancelVerifiParam couponInfoOut = request.getCouponInfoList().stream()
                        .filter(x -> x.getVCode().equals(coupon.getVCode()))
                        .findFirst()
                        .orElse(null);
                if (couponInfoOut != null) {
                    couponInfoOut.setVCode(coupon.getPlatformVCode());
                    modulRequest.getCouponInfoList().add(couponInfoOut);
                }
            }

            modulRequestMap.put(entry.getKey(), modulRequest);
        }

        return modulRequestMap;
    }

    /**
     * 调用各券模块接口
     *
     * @param modulUrl          接口url
     * @param modulRequestMap   各券模块接口入参
     * @param couponList        需要操作的券列表
     * @param successCouponList 操作成功的券列表
     * @return 接口调用结果
     */
    private APIResponse<InnerCancelVerifiModel> cancelVerifi_CallModul(String modulUrl, Map<Integer, CancelVerifiParam> modulRequestMap,
                                                                       List<CardVoucherInfo> couponList, List<CardVoucherInfo> successCouponList) {
        APIResponse<InnerCancelVerifiModel> response = new APIResponse<>();
        response.setData(new InnerCancelVerifiModel());
        response.getData().setCouponInfoList(new ArrayList<>());

        // 调用各券模块接口
        APIResponse<InnerCancelVerifiModel> modulResponse = null;
        for (Map.Entry<Integer, CancelVerifiParam> modulRequestEntry : modulRequestMap.entrySet()) {
            try {
                String bodyString = httpCommon.modulInvoke(modulRequestEntry.getKey(), modulUrl, modulRequestEntry.getValue());
                modulResponse = JsonUtil.string2Obj(bodyString, new TypeReference<APIResponse<InnerCancelVerifiModel>>() {
                });

                // 处理券模块的调用结果
                cancelVerifi_DisposeModulResponse(response, modulResponse, modulRequestEntry, couponList, successCouponList);
            } catch (Exception ex) {
                // TODO: 添加日志
                if (response.getData().getCouponInfoList().isEmpty()) {
                    response.setCode(APIClientCode.Failure.getCode());
                    response.setMessage(ex.getMessage());
                    return response;
                }
            }
        }

        // 处理总的调用结果
        // 只调用了一个券模块时，外层Code就是这个券模块返回的Code
        if (response.getData().getCouponInfoList().isEmpty() || modulRequestMap.size() == 1) {
            response.setCode(modulResponse.getCode());
            response.setMessage(modulResponse.getMessage());
            return response;
        }

        return response;
    }

    /**
     * 券模块接口返回值处理
     *
     * @param response          接口返回值
     * @param modulResponse     券模块接口返回值
     * @param modulRequestEntry 券模块接口入参
     * @param couponList        要操作的券集合
     * @param successCouponList 操作成功的券集合
     */
    private void cancelVerifi_DisposeModulResponse(APIResponse<InnerCancelVerifiModel> response, APIResponse<InnerCancelVerifiModel> modulResponse,
                                                   Map.Entry<Integer, CancelVerifiParam> modulRequestEntry, List<CardVoucherInfo> couponList, List<CardVoucherInfo> successCouponList) {
        if (modulResponse.getData() == null || modulResponse.getData().getCouponInfoList() == null) {
            return;
        }

        for (InnerCouponInfo_CancelVerifi_Out item : modulResponse.getData().getCouponInfoList()) {
            CardVoucherInfo coupon = couponList.stream()
                    .filter(x -> x.getPlatformID() == item.getCVIID() && x.getPlatformType() == modulRequestEntry.getKey())
                    .findFirst()
                    .orElse(null);

            // 调用成功的信息拼接
            if (modulRequestEntry.getKey() != PlatformType.Mallcoo.getCode()) { // 猫酷券直接操作同一张表，所以成功后不需要再处理了
                if (item.getCode() == APIClientCode.Success.getCode() && coupon != null) {
                    coupon.setUseState(item.getUseState());
                    coupon.setCancelCount(item.getCancelCount());
                    successCouponList.add(coupon);
                }
            }

            // 接口返回实体拼接
            InnerCouponInfo_CancelVerifi_Out cancelCouponOut = CouponMapping.INSTANCE.mapInnerCouponInfoCancelVerifiOut(item);
            cancelCouponOut.setPlatformType(modulRequestEntry.getKey());
            // 结果集ID转换
            if (coupon != null) {
                cancelCouponOut.setCVIID(coupon.getId());
                cancelCouponOut.setCVRID(coupon.getCouponCenterRuleID());
                cancelCouponOut.setVCode(coupon.getVCode());
            }
            response.getData().getCouponInfoList().add(cancelCouponOut);
        }
    }

    /**
     * 券中心冗余相关券数据
     *
     * @param request           接口入参
     * @param successCouponList 操作成功的券列表
     */
    private void cancelVerifi_RedundantData(CancelVerifiParam request, List<CardVoucherInfo> successCouponList) throws Exception {
        if (successCouponList == null || successCouponList.isEmpty()) {
            return;
        }

        // 处理成功，但券已过期的券信息集合
        List<CardVoucherInfo> couponOK_Expire_List = new ArrayList<>();
        // 券生命周期集合
        List<CouponLifeCycle> couponLifeList = new ArrayList<>();
        // 处理操作成功的券
        for (CardVoucherInfo coupon : successCouponList) {
            // 撤销核销券
            couponRepo.cancelVerifi(coupon.getId(), coupon.getCancelCount(), CommonEnum.getEnum(coupon.getUseState(), UseCouponState.class));

            // 获取撤销核销方信息
            OperationMethod cancelVerifyType = OperationMethod.Mall;
            CouponInfo_CancelVerifiParam r_CouponInfo = request.getCouponInfoList().stream()
                    .filter(x -> x.getVCode().equals(coupon.getVCode()))
                    .findFirst()
                    .orElse(null);
            if (r_CouponInfo != null && r_CouponInfo.getShopID() > 0) {
                cancelVerifyType = OperationMethod.Shop;
            }

            // 撤销核销 统计（商场/商户 核销的券中，又被撤销核销的数量）
            /*
             * 注意：
             * 1. 传输的统计时间是券的核销时间
             * 2. 撤销核销方是券的核销方
             */
            OperationMethod coperaType = CouponBusiness.getOperaType(CommonEnum.getEnum(coupon.getVerification(), VerificationType.class));
            statisticsService.verifyStatisticsCancelCount(coupon.getOperatorMallID(), coupon.getOperatorShopID(), coupon.getCouponCenterRuleID(),
                    request.getChangePeopleID(), request.getChangePeople(), coperaType.getCode(), coupon.getPlatformType(), coupon.getOperatorTime());

            // 券生命周期记录
            CouponLifeCycle couponLife = new CouponLifeCycle();
            couponLife.setCardVoucherInfoID(coupon.getId());
            couponLife.setCardVoucherRuleID(coupon.getCardVoucherRuleID());
            couponLife.setChangeChannel(request.getChangeChannel());
            couponLife.setChangePlatform(request.getChangePlatform());
            couponLife.setChangePeopleID(request.getChangePeopleID());
            couponLife.setChangePeople(request.getChangePeople());
            couponLife.setUserID(coupon.getUserID());
            couponLife.setChangeTime(LocalDateTime.now());
            couponLife.setChangeType(CouponChangeType.CancelVerification.getCode());
            couponLife.setMallID(coupon.getMallID());
            couponLife.setCancelDesc(r_CouponInfo != null ? r_CouponInfo.getCancelDesc() : null);
            couponLife.setCancelTypeList(r_CouponInfo != null ? r_CouponInfo.getCancelTypeList() : null);
            couponLife.setOperatMallID(coupon.getOperatorMallID());
            couponLife.setOperatMallName(coupon.getOperatorMallName());
            // 撤销核销方记录
            couponLife.setOperationType(cancelVerifyType.getCode());
            couponLife.setShopID(coupon.getOperatorShopID()); // 定死为此券的核销方shopID（即使撤销核销方是"商场"也一样）
            couponLifeList.add(couponLife);

            if (coupon.getUseState() == UseCouponState.Expire.getCode()) {
                couponOK_Expire_List.add(coupon);
            }
        }
        // 批量新增券生命周期
        couponLifeRepo.insertBatch(couponLifeList);

        // 将撤销核销成功且是已过期的券 存入券过期推送任务表中
        saveExpiredCouponTask(couponOK_Expire_List);
    }

    /**
     * 将已过期的券保存到推送通知任务表中
     *
     * @param couponOK_Expire_List 已过期的卡券列表
     */
    private void saveExpiredCouponTask(List<CardVoucherInfo> couponOK_Expire_List) {
        if (couponOK_Expire_List == null || couponOK_Expire_List.isEmpty()) {
            return;
        }

        List<CouponExpiredNoticeTask> cenTaskList = new ArrayList<>();
        try {
            for (CardVoucherInfo cvi : couponOK_Expire_List) {
                CouponExpiredNoticeTask task = new CouponExpiredNoticeTask();
                task.setMallID(cvi.getMallID());
                task.setBussinessID(cvi.getBussinessID());
                task.setCVIID(cvi.getId());
                task.setPutInChannelID(cvi.getPutInChannelID());
                task.setTraceID(cvi.getTraceID());
                task.setOverdueTime(cvi.getOverdueTime());
                cenTaskList.add(task);
            }
            expiredNoticeTaskRepo.insertBatch(cenTaskList);
        } catch (Exception e) {
            // 异常处理
        }
    }

    /**
     * 券撤销核销检查
     *
     * @param request 接口入参
     * @return 撤销核销检查结果
     */
    public APIResponse<CancelVerifiCheckModel> cancelVerifiCheck(CancelVerifiParam request) {
        APIResponse<CancelVerifiCheckModel> response = new APIResponse<>();

        // 基础参数校验
        if (request == null || request.getCouponInfoList() == null || request.getCouponInfoList().isEmpty()) {
            response.setCode(APIClientCode.ParamError.getCode());
            response.setMessage(APIClientCode.ParamError.getDesc());
            return response;
        }

        // 获取券信息并校验
        long mallID = request.getCouponInfoList().get(0).getMallID();
        List<String> vcodeList = request.getCouponInfoList().stream()
                .map(CouponInfo_CancelVerifiParam::getVCode)
                .collect(Collectors.toList());
        List<CardVoucherInfo> couponList = couponRepo.getBasicListByVCodes(mallID, vcodeList);
        if (couponList == null || couponList.isEmpty()) {
            response.setCode(APIClientCode.DataError.getCode());
            response.setMessage(APIClientCode.DataError.getDesc() + "[05]");
            return response;
        }

        // 获取各券模块接口的调用入参
        Map<Integer, CancelVerifiParam> modulRequestDic = cancelVerifiGetModulRequest(request, couponList);

        // 操作成功的券集合
        List<CardVoucherInfo> successCouponList = new ArrayList<>();

        // 调用各券模块接口
        APIResponse<InnerCancelVerifiModel> innerResponse = cancelVerifiCallModul(CouponApiUrl.CancelVerifiCheck_V1_Url, modulRequestDic, couponList, successCouponList);

        // 将内部的接口返回值处理成对外的接口返回值
        response.setCode(innerResponse.getCode());
        response.setMessage(innerResponse.getMessage());
        response.setData(CouponMapping.INSTANCE.mapInnerCancelVerifiModelToCancelVerifiCheckModel(innerResponse.getData()));

        return response;
    }

    /**
     * 获取各券模块请求入参
     *
     * @param request    接口入参
     * @param couponList 券信息集合
     * @return 各券模块请求入参
     */
    private Map<Integer, CancelVerifiParam> cancelVerifiGetModulRequest(CancelVerifiParam request, List<CardVoucherInfo> couponList) {
        Map<Integer, CancelVerifiParam> modulRequestDic = new HashMap<>();

        Map<Integer, List<CardVoucherInfo>> couponLookup = couponList.stream()
                .collect(Collectors.groupingBy(CardVoucherInfo::getPlatformType));

        for (Map.Entry<Integer, List<CardVoucherInfo>> entry : couponLookup.entrySet()) {
            CancelVerifiParam modulRequest = CouponMapping.INSTANCE.mapCancelVerifiParam(request);
            modulRequest.setCouponInfoList(new ArrayList<>());
            for (CardVoucherInfo coupon : entry.getValue()) {
                CouponInfo_CancelVerifiParam couponInfoOut = request.getCouponInfoList().stream()
                        .filter(x -> x.getVCode().equals(coupon.getVCode()))
                        .findFirst()
                        .orElse(null);
                if (couponInfoOut != null) {
                    couponInfoOut.setVCode(coupon.getPlatformVCode());
                    modulRequest.getCouponInfoList().add(couponInfoOut);
                }
            }

            modulRequestDic.put(entry.getKey(), modulRequest);
        }

        return modulRequestDic;
    }

    /**
     * 调用各券模块接口
     *
     * @param modulUrl          接口url
     * @param modulRequestDic   各券模块接口入参
     * @param couponList        需要操作的券列表
     * @param successCouponList 操作成功的券列表
     * @return 接口调用结果
     */
    private APIResponse<InnerCancelVerifiModel> cancelVerifiCallModul(String modulUrl, Map<Integer, CancelVerifiParam> modulRequestDic,
                                                                      List<CardVoucherInfo> couponList, List<CardVoucherInfo> successCouponList) {
        APIResponse<InnerCancelVerifiModel> response = new APIResponse<>();
        response.setData(new InnerCancelVerifiModel());
        response.getData().setCouponInfoList(new ArrayList<>());

        // 调用各券模块接口
        APIResponse<InnerCancelVerifiModel> modulResponse = null;
        for (Map.Entry<Integer, CancelVerifiParam> modulRequestKV : modulRequestDic.entrySet()) {
            try {
                String bodyString = httpCommon.modulInvoke(modulRequestKV.getKey(), modulUrl, modulRequestKV.getValue());
                modulResponse = JsonUtil.string2Obj(bodyString, new TypeReference<APIResponse<InnerCancelVerifiModel>>() {
                });

                // 处理券模块的调用结果
                cancelVerifiDisposeModulResponse(response, modulResponse, modulRequestKV, couponList, successCouponList);
            } catch (Exception ex) {
                // TODO: 添加日志记录
                if (response.getData().getCouponInfoList().isEmpty()) {
                    response.setCode(APIClientCode.Failure.getCode());
                    response.setMessage(ex.getMessage());
                    return response;
                }
            }
        }

        // 处理总的调用结果
        if (response.getData().getCouponInfoList().isEmpty() || modulRequestDic.size() == 1) {
            response.setCode(modulResponse.getCode());
            response.setMessage(modulResponse.getMessage());
            return response;
        }

        return response;
    }

    /**
     * 券模块接口返回值处理
     *
     * @param response          接口返回值
     * @param modulResponse     券模块接口返回值
     * @param modulRequestKV    券模块接口入参
     * @param couponList        要操作的券集合
     * @param successCouponList 操作成功的券集合
     */
    private void cancelVerifiDisposeModulResponse(APIResponse<InnerCancelVerifiModel> response, APIResponse<InnerCancelVerifiModel> modulResponse,
                                                  Map.Entry<Integer, CancelVerifiParam> modulRequestKV, List<CardVoucherInfo> couponList, List<CardVoucherInfo> successCouponList) {
        if (modulResponse.getData() == null || modulResponse.getData().getCouponInfoList() == null) {
            return;
        }

        for (InnerCouponInfo_CancelVerifi_Out item : modulResponse.getData().getCouponInfoList()) {
            CardVoucherInfo coupon = couponList.stream()
                    .filter(x -> x.getPlatformID() == item.getCVIID() && x.getPlatformType() == modulRequestKV.getKey())
                    .findFirst()
                    .orElse(null);

            // 调用成功的信息拼接
            if (modulRequestKV.getKey() != PlatformType.Mallcoo.getCode()) { // 猫酷券直接操作同一张表，所以成功后不需要再处理了
                if (item.getCode() == APIClientCode.Success.getCode() && coupon != null) {
                    coupon.setUseState(item.getUseState());
                    coupon.setCancelCount(item.getCancelCount());
                    successCouponList.add(coupon);
                }
            }

            // 接口返回实体拼接
            InnerCouponInfo_CancelVerifi_Out cancelCouponOut = CouponMapping.INSTANCE.mapInnerCouponInfoCancelVerifiOut(item);
            cancelCouponOut.setPlatformType(modulRequestKV.getKey());
            // 结果集ID转换
            if (coupon != null) {
                cancelCouponOut.setCVIID(coupon.getId());
                cancelCouponOut.setCVRID(coupon.getCouponCenterRuleID());
                cancelCouponOut.setVCode(coupon.getVCode());
            }
            response.getData().getCouponInfoList().add(cancelCouponOut);
        }
    }

}