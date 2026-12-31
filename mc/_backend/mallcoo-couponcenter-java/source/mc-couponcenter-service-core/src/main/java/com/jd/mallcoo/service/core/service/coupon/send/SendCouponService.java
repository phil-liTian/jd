package com.jd.mallcoo.service.core.service.coupon.send;

import com.fasterxml.jackson.core.type.TypeReference;
import com.jd.mallcoo.common.business.NumberBusiness;
import com.jd.mallcoo.common.component.CouponApiUrl;
import com.jd.mallcoo.common.component.HttpCommon;
import com.jd.mallcoo.common.utils.JsonUtil;
import com.jd.mallcoo.common.utils.TupleThree;
import com.jd.mallcoo.enums.CommonEnum;
import com.jd.mallcoo.enums.State;
import com.jd.mallcoo.enums.basic.*;
import com.jd.mallcoo.enums.info.CouponChangeType;
import com.jd.mallcoo.enums.info.OperationMethod;
import com.jd.mallcoo.pojo.basic.PutInChannel;
import com.jd.mallcoo.pojo.entity.SyncCoupon;
import com.jd.mallcoo.pojo.info.CardVoucherInfo;
import com.jd.mallcoo.pojo.info.CouponAffiliate;
import com.jd.mallcoo.pojo.info.CouponLifeCycle;
import com.jd.mallcoo.pojo.rule.CouponRule;
import com.jd.mallcoo.pojo.rule.PutInCouponManage;
import com.jd.mallcoo.pojo.taskz.CouponExpireTask;
import com.jd.mallcoo.pojo.taskz.CouponUserComplementTask;
import com.jd.mallcoo.pojo.taskz.SendCouponNoticeTask;
import com.jd.mallcoo.pojo.taskz.SendCouponSyncTask;
import com.jd.mallcoo.service.contract.APIClientCode;
import com.jd.mallcoo.service.contract.APIResponse;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.entity.SendCoupon_UserInfo;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.model.SendCouponModel;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param.CouponDataSyncParam;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param.SendCouponParam;
import com.jd.mallcoo.service.contract.enums.SendResultStatus;
import com.jd.mallcoo.service.core.objmapping.CouponMapping;
import com.jd.mallcoo.service.core.repository.basic.PlatformConfigRepository;
import com.jd.mallcoo.service.core.repository.coupon.CardVoucherInfoRepository;
import com.jd.mallcoo.service.core.repository.coupon.CouponAffiliateRepository;
import com.jd.mallcoo.service.core.repository.coupon.CouponLifeCycleRepository;
import com.jd.mallcoo.service.core.repository.order.SendCouponOrderRepository;
import com.jd.mallcoo.service.core.repository.rule.CouponRuleRepository;
import com.jd.mallcoo.service.core.repository.rule.PutInChannelRepository;
import com.jd.mallcoo.service.core.repository.rule.PutInCouponManageRepository;
import com.jd.mallcoo.service.core.repository.taskz.*;
import com.jd.mallcoo.service.core.service.rule.GetRuleInfoService;
import com.jd.mallcoo.service.core.service.statistics.StatisticsCountService;
import com.jd.mallcoo.service.core.service.taskz.TaskService;
import com.jd.mallcoo.service.inner.contract.v1.coupon.model.InnerCouponDetailModel;
import com.jd.mallcoo.service.inner.contract.v1.coupon.model.InnerSendCouponModel;
import com.jd.mallcoo.service.inner.contract.v1.coupon.param.InnerCouponDetailParam;
import org.apache.commons.lang3.StringUtils;
import org.springframework.core.ParameterizedTypeReference;
import org.springframework.stereotype.Service;
import org.springframework.web.client.ResourceAccessException;

import java.net.SocketTimeoutException;
import java.time.LocalDateTime;
import java.util.*;
import java.util.stream.Collectors;

/**
 * 发券service
 */
@Service
public class SendCouponService {

    // 服务注入
    private final PutInCouponManageRepository picmRepo;
    private final CardVoucherInfoRepository couponRepo;
    private final CouponAffiliateRepository couponAffiliateRepo;
    private final CouponLifeCycleRepository couponLifeRepo;
    private final SendCouponNoticeTaskRepository sendNoticeTaskRepo;
    private final CouponUserComplementTaskRepository userComplementTaskRepo;
    private final CouponExpireTaskRepository couponExpireTaskRepo;
    private final CouponRuleRepository couponRuleRepo;
    private final StatisticsCountService statisticsService;
    private final PlatformConfigRepository pConfigRepo;
    private final TaskService taskService;
    private final SendCouponOrderRepository sendOrderRepo;
    private final SendCouponSyncTaskRepository sendSyncTaskRepo;
    private final PutInChannelRepository piChannleRepo;
    private final GetRuleInfoService getRuleInfoService;
    private final HttpTimeOutRetryTaskRepository httpTORetryTaskRepo;
    private final SendCouponPub sendCouponPub;

    private final HttpCommon httpCommon;

    // 构造函数
    public SendCouponService(PutInCouponManageRepository putInCouponManageRepository,
                             CardVoucherInfoRepository cardVoucherInfoRepository, CouponAffiliateRepository couponAffiliateRepository,
                             CouponLifeCycleRepository couponLifeCycleRepository, SendCouponNoticeTaskRepository sendCouponNoticeTaskRepository,
                             CouponUserComplementTaskRepository couponUserComplementTaskRepository, CouponExpireTaskRepository couponExpireTaskRepository,
                             CouponRuleRepository cardVoucherRuleRepository, StatisticsCountService statisticsService,
                             PlatformConfigRepository platformConfigRepository, TaskService taskService, SendCouponOrderRepository sendCouponOrderRepository,
                             SendCouponSyncTaskRepository sendCouponSyncTaskRepository, PutInChannelRepository putInChannelRepository,
                             GetRuleInfoService getRuleInfoService, HttpTimeOutRetryTaskRepository httpTimeOutRetryTaskRepository, SendCouponPub sendCouponPub, HttpCommon httpCommon) {
        this.picmRepo = putInCouponManageRepository;
        this.couponRepo = cardVoucherInfoRepository;
        this.couponAffiliateRepo = couponAffiliateRepository;
        this.couponLifeRepo = couponLifeCycleRepository;
        this.sendNoticeTaskRepo = sendCouponNoticeTaskRepository;
        this.userComplementTaskRepo = couponUserComplementTaskRepository;
        this.couponExpireTaskRepo = couponExpireTaskRepository;
        this.couponRuleRepo = cardVoucherRuleRepository;
        this.statisticsService = statisticsService;
        this.pConfigRepo = platformConfigRepository;
        this.taskService = taskService;
        this.sendOrderRepo = sendCouponOrderRepository;
        this.sendSyncTaskRepo = sendCouponSyncTaskRepository;
        this.piChannleRepo = putInChannelRepository;
        this.getRuleInfoService = getRuleInfoService;
        this.httpTORetryTaskRepo = httpTimeOutRetryTaskRepository;
        this.sendCouponPub = sendCouponPub;
        this.httpCommon = httpCommon;
    }

    // 发券
    public APIResponse<List<SendCouponModel>> sendCoupon(SendCouponParam request, int sendMax) {
        APIResponse<List<SendCouponModel>> response = new APIResponse<>();

        // 基础入参校验处理
        APIResponse checkSendResponse = sendCouponPub.checkSendRequest(request, sendMax);
        if (checkSendResponse.getCode() != APIClientCode.Success.getCode()) {
            return response.setResponse(checkSendResponse);
        }

        // 获取其对应的投放信息
        APIResponse<List<PutInCouponManage>> getPICMListResponse = getPICMLIst(request);
        if (getPICMListResponse.getCode() != APIClientCode.Success.getCode()) {
            response.setCode(getPICMListResponse.getCode());
            response.setMessage(getPICMListResponse.getMessage());
            return response;
        }
        List<PutInCouponManage> picmList = getPICMListResponse.getData();

        // 获取券模板信息集合
        List<CouponRule> ruleList = couponRuleRepo.getListByIDs(picmList.stream().map(PutInCouponManage::getCouponCenterRuleID).collect(Collectors.toList()));

        // 获取各券模块的发券入参对象
        Map<Integer, SendCouponParam> modulRequestDic = getModulRequest(request, picmList);

        // 保存成功的券信息到券中心
        List<CardVoucherInfo> successCouponList = new ArrayList<>();      // 券表
        List<CouponAffiliate> successAffiliateList = new ArrayList<>();   // 券附属规则信息表

        // 调用各模块发券接口
        response = callModul(modulRequestDic, ruleList, picmList, successCouponList, successAffiliateList);

        // 券中心冗余相关发券信息
        List<CardVoucherInfo> allCouponList = redundantData(request, response.getData(), successCouponList, successAffiliateList);

        // 结果集转换
        responseConvert(response.getData());

        return response;
    }

    /**
     * 获取其对应的投放信息 及 做基本校验
     *
     * @param request 发券入参
     * @return 投放信息列表的APIResponse
     */
    private APIResponse<List<PutInCouponManage>> getPICMLIst(SendCouponParam request) {
        APIResponse<List<PutInCouponManage>> response = new APIResponse<>();

        // 获取其对应的 投放信息
        List<Long> picmIDs = request.getUserList().stream()
                .map(SendCoupon_UserInfo::getPICMID)
                .distinct()
                .collect(Collectors.toList());

        List<PutInCouponManage> picmList = picmRepo.getListByIDsForSend(request.getMallID(), request.getGroupID(), picmIDs);
        if (picmList == null || picmList.isEmpty()) {
            response.setCode(APIClientCode.DataError.getCode());
            response.setMessage(APIClientCode.DataError.getDesc() + "[91]");
            return response;
        }

        // 确保每一个投放ID都在数据库中有对应的投放信息
        if (picmList.size() != picmIDs.size()) {
            response.setCode(APIClientCode.DataError.getCode());
            response.setMessage(APIClientCode.DataError.getDesc() + "[92]");
            return response;
        }

        // 混合发券 的全部成功 功能校验
        APIResponse checkResponse = checkSupportAbility(picmList, request.getIsAllSuccess());
        if (checkResponse.getCode() != APIClientCode.Success.getCode()) {
            response.setCode(checkResponse.getCode());
            response.setMessage(checkResponse.getMessage());
            return response;
        }

        response.setData(picmList);
        return response;
    }

    /**
     * 混合发券 全部成功功能 校验
     *
     * @param picmList     发券对应的投放信息
     * @param isAllSuccess 是否要求全部成功
     * @return APIResponse
     */
    private APIResponse checkSupportAbility(List<PutInCouponManage> picmList, boolean isAllSuccess) {
        APIResponse response = new APIResponse();

        // 当不需要全部成功时，无需做混合发券 全部成功的能力校验
        if (!isAllSuccess) {
            return response;
        }

        // 注：当不支持全部成功时，直接发

        return response;
    }

    /**
     * 拼接各模块发券接口入参
     *
     * @param request  发券入参
     * @param picmList 投放信息集合
     * @return 各券模块发券接口入参
     */
    private Map<Integer, SendCouponParam> getModulRequest(SendCouponParam request, List<PutInCouponManage> picmList) {
        Map<Integer, SendCouponParam> modulRequestMap = new HashMap<>();

        // 要发券的券模块列表
        List<Integer> platformList = picmList.stream()
                .map(PutInCouponManage::getPlatformType)
                .distinct()
                .collect(Collectors.toList());

        Map<Long, List<SendCoupon_UserInfo>> userInfoMap = request.getUserList().stream()
                .collect(Collectors.groupingBy(SendCoupon_UserInfo::getPICMID));

        for (Integer platform : platformList) {
            SendCouponParam modulRequest = CouponMapping.INSTANCE.mapSendCouponParam(request);
            modulRequest.setUserList(new ArrayList<>());

            for (Map.Entry<Long, List<SendCoupon_UserInfo>> entry : userInfoMap.entrySet()) {
                PutInCouponManage picm = picmList.stream()
                        .filter(p -> p.getId() == entry.getKey())
                        .findFirst()
                        .orElse(null);

                // 非本模块的券不处理
                if (picm == null || picm.getPlatformType() != platform) {
                    continue;
                }

                List<SendCoupon_UserInfo> mappedUserList = entry.getValue().stream()
                        .map(user ->
                                CouponMapping.INSTANCE.mapSendCouponUserInfoToSendCouponUserInfo(user)
                        )
                        .collect(Collectors.toList());

                modulRequest.getUserList().addAll(mappedUserList);
            }

            modulRequestMap.put(platform, modulRequest);
        }

        return modulRequestMap;
    }

    /**
     * 调用各券模块接口
     *
     * @param modulRequestDic      券模块接口入参
     * @param ruleList             券模板集合
     * @param picmList             投放集合
     * @param successCouponList    发放成功的券信息集合
     * @param successAffiliateList 发放成功的券附属规则信息集合
     * @return 发券结果
     */
    private APIResponse<List<SendCouponModel>> callModul(Map<Integer, SendCouponParam> modulRequestDic,
                                                         List<CouponRule> ruleList,
                                                         List<PutInCouponManage> picmList,
                                                         List<CardVoucherInfo> successCouponList,
                                                         List<CouponAffiliate> successAffiliateList) {
        APIResponse<List<SendCouponModel>> response = new APIResponse<>();
        response.setData(new ArrayList<>());

        // 调用各券模块
        APIResponse<List<InnerSendCouponModel>> modulResponse = null;
        for (Map.Entry<Integer, SendCouponParam> modulRequestKV : modulRequestDic.entrySet()) {
            try {
                modulResponse = sendInvoke(response, modulRequestKV);

                // 处理券模块发券接口的调用结果
                disposeModulResponse(response, modulRequestKV, modulResponse, ruleList, picmList, successCouponList, successAffiliateList);
            } catch (Exception ex) {
                // 异常处理
                if (isHttpTimeoutException(ex)) {
                    // 超时的券全部当成发放中处理
                    for (SendCoupon_UserInfo sendUserInfo : modulRequestKV.getValue().getUserList()) {
                        SendCouponModel sendModel = getTimeOutSendModel(modulRequestKV, ex, sendUserInfo);
                        response.getData().add(sendModel);
                    }
                } else {
                    if (response.getData().isEmpty()) {
                        response.setCode(APIClientCode.Failure.getCode());
                        response.setMessage(ex.getMessage());
                        return response;
                    }
                }
            }
        }

        // 处理总的调用结果
        // 只调用了一个券模块时，外层Code就是这个券模块返回的Code
        if (modulResponse != null && (response.getData().isEmpty() || modulRequestDic.size() == 1)) {
            response.setCode(modulResponse.getCode());
            response.setMessage(modulResponse.getMessage());
            return response;
        }

        return response;
    }

    /**
     * 超时的发券结果拼接
     */
    private static SendCouponModel getTimeOutSendModel(Map.Entry<Integer, SendCouponParam> modulRequestKV,
                                                       Exception ex,
                                                       SendCoupon_UserInfo sendUserInfo) {
        SendCouponModel sendModel = new SendCouponModel();
        sendModel.setMallID(modulRequestKV.getValue().getMallID());
        sendModel.setBussinessID(sendUserInfo.getBussinessID());
        sendModel.setTraceID(sendUserInfo.getTraceID());
        sendModel.setPICMID(sendUserInfo.getPICMID());
        sendModel.setCode(APIClientCode.HttpTimeOut.getCode());
        sendModel.setCodeMsg(ex.getMessage());
        sendModel.setPlatformType(modulRequestKV.getKey());
        sendModel.setSendResult(SendResultStatus.Sending.getCode());
        return sendModel;
    }

    /**
     * 调用券模块接口
     *
     * @param response       总的发券结果
     * @param modulRequestKV 券模块接口入参
     * @return 券模块接口返回结果
     */
    private APIResponse<List<InnerSendCouponModel>> sendInvoke(APIResponse<List<SendCouponModel>> response,
                                                               Map.Entry<Integer, SendCouponParam> modulRequestKV) throws Exception {
        List<SendCoupon_UserInfo> rawUserList = new ArrayList<>(modulRequestKV.getValue().getUserList());

        // 获取本批次发券信息中，已经发放过的券信息集合
        List<CardVoucherInfo> checkList = couponRepo.batchCheckSend(modulRequestKV.getValue().getMallID(), rawUserList);
        for (SendCoupon_UserInfo sendInfo : rawUserList) {
            CardVoucherInfo checkCoupon = checkList.stream()
                    .filter(x -> x.getMallID() == modulRequestKV.getValue().getMallID()
                            && x.getUserID() == sendInfo.getUserID()
                            && x.getTraceID().equals(sendInfo.getTraceID()))
                    .findFirst().orElse(null);
            if (checkCoupon != null) {
                // 从接口入参中剔除掉已经发放过的券
                modulRequestKV.getValue().getUserList().remove(sendInfo);
                SendCouponModel model = CouponMapping.INSTANCE.mapCardVoucherInfoToSendCouponModel(checkCoupon);
                model.setCode(APIClientCode.CouponReceive.getCode());
                model.setCodeMsg("通过检查【TraceID】发现券" + APIClientCode.CouponReceive.getDesc());
                // model.setShowType(cvr.getShowType());
                model.setShowType(CouponShowType.QRCode.getCode()); // 临时处理（应该要取对应附属规则信息中的值）
                response.getData().add(model);
            }
        }

        // 如果剔除掉所有重复发券后，还有券需要发放，则将需要发放的券单独调用券模块发券接口
        if (!modulRequestKV.getValue().getUserList().isEmpty()) {
            String bodyString = httpCommon.modulInvoke(modulRequestKV.getKey(), CouponApiUrl.SendCoupon_V1_Url, modulRequestKV.getValue());
            APIResponse<List<InnerSendCouponModel>> modulResponse = JsonUtil.string2Obj(bodyString, new TypeReference<APIResponse<List<InnerSendCouponModel>>>() {
            });
            return modulResponse;
        }

        return null;
    }

    /**
     * 处理发券结果
     *
     * @param response             券中心发券接口返回对象
     * @param modulRequestKV       券模块请求入参
     * @param modulResponse        券模块返回参数
     * @param ruleList             券模板集合
     * @param picmList             投放集合
     * @param successCouponList    发放成功的券信息集合
     * @param successAffiliateList 发放成功的券附属规则信息集合
     */
    private void disposeModulResponse(APIResponse<List<SendCouponModel>> response,
                                      Map.Entry<Integer, SendCouponParam> modulRequestKV,
                                      APIResponse<List<InnerSendCouponModel>> modulResponse,
                                      List<CouponRule> ruleList,
                                      List<PutInCouponManage> picmList,
                                      List<CardVoucherInfo> successCouponList,
                                      List<CouponAffiliate> successAffiliateList) {
        // 有可能不用调用模块的发券接口，所以也不需要做模块接口结果集处理了
        if (modulResponse == null) {
            return;
        }
        // 接口data没有数据时，不做特殊处理
        if (modulResponse.getData() == null) {
            return;
        }

        for (InnerSendCouponModel item : modulResponse.getData()) {
            // 接口返回值拼接
            SendCouponModel sendModel = CouponMapping.INSTANCE.mapInnerSendCouponModelToSendCouponModel(item);
            sendModel.setPlatformType(modulRequestKV.getKey());
            response.getData().add(sendModel);

            if (modulRequestKV.getKey() != PlatformType.Mallcoo.getCode()) { // 猫酷券在发券时，就会直接将数据写入表中（临时处理）
                // 将发放成功的券信息保存到券中心
                if (item.getCode() == APIClientCode.Success.getCode() || item.getCode() == APIClientCode.CouponReceive.getCode()) {
                    CouponRule rule = ruleList.stream()
                            .filter(x -> x.getPlatformID() == item.getCVRID() && x.getPlatformType() == modulRequestKV.getKey())
                            .findFirst()
                            .orElse(null);
                    PutInCouponManage picm = picmList.stream()
                            .filter(x -> x.getId() == item.getPICMID())
                            .findFirst()
                            .orElse(null);
                    // 券信息拼接（生成一部分信息）（包含之前已经领取过的，可能会重复添加，需要在后面剔除掉重复数据）
                    CardVoucherInfo coupon = CouponMapping.INSTANCE.mapInnerSendCouponModelToCardVoucherInfo(item);

                    successCouponList.add(coupon);
                    String centerVCode = NumberBusiness.getCenterVCode(coupon.getVCode(), CommonEnum.getEnum(modulRequestKV.getKey(), PlatformType.class));
                    sendModel.setCenterVCode(centerVCode);
                    coupon.setCenterVCode(centerVCode);
                    // 默认将券模块码当作券正在使用码，如果配置了使用码类别，也可以使用券中心码
                    if (item.getUseVCodeType() == UseVCodeType.CenterVCode.getCode()) {
                        sendModel.setVCode(coupon.getCenterVCode());
                        coupon.setVCode(coupon.getCenterVCode());
                    }
                    sendModel.setPlatformVCode(coupon.getPlatformVCode());
                    sendModel.setCVRID(rule.getId());
                    coupon.setCouponCenterRuleID(rule.getId());
                    coupon.setPlatformType(modulRequestKV.getKey());
                    coupon.setState(State.Deleted.getCode()); // 简单写法，默认是删除的，只有当同步了券信息后才会变成正常
                    coupon.setOPType(modulRequestKV.getValue().getChangePlatform());
                    coupon.setSendShopID(modulRequestKV.getValue().getSendShopID());
                    coupon.setSendType(modulRequestKV.getValue().getSendType());
                    // 券所属方处理
                    coupon.setGroupID(rule.getGroupID());
                    coupon.setShopID(rule.getShopID());
                    coupon.setLevelType(rule.getLevelType());
                    coupon.setCreateLevelType(rule.getCreateLevelType());
                    coupon.setPutInLevelType(picm.getPutInLevelType());
                    // 防止除猫酷券之外的其它券平台都是直接已领取，但是没有领取时间
                    if (modulRequestKV.getValue().getReceiveState() == ReceiveState.Receive.getCode()) {
                        coupon.setReceiveTime(LocalDateTime.now());
                    }

                    // 券附属规则信息（生成一部分信息）
                    CouponAffiliate affiliate = new CouponAffiliate();
                    affiliate.setCouponID(coupon.getId());
                    affiliate.setPlatformCouponID(coupon.getPlatformID());
                    affiliate.setPlatformRuleID(coupon.getCardVoucherRuleID());
                    affiliate.setPlatformRuleNo(rule.getPlatformRuleNo());
                    affiliate.setCouponCenterRuleID(coupon.getCouponCenterRuleID());
                    affiliate.setCouponCenterRuleNo(rule.getRuleNo());
                    affiliate.setMallID(coupon.getMallID());
                    affiliate.setPlatformType(coupon.getPlatformType());
                    successAffiliateList.add(affiliate);
                }
            }
        }
    }

    /**
     * 发券成功后，券中心冗余相关信息
     *
     * @param request              发券接口入参
     * @param sendModelList        发券接口回参
     * @param successCouponList    发放成功的卡券信息集合
     * @param successAffiliateList 发放成功的卡券的附属规则信息集合
     * @return 所有发的券在券中心的信息集合
     */
    private List<CardVoucherInfo> redundantData(SendCouponParam request, List<SendCouponModel> sendModelList,
                                                List<CardVoucherInfo> successCouponList, List<CouponAffiliate> successAffiliateList) {
        // 券跟券附属规则信息是 1:1
        if (sendModelList == null || sendModelList.isEmpty() || successCouponList.isEmpty()
                || successCouponList.size() != successAffiliateList.size()) {
            return successCouponList;
        }

        // 保存券相关信息
        for (int i = 0; i < successCouponList.size(); i++) {
            CardVoucherInfo successCoupon = successCouponList.get(i);
            CouponAffiliate affiliate = successAffiliateList.get(i);
            SendCouponModel sendModel = sendModelList.stream()
                    .filter(x -> x.getVCode().equals(successCoupon.getVCode())
                            && x.getPlatformType() == successCoupon.getPlatformType())
                    .findFirst().orElse(null);
            try {
                // 这里之所以增加try catch 是因为新增的时候可能触碰到唯一索引报错
                couponRepo.add(successCoupon);

                // 新增部分券附属规则信息
                affiliate.setCouponID(successCoupon.getId());
                affiliate.setPlatformCouponID(successCoupon.getPlatformID());
                couponAffiliateRepo.insert(affiliate);

                if (sendModel != null) {
                    sendModel.setCVIID(successCoupon.getId());
                }
            } catch (Exception e) {
                // 处理异常
            }
        }

        // 添加发券后的券同步任务
        addSendCouponSyncTask(successCouponList);

        // 券生命周期 及 发券统计 处理
        addLifeCycle(successCouponList, request);

        // 组装成功返回结果
        return new ArrayList<>(successCouponList);
    }

    /**
     * 添加发券后的券同步任务
     *
     * @param couponList 发放成功的券信息列表
     * @return 异步任务
     */
    private void addSendCouponSyncTask(List<CardVoucherInfo> couponList) {
        SendCouponSyncTask scsTask = new SendCouponSyncTask();
        scsTask.setMallID(couponList.get(0).getMallID());
        scsTask.setPlatformType(couponList.get(0).getPlatformType());
        scsTask.setCouponList(new ArrayList<>(couponList.size()));

        for (CardVoucherInfo coupon : couponList) {
            SyncCoupon syncCoupon = new SyncCoupon();
            syncCoupon.setID(coupon.getId());
            scsTask.getCouponList().add(syncCoupon);
        }

        sendSyncTaskRepo.insert(scsTask);
    }


    /**
     * 添加券生命周期及发券统计
     *
     * @param successCouponList 发放成功的券信息
     * @param request           发券接口入参
     * @return 无返回值
     */
    private void addLifeCycle(List<CardVoucherInfo> successCouponList, SendCouponParam request) {
        // 券生命周期集合
        List<CouponLifeCycle> couponLifeList = new ArrayList<>();
        for (CardVoucherInfo successCoupon : successCouponList) {
            // 发券统计（如果有发券方则需要统计）
            statisticsService.sendStatistics(request.getMallID(), successCoupon.getSendShopID(), successCoupon.getCouponCenterRuleID(), request.getChangePeopleID(),
                    request.getChangePeople(), CommonEnum.getEnum(successCoupon.getSendType(), OperationMethod.class), CommonEnum.getEnum(successCoupon.getPlatformType(), PlatformType.class), 1);

            // 保存券生命周期信息
            CouponLifeCycle couponLife = new CouponLifeCycle();
            couponLife.setCardVoucherInfoID(successCoupon.getId());
            couponLife.setCardVoucherRuleID(successCoupon.getCardVoucherRuleID());
            couponLife.setChangeChannel(request.getChangeChannel());
            couponLife.setChangePeople(request.getChangePeople());
            couponLife.setUserID(successCoupon.getUserID());
            couponLife.setUserRefID(successCoupon.getUserRefID());
            couponLife.setChangePeopleID(request.getChangePeopleID());
            couponLife.setChangePlatform(request.getChangePlatform());
            couponLife.setChangeTime(successCoupon.getCreateTime());
            couponLife.setChangeType(CouponChangeType.Receive.getCode());
            couponLife.setMallID(successCoupon.getMallID());
            couponLife.setOperatMallID(successCoupon.getMallID());
            couponLife.setGroupID(request.getGroupID());
            // 发券方记录（如果有的话）
            couponLife.setOperationType(successCoupon.getSendType());
            couponLife.setShopID(successCoupon.getSendShopID());
            couponLifeList.add(couponLife);
        }
        // 批量新增进数据库中
        couponLifeRepo.insertBatch(couponLifeList);
    }

    /**
     * 领券成功通知任务保存
     *
     * @param successCouponList 发放成功的券信息集合
     * @param changeChannel     发券渠道
     * @return 无返回值
     */
    private void addSendNoticeTask(List<CardVoucherInfo> successCouponList, CouponChangeChannelV2 changeChannel) {
        if (successCouponList.isEmpty()) {
            return;
        }

        long mallID = successCouponList.get(0).getMallID();

        Map<Long, List<CardVoucherInfo>> successCouponDic = successCouponList.stream()
                .collect(Collectors.groupingBy(CardVoucherInfo::getUserID));

        List<SendCouponNoticeTask> sendTaskList = new ArrayList<>();
        for (Map.Entry<Long, List<CardVoucherInfo>> entry : successCouponDic.entrySet()) {
            SendCouponNoticeTask model = new SendCouponNoticeTask();
            model.setUserID(entry.getKey());
            model.setMallID(mallID);
            model.setChangeChannel(changeChannel.getCode());
            model.setCVIList(entry.getValue().stream()
                    .map(CardVoucherInfo::getId)
                    .collect(Collectors.toList()));
            sendTaskList.add(model);
        }

        sendNoticeTaskRepo.insertBatch(sendTaskList);
    }

    /**
     * 领券成功后 用户信息补全任务
     *
     * @param successCouponList 发成功的券信息集合
     * @return
     */
    private void addMakeCouponUserTask(List<CardVoucherInfo> successCouponList) {
        if (successCouponList.isEmpty()) {
            return;
        }

        List<CouponUserComplementTask> makeCouponUserTasks = new ArrayList<>();
        for (CardVoucherInfo cvi : successCouponList) {
            // 已经有会员卡号、手机号、昵称的卡券，不需要再做补全
            if (!StringUtils.isBlank(cvi.getCardNo()) && !StringUtils.isBlank(cvi.getMobile()) && !StringUtils.isBlank(cvi.getNickName())) {
                continue;
            }

            makeCouponUserTasks.add(new CouponUserComplementTask(cvi.getMallID(), cvi.getId()));
        }

        if (makeCouponUserTasks.isEmpty()) {
            return;
        }
        userComplementTaskRepo.insertBatch(makeCouponUserTasks);
    }


    /**
     * 将发放成功的卡券保存到 卡券待过期任务表 中
     *
     * @param successCouponList 发放成功的券信息集合
     */
    private void addCouponExpireTask(List<CardVoucherInfo> successCouponList) {
        if (successCouponList.isEmpty()) {
            return;
        }

        List<CouponExpireTask> couponExpireTasks = new ArrayList<>();
        for (CardVoucherInfo cvi : successCouponList) {
            CouponExpireTask task = new CouponExpireTask();
            task.setPICID(cvi.getPutInChannelID());
            task.setCVIID(cvi.getId());
            task.setMallID(cvi.getMallID());
            task.setOverdueTime(cvi.getOverdueTime());

            task.setOverdueTimeFormat(Integer.parseInt(cvi.getOverdueTime().format(java.time.format.DateTimeFormatter.ofPattern("yyyyMMdd"))));

            couponExpireTasks.add(task);
        }

        if (!couponExpireTasks.isEmpty()) {
            couponExpireTaskRepo.insertBatch(couponExpireTasks);
        }
    }

    // 所有发放成功的code集合
    private final List<Integer> successCodeList = Arrays.asList(
            APIClientCode.Success.getCode(), APIClientCode.CouponReceive.getCode(), APIClientCode.AddCouponFailure.getCode());

    // 所有明确发放失败的code集合
    private final List<Integer> failureCodeList = Arrays.asList(
            APIClientCode.UpdateEDGetFailure.getCode(), APIClientCode.EDGetInventoryShortage.getCode(),
            APIClientCode.UpdateEPGetFailure.getCode(), APIClientCode.UserGetInventoryShortage.getCode(),
            APIClientCode.UpdateEPEDGetFailure.getCode(), APIClientCode.UserEDGetInventoryShortage.getCode(),
            APIClientCode.StockNotEnough.getCode(),
            APIClientCode.PlatformSendFail.getCode(),
            APIClientCode.CouponGeneralVCodeFail.getCode());

    /**
     * 发券成功后结果集转换
     *
     * @param sendModelList 发券结果返回具体集合
     */
    private void responseConvert(List<SendCouponModel> sendModelList) {
        if (sendModelList == null || sendModelList.isEmpty()) {
            return;
        }

        for (SendCouponModel sendModel : sendModelList) {
            if (sendModel.getSendResult() != SendResultStatus.None.getCode()) {
                continue;
            }

            // 发放成功
            if (successCodeList.contains(sendModel.getCode())) {
                sendModel.setSendResult(SendResultStatus.Success.getCode());
                continue;
            }

            // 发放失败
            if (failureCodeList.contains(sendModel.getCode())) {
                sendModel.setSendResult(SendResultStatus.Failure.getCode());
                continue;
            }

            // 发放中
            sendModel.setSendResult(SendResultStatus.Sending.getCode());
        }
    }

    // 发券后的信息同步接口
    public APIResponse couponDataSync(CouponDataSyncParam request) {
        APIResponse response = new APIResponse();

        // 基础入参校验
        if (request == null || request.getCouponIDList() == null || request.getCouponIDList().isEmpty()) {
            return response.setResponse(APIClientCode.ParamError);
        }

        // 获取要同步的券信息，并做基础校验
        List<CardVoucherInfo> couponList = couponRepo.getListByCouponDataSync(request.getCouponIDList());
        if (couponList == null || couponList.isEmpty()) {
            return response.setResponse(APIClientCode.DataIsNull);
        }

        // 调用券模块接口获取券明细数据
        var callResult = couponDataSync_CallModul(couponList);
        // 同步成功的券信息集合
        List<CardVoucherInfo> successCouponList = callResult.getItem1();
        // 错误信息记录
        List<String> errMsgList = callResult.getItem2();
        // 本批次是否执行成功（true：成功）
        boolean isSuccess = callResult.getItem3();

        if (!isSuccess) {
            response.setCode(APIClientCode.Failure.getCode());
            response.setMessage(String.join("-----", errMsgList));
            return response;
        }

        // 做发券成功后的后续步骤
        sendSuccessFollowUp(successCouponList);

        return response;
    }

    /**
     * 调用券模块获取券明细数据接口
     *
     * @param couponList 需要处理的券信息集合
     * @return 处理成功的券信息集合，错误信息集合，本批次执行结果（true：成功）
     */
    private TupleThree<List<CardVoucherInfo>, List<String>, Boolean> couponDataSync_CallModul(List<CardVoucherInfo> couponList) {
        List<CardVoucherInfo> successCouponList = new ArrayList<>();
        List<String> errMsgList = new ArrayList<>();
        // 本批次是否执行成功（true：成功）
        boolean isSuccess = true;

        // 获取对应投放信息
        List<PutInCouponManage> picmList = picmRepo.getListByIDs(couponList.stream()
                .map(CardVoucherInfo::getPutInCouponManageID)
                .collect(Collectors.toList()));

        for (CardVoucherInfo coupon : couponList) {
            // 无需做同步（一般是已经同步过，再同步就属于重复提交数据）
            if (coupon.getState() != State.Deleted.getCode()) {
                errMsgList.add(String.format("%s_【CouponID：%d】", APIClientCode.RepeatSubmit.getDesc(), coupon.getId()));
                continue;
            }

            // 调用券模块接口，获取其对应的详细信息
            InnerCouponDetailParam innerDetailRequest = new InnerCouponDetailParam();
            innerDetailRequest.setMallID(coupon.getMallID());
            innerDetailRequest.setUserID(coupon.getUserID());
            innerDetailRequest.setUserRefID(coupon.getUserRefID());
            innerDetailRequest.setPlatformRuleID(coupon.getCardVoucherRuleID());
            innerDetailRequest.setPlatformCouponID(coupon.getPlatformID());
            innerDetailRequest.setPlatformVCode(coupon.getPlatformVCode());

            try {
                String bodyString = httpCommon.modulInvoke(coupon.getPlatformType(), CouponApiUrl.GetCouponDetail_V1_Url, innerDetailRequest);
                APIResponse<InnerCouponDetailModel> modulResponse = JsonUtil.string2Obj(bodyString, new TypeReference<APIResponse<InnerCouponDetailModel>>() {
                });


                if (modulResponse.getCode() != APIClientCode.Success.getCode()) {
                    isSuccess = false;
                    errMsgList.add(String.format("%s_【CouponID：%d】", modulResponse.getMessage(), coupon.getId()));
                    continue;
                }

                PutInCouponManage picm = picmList.stream()
                        .filter(x -> x.getId() == coupon.getPutInCouponManageID())
                        .findFirst()
                        .orElse(null);

                // 同步券数据
                CardVoucherInfo successCoupon = couponRepo.couponDataSync(
                        coupon.getMallID(),
                        coupon.getId(),
                        picm.getPutInChannelID(),
                        picm.getThirdPartyID(),
                        picm.getThirdPartyName(),
                        picm.getThirdPartyItemID(),
                        modulResponse.getData()
                );
                successCouponList.add(successCoupon);

                // 同步券附属规则数据
                couponAffiliateRepo.affiliateDataSync(successCoupon, modulResponse.getData().getInnerCouponAffiliate());
            } catch (Exception ex) {
                isSuccess = false;
                errMsgList.add(String.format("%s_【CouponID：%d】", ex.getMessage(), coupon.getId()));
            }
        }

        return new TupleThree<>(successCouponList, errMsgList, isSuccess);
    }

    /**
     * 做发券成功后的后续步骤
     *
     * @param successCouponList 成功发放的券信息列表
     */
    private void sendSuccessFollowUp(List<CardVoucherInfo> successCouponList) {
        if (successCouponList == null || successCouponList.isEmpty()) {
            return;
        }

        // 领券成功通知任务保存
        // 注：因为是根据 用户和渠道聚合，所以需要特殊处理
        // 获取发券渠道信息
        List<PutInChannel> piChannelList = piChannleRepo.getListByIDs(successCouponList.stream()
                .map(CardVoucherInfo::getPutInChannelID)
                .collect(Collectors.toList()));
        if (piChannelList == null) {
            piChannelList = new ArrayList<>();
        }
        Map<Long, List<CardVoucherInfo>> scLookup = successCouponList.stream()
                .collect(Collectors.groupingBy(CardVoucherInfo::getPutInChannelID));

        for (Map.Entry<Long, List<CardVoucherInfo>> entry : scLookup.entrySet()) {
            CouponChangeChannelV2 changeChannel = CouponChangeChannelV2.None;

            PutInChannel pic = piChannelList.stream()
                    .filter(x -> x.getId() == entry.getKey())
                    .findFirst()
                    .orElse(null);
            if (pic != null) {
                changeChannel = CommonEnum.getEnum(pic.getChannelEnumValue(), CouponChangeChannelV2.class);
            }
            addSendNoticeTask(entry.getValue(), changeChannel);
        }

        // 领券成功后 用户信息补全任务
        addMakeCouponUserTask(successCouponList);

        // 将发放成功的卡券保存到 卡券待过期任务表 中
        addCouponExpireTask(successCouponList);

        // 将状态变更需要通知的券保存到 券状态变更通知任务表 中
        taskService.saveCouponUseStateNotityTask(successCouponList, CouponChangeType.Receive.getCode());
    }

    /**
     * 判断是否为HTTP超时异常
     *
     * @param ex 异常对象
     * @return 是否为HTTP超时异常
     */
    private boolean isHttpTimeoutException(Exception ex) {
        if (ex instanceof ResourceAccessException) {
            // ResourceAccessException可能是由SocketTimeoutException引起的
            Throwable cause = ex.getCause();
            return cause instanceof SocketTimeoutException;
        }
        return false;
    }
}
