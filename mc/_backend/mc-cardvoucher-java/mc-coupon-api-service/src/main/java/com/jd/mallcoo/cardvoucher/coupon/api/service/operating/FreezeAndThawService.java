package com.jd.mallcoo.cardvoucher.coupon.api.service.operating;

import com.jd.mallcoo.cardvoucher.clientcode.enums.APIClientCode;
import com.jd.mallcoo.cardvoucher.contract.APIResponse;
import com.jd.mallcoo.cardvoucher.coupon.api.repository.record.CardVoucherInfoV2Repository;
import com.jd.mallcoo.cardvoucher.coupon.api.repository.record.CouponLifeCycleRepository;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.param.FreezeAndThawParam;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.param.FreezeAndThawV2Param;
import com.jd.mallcoo.cardvoucher.dto.v2.operatingcoupon.entity.FreezeAndThawV2Out;
import com.jd.mallcoo.cardvoucher.dto.v2.operatingcoupon.model.FreezeAndThawV2Model;
import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfoV2;
import com.jd.mallcoo.cardvoucher.entity.info.CouponLifeCycle;
import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangeChannelV2;
import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangeType;
import com.jd.mallcoo.cardvoucher.enums.Basic.CouponChangePlatformV2;
import com.jd.mallcoo.cardvoucher.enums.State;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Slf4j
@Service
public class FreezeAndThawService {

    @Autowired
    private CardVoucherInfoV2Repository cardVoucherInfoV2Repository;

    @Autowired
    private CouponLifeCycleRepository couponLifeCycleRepository;

    public APIResponse<FreezeAndThawV2Model> freezeAndThawAllSuccess(FreezeAndThawParam param) {
        return freezeAndThawConduct(
                param.getNodeID(), param.getUserID(), param.getBussinessID(), param.getCouponID(),
                param.getIsFreeze(), param.getChangeChannel(), param.getChangePlatform(),
                param.getChangePeopleID(), param.getChangePeople(), true);
    }

    public APIResponse<FreezeAndThawV2Model> freezeAndThaw(FreezeAndThawV2Param param) {
        return freezeAndThawConduct(
                param.getNodeID(), param.getUserID(), param.getBussinessID(), param.getCouponID(),
                param.getIsFreeze(), param.getChangeChannel(), param.getChangePlatform(),
                param.getChangePeopleID(), param.getChangePeople(),
                param.getIsAllSuccess() != null && param.getIsAllSuccess());
    }

    private APIResponse<FreezeAndThawV2Model> freezeAndThawConduct(
            Long nodeID, Long userID, String businessID, Long couponID, Boolean isFreeze,
            int changeChannel, int changePlatform,
            Long changePeopleID, String changePeople, boolean isAllSuccess) {

        if (changeChannel <= 0
                || nodeID == null || nodeID < 1
                || changePlatform <= 0
                || changePeopleID == null || changePeopleID < 1
                || ((businessID == null || businessID.trim().isEmpty()) && (couponID == null || couponID < 1))) {
            return APIResponse.fail(APIClientCode.ParamError.getCode(), APIClientCode.ParamError.getDesc());
        }

        List<CardVoucherInfoV2> cviList = cardVoucherInfoV2Repository.getListForFreezeAndThaw(nodeID, userID, businessID, couponID);
        if (cviList == null || cviList.isEmpty()) {
            return APIResponse.fail(APIClientCode.DataIsNull.getCode(), "券数据不存在");
        }

        boolean freeze = isFreeze != null && isFreeze;
        List<FreezeAndThawV2Out> successList = new ArrayList<>();
        List<FreezeAndThawV2Out> limboList = new ArrayList<>();
        List<FreezeAndThawV2Out> failList = new ArrayList<>();

        for (CardVoucherInfoV2 coupon : cviList) {
            if (isAllSuccess && !failList.isEmpty()) {
                break;
            }

            if (!CardVoucherInfoV2Repository.FREEZE_THAW_USE_STATES.contains(coupon.getUseState())) {
                failList.add(buildOut(coupon, APIClientCode.HasExecpCoupon.getCode(), APIClientCode.HasExecpCoupon.getDesc()));
                continue;
            }

            if ((freeze && coupon.getState() == State.Freezed.getCode())
                    || (!freeze && coupon.getState() == State.Normal.getCode())) {
                limboList.add(buildOut(coupon, APIClientCode.CouponIsFreezeAndThaw.getCode(),
                        String.format(APIClientCode.CouponIsFreezeAndThaw.getDesc(), freeze ? "冻结" : "解冻")));
                continue;
            }

            CardVoucherInfoV2 singleResult = singleFreezeAndThaw(nodeID, coupon.getId(), freeze);
            if (singleResult != null) {
                successList.add(buildOut(singleResult, APIClientCode.Success.getCode(), APIClientCode.Success.getDesc()));
            } else {
                failList.add(buildOut(coupon, APIClientCode.Failure.getCode(), APIClientCode.Failure.getDesc()));
            }
        }

        if (isAllSuccess && !failList.isEmpty()) {
            for (FreezeAndThawV2Out item : successList) {
                singleFreezeAndThaw(nodeID, item.getCouponID(), !freeze);
            }
            FreezeAndThawV2Model model = new FreezeAndThawV2Model();
            model.setIsSuccess(false);
            model.setFreezeAndThawV2List(failList);
            APIResponse<FreezeAndThawV2Model> failResponse = new APIResponse<>();
            failResponse.setCode(APIClientCode.PartOfTheSuccessOfTheFailure.getCode());
            failResponse.setMessage(APIClientCode.PartOfTheSuccessOfTheFailure.getDesc() + "【有部分券未操作成功，导致整体操作失败了】");
            failResponse.setData(model);
            return failResponse;
        }

        if (!successList.isEmpty()) {
            List<CouponLifeCycle> coList = new ArrayList<>();
            for (FreezeAndThawV2Out item : successList) {
                CardVoucherInfoV2 coupon = cviList.stream()
                        .filter(x -> x.getId() == item.getCouponID())
                        .findFirst()
                        .orElse(null);
                if (coupon != null) {
                    CouponLifeCycle lifeCycle = getFAAddLifeCycleEntity(freeze, changeChannel, changePlatform, changePeopleID, changePeople, coupon);
                    coList.add(lifeCycle);
                }
            }
            if (!coList.isEmpty()) {
                couponLifeCycleRepository.insertBatchAsync(coList);
            }
        }

        FreezeAndThawV2Model resultModel = new FreezeAndThawV2Model();
        resultModel.setIsSuccess(true);
        List<FreezeAndThawV2Out> resultList = new ArrayList<>();
        resultList.addAll(limboList);
        resultList.addAll(successList);
        if (!isAllSuccess && !failList.isEmpty()) {
            resultList.addAll(failList);
        }
        resultModel.setFreezeAndThawV2List(resultList);
        return APIResponse.success(resultModel);
    }

    private CardVoucherInfoV2 singleFreezeAndThaw(long nodeID, long couponID, boolean isFreeze) {
        return cardVoucherInfoV2Repository.singleFreezeAndThaw(nodeID, couponID, isFreeze);
    }

    /**
     * 构建冻结/解冻单张券返回项
     *
     * @param coupon  券明细V2
     * @param code    结果码
     * @param message 结果描述
     * @return 返回项
     */
    private FreezeAndThawV2Out buildOut(CardVoucherInfoV2 coupon, int code, String message) {
        FreezeAndThawV2Out out = new FreezeAndThawV2Out();
        out.setCouponID(coupon.getId());
        out.setName(coupon.getName());
        out.setUseState(coupon.getUseState());
        out.setState(coupon.getState());
        out.setVCode(coupon.getVCode());
        out.setCode(code);
        out.setMessage(message);
        return out;
    }

    private CouponLifeCycle getFAAddLifeCycleEntity(boolean isFreeze,
                                                    int changeChannel, int changePlatform,
                                                    long changePeopleID, String changePeople, CardVoucherInfoV2 coupon) {
        CouponLifeCycle lifeCycle = new CouponLifeCycle();
        lifeCycle.setCardVoucherInfoID(coupon.getId());
        lifeCycle.setCardVoucherRuleID(coupon.getCardVoucherRuleID());
        lifeCycle.setChangeChannel(changeChannel);
        lifeCycle.setChangePeople(changePeople);
        lifeCycle.setChangePeopleID(changePeopleID);
        lifeCycle.setChangePlatform(changePlatform);
        lifeCycle.setChangeTime(LocalDateTime.now());
        lifeCycle.setChangeType(isFreeze ? CouponChangeType.Freezed.getCode() : CouponChangeType.Restore.getCode());
        // 操作方节点取自券自身发放方节点（SendNode*）
        lifeCycle.setOperateNodeType(coupon.getSendNodeType());
        lifeCycle.setOperateNodeId(coupon.getSendNodeId());
        lifeCycle.setOperateNodeName(coupon.getSendNodeName());
        lifeCycle.setUserID(coupon.getUserID());
        return lifeCycle;
    }
}
