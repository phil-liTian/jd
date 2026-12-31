package com.jd.mallcoo.crm.business.bonus.center.tactic;

import com.jd.mallcoo.crm.business.BonusBiz;
import com.jd.mallcoo.crm.business.bonus.center.BonusTacticSuper;
import com.jd.mallcoo.crm.code.BizCodeEnum;
import com.jd.mallcoo.crm.code.api.BonusBizCodeEnum;
import com.jd.mallcoo.crm.code.api.MemberCodeEnum;
import com.jd.mallcoo.crm.contract.response.dto.ModifyMemberBonusDTO;
import com.jd.mallcoo.crm.domain.BonusCenterEntity;
import com.jd.mallcoo.crm.domain.BonusUpdateEntity;
import com.jd.mallcoo.crm.enums.AuditStatusEnum;
import com.jd.mallcoo.crm.enums.BonusActionEnum;
import com.jd.mallcoo.crm.pojo.BonusHistoryUser;
import com.jd.mallcoo.crm.repository.*;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.context.annotation.Scope;
import org.springframework.stereotype.Component;

import java.math.BigDecimal;
import java.time.LocalDateTime;


@Component
@Scope("prototype")
public class RollBackTac extends BonusTacticSuper {

    @Autowired
    private BonusConfigRepository bonusConfigRepository;

    @Autowired
    private MemberRepository memberRepository;
    @Autowired
    private BonusHistoryUserRepository bonusHistoryUserRepository;
    @Autowired
    private BonusRepository bonusRepository;
    @Autowired
    private ProjectRepository projectRepository;
    @Autowired
    private BonusBiz bonusBiz;


    @Override
    public BizResult<ModifyMemberBonusDTO> Handling(BonusCenterEntity entity) {
        BizResult<ModifyMemberBonusDTO> res = new BizResult<>(new ModifyMemberBonusDTO());
        res.data.cardTypeId = entity.getCardTypeId();
        var bonusConfig = bonusConfigRepository.GetBonusConfig(entity.getBonusPoolID());
        BonusActionEnum rollBackBonusAction = GetRollBackBonusAction(entity.getBonusAction());
        if (rollBackBonusAction == null) {
            return new BizResult(BizCodeEnum.PARAMS_ERROR.getCode(), "暂不支持该积分动作的积分返还");
        }
        //获取会员
        var member = memberRepository.getNormalMember(entity.getGroupID(), entity.getMemberPoolID(), entity.getUserID());
        if (member == null) {
            return new BizResult(MemberCodeEnum.MEMBER_NOT_EXIST.getCode(), MemberCodeEnum.MEMBER_NOT_EXIST.getDesc());
        }
        //获取积分
        var memberBonus = bonusRepository.getBonus(entity.getGroupID(), entity.getBonusPoolID(), entity.getUserID());
        BonusHistoryUser parentBonusHistory = bonusHistoryUserRepository.getByBonusActionAndRefID(entity.getProjectID(), entity.getBonusAction(), entity.getRollBackRefID());
        if (parentBonusHistory == null || !parentBonusHistory.getUserId().equals(member.getUserId()) || !parentBonusHistory.getMemberId().equals(member.getId())) {
            return new BizResult(BizCodeEnum.PARAMS_ERROR.getCode(), "RollBackRefID未找到");
        }
        if (rollBackBonusAction != BonusActionEnum.COST_RETURN) {
            if (entity.getBonus().compareTo(BigDecimal.ZERO) == 0) {
                entity.setBonus(parentBonusHistory.getRealBonus().negate());
            }
        }

        //积分下限值
        BigDecimal bonusLowerLimit = BigDecimal.ZERO;
        if (bonusConfig != null && bonusConfig.isBonusLowerLimitSwitch()) {
            bonusLowerLimit = BigDecimal.valueOf(bonusConfig.getBonusLowerLimit());
        }
        if (entity.getBonus().compareTo(bonusLowerLimit) == -1) {
            if (memberBonus.getBonus().compareTo(entity.getBonus()) == -1) {
                return new BizResult(BonusBizCodeEnum.BONUS_LESS_ERROR.getCode(), BonusBizCodeEnum.BONUS_LESS_ERROR.getDesc());

            }
        }
        if (entity.getBonus().compareTo(BigDecimal.ZERO) == 1) {
            if (entity.getBonus().compareTo(parentBonusHistory.getRealBonus().negate()) == 1) {
                return new BizResult(BizCodeEnum.PARAMS_ERROR.getCode(), "退还的积分值比原单的积分值高");

            }
        }
        if (entity.getBonus().compareTo(BigDecimal.ZERO) == -1) {
            if (entity.getBonus().negate().compareTo(parentBonusHistory.getRealBonus()) == 1) {
                return new BizResult(BizCodeEnum.PARAMS_ERROR.getCode(), "退还的积分值比原单的积分值高");

            }
        }
        res.data.setCardNO(member.getCardNo());
        res.data.setMobile(member.getMobile());
        //判断是否重复提交
        var boushistory = bonusHistoryUserRepository.getByBonusActionAndRefID(entity.getProjectID(), rollBackBonusAction, entity.getRefId());
        if (boushistory != null) {

            //#region 重复提交返回正确消息，但不走后续逻辑
            //此处逻辑不能作为幂等判断，因为部分RefID相同而查出来的bonusHistory，有可能是因为刷数据导致的重复refId
            res.bizCode = BonusBizCodeEnum.NOT_GOON.getCode();
            res.msg=BonusBizCodeEnum.NOT_GOON.getDesc();
            res.data.setGetBonus(boushistory.getBonus());
            res.data.setBonus(memberBonus.getBonus());
            res.data.setTotalBonus(memberBonus.getTotalBonus());

            //#endregion
            return res;
        }
        StringBuilder sbDesc = new StringBuilder();
        var project = projectRepository.selectById(entity.getProjectID());
        var desc = StringUtils.isEmpty(entity.getReason()) ? rollBackBonusAction.getDesc() : entity.getReason();

        //更改积分
        BonusUpdateEntity result = new BonusUpdateEntity();
        var model = new BonusHistoryUser();
        model.setMemberPoolId(member.getMemberPoolId());
        model.setProjectId(entity.getProjectID());
        model.setPjName(project.getPjName());
        model.setBonusPoolId(project.getBonusPoolId());
        model.setGroupId(project.getGroupId());
        model.setUserId(entity.getUserID());
        model.setRefid(entity.getRefId());
        model.setBonusAction(rollBackBonusAction.getCode());
        model.setActionName(rollBackBonusAction.getDesc());
        model.setBonus(entity.getBonus());
        model.setDesiredBonus(entity.getBonus());
        model.setRealBonus(entity.getBonus());
        model.setBhuDesc(desc);
        model.setBonusTime(entity.getBonusTime());
        model.setUpdateTime(LocalDateTime.now());
        model.setCreaterId(entity.getCreatorID());
        model.setCreater(entity.getCreator());
        model.setUpdaterId(entity.getCreatorID());
        model.setUpdater(entity.getCreator());
        model.setCalculateTime(entity.getBonusTime() != null ? entity.getBonusTime() : model.getUpdateTime());
        model.setChannel1(entity.getChannel1());
        model.setChannel2(entity.getChannel2());
        model.setChannel3(entity.getChannel3());
        model.setReturnBonusHistoryUserId(parentBonusHistory.getId());
        model.setIsReturnBonus(1);
        model.setBusinessSourceId(entity.getBusinessSourceID());
        model.setBusinessSourceData(entity.getBusinessSourceData());
        model.setCardTypeId(entity.getCardTypeId());
        if (bonusConfig != null && bonusConfig.getBonusLimitSetting() == 2) {
            if (res.bizCode == BonusBizCodeEnum.ABOVE_LIMIT.getCode()) {
                model.setAuditStatus(AuditStatusEnum.UNAUDIT.getCode());
                model.setExceedLimitReason(sbDesc.toString());
                model.setRealBonus(BigDecimal.ZERO);
                res.data.isUpLimit = true;
            }
        }
        result = bonusBiz.UpdateBonus(entity.getUserID(), project.getId(), res.bizCode == BonusBizCodeEnum.ABOVE_LIMIT.getCode() ? BigDecimal.ZERO : entity.getBonus(), desc, entity.getRefId(), BigDecimal.ZERO, entity.getOther(), "", true, entity.getBusinessSourceID(), entity.getBusinessSourceData(), entity.getCardTypeId(), model.getBonusAction());
        if (result.getdStatus() == 1) {
            model.setUseableBonus(result.getBonus());
            model.setMemberId(result.getMemberID());
            model.setCardNo(result.getCardNo());
            model.setMobile(result.getMobile());
            bonusHistoryUserRepository.insert(model);

            //res.data.getBonus = getBonus;
            res.data.bonus = result.getBonus();
            res.data.totalBonus = result.getTotalBonus();

            if (rollBackBonusAction != BonusActionEnum.COST_RETURN) {

                var myRealBonus = parentBonusHistory.getRealBonus().add(entity.getBonus());
                var myIsReturnAccomplish = parentBonusHistory.getIsReturnAccomplish();
                if (myRealBonus.compareTo(BigDecimal.ZERO) == 0) {
                    myIsReturnAccomplish = 1;
                    parentBonusHistory.setBhuDesc(parentBonusHistory.getBhuDesc() + "-已退单");
                }

                parentBonusHistory.setRealBonus(myRealBonus);

                bonusHistoryUserRepository.updateRealBonusAndIsReturnAccAndDesc(parentBonusHistory.getId(), parentBonusHistory.getRealBonus(), myIsReturnAccomplish, parentBonusHistory.getBhuDesc());

                //积分上限历史
                UpdateBonusHistoryLimitReturnBonus(entity.getProjectID(), entity.getUserID(), entity.getBonusAction(), res.bizCode == BonusBizCodeEnum.ABOVE_LIMIT.getCode() ? BigDecimal.ZERO : entity.getBonus(), parentBonusHistory.getBonusTime(), entity.getShopID(), myIsReturnAccomplish);

            }

        }
        res.setMsg(result.getMessage());
        res.setBizCode(result.getdStatus());
        res.data.setGetBonus(entity.getBonus());
        return res;
    }

    private BonusActionEnum GetRollBackBonusAction(BonusActionEnum bonusAction) {
        switch (bonusAction) {
            case COST:
                return BonusActionEnum.COST_RETURN;
            case PROMOTION_REWARD:
                return BonusActionEnum.PROMOTION_REWARD_RETURN;
            case PRODUCT_REDU:
                return BonusActionEnum.PRODUCT_REDU_RETURN;
            case ACTIVITY_REDU:
                return BonusActionEnum.ACTIVITY_REDU_RETURN;
            case MOVIE_TICKET_REDU:
                return BonusActionEnum.MOVIETICKET_REDU_RETURN;
            case PARKFEE_REDU:
                return BonusActionEnum.PARK_FEE_REDU_RETURN;
            case GROUPON_REDU:
                return BonusActionEnum.GROUPON_REDU_RETURN;
            case FULL_GIFT_REDU:
                return BonusActionEnum.FULL_GIFT_REDU_RETURN;
            case RES_BOOKING_SEAT_REDU:
                return BonusActionEnum.RES_BOOKING_SEAT_REDU_RETURN;
            case RES_QUEUE_REDU:
                return BonusActionEnum.RES_QUEUE_REDU_RETURN;
            case PARK_FEEMIANMI_REDU:
                return BonusActionEnum.PARK_FEEMIANMI_REDU_RETURN;
            case TMALL_REDU:
                return BonusActionEnum.TMALL_REDU_RETURN;
            case BOOK_PARKING_REDU:
                return BonusActionEnum.BOOK_PARKING_REDU_RETURN;
            case BOOK_PARKING_EXTEND:
                return BonusActionEnum.BOOK_PARKING_EXTEND_RETURN;
            case MALLCOO_GOLD:
                return BonusActionEnum.MALLCOO_GOLD_RETURN;
            case MALLCOO_GOLD_REDU:
                return BonusActionEnum.MALLCOO_GOLD_REDU_RETURN;
            case GIFT_REDU:
                return BonusActionEnum.GIFT_RETURN;
            case SMARTVEND_REDU:
                return BonusActionEnum.SMARTVEND_REDU_RETURN;
            case GOODS_LEASE_REDU:
                return BonusActionEnum.GOODSLEASE_REDU_RETURN;
            case SMARTVEND_DEDUCTION:
                return BonusActionEnum.SMARTVEND_DEDUCTION_RETURN;
            case ALIPAYPVC:
                return BonusActionEnum.ALIPAYPVC_RETURN;
            case OTHERS:
                return BonusActionEnum.OTHERS;
            case COST_REDE:
                return BonusActionEnum.COST_REDE_RETURN;
            case GAME:
                return BonusActionEnum.GAME_RETURN;
            case GAME_REDU:
                return BonusActionEnum.GAME_REDU_RETURN;
        }
        return null;
    }
}
