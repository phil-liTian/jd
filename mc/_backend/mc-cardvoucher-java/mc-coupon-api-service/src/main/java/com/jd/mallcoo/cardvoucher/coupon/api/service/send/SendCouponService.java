package com.jd.mallcoo.cardvoucher.coupon.api.service.send;

import com.baomidou.mybatisplus.core.conditions.update.UpdateWrapper;
import com.jd.mallcoo.cardvoucher.client.uniquecode.UniqueCodeClient;
import com.jd.mallcoo.cardvoucher.contract.APIResponse;
import com.jd.mallcoo.cardvoucher.coupon.api.repository.couponcenter.CouponAffiliateV2Repository;
import com.jd.mallcoo.cardvoucher.coupon.api.repository.couponcenter.CouponRuleRepository;
import com.jd.mallcoo.cardvoucher.coupon.api.repository.putin.PutInChannelRepository;
import com.jd.mallcoo.cardvoucher.coupon.api.repository.putin.PutInCouponManageRepository;
import com.jd.mallcoo.cardvoucher.coupon.api.repository.record.CardVoucherInfoV2Repository;
import com.jd.mallcoo.cardvoucher.coupon.api.repository.record.EDGetCouponRecordRepository;
import com.jd.mallcoo.cardvoucher.coupon.api.repository.record.UserEDGetCouponRecordRepository;
import com.jd.mallcoo.cardvoucher.coupon.api.repository.record.UserGetCouponRecordRepository;
import com.jd.mallcoo.cardvoucher.coupon.api.repository.rule.CardVoucherRuleOrgRepository;
import com.jd.mallcoo.cardvoucher.coupon.api.repository.rule.CardVoucherRuleV2Repository;
import com.jd.mallcoo.cardvoucher.coupon.api.repository.rule.SequenceRepository;
import com.jd.mallcoo.cardvoucher.coupon.api.repository.rule.ThirdPartyVCodeRepository;
import com.jd.mallcoo.cardvoucher.coupon.api.repository.taskr.CouponExpireTaskRepository;
import com.jd.mallcoo.cardvoucher.coupon.api.repository.taskr.SendAbandonedTaskRepository;
import com.jd.mallcoo.cardvoucher.coupon.api.repository.taskr.SendCouponFollowUpTaskRepository;
import com.jd.mallcoo.cardvoucher.coupon.api.service.objmapping.CardVoucherCommonMapping;
import com.jd.mallcoo.cardvoucher.coupon.api.service.objmapping.CardVoucherRuleMapping;
import com.jd.mallcoo.cardvoucher.coupon.clientcode.ApiClientCode;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.entity.SendCoupon_UserInfo;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.model.SendCouponModel;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.param.SendCouponParam;
import com.jd.mallcoo.cardvoucher.entity.basic.PutInChannel;
import com.jd.mallcoo.cardvoucher.entity.common.Sequence;
import com.jd.mallcoo.cardvoucher.entity.couponcenter.CouponAffiliateV2;
import com.jd.mallcoo.cardvoucher.entity.couponcenter.RemarkNode;
import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfoV2;
import com.jd.mallcoo.cardvoucher.entity.info.EDGetCouponRecord;
import com.jd.mallcoo.cardvoucher.entity.info.ThirdPartyVCode;
import com.jd.mallcoo.cardvoucher.entity.info.UserEDGetCouponRecord;
import com.jd.mallcoo.cardvoucher.entity.info.UserGetCouponRecord;
import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRuleOrg;
import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRuleV2;
import com.jd.mallcoo.cardvoucher.entity.rule.PutInCouponManage;
import com.jd.mallcoo.cardvoucher.entity.task.CouponExpireTask;
import com.jd.mallcoo.cardvoucher.entity.task.SendAbandonedTask;
import com.jd.mallcoo.cardvoucher.entity.task.SendCouponFollowUpTask;
import com.jd.mallcoo.cardvoucher.enums.Basic.*;
import com.jd.mallcoo.cardvoucher.enums.CommonEnum;
import com.jd.mallcoo.cardvoucher.enums.State;
import com.jd.mallcoo.cardvoucher.enums.UCodeType;
import com.jd.mallcoo.cardvoucher.repository.util.CouponBusiness;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.AbstractMap;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.IdentityHashMap;
import java.util.Iterator;
import java.util.List;
import java.util.Map;
import java.util.Set;
import java.util.stream.Collectors;

/**
 * 发券服务
 * 对应C#: SendCouponService (Mc.Coupon.API.Service.Send)
 * <p>
 * V2 版本：PICMID 经 PutInCouponManage 路由，库存直接在 CardVoucherRuleV2 上操作；
 * 券码（VCode）通过 Sequence 预分配 ID 后一次性生成并写入。
 */
@Service
public class SendCouponService {

    private static final Logger logger = LoggerFactory.getLogger(SendCouponService.class);

    // ==================== 仓储依赖 ====================

    /**
     * 券模板V2信息-仓储
     */
    @Autowired
    private CardVoucherRuleV2Repository cardVoucherRuleV2Repository;

    /**
     * 券模板组织架构-仓储（用于可发放方校验）
     */
    @Autowired
    private CardVoucherRuleOrgRepository cardVoucherRuleOrgRepository;

    /**
     * 券明细V2-仓储
     */
    @Autowired
    private CardVoucherInfoV2Repository cardVoucherInfoV2Repository;

    /**
     * 用户领取券记录-仓储
     */
    @Autowired
    private UserGetCouponRecordRepository userGetCouponRecordRepository;

    /**
     * 每日领券记录-仓储
     */
    @Autowired
    private EDGetCouponRecordRepository edGetCouponRecordRepository;

    /**
     * 每人每日领券记录-仓储
     */
    @Autowired
    private UserEDGetCouponRecordRepository userEDGetCouponRecordRepository;

    /**
     * 券附属模板V2-仓储
     */
    @Autowired
    private CouponAffiliateV2Repository couponAffiliateV2Repository;

    /**
     * 自增序列-仓储（用于预分配 CardVoucherInfoV2 主键ID）
     */
    @Autowired
    private SequenceRepository sequenceRepository;

    /**
     * 第三方VCode-仓储
     */
    @Autowired
    private ThirdPartyVCodeRepository thirdPartyVCodeRepository;

    /**
     * 卡券过期任务表-仓储
     */
    @Autowired
    private CouponExpireTaskRepository couponExpireTaskRepository;

    /**
     * 券中心-券模板表-仓储
     */
    @Autowired
    private CouponRuleRepository couponRuleRepository;

    /**
     * 发券接口后续流程补全任务-仓储
     */
    @Autowired
    private SendCouponFollowUpTaskRepository sendCouponFollowUpTaskRepository;

    /**
     * 已发券删除任务-仓储
     */
    @Autowired
    private SendAbandonedTaskRepository sendAbandonedTaskRepository;

    @Autowired
    private UniqueCodeClient uniqueCodeClient;

    /**
     * 投放渠道-仓储（根据 changeChannel 换取 PICID）
     */
    @Autowired
    private PutInChannelRepository putInChannelRepository;

    @Autowired
    private PutInCouponManageRepository putInCouponManageRepository;

    /**
     * Sequence 序列名 —— CardVoucherInfoV2 专用
     */
    private static final String SEQ_NAME_CVI_V2 = "CardVoucherInfo";

    /**
     * 免 UserID 业务渠道白名单：这些 changeChannel 发券时允许不传 UserID，券不绑定用户（UserID 落 0）。
     */
    private static final Set<Integer> NO_USER_CHANNELS = Set.of(
            CouponChangeChannelV2.CouponCodeExport.getCode());

    // ==================== 发券 ====================

    /**
     * 发券
     *
     * @param param   发券参数
     * @param sendMax 发券接口一次最多支持发放的卡券张数
     * @return 发券结果
     */
    public APIResponse<List<SendCouponModel>> sendCoupon(SendCouponParam param, Integer sendMax) {
        if (sendMax == null) {
            sendMax = 100;
        }
        APIResponse<List<SendCouponModel>> result = new APIResponse<>();

        // ---- 1. 入参基础校验 ----
        APIResponse<Void> checkResult = sendCouponParamCheck(param, sendMax);
        if (checkResult.getCode() != ApiClientCode.Success.getCode()) {
            result.setCode(checkResult.getCode());
            result.setMessage(checkResult.getMessage());
            return result;
        }

        LocalDateTime nowTime = LocalDateTime.now();
        long claimDay = CouponBusiness.getDaysNumber();

        // ---- 2. 获取券模板V2（RuleNo 直查，PICMID 经投放解析） ----
        Map<Long, PutInCouponManage> putInByID = new HashMap<>();
        APIResponse<List<CardVoucherRuleV2>> getCvrResult = getCVRListBySend(param, putInByID);
        if (getCvrResult.getCode() != ApiClientCode.Success.getCode()) {
            result.setCode(getCvrResult.getCode());
            result.setMessage(getCvrResult.getMessage());
            return result;
        }
        List<CardVoucherRuleV2> cvrList = getCvrResult.getData();

        // ---- 3. 可发放方权限校验：NodeID 必须在每个模板的可发放方列表中 ----
        APIResponse<Map<SendCoupon_UserInfo, CardVoucherRuleOrg>> permResult =
                checkSendNodePermission(param, cvrList, putInByID);
        if (permResult.getCode() != ApiClientCode.Success.getCode()) {
            result.setCode(permResult.getCode());
            result.setMessage(permResult.getMessage());
            return result;
        }
        // 每个请求项匹配到的发放方节点（同模板的不同投放可使用不同节点）
        Map<SendCoupon_UserInfo, CardVoucherRuleOrg> itemToSendNode = permResult.getData();

        // ---- 4. 请求参数与券模板数据对比验证 ----
        result = sendDataComparison(param, cvrList, putInByID, nowTime);
        if (result.getCode() != ApiClientCode.Success.getCode()) {
            return result;
        }

        // ---- 5. 获取本批次已发放过的券集合（按 UserID+TraceID 查） ----
        List<CardVoucherInfoV2> checkList = cardVoucherInfoV2Repository.batchCheckSend(param.getUserList());

        // ---- 6. 循环发券 ----
        // 已生成的券实体集合（尚未写库）
        List<CardVoucherInfoV2> couponList = new ArrayList<>();
        // 券 → 其占用的第三方券码（仅第三方券有值），用于券ID分配后绑定与失败还原
        Map<CardVoucherInfoV2, ThirdPartyVCode> couponTpvcMap = new java.util.IdentityHashMap<>();
        Map<CardVoucherInfoV2, Long> couponPicmidMap = new IdentityHashMap<>();
        // 发券成功集合
        List<SendCouponModel> successList = new ArrayList<>();
        // 发券失败集合
        List<SendCouponModel> failureList = new ArrayList<>();
        // 已成功生成（待保存）的券
        List<CardVoucherInfoV2> cviListSuccess = new ArrayList<>();

        // 根据 changeChannel 换取投放渠道ID(PICID)，作为券明细的 PutInChannelID
        // 未匹配到投放渠道，视为使用非法的业务渠道发券，直接返回失败
        boolean hasRuleNoItem = param.getUserList().stream().anyMatch(x -> !isBlank(x.getRuleNo()));
        PutInChannel ruleNoPutInChannel = hasRuleNoItem
                ? putInChannelRepository.getByChannelEnumValue(param.getChangeChannel()) : null;
        if (hasRuleNoItem && ruleNoPutInChannel == null) {
            result.setCode(ApiClientCode.ParamError.getCode());
            result.setMessage(ApiClientCode.ParamError.getDesc() + "【非法的业务渠道】");
            return result;
        }
        for (SendCoupon_UserInfo item : param.getUserList()) {
            // 全部成功模式下，遇到失败即停止
            if (Boolean.TRUE.equals(param.getAllSuccess()) && !failureList.isEmpty()) {
                break;
            }

            // 匹配券模板
            PutInCouponManage putIn = isBlank(item.getRuleNo()) ? putInByID.get(item.getPicmid()) : null;
            long picmid = putIn == null ? 0L : putIn.getId();
            long putInChannelID = putIn == null ? ruleNoPutInChannel.getId() : putIn.getPutInChannelID();
            Long sendNodeID = putIn == null ? param.getNodeID() : putIn.getNodeID();
            if (putIn != null) {
                item.setThirdPartyID(putIn.getThirdPartyID());
                item.setThirdPartyName(putIn.getThirdPartyName());
                item.setThirdPartyItemID(putIn.getThirdPartyItemID());
            }

            CardVoucherRuleV2 cvr = matchCVR(item, cvrList, putInByID);
            if (cvr == null) {
                SendCouponModel model = CardVoucherCommonMapping.INSTANCE.toSendCouponModel(item);
                model.setPicmid(picmid);
                model.setCode(ApiClientCode.ParamError.getCode());
                model.setCodeMsg(ApiClientCode.ParamError.getDesc() + "【未匹配到券模板】");
                failureList.add(model);
                continue;
            }

            // 重复发放检查
            boolean repeatCheckResult = repeatSendCheck(item, cvr, checkList, successList, picmid, sendNodeID);
            if (!repeatCheckResult) {
                continue;
            }

            // 领取限制验证 - 当有投放时（PICMID投放ID有值时）做领取数量限制，否则不做领取数量限制
            if (putIn != null && !maxGetInfiniteCheck(putIn, item, failureList, claimDay)) {
                continue;
            }

            ThirdPartyVCode tpvc = null;
            boolean inventoryAcquired = false;
            try {
                // 获取第三方券码（若需）
                if (cvr.getIsThirdVCode()) {
                    tpvc = thirdPartyVCodeRepository.getVCode(cvr.getId());
                    if (tpvc == null) {
                        restoreGetCount(item.getUserID(), picmid, true, true,
                                putIn != null && putIn.getIsEPEDMaxGetInfinite() != null, claimDay);
                        SendCouponModel model = CardVoucherCommonMapping.INSTANCE.toSendCouponModel(item);
                        model.setPicmid(picmid);
                        model.setCode(ApiClientCode.StockNotEnough.getCode());
                        model.setCodeMsg(ApiClientCode.StockNotEnough.getDesc() + "【获取第三方券码失败】");
                        failureList.add(model);
                        continue;
                    }
                }

                // 扣除库存 - 直接扣除券模板库存
                CardVoucherRuleV2 storeOverCount = cardVoucherRuleV2Repository.operatingStoreCount(cvr.getId(), -1);
                if (storeOverCount == null) {
                    restoreGetCount(item.getUserID(), picmid, true, true,
                            putIn != null && putIn.getIsEPEDMaxGetInfinite() != null, claimDay);
                    restoreThirdVCode(cvr.getIsThirdVCode(), tpvc);
                    SendCouponModel model = CardVoucherCommonMapping.INSTANCE.toSendCouponModel(item);
                    model.setPicmid(picmid);
                    model.setCode(ApiClientCode.StockNotEnough.getCode());
                    model.setCodeMsg(ApiClientCode.StockNotEnough.getDesc() + "【库存扣除失败】");
                    failureList.add(model);
                    continue;
                }
                inventoryAcquired = true;

                // 拼装券实体（此时不含 ID 和 VCode）
                CardVoucherInfoV2 coupon = getCouponEntity(param, item, cvr, tpvc, nowTime, putInChannelID,
                        itemToSendNode.get(item));
                couponList.add(coupon);
                if (putIn != null) {
                    couponPicmidMap.put(coupon, picmid);
                }
                if (cvr.getIsThirdVCode() && tpvc != null) {
                    couponTpvcMap.put(coupon, tpvc);
                }
            } catch (RuntimeException ex) {
                logger.error("发券资源获取异常，TraceID: {}", item.getTraceID(), ex);
                ThirdPartyVCode acquiredTpvc = tpvc;
                if (inventoryAcquired) {
                    runCompensation(() -> cardVoucherRuleV2Repository.operatingStoreCount(cvr.getId(), 1));
                }
                restoreThirdVCode(acquiredTpvc != null, acquiredTpvc);
                restoreGetCount(item.getUserID(), picmid, true, true,
                        putIn != null && putIn.getIsEPEDMaxGetInfinite() != null, claimDay);
                SendCouponModel model = CardVoucherCommonMapping.INSTANCE.toSendCouponModel(item);
                model.setPicmid(picmid);
                model.setCode(ApiClientCode.Failure.getCode());
                model.setCodeMsg(ApiClientCode.Failure.getDesc());
                failureList.add(model);
            }
        }

        // ---- 7. 批量预分配 ID + 批量生成 VCode（非第三方券） ----
        APIResponse<Void> vcodeResult;
        try {
            vcodeResult = assignIdsAndVCodes(couponList, cvrList);
        } catch (Exception ex) {
            vcodeResult = new APIResponse<>();
            vcodeResult.setCode(ApiClientCode.Failure.getCode());
            vcodeResult.setMessage(ex.getMessage());
        }
        if (vcodeResult.getCode() != ApiClientCode.Success.getCode()) {
            for (CardVoucherInfoV2 coupon : couponList) {
                runCompensation(() -> cardVoucherRuleV2Repository.operatingStoreCount(
                        coupon.getCardVoucherRuleID(), 1));
                ThirdPartyVCode tpvc = couponTpvcMap.get(coupon);
                restoreThirdVCode(tpvc != null, tpvc);
                Long picmid = couponPicmidMap.get(coupon);
                PutInCouponManage putIn = putInByID.get(picmid);
                restoreGetCount(coupon.getUserID(), picmid, true, true,
                        putIn != null && putIn.getIsEPEDMaxGetInfinite() != null, claimDay);
            }
            result.setCode(vcodeResult.getCode());
            result.setMessage(vcodeResult.getMessage());
            return result;
        }

        // ---- 8. 绑定第三方券码到券（券ID已分配） ----
        List<ThirdPartyVCode> tpvcList = new ArrayList<>();
        for (Iterator<CardVoucherInfoV2> iterator = couponList.iterator(); iterator.hasNext(); ) {
            CardVoucherInfoV2 coupon = iterator.next();
            ThirdPartyVCode tpvc = couponTpvcMap.get(coupon);
            if (tpvc != null) {
                ThirdPartyVCode bound;
                try {
                    bound = thirdPartyVCodeRepository.bindCoupon(tpvc.getId(), coupon.getId());
                } catch (RuntimeException ex) {
                    logger.error("绑定第三方券码异常，CVIID: {}", coupon.getId(), ex);
                    bound = null;
                }
                if (bound == null) {
                    SendCoupon_UserInfo item = param.getUserList().stream()
                            .filter(x -> (x.getUserID() == null ? 0L : x.getUserID()) == coupon.getUserID()
                                    && x.getTraceID().equals(coupon.getTraceID()))
                            .findFirst().orElse(null);
                    CardVoucherRuleV2 cvr = cvrList.stream()
                            .filter(x -> x.getId() == coupon.getCardVoucherRuleID())
                            .findFirst().orElse(null);
                    failureList.add(failRestoreBase(item, coupon, cvr, tpvc,
                            ApiClientCode.CouponGeneralVCodeFail, couponPicmidMap, null, claimDay,
                            hasEPEDCounter(coupon, couponPicmidMap, putInByID), true));
                    iterator.remove();
                    continue;
                }
                tpvcList.add(bound);
            }
        }

        // ---- 9. 保存券实体与附属模板 ----
        saveCouponList(param, cvrList, nowTime, couponList, tpvcList, couponPicmidMap,
                successList, failureList, cviListSuccess, claimDay, putInByID);

        // ---- 10. 退券处理（全部成功模式下有失败则退已成功的） ----
        APIResponse<List<SendCouponModel>> failBackResponse =
                failBack(param, cviListSuccess, failureList, couponPicmidMap, claimDay, putInByID);
        if (failBackResponse.getCode() != ApiClientCode.Success.getCode()) {
            return failBackResponse;
        }

        // ---- 11. 修改领取状态 ----
        receiveCVI(param, cviListSuccess);

        // ---- 12. 保存待过期任务 ----
        addCouponExpireTask(cviListSuccess);

        // ---- 13. 发券成功后续流程补全任务 ----
        saveSendFollowUp(cviListSuccess, param);

        // ---- 14. 组装返回结果 ----
        result.setCode(ApiClientCode.Success.getCode());
        result.setMessage(ApiClientCode.Success.getDesc());
        result.setData(new ArrayList<>());
        result.getData().addAll(successList);
        if (!Boolean.TRUE.equals(param.getAllSuccess()) && !failureList.isEmpty()) {
            result.getData().addAll(failureList);
        }
        return result;
    }

    // ==================== 发券接口入参基础校验 ====================

    /**
     * 发券接口入参基础校验
     */
    private APIResponse<Void> sendCouponParamCheck(SendCouponParam param, int sendMax) {
        APIResponse<Void> response = new APIResponse<>();

        boolean hasRuleNoItem = param.getUserList().stream().anyMatch(x -> !isBlank(x.getRuleNo()));
        if (hasRuleNoItem && (param.getNodeID() == null || param.getNodeID() <= 0)) {
            response.setCode(ApiClientCode.ParamError.getCode());
            response.setMessage(ApiClientCode.ParamError.getDesc() + ".01");
            return response;
        }

        // 用户信息基础校验
        // 免 UserID 业务渠道（白名单）发券时允许不传 UserID（券不绑用户），TraceID 仍必填
        boolean allowNoUser = param.getChangeChannel() != null
                && NO_USER_CHANNELS.contains(param.getChangeChannel());
        boolean hasInvalidUser = param.getUserList().stream()
                .anyMatch(x -> {
                    boolean hasRuleNo = !isBlank(x.getRuleNo());
                    boolean hasPicmid = x.getPicmid() != null && x.getPicmid() > 0;
                    return x.getTraceID() == null || x.getTraceID().trim().isEmpty()
                        || (!allowNoUser && (x.getUserID() == null || x.getUserID() < 1))
                        || hasRuleNo == hasPicmid;
                });
        if (hasInvalidUser || param.getChangeChannel() == null
                || CouponChangeChannelV2.None.getCode() == param.getChangeChannel()
                || param.getChangePlatform() == null
                || CouponChangePlatformV2.None.getCode() == param.getChangePlatform()) {
            response.setCode(ApiClientCode.ParamError.getCode());
            response.setMessage(ApiClientCode.ParamError.getDesc() + ".01");
            return response;
        }

        Set<Map.Entry<Long, String>> identities = new java.util.HashSet<>();
        boolean hasDuplicateIdentity = param.getUserList().stream().anyMatch(x ->
                !identities.add(new AbstractMap.SimpleImmutableEntry<>(
                        x.getUserID() == null ? 0L : x.getUserID(), x.getTraceID())));
        if (hasDuplicateIdentity) {
            response.setCode(ApiClientCode.ParamError.getCode());
            response.setMessage(ApiClientCode.ParamError.getDesc() + "【UserID和TraceID重复】");
            return response;
        }

        // 每次最多发放数量验证
        if (param.getUserList().size() > sendMax) {
            response.setCode(ApiClientCode.DataOverflow.getCode());
            response.setMessage(String.format(ApiClientCode.DataOverflow.getDesc() + "【MaxCount：%d】", sendMax));
            return response;
        }

        return response;
    }

    // ==================== 获取券模板V2数据 ====================

    /**
     * 按 RuleNo 或 PICMID 对应投放批量获取已激活的券模板V2
     */
    private APIResponse<List<CardVoucherRuleV2>> getCVRListBySend(
            SendCouponParam param, Map<Long, PutInCouponManage> putInByID) {
        APIResponse<List<CardVoucherRuleV2>> response = new APIResponse<>();

        List<String> ruleNoList = param.getUserList().stream()
                .map(SendCoupon_UserInfo::getRuleNo)
                .filter(x -> x != null && !x.trim().isEmpty())
                .distinct()
                .collect(Collectors.toList());

        List<Long> picmidList = param.getUserList().stream()
                .map(SendCoupon_UserInfo::getPicmid)
                .filter(x -> x != null && x > 0)
                .distinct()
                .collect(Collectors.toList());

        List<CardVoucherRuleV2> cvrList = new ArrayList<>();
        if (!ruleNoList.isEmpty()) {
            cvrList.addAll(cardVoucherRuleV2Repository.getListByRuleNoList(ruleNoList));
        }
        if (!picmidList.isEmpty()) {
            List<PutInCouponManage> putIns = putInCouponManageRepository.getListForSend(picmidList);
            putIns.forEach(x -> putInByID.put(x.getId(), x));
            if (putInByID.size() != picmidList.size()) {
                response.setCode(ApiClientCode.DataError.getCode());
                response.setMessage(ApiClientCode.DataError.getDesc() + "【投放数据不存在或者状态异常】");
                return response;
            }
            List<Long> cvridList = putIns.stream()
                    .map(PutInCouponManage::getCardVoucherRuleID)
                    .distinct()
                    .collect(Collectors.toList());
            cvrList.addAll(cardVoucherRuleV2Repository.getListForSend(cvridList));
        }

        // 去重（同一模板可能同时被 ruleNo 和 picmid 命中）
        cvrList = cvrList.stream()
                .collect(Collectors.toMap(CardVoucherRuleV2::getId, x -> x, (a, b) -> a))
                .values().stream().collect(Collectors.toList());

        Set<Long> loadedCVRIDs = cvrList.stream().map(CardVoucherRuleV2::getId).collect(Collectors.toSet());
        if (putInByID.values().stream().anyMatch(x -> !loadedCVRIDs.contains(x.getCardVoucherRuleID()))) {
            response.setCode(ApiClientCode.DataError.getCode());
            response.setMessage(ApiClientCode.DataError.getDesc() + "【投放对应的券模板数据有问题】");
            return response;
        }
        if (cvrList.isEmpty()) {
            response.setCode(ApiClientCode.DataError.getCode());
            response.setMessage(ApiClientCode.DataError.getDesc() + "【券模板数据有问题】");
            return response;
        }

        response.setData(cvrList);
        return response;
    }

    // ==================== 可发放方权限校验 ====================

    /**
     * 校验入参 NodeID 是否在所有涉及券模板的可发放方列表中。
     * 任一模板不通过即统一返回失败。
     *
     * @return 成功时 data 为 CVRID → 入参 NodeID 匹配到的可发放方节点 的映射
     */
    private APIResponse<Map<SendCoupon_UserInfo, CardVoucherRuleOrg>> checkSendNodePermission(
            SendCouponParam param, List<CardVoucherRuleV2> cvrList, Map<Long, PutInCouponManage> putInByID) {
        APIResponse<Map<SendCoupon_UserInfo, CardVoucherRuleOrg>> response = new APIResponse<>();

        List<Long> cvrIDList = cvrList.stream()
                .map(CardVoucherRuleV2::getId)
                .distinct()
                .collect(Collectors.toList());

        List<CardVoucherRuleOrg> sendNodes = cardVoucherRuleOrgRepository.getSendNodes(cvrIDList);

        // 按 CCRuleID 分组
        Map<Long, List<CardVoucherRuleOrg>> cvrToSendNodes = sendNodes.stream()
                .collect(Collectors.groupingBy(CardVoucherRuleOrg::getCcRuleID));

        Map<SendCoupon_UserInfo, CardVoucherRuleOrg> matchedNodeMap = new IdentityHashMap<>();
        for (SendCoupon_UserInfo item : param.getUserList()) {
            CardVoucherRuleV2 cvr = matchCVR(item, cvrList, putInByID);
            if (cvr == null) {
                response.setCode(ApiClientCode.ParamError.getCode());
                response.setMessage(ApiClientCode.ParamError.getDesc() + "【未匹配到券模板】");
                return response;
            }
            PutInCouponManage putIn = isBlank(item.getRuleNo()) ? putInByID.get(item.getPicmid()) : null;
            if (putIn != null && putIn.getNodeID() <= 0) {
                response.setCode(ApiClientCode.DataError.getCode());
                response.setMessage(ApiClientCode.DataError.getDesc() + "【投放节点数据有问题】");
                return response;
            }
            Long expectedNodeID = putIn == null ? param.getNodeID() : putIn.getNodeID();
            List<CardVoucherRuleOrg> nodes = cvrToSendNodes.get(cvr.getId());
            CardVoucherRuleOrg matched = nodes == null ? null : nodes.stream()
                    .filter(o -> o.getNodeId() != null && o.getNodeId().equals(expectedNodeID))
                    .findFirst()
                    .orElse(null);
            if (matched == null) {
                response.setCode(ApiClientCode.ParamError.getCode());
                response.setMessage(String.format("%s【券模板(%s)不支持当前节点发放】",
                        ApiClientCode.ParamError.getDesc(), cvr.getRuleNo()));
                return response;
            }
            matchedNodeMap.put(item, matched);
        }

        response.setData(matchedNodeMap);
        return response;
    }

    // ==================== 匹配券模板 ====================

    /**
     * 根据用户信息匹配券模板：RuleNo 优先，否则通过 PICMID 对应投放匹配
     */
    private CardVoucherRuleV2 matchCVR(SendCoupon_UserInfo item, List<CardVoucherRuleV2> cvrList,
                                       Map<Long, PutInCouponManage> putInByID) {
        if (item.getRuleNo() != null && !item.getRuleNo().trim().isEmpty()) {
            return cvrList.stream()
                    .filter(x -> item.getRuleNo().equals(x.getRuleNo()))
                    .findFirst()
                    .orElse(null);
        }
        PutInCouponManage putIn = putInByID.get(item.getPicmid());
        return putIn == null ? null : cvrList.stream()
                .filter(x -> x.getId() == putIn.getCardVoucherRuleID())
                .findFirst().orElse(null);
    }

    // ==================== 发券接口的券是否已发放过验证 ====================

    /**
     * 检查券是否已经发放过
     */
    private boolean repeatSendCheck(SendCoupon_UserInfo item, CardVoucherRuleV2 cvr,
                                    List<CardVoucherInfoV2> checkList, List<SendCouponModel> successList,
                                    long picmid, Long nodeID) {
        CardVoucherInfoV2 check = checkList.stream()
                .filter(x -> x.getUserID() == (item.getUserID() == null ? 0L : item.getUserID())
                        && x.getTraceID().equals(item.getTraceID()))
                .findFirst()
                .orElse(null);
        if (check != null) {
            successList.add(getCouponReceiveModel(check, cvr, item.getTraceID(), item.getBussinessID(), picmid, nodeID));
            return false;
        }
        return true;
    }

    // ==================== 获取已领取券的返回Model ====================

    private SendCouponModel getCouponReceiveModel(CardVoucherInfoV2 check, CardVoucherRuleV2 cvr,
                                                  String traceID, String businessID, long picmid, Long nodeID) {
        SendCouponModel model = new SendCouponModel();
        model.setCode(ApiClientCode.CouponReceive.getCode());
        model.setCodeMsg("通过检查【TraceID】发现券" + ApiClientCode.CouponReceive.getDesc());
        model.setNodeID(nodeID);
        model.setCviid(check.getId());
        model.setCvrid(check.getCardVoucherRuleID());
        model.setPicmid(picmid);
        model.setRuleNo(cvr != null ? cvr.getRuleNo() : null);
        model.setShowType(cvr != null ? cvr.getShowType() : null);
        model.setVCode(check.getVCode());
        model.setEnableTime(check.getEnableTime());
        model.setOverdueTime(check.getOverdueTime());
        model.setBussinessID(businessID);
        model.setTraceID(traceID);
        return model;
    }

    // ==================== 拼接券实体 ====================

    /**
     * 拼装券实体V2（此时不含 ID 和 VCode，后续统一分配）
     */
    private CardVoucherInfoV2 getCouponEntity(SendCouponParam param, SendCoupon_UserInfo item,
                                              CardVoucherRuleV2 cvr, ThirdPartyVCode tpvc,
                                              LocalDateTime nowTime, long putInChannelID,
                                              CardVoucherRuleOrg sendNode) {
        CardVoucherInfoV2 cvi = new CardVoucherInfoV2();
        cvi.setBussinessID(item.getBussinessID());
        cvi.setCardNo(item.getCardNo());
        cvi.setCardVoucherRuleID(cvr.getId());
        cvi.setCouponCenterRuleID(cvr.getId());
        cvi.setRuleNo(cvr.getRuleNo());
        cvi.setPlatformType(CouponBusiness.PLATFORMTYPE_VALUE);
        cvi.setCreateTime(nowTime);
        cvi.setUpdateTime(nowTime);

        // 有效期拼接
        getCouponInDate(cvr, cvi, item, nowTime);

        // 场次券信息
        if (cvr.getType() == CardVoucherType.EntranceVoucher.getCode()) {
            cvi.setEntranceVoucherInfo(item.getEntranceVoucherInfo());
        }
        cvi.setIsThirdVCode(cvr.getIsThirdVCode());
        cvi.setMobile(item.getMobile());
        cvi.setName(cvr.getName());
        cvi.setNickName(item.getNickName());
        cvi.setSendChannel(param.getChangeChannel());
        cvi.setPutInChannelID(putInChannelID);
        cvi.setReceiveState(Boolean.TRUE.equals(param.getAllSuccess())
                ? ReceiveState.NotReceive.getCode() : param.getReceiveState());
        cvi.setReceiveTime(cvi.getReceiveState() == ReceiveState.Receive.getCode()
                ? LocalDateTime.now() : LocalDateTime.of(1, 1, 1, 0, 0, 0));
        cvi.setState(State.Normal.getCode());
        cvi.setThirdPartyID(item.getThirdPartyID());
        cvi.setThirdPartyItemID(item.getThirdPartyItemID());
        cvi.setThirdPartyName(item.getThirdPartyName());
        cvi.setTraceID(item.getTraceID());
        cvi.setType(cvr.getType());
        // 免 UserID 渠道可不传 UserID，此时 userID/originalUID 落 0（不绑用户）
        long userID = item.getUserID() == null ? 0L : item.getUserID();
        cvi.setUserID(userID);
        cvi.setOriginalUID(userID);
        cvi.setUserName(item.getUserName());

        // 第三方券码：直接使用原始第三方券码，不做前缀拼接
        cvi.setVCode(tpvc == null ? null : tpvc.getVCode());
        if (cvi.getVCode() != null && !cvi.getVCode().isEmpty()) {
            cvi.setPlatformVCode(cvi.getVCode());
            cvi.setCenterVCode(CouponBusiness.getCenterVCode(cvi.getVCode()));
        }
        cvi.setVerificationSource(0);

        // 节点信息
        cvi.setCreateNodeType(cvr.getCreateNodeType());
        cvi.setCreateNodeId(cvr.getCreateNodeId());
        // 发放方节点：取入参 NodeID 匹配到的可发放方节点
        cvi.setSendNodeType(sendNode.getNodeType() == null ? 0 : sendNode.getNodeType());
        cvi.setSendNodeId(sendNode.getNodeId() == null ? 0L : sendNode.getNodeId());
        cvi.setSendNodeName(sendNode.getNodeName());

        // 转赠/消息提醒
        cvi.setIsDonation(cvr.getIsDonation());
        cvi.setIsExpireMsg(cvr.getIsExpireMsg());

        // 核销规则版本
        cvi.setVerifiRuleVersionID(cvr.getVerifiRuleVersionID());

        return cvi;
    }

    /**
     * 拼接券信息的有效期
     */
    private void getCouponInDate(CardVoucherRuleV2 cvr, CardVoucherInfoV2 cvi, SendCoupon_UserInfo item,
                                 LocalDateTime nowTime) {
        IndateType indateType = CommonEnum.getEnum(cvr.getIndateType(), IndateType.class);
        switch (indateType) {
            case Empty:
                cvi.setEnableTime(item.getEnableTimeC());
                cvi.setOverdueTime(item.getOverdueTimeC());
                break;
            case Fixed:
                cvi.setEnableTime(cvr.getFixedDateBegin());
                cvi.setOverdueTime(cvr.getFixedDateEnd());
                break;
            case RelativeDays:
                cvi.setEnableTime(nowTime.toLocalDate().plusDays(cvr.getDelayEffectiveDays()).atStartOfDay()
                        .plusHours(cvr.getDelayEffectiveTime().getHour())
                        .plusMinutes(cvr.getDelayEffectiveTime().getMinute())
                        .plusSeconds(cvr.getDelayEffectiveTime().getSecond()));
                cvi.setOverdueTime(nowTime.toLocalDate().plusDays(cvr.getDelayEffectiveDays() + cvr.getEffectiveDays() - 1L).atStartOfDay()
                        .plusHours(cvr.getEffectiveTime().getHour())
                        .plusMinutes(cvr.getEffectiveTime().getMinute())
                        .plusSeconds(cvr.getEffectiveTime().getSecond()));
                break;
            case RelativeCycle:
                cvi.setEnableTime(nowTime.toLocalDate().atStartOfDay());
                DateCycleType datecycleType = CommonEnum.getEnum(cvr.getDateCycleType(), DateCycleType.class);
                switch (datecycleType) {
                    case ThisWeek:
                        cvi.setOverdueTime(nowTime.plusDays(7L - CouponBusiness.getDayOfWeek(nowTime)));
                        break;
                    case ThisMonth:
                        int shortDays = java.time.LocalDate.now().lengthOfMonth() - java.time.LocalDate.now().getDayOfMonth();
                        cvi.setOverdueTime(nowTime.plusDays(shortDays));
                        break;
                    case ThisYear:
                        cvi.setOverdueTime(LocalDateTime.of(nowTime.getYear() + 1, 1, 1, 0, 0, 0, 0).minusSeconds(1));
                        break;
                }
                cvi.setOverdueTime(cvi.getOverdueTime().toLocalDate().plusDays(1).atStartOfDay().minusSeconds(1));
                break;
        }
        if (cvr.getValidEndTime() != null && cvi.getOverdueTime() != null
                && cvi.getOverdueTime().isAfter(cvr.getValidEndTime())) {
            cvi.setOverdueTime(cvr.getValidEndTime());
        }
        UseCouponState useState = cvi.getOverdueTime().isBefore(nowTime) ? UseCouponState.Expire : UseCouponState.Normal;
        cvi.setUseState(useState.getCode());
    }

    // ==================== 批量预分配ID + 批量生成VCode ====================

    /**
     * 为每张券预分配主键ID，并批量调用唯一码服务生成 VCode。
     * 第三方券码的券跳过（VCode 已在 getCouponEntity 中设好）。
     */
    private APIResponse<Void> assignIdsAndVCodes(List<CardVoucherInfoV2> couponList, List<CardVoucherRuleV2> cvrList) {
        APIResponse<Void> response = new APIResponse<>();

        // 非第三方券列表
        List<CardVoucherInfoV2> nonThirdList = couponList.stream()
                .filter(x -> x.getIsThirdVCode() == null || !x.getIsThirdVCode())
                .collect(Collectors.toList());

        // 一次性预分配 ID 区间，循环赋值给每张券
        if (!couponList.isEmpty()) {
            long startId = sequenceRepository.nextRangeStart(SEQ_NAME_CVI_V2, couponList.size());
            for (int i = 0; i < couponList.size(); i++) {
                long newId = startId + i;
                couponList.get(i).setId(newId);
                couponList.get(i).setPlatformID(newId);
            }
        }

        // 批量获取非第三方券的 VCode
        if (nonThirdList.isEmpty()) {
            return response;
        }

        try {
            List<Long> cviIDList = nonThirdList.stream()
                    .map(CardVoucherInfoV2::getId)
                    .collect(Collectors.toList());
            String ids = cviIDList.stream()
                    .map(String::valueOf)
                    .collect(Collectors.joining(","));

            ResultVO<Map<Long, String>> res = uniqueCodeClient.getUniqueCodeByIDs(
                    UCodeType.CouponSys.getCode(), ids, "Num10");
            if (res == null || res.data == null || res.data.size() == 0) {
                response.setCode(ApiClientCode.DataError.getCode());
                response.setMessage("未获取到对应唯一码");
                return response;
            }
            if (res.code != com.jd.mallcoo.cardvoucher.enums.Client.Code.Success.getCode()) {
                response.setCode(res.getCode());
                response.setMessage(res.getMessage());
                return response;
            }

            for (CardVoucherInfoV2 cvi : nonThirdList) {
                if (!res.data.containsKey(cvi.getId())) {
                    continue;
                }
                CardVoucherRuleV2 cvr = cvrList.stream()
                        .filter(x -> x.getId() == cvi.getCardVoucherRuleID())
                        .findFirst()
                        .orElse(null);
                String vCode = CouponBusiness.synthetizeVCode(cvi.getType(), res.data.get(cvi.getId()).trim(), cvr.getShowType());
                cvi.setPlatformVCode(vCode);
                cvi.setVCode(vCode);
                cvi.setCenterVCode(CouponBusiness.getCenterVCode(vCode));
            }
            return response;
        } catch (Exception ex) {
            response.setCode(ApiClientCode.Failure.getCode());
            response.setMessage(ex.getMessage());
            return response;
        }
    }

    // ==================== 保存券实体数据到数据库中 ====================

    /**
     * 保存券实体数据到数据库中
     */
    private void saveCouponList(SendCouponParam param, List<CardVoucherRuleV2> cvrList,
                                LocalDateTime nowTime, List<CardVoucherInfoV2> couponList,
                                List<ThirdPartyVCode> tpvcList, Map<CardVoucherInfoV2, Long> couponPicmidMap,
                                List<SendCouponModel> successList,
                                List<SendCouponModel> failureList, List<CardVoucherInfoV2> cviListSuccess,
                                long claimDay, Map<Long, PutInCouponManage> putInByID) {
        for (CardVoucherInfoV2 coupon : couponList) {
            SendCoupon_UserInfo sendUserInfo = param.getUserList().stream()
                    .filter(x -> (x.getUserID() == null ? 0L : x.getUserID()) == coupon.getUserID()
                            && x.getTraceID().equals(coupon.getTraceID()))
                    .findFirst()
                    .orElse(null);

            CardVoucherRuleV2 cvr = cvrList.stream()
                    .filter(x -> x.getId() == coupon.getCardVoucherRuleID())
                    .findFirst()
                    .orElse(null);

            ThirdPartyVCode tpvc = tpvcList.stream()
                    .filter(x -> x.getCardVoucherInfoID() == coupon.getId())
                    .findFirst()
                    .orElse(null);

            // 如果没有正确生成券码，则还原
            if (coupon.getVCode() == null || coupon.getVCode().trim().isEmpty()) {
                SendCouponModel failModel = failRestoreBase(sendUserInfo, coupon, cvr, tpvc,
                        ApiClientCode.CouponGeneralVCodeFail, couponPicmidMap, null, claimDay,
                        hasEPEDCounter(coupon, couponPicmidMap, putInByID), true);
                failureList.add(failModel);
                continue;
            }

            // 保存券数据（VCode 已在实体上，一次插入即可）
            boolean createCouponResult = createCoupon(coupon, sendUserInfo, cvr, tpvc, nowTime,
                    failureList, couponPicmidMap, claimDay,
                    hasEPEDCounter(coupon, couponPicmidMap, putInByID));
            if (!createCouponResult) {
                continue;
            }
            cviListSuccess.add(coupon);

            // 组装发券成功结果
            SendCouponModel successModel = CardVoucherCommonMapping.INSTANCE.toSendCouponModel(sendUserInfo);
            successModel.setNodeID(coupon.getSendNodeId());
            successModel.setCode(ApiClientCode.Success.getCode());
            successModel.setCodeMsg(ApiClientCode.Success.getDesc());
            successModel.setOverdueTime(coupon.getOverdueTime());
            successModel.setEnableTime(coupon.getEnableTime());
            successModel.setVCode(coupon.getVCode());
            successModel.setCviid(coupon.getId());
            successModel.setCvrid(coupon.getCardVoucherRuleID());
            successModel.setPicmid(couponPicmidMap.getOrDefault(coupon, 0L));
            successModel.setRuleNo(cvr != null ? cvr.getRuleNo() : null);
            successModel.setShowType(cvr != null ? cvr.getShowType() : null);
            successList.add(successModel);
        }
    }

    // ==================== 创建并保存券数据 ====================

    /**
     * 保存券数据 + 新增附属模板V2
     */
    private boolean createCoupon(CardVoucherInfoV2 coupon, SendCoupon_UserInfo item,
                                 CardVoucherRuleV2 cvr, ThirdPartyVCode tpvc,
                                 LocalDateTime nowTime, List<SendCouponModel> failureList,
                                 Map<CardVoucherInfoV2, Long> couponPicmidMap, long claimDay,
                                 boolean restoreEPED) {
        boolean couponInserted = false;
        try {
            // 新增券（VCode 已在实体上）
            cardVoucherInfoV2Repository.add(coupon);
            couponInserted = true;
            // 新增券对应的附属模板V2信息
            addCouponAffiliateV2(cvr, coupon.getId(), nowTime,
                    CardVoucherCommonMapping.INSTANCE.toRemarkNode(item.getRemarkNodeList()));
            return true;
        } catch (Exception ex) {
            ApiClientCode failCode = ApiClientCode.SaveCouponFail;
            CardVoucherInfoV2 existsCoupon = null;
            boolean releaseResources = true;
            if (couponInserted) {
                releaseResources = abandonedCoupon(List.of(coupon.getId()));
            } else {
                Long userID = item.getUserID();
                try {
                    item.setUserID(userID == null ? 0L : userID);
                    try {
                        existsCoupon = cardVoucherInfoV2Repository.checkSend(item);
                        if (existsCoupon != null) {
                            failCode = ApiClientCode.CouponReceive;
                        }
                    } catch (RuntimeException lookupException) {
                        logger.error("发券失败后查重异常，TraceID: {}", item.getTraceID(), lookupException);
                    }
                } finally {
                    item.setUserID(userID);
                }
            }
            failureList.add(failRestoreBase(item, coupon, cvr, tpvc, failCode,
                    couponPicmidMap, existsCoupon, claimDay, restoreEPED, releaseResources));
            return false;
        }
    }

    // ==================== 失败还原基本信息 ====================

    /**
     * 失败还原：还原库存 + 还原第三方券码
     */
    private SendCouponModel failRestoreBase(SendCoupon_UserInfo item,
                                            CardVoucherInfoV2 coupon, CardVoucherRuleV2 cvr,
                                            ThirdPartyVCode tpvc, ApiClientCode failCode,
                                            Map<CardVoucherInfoV2, Long> couponPicmidMap,
                                            CardVoucherInfoV2 existsCoupon, long claimDay,
                                            boolean restoreEPED, boolean releaseResources) {
        Long picmid = coupon == null ? null : couponPicmidMap.get(coupon);
        if (releaseResources) {
            // 第三方券码还原
            restoreThirdVCode(cvr != null && cvr.getIsThirdVCode(), tpvc);
            // 库存还原（在 CardVoucherRuleV2 上 +1）
            if (cvr != null) {
                runCompensation(() -> cardVoucherRuleV2Repository.operatingStoreCount(cvr.getId(), 1));
            }
            restoreGetCount(coupon == null ? null : coupon.getUserID(), picmid,
                    true, true, restoreEPED, claimDay);
        } else {
            logger.error("券作废失败，跳过资源释放，CVIID: {}", coupon == null ? null : coupon.getId());
        }

        SendCouponModel model;
        if (failCode == ApiClientCode.CouponReceive && existsCoupon != null) {
            // 已经领取过
            model = getCouponReceiveModel(existsCoupon, cvr,
                    existsCoupon.getTraceID(), existsCoupon.getBussinessID(),
                    picmid == null ? 0L : picmid, existsCoupon.getSendNodeId());
        } else {
            // 常规错误
            model = CardVoucherCommonMapping.INSTANCE.toSendCouponModel(item);
            model.setCode(failCode.getCode());
            model.setCodeMsg(failCode.getDesc());
            model.setPicmid(picmid == null ? 0L : picmid);
        }
        return model;
    }

    // ==================== 做退券处理 ====================

    /**
     * 做退券处理（全部成功模式下有失败则退已成功的券）
     */
    private APIResponse<List<SendCouponModel>> failBack(SendCouponParam param, List<CardVoucherInfoV2> cviListSuccess,
                                                        List<SendCouponModel> failureList,
                                                        Map<CardVoucherInfoV2, Long> couponPicmidMap,
                                                        long claimDay,
                                                        Map<Long, PutInCouponManage> putInByID) {
        APIResponse<List<SendCouponModel>> response = new APIResponse<>();

        if (!Boolean.TRUE.equals(param.getAllSuccess()) || failureList.isEmpty()) {
            return response;
        }

        List<Long> cviIDList = cviListSuccess.stream()
                .map(CardVoucherInfoV2::getId)
                .collect(Collectors.toList());

        if (!cviIDList.isEmpty()) {
            // 废弃已成功的券
            if (!abandonedCoupon(cviIDList)) {
                logger.error("批量券作废失败，跳过全部资源释放，CVIID: {}", cviIDList);
                response.setCode(ApiClientCode.PartOfTheSuccessOfTheFailure.getCode());
                response.setMessage(ApiClientCode.PartOfTheSuccessOfTheFailure.getDesc()
                        + "【有部分券未发放成功，导致整体发券失败了】");
                response.setData(failureList);
                return response;
            }
            // 恢复已使用的第三方券码
            runCompensation(() -> thirdPartyVCodeRepository.restoreVCode(cviIDList));
        }

        // 库存还原：按 cardVoucherRuleID 分组
        Map<Long, List<CardVoucherInfoV2>> cvrDict = cviListSuccess.stream()
                .collect(Collectors.groupingBy(CardVoucherInfoV2::getCardVoucherRuleID));
        for (Map.Entry<Long, List<CardVoucherInfoV2>> entry : cvrDict.entrySet()) {
            //库存还原
            runCompensation(() -> cardVoucherRuleV2Repository.operatingStoreCount(
                    entry.getKey(), entry.getValue().size()));
        }

        // 【每日领取统计还原】、【每人领取统计还原】、【每人每日领取统计还原】
        for (CardVoucherInfoV2 cviSuccess : cviListSuccess) {
            restoreGetCount(cviSuccess.getUserID(), couponPicmidMap.get(cviSuccess),
                    true, true, hasEPEDCounter(cviSuccess, couponPicmidMap, putInByID), claimDay);
        }

        response.setCode(ApiClientCode.PartOfTheSuccessOfTheFailure.getCode());
        response.setMessage(ApiClientCode.PartOfTheSuccessOfTheFailure.getDesc()
                + "【有部分券未发放成功，导致整体发券失败了】");
        response.setData(failureList);
        return response;
    }

    // ==================== 发券时的领取限制验证 ====================

    /**
     * 发券时的领取限制验证
     *
     * @param picm        投放实体
     * @param item        发券接口入参中的要发放券信息的入参实体
     * @param failureList 发放失败的券信息集合
     * @return true：无需暂停，false：要暂停
     */
    private boolean maxGetInfiniteCheck(PutInCouponManage picm, SendCoupon_UserInfo item,
                                        List<SendCouponModel> failureList, long claimDay) {
        long userID = item.getUserID() == null ? 0L : item.getUserID();
        long picmid = picm.getId();
        boolean edAcquired = false;
        boolean epAcquired = false;
        boolean epedAcquired = false;
        try {
        // 每日领取限制验证
        // 判断是否开启了每日无限领取
        if (!Boolean.TRUE.equals(picm.isEDMaxGetInfinite())) {
            // 当未开启每日无限领取时，判断后台设置的每日最多领取数量是否有值
            if (picm.getEdMaxGet() <= 0) {
                SendCouponModel model = CardVoucherCommonMapping.INSTANCE.toSendCouponModel(item);
                model.setPicmid(picmid);
                model.setCode(ApiClientCode.UpdateEDGetFailure.getCode());
                model.setCodeMsg(ApiClientCode.UpdateEDGetFailure.getDesc() + "【后台设置的每日最多领取数量为0】");
                failureList.add(model);
                return false;
            }
        }
        // 增加券模板的当日领取数量
        EDGetCouponRecord edgcr = edGetCouponRecordRepository.updateGetCount(picm.getId(), picm.getEdMaxGet(),
                claimDay, Boolean.TRUE.equals(picm.isEDMaxGetInfinite()));
        if (edgcr == null) {
            SendCouponModel model = CardVoucherCommonMapping.INSTANCE.toSendCouponModel(item);
            model.setPicmid(picmid);
            model.setCode(ApiClientCode.EDGetInventoryShortage.getCode());
            model.setCodeMsg(ApiClientCode.EDGetInventoryShortage.getDesc());
            failureList.add(model);
            return false;
        }
        edAcquired = true;

        // 每人领取限制验证
        if (!Boolean.TRUE.equals(picm.isEPMaxGetInfinite())) {
            // 当未开启每人无限领取时，判断后台设置的每人最多领取数量是否有值
            if (picm.getEpMaxGet() <= 0) {
                restoreGetCount(userID, picmid, true, false, false, claimDay);
                edAcquired = false;
                SendCouponModel model = CardVoucherCommonMapping.INSTANCE.toSendCouponModel(item);
                model.setPicmid(picmid);
                model.setCode(ApiClientCode.UpdateEPGetFailure.getCode());
                model.setCodeMsg(ApiClientCode.UpdateEPGetFailure.getDesc() + "【后台设置的每人最多领取数量为0】");
                failureList.add(model);
                return false;
            }
        }
        // 增加券模板的每人领取数量
        UserGetCouponRecord ugcr = userGetCouponRecordRepository.updateUserGetCount(
                userID, picmid, picm.getEpMaxGet(),
                Boolean.TRUE.equals(picm.isEPMaxGetInfinite()));
        if (ugcr == null) {
            // 回滚每日领取数量
            restoreGetCount(userID, picmid, true, false, false, claimDay);
            edAcquired = false;
            SendCouponModel model = CardVoucherCommonMapping.INSTANCE.toSendCouponModel(item);
            model.setPicmid(picmid);
            model.setCode(ApiClientCode.UserGetInventoryShortage.getCode());
            model.setCodeMsg(ApiClientCode.UserGetInventoryShortage.getDesc());
            failureList.add(model);
            return false;
        }
        epAcquired = true;

        // 每人每日领取限制
        // 当未开启每人无限领取时，判断后台设置的每人最多领取数量是否有值
        if (picm.getIsEPEDMaxGetInfinite() != null) { // 兼容老数据和老的操作
            if (!picm.getIsEPEDMaxGetInfinite() && picm.getEpedMaxGet() <= 0) {
                restoreGetCount(userID, picmid, true, true, false, claimDay);
                edAcquired = false;
                epAcquired = false;
                SendCouponModel model = CardVoucherCommonMapping.INSTANCE.toSendCouponModel(item);
                model.setPicmid(picmid);
                model.setCode(ApiClientCode.UpdateEPEDGetFailure.getCode());
                model.setCodeMsg(ApiClientCode.UpdateEPEDGetFailure.getDesc() + "【后台设置的每人每日最多领取数量为0】");
                failureList.add(model);
                return false;
            }
            // 增加券模板的每人每日领取数量
            UserEDGetCouponRecord userEDGet = userEDGetCouponRecordRepository.addGetCount(
                    picmid, userID, claimDay,
                    picm.getEpedMaxGet(), picm.getIsEPEDMaxGetInfinite());
            if (userEDGet == null) {
                // 回滚每日领取数量和每人领取数量
                restoreGetCount(userID, picmid, true, true, false, claimDay);
                edAcquired = false;
                epAcquired = false;

                SendCouponModel model = CardVoucherCommonMapping.INSTANCE.toSendCouponModel(item);
                model.setPicmid(picmid);
                model.setCode(ApiClientCode.UserEDGetInventoryShortage.getCode());
                model.setCodeMsg(ApiClientCode.UserEDGetInventoryShortage.getDesc());
                failureList.add(model);
                return false;
            }
            epedAcquired = true;
        }

        return true;
        } catch (RuntimeException ex) {
            logger.error("领取限制计数异常，PICMID: {}", picmid, ex);
            restoreGetCount(userID, picmid, edAcquired, epAcquired, epedAcquired, claimDay);
            SendCouponModel model = CardVoucherCommonMapping.INSTANCE.toSendCouponModel(item);
            model.setPicmid(picmid);
            model.setCode(ApiClientCode.Failure.getCode());
            model.setCodeMsg(ApiClientCode.Failure.getDesc());
            failureList.add(model);
            return false;
        }
    }

    // ==================== 领取数量还原 ====================

    /**
     * 领取数量还原（【每日领取数量还原】和【每人领取数量还原】）
     *
     * @param userID        用户ID
     * @param picmID        投放ID
     * @param restoreEDGC   是否需要回滚每日领取数量
     * @param restoreUGCR   是否需要回滚每人领取数量
     * @param restoreUGEDGC 是否需要回滚每人每日领取数量
     */
    private void restoreGetCount(Long userID, Long picmID,
                                 boolean restoreEDGC, boolean restoreUGCR, boolean restoreUGEDGC,
                                 long claimDay) {
        if (picmID == null || picmID <= 0) {
            return;
        }
        long normalizedUserID = userID == null ? 0L : userID;
        // 每日领取数量还原、每人领取数量还原和每人每日领取数量还原
        if (restoreEDGC) {
            // 回滚每日领取数量
            // 不判断 picm.IsEDMaxGetInfinite 是因为即使开启了无限领取，也会在领取时增加领取数量
            runCompensation(() -> edGetCouponRecordRepository.restoreCount(picmID, claimDay));
        }

        if (restoreUGCR) {
            // 回滚每人领取数量
            // 同上
            runCompensation(() -> userGetCouponRecordRepository.restoreCount(picmID, normalizedUserID, 1));
        }

        if (restoreUGEDGC) {
            // 回滚每人每日领取数量
            // 同上
            runCompensation(() -> userEDGetCouponRecordRepository.reduceGetCount(
                    picmID, normalizedUserID, claimDay, 1));
        }
    }

    // ==================== 废弃已成功的券 ====================

    /**
     * 废弃已成功的券
     */
    private boolean abandonedCoupon(List<Long> cviIDList) {
        try {
            cardVoucherInfoV2Repository.abandoned(cviIDList);
        } catch (RuntimeException ex) {
            logger.error("券作废失败，补偿未完成，CVIID: {}", cviIDList, ex);
            return false;
        }

        SendAbandonedTask saTask = new SendAbandonedTask();
        saTask.setCouponIDList(cviIDList);
        saTask.setCreateTime(LocalDateTime.now());
        runCompensation(() -> sendAbandonedTaskRepository.add(saTask));
        return true;
    }

    // ==================== 第三方券码还原 ====================

    /**
     * 第三方券码还原
     */
    private void restoreThirdVCode(boolean isThirdVCode, ThirdPartyVCode tpvc) {
        if (isThirdVCode && tpvc != null) {
            runCompensation(() -> thirdPartyVCodeRepository.restoreVCode(tpvc.getId()));
        }
    }

    private void runCompensation(Runnable compensation) {
        try {
            compensation.run();
        } catch (RuntimeException ex) {
            logger.error("发券补偿失败", ex);
        }
    }

    private boolean hasEPEDCounter(CardVoucherInfoV2 coupon,
                                   Map<CardVoucherInfoV2, Long> couponPicmidMap,
                                   Map<Long, PutInCouponManage> putInByID) {
        PutInCouponManage putIn = putInByID.get(couponPicmidMap.get(coupon));
        return putIn != null && putIn.getIsEPEDMaxGetInfinite() != null;
    }

    // ==================== 将发放成功的券状态修改为已领取 ====================

    /**
     * 将发放成功的券状态修改为已领取
     */
    private void receiveCVI(SendCouponParam param, List<CardVoucherInfoV2> cviListSuccess) {
        if (cviListSuccess == null || cviListSuccess.isEmpty()) {
            return;
        }
        if (Boolean.TRUE.equals(param.getAllSuccess())
                && param.getReceiveState() == ReceiveState.Receive.getCode()) {
            List<Long> cviIDList = cviListSuccess.stream()
                    .map(CardVoucherInfoV2::getId)
                    .collect(Collectors.toList());
            cardVoucherInfoV2Repository.updateReceiveState(cviIDList, param.getReceiveState());
        }
    }

    // ==================== 将发放成功的卡券保存到卡券待过期任务表中 ====================

    /**
     * 将发放成功的卡券保存到卡券待过期任务表中
     *
     * @param cviList 发放成功的卡券集合
     */
    private void addCouponExpireTask(List<CardVoucherInfoV2> cviList) {
        if (cviList == null || cviList.isEmpty()) {
            return;
        }

        List<CouponExpireTask> couponExpireTasks = new ArrayList<>();
        for (CardVoucherInfoV2 cvi : cviList) {
            CouponExpireTask task = new CouponExpireTask();
            task.setNodeID(cvi.getSendNodeId());
            task.setCviiD(cvi.getId());
            task.setOverdueTime(cvi.getOverdueTime());
            task.setPicid(cvi.getPutInChannelID());
            task.setOverdueTimeFormat(Integer.parseInt(
                    cvi.getOverdueTime().format(java.time.format.DateTimeFormatter.ofPattern("yyyyMMdd"))));
            couponExpireTasks.add(task);
        }

        if (couponExpireTasks.isEmpty()) {
            return;
        }
        couponExpireTaskRepository.addBatch(couponExpireTasks);
    }

    // ==================== 添加券附属模板信息表数据 ====================

    /**
     * 新增券附属模板V2信息
     */
    private CouponAffiliateV2 addCouponAffiliateV2(CardVoucherRuleV2 cvr, Long couponID,
                                                   LocalDateTime nowTime, List<RemarkNode> remarkNodeList) {
        CouponAffiliateV2 affiliate = CardVoucherRuleMapping.INSTANCE.toCouponAffiliateV2(cvr);
        affiliate.setCouponID(couponID);
        affiliate.setPlatformCouponID(couponID);
        affiliate.setPlatformType(CouponBusiness.PLATFORMTYPE_VALUE);
        affiliate.setCouponCenterRuleID(cvr.getId());
        affiliate.setCouponCenterRuleNo(cvr.getRuleNo());
        affiliate.setPlatformRuleID(cvr != null ? cvr.getId() : 0);
        affiliate.setPlatformRuleNo(cvr != null ? cvr.getRuleNo() : null);
        affiliate.setCreateTime(nowTime);
        affiliate.setUpdateTime(nowTime);

        // 备用字段拼接
        affiliateJoinRemarkNode(affiliate, remarkNodeList);

        couponAffiliateV2Repository.insert(affiliate);
        return affiliate;
    }

    /**
     * 券附属信息拼接备用字段
     */
    private void affiliateJoinRemarkNode(CouponAffiliateV2 affiliate, List<RemarkNode> remarkNodeList) {
        if (remarkNodeList == null || remarkNodeList.isEmpty()) {
            return;
        }
        affiliate.setRemark1(getRemark(remarkNodeList, 0));
        affiliate.setRemark2(getRemark(remarkNodeList, 1));
        affiliate.setRemark3(getRemark(remarkNodeList, 2));
        affiliate.setRemark4(getRemark(remarkNodeList, 3));
    }

    /**
     * 备用字段转换
     */
    private RemarkNode getRemark(List<RemarkNode> remarkNodeList, int index) {
        if (remarkNodeList.size() < (index + 1)) {
            return null;
        }
        return remarkNodeList.get(index);
    }

    // ==================== 发券接口传入数据与数据库中实际数据对比验证 ====================

    /**
     * 发券接口传入数据与数据库中实际数据对比验证
     */
    private APIResponse<List<SendCouponModel>> sendDataComparison(SendCouponParam param,
                                                                   List<CardVoucherRuleV2> cvrList,
                                                                   Map<Long, PutInCouponManage> putInByID,
                                                                   LocalDateTime nowTime) {
        APIResponse<List<SendCouponModel>> response = new APIResponse<>();

        for (SendCoupon_UserInfo item : param.getUserList()) {
            CardVoucherRuleV2 cvr = matchCVR(item, cvrList, putInByID);
            if (cvr == null) {
                response.setCode(ApiClientCode.DataError.getCode());
                response.setMessage(String.format("%s【券模板数据不存在或者状态异常】",
                        ApiClientCode.DataError.getDesc()));
                return response;
            }

            PutInCouponManage putIn = isBlank(item.getRuleNo()) ? putInByID.get(item.getPicmid()) : null;
            if (putIn == null && (isBlank(item.getThirdPartyID())
                    || isBlank(item.getThirdPartyName()) || isBlank(item.getThirdPartyItemID()))) {
                response.setCode(ApiClientCode.ParamError.getCode());
                response.setMessage(ApiClientCode.ParamError.getDesc() + "【RuleNo发券必须传第三方渠道信息】");
                return response;
            }
            if (putIn != null && putIn.getNodeID() <= 0) {
                response.setCode(ApiClientCode.DataError.getCode());
                response.setMessage(ApiClientCode.DataError.getDesc() + "【投放节点数据有问题】");
                return response;
            }

            // 券模板状态校验：仅"已激活"的模板可发放
            if (cvr.getRuleStatus() != RuleStatus.Active.getCode()) {
                response.setCode(ApiClientCode.DataError.getCode());
                response.setMessage(String.format("%s【券模板(%s)状态不可发放】",
                        ApiClientCode.DataError.getDesc(), cvr.getRuleNo()));
                return response;
            }

            // 券模板有效期校验：当前时间必须在 [validStartTime, validEndTime] 区间内
            if ((cvr.getValidStartTime() != null && nowTime.isBefore(cvr.getValidStartTime()))
                    || (cvr.getValidEndTime() != null && nowTime.isAfter(cvr.getValidEndTime()))) {
                response.setCode(ApiClientCode.DataError.getCode());
                response.setMessage(String.format("%s【券模板(%s)不在有效期内】",
                        ApiClientCode.DataError.getDesc(), cvr.getRuleNo()));
                return response;
            }

            // "入场券"券类型校验
            if (cvr.getType() == CardVoucherType.EntranceVoucher.getCode()) {
                if (item.getEntranceVoucherInfo() != null && item.getEntranceVoucherInfo().length() > 200) {
                    response.setCode(ApiClientCode.ParamError.getCode());
                    response.setMessage(String.format("%s【TraceID:%s，场次信息描述不能多于 200 个字符】",
                            ApiClientCode.ParamError.getDesc(), item.getTraceID()));
                    return response;
                }
            }

            // 券模板有效期做数据检查
            if (cvr.getIndateType() == IndateType.Empty.getCode()) {
                if (item.getEnableTimeC() == null || item.getOverdueTimeC() == null) {
                    response.setCode(ApiClientCode.ParamError.getCode());
                    response.setMessage(String.format("%s【TraceID:%s 属于\"入场券\"类型，必须要传入发送券的启用时间和过期时间】",
                            ApiClientCode.ParamError.getDesc(), item.getTraceID()));
                    return response;
                }
                if (!item.getOverdueTimeC().isAfter(nowTime)) {
                    response.setCode(ApiClientCode.ParamError.getCode());
                    response.setMessage(String.format("%s【TraceID:%s，过期时间必须要大于当前时间】",
                            ApiClientCode.ParamError.getDesc(), item.getTraceID()));
                    return response;
                }
                if (!item.getOverdueTimeC().isAfter(item.getEnableTimeC())) {
                    response.setCode(ApiClientCode.ParamError.getCode());
                    response.setMessage(String.format("%s【TraceID:%s，过期时间必须要大于启用时间】",
                            ApiClientCode.ParamError.getDesc(), item.getTraceID()));
                    return response;
                }
                if (item.getOverdueTimeC().isAfter(nowTime.plusYears(3))) {
                    response.setCode(ApiClientCode.ParamError.getCode());
                    response.setMessage(String.format("%s【TraceID:%s，请将过期时间缩短为距离当前时间三年以内】",
                            ApiClientCode.ParamError.getDesc(), item.getTraceID()));
                    return response;
                }
            }
        }

        return response;
    }

    private boolean isBlank(String value) {
        return value == null || value.trim().isEmpty();
    }

    // ==================== 发券成功后续流程补全任务保存 ====================

    /**
     * 发券成功后续流程补全任务保存
     */
    private void saveSendFollowUp(List<CardVoucherInfoV2> cviListSuccess, SendCouponParam param) {
        if (cviListSuccess == null || cviListSuccess.isEmpty()) {
            return;
        }

        List<Long> couponIDList = cviListSuccess.stream()
                .map(CardVoucherInfoV2::getId)
                .collect(Collectors.toList());

        SendCouponFollowUpTask task = new SendCouponFollowUpTask();
        task.setChangeChannel(param.getChangeChannel());
        task.setChangePlatform(param.getChangePlatform());
        task.setChangePeople(param.getChangePeople());
        task.setChangePeopleID(param.getChangePeopleID());
        task.setCouponIDList(couponIDList);

        sendCouponFollowUpTaskRepository.add(task);
    }
}
