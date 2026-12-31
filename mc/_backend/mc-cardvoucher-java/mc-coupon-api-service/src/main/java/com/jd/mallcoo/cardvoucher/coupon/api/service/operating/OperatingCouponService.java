package com.jd.mallcoo.cardvoucher.coupon.api.service.operating;

import com.jd.mallcoo.cardvoucher.contract.APIResponse;
import com.jd.mallcoo.cardvoucher.coupon.api.repository.config.CouponConfigRepository;
import com.jd.mallcoo.cardvoucher.coupon.api.repository.putin.PutInCouponManageRepository;
import com.jd.mallcoo.cardvoucher.coupon.api.repository.record.CardVoucherInfoHistoryRepository;
import com.jd.mallcoo.cardvoucher.coupon.api.repository.record.CardVoucherInfoRepository;
import com.jd.mallcoo.cardvoucher.coupon.api.repository.record.CardVoucherInfoV2Repository;
import com.jd.mallcoo.cardvoucher.coupon.api.repository.record.CouponLifeCycleRepository;
import com.jd.mallcoo.cardvoucher.coupon.api.repository.rule.ThirdPartyVCodeRepository;
import com.jd.mallcoo.cardvoucher.coupon.api.service.objmapping.CardVoucherInfoMapping;
import com.jd.mallcoo.cardvoucher.coupon.api.service.statistics.StatisticsService;
import com.jd.mallcoo.cardvoucher.coupon.api.service.taskr.TaskService;
import com.jd.mallcoo.cardvoucher.coupon.clientcode.ApiClientCode;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.entity.CouponInfoCancelVerifi;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.entity.CouponInfoCancelVerifiCheck;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.model.CancelByBusinessIDModel;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.model.CancelVerifiCheckModel;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.model.CancelVerifiModel;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.model.MergeModel;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.param.*;
import com.jd.mallcoo.cardvoucher.entity.basic.CouponConfig;
import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfo;
import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfoV2;
import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfoHistory;
import com.jd.mallcoo.cardvoucher.entity.info.CouponLifeCycle;
import com.jd.mallcoo.cardvoucher.entity.info.ThirdPartyVCode;
import com.jd.mallcoo.cardvoucher.enums.Basic.CardVoucherType;
import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangeType;
import com.jd.mallcoo.cardvoucher.enums.Basic.UseCouponState;
import com.jd.mallcoo.cardvoucher.enums.CommonEnum;
import com.jd.mallcoo.cardvoucher.enums.State;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 操作券服务
 * 对应C#: OperatingCouponService (Mc.Coupon.API.Service.Operating)
 */
@Service
public class OperatingCouponService {

    // ==================== 仓储依赖 ====================

    /**
     * 券信息-仓储
     */
    @Autowired
    private CardVoucherInfoRepository cardVoucherInfoRepository;

    /**
     * 券信息V2-仓储
     */
    @Autowired
    private CardVoucherInfoV2Repository cardVoucherInfoV2Repository;

    /**
     * 券信息【冷表】-仓储
     */
    @Autowired
    private CardVoucherInfoHistoryRepository cardVoucherInfoHistoryRepository;

    /**
     * 券操作记录-仓储
     */
    @Autowired
    private CouponLifeCycleRepository couponLifeCycleRepository;

    /**
     * 券系统配置-仓储
     */
    @Autowired
    private CouponConfigRepository couponConfigRepository;

    /**
     * 第三方VCode-仓储
     */
    @Autowired
    private ThirdPartyVCodeRepository thirdPartyVCodeRepository;

    /**
     * 投放券管理-仓储
     */
    @Autowired
    private PutInCouponManageRepository putInCouponManageRepository;

//    /**
//     * 券明细结算信息补全任务表 - 仓储
//     */
//    @Autowired
//    private CouponInfoCompleteTaskRepository couponInfoCompleteTaskRepository;

    // ==================== 券合并 ====================

    @Autowired
    private StatisticsService statisticsService;

    @Autowired
    private TaskService taskService;

    // 废弃，不需要此功能。
    /**
     * 券合并
     *
     * @param param 合并参数
     * @return 合并结果
     */
    /*public APIResponse<MergeModel> merge(MergeParam param) {
        MergeModel resultData = new MergeModel();
        APIResponse<MergeModel> result = new APIResponse<>();
        result.setData(resultData);

        // 参数验证
        if (param.getChangeChannel() == null || param.getChangePlatform() == null
                || param.getMallID() == null || param.getMallID() < 1
                || param.getMobile() == null || param.getMobile().trim().isEmpty()
                || param.getNewUserID() == null || param.getNewUserID() < 1
                || param.getNickName() == null || param.getNickName().trim().isEmpty()
                || param.getOldUserID() == null || param.getOldUserID() < 1) {
            return APIResponse.error(ApiClientCode.ParamError.getDesc());
        }

        // 获取当前用户所有的券
        List<CardVoucherInfo> couponList = cardVoucherInfoRepository.getListByOldUserID(param);
        List<CardVoucherInfoHistory> couponHistoryList = cardVoucherInfoHistoryRepository.getListByOldUserID(param);

        if (couponList.isEmpty() && couponHistoryList.isEmpty()) {
            return APIResponse.success(resultData);
        }

        // 合并热表数据
        if (!couponList.isEmpty()) {
            List<Long> ids = couponList.stream().map(CardVoucherInfo::getId).collect(Collectors.toList());
            cardVoucherInfoRepository.merge(param, ids);
            // 创建券生命周期
            addMergeLifeCycle(param, couponList);
            resultData.setCount(resultData.getCount() + couponList.size());
        }

        // 合并冷表数据
        if (!couponHistoryList.isEmpty()) {
            List<Long> ids = couponHistoryList.stream().map(CardVoucherInfoHistory::getId).collect(Collectors.toList());
            cardVoucherInfoHistoryRepository.merge(param, ids);
            // 创建券生命周期
            List<CardVoucherInfo> convertedList = convertHistoryToInfo(couponHistoryList);
            addMergeLifeCycle(param, convertedList);
            resultData.setCount(resultData.getCount() + couponHistoryList.size());
        }

        return APIResponse.success(resultData);
    }

    // 添加券合并的生命周期
    private void addMergeLifeCycle(MergeParam param, List<CardVoucherInfo> cviList) {
        List<CouponLifeCycle> coList = new ArrayList<>();
        LocalDateTime changeTime = LocalDateTime.now();

        for (CardVoucherInfo item : cviList) {
            CouponLifeCycle co = new CouponLifeCycle();
            co.setCardVoucherInfoID(item.getId());
            co.setCardVoucherRuleID(item.getCardVoucherRuleID());
            co.setChangeChannel(param.getChangeChannel());
            co.setChangePeople(param.getChangePeople());
            co.setChangePeopleID(param.getChangePeopleID() != null ? param.getChangePeopleID() : 0);
            co.setChangePlatform(param.getChangePlatform());
            co.setChangeTime(changeTime);
            co.setChangeType(CouponChangeType.Merge.getCode());
            co.setMallID(param.getMallID());
            co.setOperatMallID(param.getMallID());
            co.setUserID(param.getNewUserID());
            co.setUserIDOld(param.getOldUserID());
            coList.add(co);
        }

        // 新增券合并生命周期
        couponLifeCycleRepository.insertBatch(coList);
    }

    // 将历史记录转换为券信息
    private List<CardVoucherInfo> convertHistoryToInfo(List<CardVoucherInfoHistory> historyList) {
        List<CardVoucherInfo> result = CardVoucherInfoMapping.INSTANCE.toInfoList(historyList);
        return result;
    }*/

    // ==================== 删除券【逻辑删除】 ====================

    // 废弃，不需要此功能。
    /**
     * 删除券【逻辑删除】(目前只能删除已过期或者已经使用的，且删除之后C端不会展示出来)
     *
     * @param param 删除参数
     * @return 删除结果
     */
    /*public APIResponse<Void> delete(DeleteParam param) {
        APIResponse<Void> result = new APIResponse<Void>();

        // 参数验证
        if (param.getChangeChannel() == null || param.getMallID() == null || param.getMallID() < 1
                || param.getChangePlatform() == null || param.getUserID() == null || param.getUserID() < 1
                || param.getCouponID() == null || param.getCouponID() < 1
                || param.getChangePeopleID() == null || param.getChangePeopleID() < 1
                || param.getChangePeople() == null || param.getChangePeople().trim().isEmpty()) {
            result.setCode(ApiClientCode.ParamError.getCode());
            result.setMessage(ApiClientCode.ParamError.getDesc());
            return result;
        }

        // 执行删除操作
        List<Integer> useStateList = new ArrayList<>();
        useStateList.add(UseCouponState.Expire.getCode());
        useStateList.add(UseCouponState.Used.getCode());

        // 调用Repository的删除方法
        CardVoucherInfo deleteResult = cardVoucherInfoRepository.findOneAndUpdateState(
                param.getCouponID(), param.getMallID(), param.getUserID(), useStateList, State.Deleted);

        // 判断是否删除成功
        if (deleteResult == null) {
            result.setCode(ApiClientCode.Failure.getCode());
            result.setMessage(ApiClientCode.Failure.getDesc());
            return result;
        }

        // 创建券生命周期
        CouponLifeCycle co = new CouponLifeCycle();
        co.setCardVoucherInfoID(deleteResult.getId());
        co.setCardVoucherRuleID(deleteResult.getCardVoucherRuleID());
        co.setChangeChannel(param.getChangeChannel());
        co.setChangePeople(param.getChangePeople());
        co.setChangePeopleID(param.getChangePeopleID());
        co.setChangePlatform(param.getChangePlatform());
        co.setChangeTime(LocalDateTime.now());
        co.setChangeType(CouponChangeType.Deleted.getCode());
        co.setMallID(param.getMallID());
        co.setUserID(param.getUserID());
        couponLifeCycleRepository.add(co);

        // 组装返回结果
        result.setCode(ApiClientCode.Success.getCode());
        result.setMessage(ApiClientCode.Success.getDesc());
        return result;
    }*/

    // ==================== 券撤销核销相关接口 ====================

    /**
     * 券撤销核销
     *
     * @param request           撤销核销参数
     * @param batchAPIMaxCount  批量API最大数量
     * @return 撤销核销结果
     */
    public APIResponse<CancelVerifiModel> cancelVerifi(CancelVerifiParam request, int batchAPIMaxCount) {
        APIResponse<CancelVerifiModel> response = new APIResponse<>();
        CancelVerifiModel resultData = new CancelVerifiModel();
        response.setData(resultData);

        // 参数校验
        if (request.getCouponInfoList() == null || request.getCouponInfoList().isEmpty()
                || request.getChangeChannel() == null || request.getChangePeopleID() == null || request.getChangePeopleID() < 1
                || request.getChangePeople() == null || request.getChangePeople().trim().isEmpty()
                || request.getChangePlatform() == null) {
            response.setCode(ApiClientCode.ParamError.getCode());
            response.setMessage(ApiClientCode.ParamError.getDesc());
            return response;
        }

        if (request.getCouponInfoList().size() > batchAPIMaxCount) {
            response.setCode(ApiClientCode.DataOverflow.getCode());
            response.setMessage(String.format("%s[限制：%d]", ApiClientCode.DataOverflow.getDesc(), batchAPIMaxCount));
            return response;
        }

        LocalDateTime nowTime = LocalDateTime.now();
        resultData.setCouponInfoList(new ArrayList<>());

        // 获取商场配置信息并做基础校验（V2 已去除商场配置能力，整体注释）
        // List<Long> mallIDList = request.getCouponInfoList().stream()
        //         .map(CouponInfo_CancelVerifiParam::getMallID)
        //         .collect(Collectors.toList());
        // APIResponse<List<CouponConfig>> configResponse = getCouponConfig(mallIDList, request.getIsAllowCouponConfig());
        // if (configResponse.getCode() != ApiClientCode.Success.getCode()) {
        //     response.setCode(configResponse.getCode());
        //     response.setMessage(configResponse.getMessage());
        //     return response;
        // }
        // List<CouponConfig> couponConfigList = configResponse.getData();

        // 查询对应券集合（V2 无 MallID，仅按 VCode 查）
        List<String> vCodes = request.getCouponInfoList().stream()
                .map(CouponInfo_CancelVerifiParam::getVCode)
                .collect(Collectors.toList());
        List<CardVoucherInfoV2> couponList = cardVoucherInfoV2Repository.getListForCancelVerifi(vCodes);
        if (couponList == null || couponList.isEmpty()) {
            response.setCode(ApiClientCode.ParamError.getCode());
            response.setMessage(ApiClientCode.ParamError.getDesc());
            return response;
        }

        // 第三方VCode处理
        thirdCodeConduct(couponList, request);

        // 核销成功的券记录
        List<CardVoucherInfoV2> cviListSuccess = new ArrayList<>();
        List<CardVoucherInfoV2> cviOKExpireList = new ArrayList<>();

        // 循环撤销核销
        for (CouponInfo_CancelVerifiParam item : request.getCouponInfoList()) {
            // 撤销方 NodeID（必传，不再回退 ShopID/MallID）
            long nodeID = item.getNodeID() == null ? 0 : item.getNodeID();

            CouponInfoCancelVerifi model = new CouponInfoCancelVerifi();
            resultData.getCouponInfoList().add(model);
            model.setNodeID(nodeID);
            model.setMallID(item.getMallID());
            model.setVCode(item.getVCode());

            // 基础的券状态验证（含撤销方印证：入参 NodeID 必须等于券上 UseNodeID）
            useStateCheck(item.getVCode(), couponList, model, nodeID);
            if (model.getCode() != null && model.getCode() != ApiClientCode.Success.getCode()) {
                continue;
            }

            CardVoucherInfoV2 entity = couponList.stream()
                    .filter(x -> x.getVCode().equals(item.getVCode()))
                    .findFirst()
                    .orElse(null);

            if (entity == null) {
                model.setCode(ApiClientCode.DataIsNull.getCode());
                model.setIsSuccess(false);
                model.setMsg("数据不存在");
                continue;
            }

            // 撤销核销配置验证（V2 已去除商场配置能力，整体注释）
            // couponConfigCheck(request.getIsAllowCouponConfig(), couponConfigList, model, item.getMallID(), entity);
            // if (model.getCode() != null && model.getCode() != ApiClientCode.Success.getCode()) {
            //     continue;
            // }

            model.setCviiD(entity.getId());
            model.setCvrid(entity.getCardVoucherRuleID());
            model.setUserID(entity.getUserID());

            UseCouponState useState;
            if (entity.getOverdueTime() != null && entity.getOverdueTime().isAfter(nowTime)) {
                useState = UseCouponState.Normal;
            } else {
                useState = UseCouponState.Expire;
            }

            // 开始撤销核销券
            CardVoucherInfoV2 updateResult = cardVoucherInfoV2Repository.updateUseStateAPI(entity.getId(), useState);
            if (updateResult != null) {
                model.setCancelCount(updateResult.getCancelCount());
                model.setUseState(updateResult.getUseState());
                cviListSuccess.add(entity);

                if (useState == UseCouponState.Expire) {
                    cviOKExpireList.add(entity);
                }

                model.setCode(ApiClientCode.Success.getCode());
                model.setIsSuccess(true);
                model.setMsg("撤销核销成功");

                // if (Boolean.TRUE.equals(request.getIsAllowCouponConfig())) {
                //     // 如果使用商场配置则记录撤销次数（V2 已去除商场配置能力，整体注释）
                //     cardVoucherInfoV2Repository.updateCancelCount(entity.getId());
                // }

                // 保存券结算明细信息补全任务
                saveCouponInfoCompleteTask(request, entity);
            } else {
                model.setCode(ApiClientCode.DataIsNull.getCode());
                model.setIsSuccess(false);
                model.setMsg("撤销核销失败");
            }
        }

        // 创建券的生命周期（V2：撤销核销统计逻辑已去除）
        if (!cviListSuccess.isEmpty()) {
            List<CouponLifeCycle> coList = new ArrayList<>();

            for (CardVoucherInfoV2 item : cviListSuccess) {
                CouponInfo_CancelVerifiParam rCouponInfo = request.getCouponInfoList().stream()
                        .filter(x -> x.getVCode().equals(item.getVCode()))
                        .findFirst()
                        .orElse(null);

                // 券生命周期
                CouponLifeCycle co = new CouponLifeCycle();
                co.setCardVoucherInfoID(item.getId());
                co.setCardVoucherRuleID(item.getCardVoucherRuleID());
                co.setChangeChannel(request.getChangeChannel());
                co.setChangePlatform(request.getChangePlatform());
                co.setChangePeopleID(request.getChangePeopleID());
                co.setChangePeople(request.getChangePeople());
                co.setUserID(item.getUserID());
                co.setChangeTime(nowTime);
                co.setChangeType(CouponChangeType.CancelVerification.getCode());

                // 撤销核销方记录（取自券上核销方节点，即当初的核销方 NodeID）
                co.setOperateNodeType(item.getUseNodeType());
                co.setOperateNodeId(item.getUseNodeId());
                co.setOperateNodeName(item.getUseNodeName());

                if (rCouponInfo != null) {
                    co.setCancelDesc(rCouponInfo.getCancelDesc());
                    co.setCancelTypeList(rCouponInfo.getCancelTypeList());
                }

                coList.add(co);
            }

            // 新增券操作记录
            for (CouponLifeCycle co : coList) {
                couponLifeCycleRepository.add(co);
            }
        }

        // 将撤销核销成功且是已过期的券存入券过期推送任务表中
        taskService.saveExpiredCouponTask(cviOKExpireList);

        //将状态变更需要通知的券保存到 券状态变更通知任务 中（已过期）
        taskService.saveCouponUseStateNotifyTask(cviOKExpireList, CouponChangeType.Expire);

        //将状态变更需要通知的券保存到 券状态变更通知任务 中（撤销核销）
        taskService.saveCouponUseStateNotifyTask(cviListSuccess, CouponChangeType.CancelVerification);

        return response;
    }

    /**
     * 保存券结算明细信息补全任务
     *
     * @param request      撤销核销参数
     * @param updateResult 券信息
     */
    private void saveCouponInfoCompleteTask(CancelVerifiParam request, CardVoucherInfoV2 updateResult) {
//        CouponInfoCompleteTask task = new CouponInfoCompleteTask();
//        // 撤销核销
//        task.setSettlementStatus(2);
//        task.setTaskStatus(1);
//        task.setCount(0);
//        task.setNextExecTime(LocalDateTime.now());
//        task.setNodeID(updateResult.getUseNodeId());
//        task.setCouponID(updateResult.getId());
//        task.setOperatorTime(LocalDateTime.now());
//        task.setOperatorName(request.getChangePeople());
//        task.setDesc("撤销核销创建任务");
//        task.setCreateTime(LocalDateTime.now());
//        task.setUpdateTime(LocalDateTime.now());
//
//        couponInfoCompleteTaskRepository.add(task);
    }

    /**
     * 券撤销核销Check【撤销核销专用】
     *
     * @param request           撤销核销参数
     * @param batchAPIMaxCount  批量API最大数量
     * @return 检查结果
     */
    public APIResponse<CancelVerifiCheckModel> cancelVerifiCheck(CancelVerifiParam request, int batchAPIMaxCount) {
        APIResponse<CancelVerifiCheckModel> response = new APIResponse<>();

        // 参数校验
        if (request.getCouponInfoList() == null || request.getCouponInfoList().isEmpty()
                || request.getChangeChannel() == null
                || request.getChangePeopleID() == null || request.getChangePeopleID() < 1
                || request.getChangePeople() == null || request.getChangePeople().trim().isEmpty()
                || request.getChangePlatform() == null) {
            response.setCode(ApiClientCode.ParamError.getCode());
            response.setMessage(ApiClientCode.ParamError.getDesc());
            return response;
        }

        if (request.getCouponInfoList().size() > batchAPIMaxCount) {
            response.setCode(ApiClientCode.DataOverflow.getCode());
            response.setMessage(String.format("%s[限制：%d]", ApiClientCode.DataOverflow.getDesc(), batchAPIMaxCount));
            return response;
        }

        // 获取商场配置信息并做基础校验（V2 已去除商场配置能力，整体注释）
        // List<Long> mallIDList = request.getCouponInfoList().stream()
        //         .map(CouponInfo_CancelVerifiParam::getMallID)
        //         .collect(Collectors.toList());
        // APIResponse<List<CouponConfig>> configResponse = getCouponConfig(mallIDList, request.getIsAllowCouponConfig());
        // if (configResponse.getCode() != ApiClientCode.Success.getCode()) {
        //     response.setCode(configResponse.getCode());
        //     response.setMessage(configResponse.getMessage());
        //     return response;
        // }
        // List<CouponConfig> couponConfigList = configResponse.getData();

        // 查询对应券集合（V2 无 MallID，仅按 VCode 查，无UserID）
        List<String> vCodes = request.getCouponInfoList().stream()
                .map(CouponInfo_CancelVerifiParam::getVCode)
                .collect(Collectors.toList());
        List<CardVoucherInfoV2> couponList = cardVoucherInfoV2Repository.getListForCancelVerifi(vCodes);
        if (couponList == null || couponList.isEmpty()) {
            response.setCode(ApiClientCode.DataIsNull.getCode());
            response.setMessage(ApiClientCode.DataIsNull.getDesc());
            return response;
        }

        // 第三方VCode处理
        thirdCodeConduct(couponList, request);

        // 检查结果集
        CancelVerifiCheckModel checkModel = new CancelVerifiCheckModel();
        checkModel.setCouponInfoList(new ArrayList<>());
        response.setData(checkModel);

        // 循环判断是否能撤销核销
        for (CouponInfo_CancelVerifiParam item : request.getCouponInfoList()) {
            // 撤销方 NodeID（必传，不再回退 ShopID/MallID）
            long nodeID = item.getNodeID() == null ? 0 : item.getNodeID();

            CouponInfoCancelVerifiCheck checkItem = new CouponInfoCancelVerifiCheck();
            checkItem.setNodeID(nodeID);
            checkItem.setMallID(item.getMallID());
            checkItem.setVCode(item.getVCode());
            checkModel.getCouponInfoList().add(checkItem);

            // 基础的券状态验证（含撤销方印证：入参 NodeID 必须等于券上 UseNodeID）
            useStateCheck(item.getVCode(), couponList, checkItem, nodeID);
            if (checkItem.getCode() != null && checkItem.getCode() != ApiClientCode.Success.getCode()) {
                continue;
            }

            CardVoucherInfoV2 entity = couponList.stream()
                    .filter(x -> x.getVCode().equals(item.getVCode()))
                    .findFirst()
                    .orElse(null);

            if (entity == null) {
                checkItem.setCode(ApiClientCode.DataIsNull.getCode());
                checkItem.setIsSuccess(false);
                checkItem.setMsg("数据不存在");
                continue;
            }

            // 撤销核销配置（V2 已去除商场配置能力，整体注释）
            // couponConfigCheck(request.getIsAllowCouponConfig(), couponConfigList, checkItem, item.getMallID(), entity);
            // if (checkItem.getCode() != null && checkItem.getCode() != ApiClientCode.Success.getCode()) {
            //     continue;
            // }

            // 结果集拼接
            checkItem.setType(entity.getType());
            checkItem.setName(entity.getName());
            checkItem.setUserID(entity.getUserID());
            checkItem.setMobile(entity.getMobile());
            checkItem.setCviiD(entity.getId());
            checkItem.setCvrid(entity.getCardVoucherRuleID());
            checkItem.setOperatorTime(entity.getOperatorTime());
            checkItem.setCancelCount(entity.getCancelCount());
            checkItem.setUseState(entity.getUseState());
            // 券核销节点（取自券上核销方节点）
            checkItem.setUseNodeType(entity.getUseNodeType());
            checkItem.setUseNodeID(entity.getUseNodeId());
            checkItem.setUseNodeName(entity.getUseNodeName());
            // 核销业务（核销来源）
            checkItem.setVerificationSource(entity.getVerificationSource());
            // 用户昵称
            checkItem.setNickName(entity.getNickName());
            checkItem.setIsSuccess(true);
        }

        return response;
    }

    /**
     * 券状态检查【撤销核销专用，V2】
     * <p>
     * V2 无 OperatorMallID/OperatorShopID，撤销方印证改为：入参 NodeID 必须等于券上 UseNodeID
     * （券已核销才能撤销，UseNodeID 一定有值）。
     *
     * @param vCode      券码
     * @param couponList 券信息列表
     * @param model      撤销核销返回Model
     * @param nodeID     核销方节点ID（回退后）
     */
    private void useStateCheck(String vCode, List<CardVoucherInfoV2> couponList,
                               CouponInfoCancelVerifi model, long nodeID) {
        CardVoucherInfoV2 coupon = couponList.stream()
                .filter(x -> x.getVCode().equals(vCode))
                .findFirst()
                .orElse(null);

        if (coupon == null) {
            model.setCode(ApiClientCode.DataIsNull.getCode());
            model.setIsSuccess(false);
            model.setMsg("数据不存在");
            return;
        }

        if (coupon.getState() != State.Normal.getCode()) {
            model.setCode(ApiClientCode.StateException.getCode());
            model.setIsSuccess(false);
            model.setMsg("券状态异常，无法撤销核销");
            return;
        }

        if (coupon.getUseState() == UseCouponState.Normal.getCode()) {
            model.setCode(ApiClientCode.StateNotUseException.getCode());
            model.setIsSuccess(false);
            model.setMsg("券尚未使用，无法进行撤销核销操作");
            return;
        }

        if (coupon.getUseState() != UseCouponState.Used.getCode()) {
            model.setCode(ApiClientCode.StateException.getCode());
            model.setIsSuccess(false);
            model.setMsg("券使用状态不是已使用状态，无法撤销核销");
            return;
        }

        // 撤销核销方与核销时的标识印证：入参 NodeID 必须等于券上 UseNodeID
        if (nodeID != coupon.getUseNodeId()) {
            model.setCode(ApiClientCode.UseShopError.getCode());
            model.setIsSuccess(false);
            model.setMsg("券不是该核销方核销，不能撤销核销");
            return;
        }
    }

    /**
     * 券撤销核销配置的强验证【撤销核销专用】
     * <p>
     * V2 已去除商场配置能力，整体注释。
     */
    /*private void couponConfigCheck(Boolean isAllowCouponConfig, List<CouponConfig> couponConfigList,
                                   CouponInfoCancelVerifi model, Long mid, CardVoucherInfoV2 cviEntity) {
        if (!Boolean.TRUE.equals(isAllowCouponConfig)) {
            return;
        }

        CouponConfig couponConfigEntity = couponConfigList.stream()
                .filter(x -> x.getMallID() == mid)
                .findFirst()
                .orElse(null);

        if (couponConfigEntity == null) {
            return;
        }

        if (!couponConfigEntity.getIsAllowCancelRecord()) {
            model.setIsSuccess(false);
            model.setCode(ApiClientCode.NotAllowCancelRecord.getCode());
            model.setMsg(ApiClientCode.NotAllowCancelRecord.getDesc());
            return;
        }

        LocalDateTime now = LocalDateTime.now();
        if (cviEntity.getOperatorTime() != null) {
            java.time.Duration duration = java.time.Duration.between(cviEntity.getOperatorTime(), now);
            long intervalHours = duration.toHours();

            Integer allowRevokeHours = couponConfigEntity.getAllowRevokeHours();
            if (allowRevokeHours != null && intervalHours > allowRevokeHours) {
                model.setIsSuccess(false);
                model.setCode(ApiClientCode.GtAllowRevokeHours.getCode());
                model.setMsg(ApiClientCode.GtAllowRevokeHours.getDesc());
                return;
            }
        }

        Integer allowRevokeCount = couponConfigEntity.getAllowRevokeCount();
        if (allowRevokeCount != null && allowRevokeCount > 0) {
            if (cviEntity.getCancelCount() >= allowRevokeCount) {
                model.setIsSuccess(false);
                model.setCode(ApiClientCode.GtAllowRevokeCount.getCode());
                model.setMsg(ApiClientCode.GtAllowRevokeCount.getDesc());
                return;
            }
        }
    }*/

    /**
     * 第三方VCode处理【撤销核销专用，V2】
     * <p>
     * 把本平台查不到的第三方码 VCode 去 ThirdPartyVCode 表反查真实券ID，再补进 couponList。
     *
     * @param couponList 券列表
     * @param request    请求参数
     */
    private void thirdCodeConduct(List<CardVoucherInfoV2> couponList, CancelVerifiParam request) {
        List<CouponInfo_CancelVerifiParam> paramList = new ArrayList<>();
        for (CouponInfo_CancelVerifiParam item : request.getCouponInfoList()) {
            String vCode = item.getVCode();
            boolean exists = couponList.stream()
                    .anyMatch(x -> x.getVCode().equals(vCode));
            if (!exists) {
                paramList.add(item);
            }
        }

        if (paramList.isEmpty()) {
            return;
        }

        List<ThirdPartyVCode> thirdPartyVCodeList = thirdPartyVCodeRepository.getVCodeList(paramList);
        if (thirdPartyVCodeList == null || thirdPartyVCodeList.isEmpty()) {
            return;
        }

        List<Long> idList = thirdPartyVCodeList.stream()
                .map(ThirdPartyVCode::getCardVoucherInfoID)
                .collect(Collectors.toList());
        List<CardVoucherInfoV2> thirdCouponList = cardVoucherInfoV2Repository.getByIDList(idList);

        couponList.addAll(thirdCouponList);
    }

    /**
     * 获取商场卡券配置【撤销核销专用】
     * <p>
     * V2 已去除商场配置能力，整体注释。
     */
    /*private APIResponse<List<CouponConfig>> getCouponConfig(List<Long> mallIDList, Boolean isAllowCouponConfig) {
        APIResponse<List<CouponConfig>> response = new APIResponse<>();

        if (Boolean.TRUE.equals(isAllowCouponConfig) && !mallIDList.isEmpty()) {
            List<CouponConfig> configList = couponConfigRepository.getByMallIDs(mallIDList);
            if (configList == null || configList.isEmpty()) {
                response.setCode(ApiClientCode.CouponConfigIsNull.getCode());
                response.setMessage(ApiClientCode.CouponConfigIsNull.getDesc());
                return response;
            }

            boolean hasAllowCancel = configList.stream()
                    .anyMatch(CouponConfig::getIsAllowCancelRecord);
            if (!hasAllowCancel) {
                response.setCode(ApiClientCode.NotAllowCancelRecord.getCode());
                response.setMessage(ApiClientCode.NotAllowCancelRecord.getDesc());
                return response;
            }

            response.setData(configList);
        }

        response.setCode(ApiClientCode.Success.getCode());
        return response;
    }*/

    // ==================== 券领取撤销接口（券作废）【根据BusinessID（三级渠道ID）作废】 ====================

    /**
     * 券领取撤销（券作废）【根据BusinessID（三级渠道ID）作废】
     * 注：有主操作结果（本次的整体流程结果），每张券也有自己的操作结果（每张券实际的操作结果）
     *
     * @param request 请求参数
     * @return 撤销结果
     */
    public APIResponse<List<CancelByBusinessIDModel>> cancelByBusinessID(CancelByBusinessIDParam request) {
        APIResponse<List<CancelByBusinessIDModel>> response = new APIResponse<>();

        // 参数及基本数据校验（操作方由 MallID 改为 NodeID，按券上 SendNodeID 匹配）
        if (request.getNodeID() == null || request.getNodeID() < 1
                || request.getBussinessID() == null || request.getBussinessID().isEmpty()) {
            response.setCode(ApiClientCode.ParamError.getCode());
            response.setMessage(ApiClientCode.ParamError.getDesc());
            return response;
        }

        long nodeID = request.getNodeID();

        // 获取对应的券集合
        List<String> businessIDs = new ArrayList<>();
        businessIDs.add(request.getBussinessID());
        List<CardVoucherInfoV2> cviList = cardVoucherInfoV2Repository.getListForCancel(
                nodeID, request.getUid() != null ? request.getUid() : 0, businessIDs, null);
        if (cviList == null || cviList.isEmpty()) {
            response.setCode(ApiClientCode.DataIsNull.getCode());
            response.setMessage(ApiClientCode.DataIsNull.getDesc());
            return response;
        }

        // 更新状态为领取撤销
        List<CancelByBusinessIDModel> successList = new ArrayList<>();
        List<CancelByBusinessIDModel> failList = new ArrayList<>();
        List<CardVoucherInfoV2> cviSuccessList = new ArrayList<>();
        cancelForeach(nodeID, request.getIsAllSuccess(), cviList, successList, failList, cviSuccessList);

        // 卡券领取撤销状态回滚
        if (Boolean.TRUE.equals(request.getIsAllSuccess()) && !failList.isEmpty()) {
            // 需要全部成功但至少有一条失败了，则回滚所有撤销成功的券
            for (CardVoucherInfoV2 item : cviSuccessList) {
                cardVoucherInfoV2Repository.couponGetCancelRoolBack(item.getId(), item.getUseState());
            }
            response.setCode(ApiClientCode.Failure.getCode());
            response.setMessage(ApiClientCode.Failure.getDesc());
            return response;
        }

        // 作废成功的后续数据处理
        cancelSuccess(cviSuccessList,
                request.getChangeChannel(), request.getChangePlatform(),
                request.getChangePeopleID(), request.getChangePeople());

        // 组装领券撤销结果
        List<CancelByBusinessIDModel> resultList = new ArrayList<>();
        resultList.addAll(successList);
        resultList.addAll(failList);
        response.setData(resultList);

        return response;
    }

    /**
     * 循环更新券为已作废状态
     *
     * @param nodeID          操作方节点ID（= 券上 SendNodeID）
     * @param isAllSuccess    是否需要全部成功
     * @param cviList         需要作废的券信息集合
     * @param successList     撤销领取成功的结果集合
     * @param failList        撤销领取失败的结果集合
     * @param cviSuccessList  操作成功的券集合
     */
    private void cancelForeach(long nodeID, Boolean isAllSuccess, List<CardVoucherInfoV2> cviList,
                               List<CancelByBusinessIDModel> successList, List<CancelByBusinessIDModel> failList,
                               List<CardVoucherInfoV2> cviSuccessList) {
        for (CardVoucherInfoV2 item : cviList) {
            // 判断是否还要继续执行
            if (Boolean.TRUE.equals(isAllSuccess) && !failList.isEmpty()) {
                break;
            }

            UseCouponState useCouponState = CommonEnum.getEnum(item.getUseState(), UseCouponState.class);
            // 只能是非删除状态的券
            if (item.getState() == State.Deleted.getCode()) {
                CancelByBusinessIDModel cancelModel = cancelByBusinessIDModelPackage(
                        nodeID, item.getBussinessID(), item.getId(), item.getVCode(),
                        item.getCardVoucherRuleID(), useCouponState,
                        ApiClientCode.HasExecpCoupon, "券已被删除，无法撤销");
                failList.add(cancelModel);
                continue;
            }

            // 只能是使用状态为不可撤销的券
            if (item.getUseState() == UseCouponState.Used.getCode() || item.getUseState() == UseCouponState.Donation.getCode()) {
                String codeMsg = String.format("券处于\"%s\"状态，不可撤销",
                        useCouponState.getDesc());
                CancelByBusinessIDModel cancelModel = cancelByBusinessIDModelPackage(
                        nodeID, item.getBussinessID(), item.getId(), item.getVCode(),
                        item.getCardVoucherRuleID(), useCouponState,
                        ApiClientCode.NotCancelCoupon, codeMsg);
                failList.add(cancelModel);
                continue;
            }

            // 重复撤销判断
            if (item.getUseState() == UseCouponState.GroupbuyCancel.getCode()) {
                CancelByBusinessIDModel cancelModel = cancelByBusinessIDModelPackage(
                        nodeID, item.getBussinessID(), item.getId(), item.getVCode(),
                        item.getCardVoucherRuleID(), useCouponState, ApiClientCode.CancelCouponAgain);
                successList.add(cancelModel);
                continue;
            }

            // 更改券为领取撤销
            State state = CommonEnum.getEnum(item.getState(), State.class);
            CardVoucherInfoV2 cvi = cardVoucherInfoV2Repository.couponGetCancelUpdateState(item.getId(), state);
            if (cvi == null) {
                CancelByBusinessIDModel cancelModel = cancelByBusinessIDModelPackage(
                        nodeID, item.getBussinessID(), item.getId(), item.getVCode(),
                        item.getCardVoucherRuleID(), useCouponState, ApiClientCode.CouponCancelError);
                failList.add(cancelModel);
            } else {
                cviSuccessList.add(item);
                CancelByBusinessIDModel cancelModel = cancelByBusinessIDModelPackage(
                        nodeID, item.getBussinessID(), item.getId(), item.getVCode(),
                        cvi.getCardVoucherRuleID(), useCouponState, ApiClientCode.Success);
                successList.add(cancelModel);
            }
        }
    }

    /**
     * 券领取撤销接口返回结果拼接【专用】
     *
     * @param nodeID     操作方节点ID（= 券上 SendNodeID）
     * @param bussinessID 三级渠道ID
     * @param cviID      券ID
     * @param vcode      券码
     * @param cvrID      券模板ID
     * @param useState   券使用状态
     * @param code       作废结果
     * @param codeMsg    作废结果描述
     * @return 撤销结果模型
     */
    private CancelByBusinessIDModel cancelByBusinessIDModelPackage(
            long nodeID, String bussinessID, Long cviID, String vcode,
            Long cvrID, UseCouponState useState, ApiClientCode code, String codeMsg) {
        if (codeMsg == null || codeMsg.isEmpty()) {
            codeMsg = code.getDesc();
        }

        CancelByBusinessIDModel cancelModel = new CancelByBusinessIDModel();
        cancelModel.setNodeID(nodeID);
        cancelModel.setBussinessID(bussinessID);
        cancelModel.setCviid(cviID);
        cancelModel.setCvrid(cvrID);
        cancelModel.setVCode(vcode);
        // picmid 改填 cardVoucherRuleID（V2 无 PutInCouponManageID）
        cancelModel.setPicmid(cvrID != null ? String.valueOf(cvrID) : null);
        cancelModel.setUseState(useState != null ? useState.getCode() : null);
        cancelModel.setCode(code.getCode());
        cancelModel.setCodeMsg(codeMsg);

        return cancelModel;
    }

    /**
     * 券领取撤销接口返回结果拼接【专用】(重载)
     *
     * @param nodeID      操作方节点ID（= 券上 SendNodeID）
     * @param bussinessID 三级渠道ID
     * @param cviID       券ID
     * @param vcode       券码
     * @param cvrID       券模板ID
     * @param useState    券使用状态
     * @param code        作废结果
     * @return 撤销结果模型
     */
    private CancelByBusinessIDModel cancelByBusinessIDModelPackage(
            long nodeID, String bussinessID, Long cviID, String vcode,
            Long cvrID, UseCouponState useState, ApiClientCode code) {
        return cancelByBusinessIDModelPackage(nodeID, bussinessID, cviID, vcode, cvrID, useState, code, null);
    }

    /**
     * 券作废成功之后的后续流程处理
     *
     * @param cviSuccessList  作废成功的券信息集合
     * @param changeChannel   券变更渠道
     * @param changePlatform  券变更平台
     * @param changePeopleID  变更人ID
     * @param changePeople    变更人名称
     */
    private void cancelSuccess(List<CardVoucherInfoV2> cviSuccessList,
                               Integer changeChannel, Integer changePlatform,
                               Long changePeopleID, String changePeople) {
        // V2 已移除 PutInCouponManage，作废领取数量统计能力去除（原 operatingCancelCount 不再调用）

        // 创建券的生命周期
        if (cviSuccessList != null && !cviSuccessList.isEmpty()) {
            List<CouponLifeCycle> coList = new ArrayList<>();

            for (CardVoucherInfoV2 item : cviSuccessList) {
                CouponLifeCycle co = new CouponLifeCycle();
                co.setCardVoucherInfoID(item.getId());
                co.setCardVoucherRuleID(item.getCardVoucherRuleID());
                co.setChangeChannel(changeChannel != null ? changeChannel : 0);
                co.setChangePeople(changePeople);
                co.setUserID(item.getUserID());
                co.setChangePeopleID(changePeopleID != null ? changePeopleID : 0);
                co.setChangePlatform(changePlatform != null ? changePlatform : 0);
                co.setChangeTime(LocalDateTime.now());
                co.setChangeType(CouponChangeType.ReturnCoupon.getCode());

                // 操作方节点（取自券自身发放方节点 SendNode*）
                co.setOperateNodeType(item.getSendNodeType());
                co.setOperateNodeId(item.getSendNodeId());
                co.setOperateNodeName(item.getSendNodeName());

                coList.add(co);
            }

            // 新增券操作记录
            for (CouponLifeCycle co : coList) {
                couponLifeCycleRepository.add(co);
            }
        }

        // 将状态变更需要通知的券保存到券状态变更通知任务中（NodeID 由 changeType 决定：作废取券 SendNodeID）
        taskService.saveCouponUseStateNotifyTask(cviSuccessList, CouponChangeType.ReturnCoupon);
    }

    // ==================== 券领取撤销接口（券作废）【根据券码集合批量作废】 ====================

    /**
     * 券领取撤销（券作废）【根据券码集合批量作废】
     *
     * @param request 请求参数
     * @return 撤销结果
     */
    public APIResponse<List<CancelByBusinessIDModel>> cancelByVCodes(CancelByVCodesParam request) {
        APIResponse<List<CancelByBusinessIDModel>> response = new APIResponse<>();

        // 参数及基本数据校验（操作方由 MallID 改为 NodeID，按券上 SendNodeID 匹配）
        if (request.getNodeID() == null || request.getNodeID() < 1
                || request.getVCodes() == null || request.getVCodes().isEmpty()
                || request.getVCodes().stream().anyMatch(x -> x == null || x.trim().isEmpty())) {
            response.setCode(ApiClientCode.ParamError.getCode());
            response.setMessage(ApiClientCode.ParamError.getDesc());
            return response;
        }

        long nodeID = request.getNodeID();

        // 获取对应的券集合
        List<CardVoucherInfoV2> cviList = getListForCancel(request);
        if (cviList == null || cviList.isEmpty()) {
            response.setCode(ApiClientCode.DataIsNull.getCode());
            response.setMessage(ApiClientCode.DataIsNull.getDesc());
            return response;
        }

        // 更新状态为领取撤销
        List<CancelByBusinessIDModel> successList = new ArrayList<>();
        List<CancelByBusinessIDModel> failList = new ArrayList<>();
        List<CardVoucherInfoV2> cviSuccessList = new ArrayList<>();
        cancelForeach(nodeID, false, cviList, successList, failList, cviSuccessList);

        // 作废成功的后续数据处理
        cancelSuccess(cviSuccessList,
                request.getChangeChannel(), request.getChangePlatform(),
                request.getChangePeopleID(), request.getChangePeople());

        // 组装领券撤销结果
        List<CancelByBusinessIDModel> resultList = new ArrayList<>();
        resultList.addAll(successList);
        resultList.addAll(failList);
        response.setData(resultList);

        return response;
    }

    /**
     * 获取作废需要的券明细集合
     *
     * @param request 请求参数
     * @return 券明细集合
     */
    private List<CardVoucherInfoV2> getListForCancel(CancelByVCodesParam request) {
        List<String> distinctVCodes = request.getVCodes().stream().distinct().collect(Collectors.toList());
        request.setVCodes(distinctVCodes);

        long nodeID = request.getNodeID();
        List<CardVoucherInfoV2> cviList = cardVoucherInfoV2Repository.getListForCancel(
                nodeID, request.getUid() != null ? request.getUid() : 0, null, request.getVCodes());

        // 如果数量相等，则表示无需做其它处理（没有第三方券码）
        if (cviList.size() == request.getVCodes().size()) {
            return cviList;
        }

        // 聚合所有没查到的券码（剩下的券码要在第三方券码表中再找一次）
        List<String> tpVCodeList = new ArrayList<>();
        for (String vCode : request.getVCodes()) {
            boolean exists = cviList.stream().anyMatch(x -> x.getVCode().equals(vCode));
            if (!exists) {
                tpVCodeList.add(vCode);
            }
        }

        // 从第三方券码表中找到对应的券明细数据，并与前面的数据聚合到一起
        if (!tpVCodeList.isEmpty()) {
            List<ThirdPartyVCode> tpvcList = thirdPartyVCodeRepository.getListVCodesAndUse(tpVCodeList);
            if (!tpvcList.isEmpty()) {
                List<Long> tpCviIDs = tpvcList.stream()
                        .map(ThirdPartyVCode::getCardVoucherInfoID)
                        .collect(Collectors.toList());
                List<CardVoucherInfoV2> tpCviList = cardVoucherInfoV2Repository.getByIDList(tpCviIDs);
                if (!tpCviList.isEmpty()) {
                    cviList.addAll(tpCviList);
                }

                // 将券码转换为跟第三方券码一致，否则返回的结果集中的券码有9570X的前缀，可能导致业务无法正常识别
                for (ThirdPartyVCode tpvc : tpvcList) {
                    CardVoucherInfoV2 tpCvi = tpCviList.stream()
                            .filter(x -> x.getId() == tpvc.getCardVoucherInfoID())
                            .findFirst()
                            .orElse(null);
                    if (tpCvi != null) {
                        tpCvi.setVCode(tpvc.getVCode());
                    }
                }
            }
        }

        return cviList;
    }

    // ==================== 检查是否可以做领取撤销（券作废）操作 ====================

    /**
     * 检查是否可以做领取撤销（券作废）操作【单BusinessID】
     *
     * @param request 请求参数
     * @return 检查结果
     */
    public APIResponse<List<CancelByBusinessIDModel>> checkCancelByBusinessID(CheckCancelByBusinessIDParam request) {
        APIResponse<List<CancelByBusinessIDModel>> response = new APIResponse<>();

        // 参数及基本数据校验（操作方由 MallID 改为 NodeID，按券上 SendNodeID 匹配）
        if (request == null || request.getNodeID() == null || request.getNodeID() < 1
                || request.getBussinessID() == null || request.getBussinessID().isEmpty()) {
            response.setCode(ApiClientCode.ParamError.getCode());
            response.setMessage(ApiClientCode.ParamError.getDesc());
            return response;
        }

        List<String> businessIDs = new ArrayList<>();
        businessIDs.add(request.getBussinessID());
        response = checkCB(request.getNodeID(), request.getUid() != null ? request.getUid() : 0, businessIDs);
        return response;
    }

    /**
     * 检查是否可以做领取撤销（券作废）操作【多BusinessID】
     *
     * @param request 请求参数
     * @return 检查结果
     */
    public APIResponse<List<CancelByBusinessIDModel>> checkCancelByBusinessIDs(CheckCancelByBusinessIDsParam request) {
        APIResponse<List<CancelByBusinessIDModel>> response = new APIResponse<>();

        // 参数及基本数据校验（操作方由 MallID 改为 NodeID，按券上 SendNodeID 匹配）
        if (request == null || request.getNodeID() == null || request.getNodeID() < 1
                || request.getBussinessIDs() == null || request.getBussinessIDs().isEmpty()) {
            response.setCode(ApiClientCode.ParamError.getCode());
            response.setMessage(ApiClientCode.ParamError.getDesc());
            return response;
        }

        response = checkCB(request.getNodeID(), request.getUid() != null ? request.getUid() : 0, request.getBussinessIDs());
        return response;
    }

    /**
     * 根据传入参数获取其对应的券集合【券撤销领取Check接口专用】
     *
     * @param nodeID       操作方节点ID（= 券上 SendNodeID）
     * @param uid          用户ID
     * @param businessIDs  业务ID列表
     * @return 检查结果
     */
    private APIResponse<List<CancelByBusinessIDModel>> checkCB(long nodeID, long uid, List<String> businessIDs) {
        APIResponse<List<CancelByBusinessIDModel>> response = new APIResponse<>();

        // 获取符合条件的卡券集合
        List<CardVoucherInfoV2> cviList = cardVoucherInfoV2Repository.getListForCancel(nodeID, uid, businessIDs, null);
        if (cviList == null || cviList.isEmpty()) {
            response.setCode(ApiClientCode.DataIsNull.getCode());
            response.setMessage(ApiClientCode.DataIsNull.getDesc());
            return response;
        }

        // 检查撤销领取可以成功的结果集合
        List<CancelByBusinessIDModel> successList = new ArrayList<>();
        List<CancelByBusinessIDModel> failList = new ArrayList<>();

        for (CardVoucherInfoV2 item : cviList) {
            UseCouponState useCouponState = CommonEnum.getEnum(item.getUseState(), UseCouponState.class);
            // 只能是非删除状态的券
            if (item.getState() == State.Deleted.getCode()) {
                CancelByBusinessIDModel cancelModel = cancelByBusinessIDModelPackage(
                        nodeID, item.getBussinessID(), item.getId(), item.getVCode(),
                        item.getCardVoucherRuleID(), useCouponState,
                        ApiClientCode.ParamError, "券已被删除，无法撤销");
                failList.add(cancelModel);
                continue;
            }

            // 只能是使用状态为不可撤销的券
            if (useCouponState == UseCouponState.Used || useCouponState == UseCouponState.Donation
                    || useCouponState == UseCouponState.GroupbuyCancel) {
                String codeMsg = String.format("券处于\"%s\"状态，不可撤销",
                        useCouponState.getDesc());
                CancelByBusinessIDModel cancelModel = cancelByBusinessIDModelPackage(
                        nodeID, item.getBussinessID(), item.getId(), item.getVCode(),
                        item.getCardVoucherRuleID(), useCouponState,
                        ApiClientCode.ParamError, codeMsg);
                failList.add(cancelModel);
                continue;
            }

            // 通过检查
            CancelByBusinessIDModel cancelModel = cancelByBusinessIDModelPackage(
                    nodeID, item.getBussinessID(), item.getId(), item.getVCode(),
                    item.getCardVoucherRuleID(), useCouponState, ApiClientCode.Success);
            successList.add(cancelModel);
        }

        // 组装领券撤销结果
        List<CancelByBusinessIDModel> resultList = new ArrayList<>();
        resultList.addAll(successList);
        resultList.addAll(failList);
        response.setData(resultList);

        return response;
    }

    // ==================== 领取指定券（将券从"未领取"状态，变更为"领取"状态） ====================

    // 废弃，不需要此功能。
    /**
     * 领取指定券
     *
     * @param request 请求参数
     * @return 领取结果
     */
    /*public APIResponse receiveByVCode(ReceiveByVCodeParam request) {
        APIResponse response = new APIResponse();

        // 入参校验
        if (request == null || request.getMallID() == null || request.getMallID() <= 0
                || request.getVCodeList() == null || request.getVCodeList().isEmpty()) {
            response.setCode(ApiClientCode.ParamError.getCode());
            response.setMessage(ApiClientCode.ParamError.getDesc());
            return response;
        }

        // 将券变更为领取状态
        cardVoucherInfoRepository.receiveByVCode(request.getMallID(), request.getVCodeList());

        return response;
    }*/
}
