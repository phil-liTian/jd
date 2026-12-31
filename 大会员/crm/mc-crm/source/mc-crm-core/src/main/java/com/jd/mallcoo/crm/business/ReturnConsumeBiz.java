package com.jd.mallcoo.crm.business;

import com.jd.mallcoo.crm.business.bonus.center.BonusTacticContext;
import com.jd.mallcoo.crm.business.bonus.center.BonusTacticFactory;
import com.jd.mallcoo.crm.business.bonus.center.BonusTacticSuper;
import com.jd.mallcoo.crm.code.api.ConsumeCodeEnum;
import com.jd.mallcoo.crm.contract.request.ReturnConsumeRequest;
import com.jd.mallcoo.crm.contract.response.dto.ModifyMemberBonusDTO;
import com.jd.mallcoo.crm.domain.BonusCenterEntity;
import com.jd.mallcoo.crm.domain.ReturnConsumeBonusModel;
import com.jd.mallcoo.crm.enums.AuditStatusEnum;
import com.jd.mallcoo.crm.enums.BonusActionEnum;
import com.jd.mallcoo.crm.enums.ReturnChannelTypeEnum;
import com.jd.mallcoo.crm.enums.SyncStateEnum;
import com.jd.mallcoo.crm.pojo.*;
import com.jd.mallcoo.crm.pojo.json.BonusActivityRuleInfo;
import com.jd.mallcoo.crm.repository.BonusHistoryUserRepository;
import com.jd.mallcoo.crm.repository.BonusRepository;
import com.jd.mallcoo.crm.repository.MemberRepository;
import com.jd.mallcoo.crm.repository.ShopRepository;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.math.BigDecimal;
import java.math.RoundingMode;
import java.time.LocalDate;
import java.time.LocalDateTime;
import java.util.List;
import java.util.concurrent.CompletableFuture;
import java.util.concurrent.ExecutorService;

@Service
public class ReturnConsumeBiz {
    @Autowired
    private MemberRepository memberRepository;
    @Autowired
    private BonusRepository bonusRepository;
    @Autowired
    private BonusHistoryUserRepository bonusHistoryUserRepo;
    @Autowired
    private BonusTacticFactory bonusTacticFactory;
    @Autowired
    private BonusTacticContext bonusTacticContext;
    @Autowired
    private ConsumeBiz consumeBiz;
    @Autowired
    private ExecutorService coreThreadPool;
    @Autowired
    private ShopRepository shopRepository;

    public BizResult<ReturnConsumeBonusModel> returnConsumeBonus(Project project, ReturnBonusHistory returnBonusHistory, ReturnBonusRule returnBonusRule,
                                                                 ConsBonusHistory consBonusHistory, Long currentReturnId, ReturnConsumeRequest request) {
        ReturnConsumeBonusModel model = new ReturnConsumeBonusModel();
        BizResult<ReturnConsumeBonusModel> result = new BizResult<>(model);
        boolean aliPay = request.isDifferenceReturn;
        Member member = memberRepository.getNormalMember(project.getGroupId(), project.getMemberPoolId(), returnBonusHistory.getUserId());
        Bonus bonusPOJO = bonusRepository.getBonus(project.getGroupId(), project.getBonusPoolId(), returnBonusHistory.getUserId());
        if (member == null || bonusPOJO == null) {
            return result;
        }

        BigDecimal jsBonus = consBonusHistory.getBonus();
        BigDecimal jsRealBonus = consBonusHistory.getRealBonus();
        if (consBonusHistory.getAuditStatus() == AuditStatusEnum.CLOSED.getCode()) {
            jsBonus = BigDecimal.ZERO;
            jsRealBonus = BigDecimal.ZERO;
        }
        BigDecimal returnAmount = consBonusHistory.getReturnAmount().add(returnBonusHistory.getReturnAmount());
        BigDecimal returnPoints = BigDecimal.ZERO;
        //0元消费退积分,不走计算，直接按0消费积分退还
        if (consBonusHistory.getAmount().compareTo(BigDecimal.ZERO) == 0) {
            //消费获得积分-已退积分=本次需要退的积分
            returnPoints = jsBonus.subtract(consBonusHistory.getReturnBonus());
        }
        //非0元消费按计算逻辑退换
        else {
            //已退金额/总金额*总积分-已退积分=本次需要退的积分
            returnPoints = returnAmount.multiply(jsBonus).divide(consBonusHistory.getAmount(), 10, RoundingMode.HALF_UP).subtract(consBonusHistory.getReturnBonus());
        }
        returnPoints = returnPoints.setScale(0, RoundingMode.DOWN);
        BigDecimal realBonus = returnPoints.add(BigDecimal.ZERO);
        BigDecimal bonusDifference = BigDecimal.ZERO;
        BigDecimal lowerLimitBonus = BigDecimal.ZERO;
        if (returnBonusRule != null) {
            lowerLimitBonus = returnBonusRule.getMinBonus();
        }
        if (returnPoints.compareTo(BigDecimal.ZERO) == 1) {
            if (bonusPOJO.getBonus().subtract(returnPoints).compareTo(lowerLimitBonus) == -1) {
                if (bonusPOJO.getBonus().compareTo(lowerLimitBonus) == -1) {
                    bonusDifference = returnPoints;
                } else {
                    bonusDifference = returnPoints.subtract(bonusPOJO.getBonus().subtract(lowerLimitBonus));
                }
                if (returnBonusHistory.getIsAmountDifference() != 1) {
                    if (aliPay) {
                        model.bonusDifference = bonusDifference;
                        realBonus = bonusPOJO.getBonus().subtract(lowerLimitBonus);
                        if (realBonus.compareTo(BigDecimal.ZERO) == -1) {
                            realBonus = BigDecimal.ZERO;
                        }
                    } else {
                        result.bizCode = ConsumeCodeEnum.NEED_DIFFERENCE.getCode();
                        result.msg = "积分余额不足，请补积分差价";
                        model.bonusDifference = bonusDifference;
                        model.bonusErrMsg = "积分余额不足，请补积分差价";
                        model.bonusSyncState = SyncStateEnum.FAIL;
                        model.consumeBonus = returnPoints;
                        return result;
                    }
                } else {
                    model.bonusDifference = bonusDifference;
                    realBonus = bonusPOJO.getBonus().subtract(lowerLimitBonus);
                    if (realBonus.compareTo(BigDecimal.ZERO) == -1) {
                        realBonus = BigDecimal.ZERO;
                    }
                }
            }
        }
        var bonusHistoryUser = bonusHistoryUserRepo.getByUserIDAndRefIDAndBonusActionAndAuditStatus(consBonusHistory.getProjectId(), consBonusHistory.getUserId(), consBonusHistory.getTradeId(), BonusActionEnum.COST);

        if (!request.onlyCheck) {
            BizResult<ModifyMemberBonusDTO> res = bonusTactic(project, member, bonusPOJO, currentReturnId, realBonus, bonusHistoryUser.getRefid(), request.updatorId, request.updator);
            if (res.bizCode == 1) {
                consBonusHistory.setReturnAmount(returnAmount);
                consBonusHistory.setReturnBonus(consBonusHistory.getReturnBonus().add(returnPoints));
                consBonusHistory.setRealAmount(consBonusHistory.getAmount().subtract(returnAmount));
                consBonusHistory.setRealBonus(consBonusHistory.getRealBonus().subtract(returnPoints));
                //BonusHistoryUser bonusHistoryUser = bonusHistoryUserRepo.selectByRefIdAndBonusAction(project.getId(), member.getUserId(),
                //consBonusHistory.getTradeId(), BonusActionEnum.COST);
                if (bonusHistoryUser != null) {
                    bonusHistoryUser.setRealBonus(bonusHistoryUser.getRealBonus().subtract(returnPoints));
                    bonusHistoryUserRepo.updateRealBonus(bonusHistoryUser.getId(), bonusHistoryUser.getRealBonus());
                }
                if (consBonusHistory.getAuditStatus() == null
                        || consBonusHistory.getAuditStatus() == AuditStatusEnum.NONE.getCode()
                        || consBonusHistory.getAuditStatus() == AuditStatusEnum.VERIFIED.getCode()) {
                    LocalDateTime tradeTime = consBonusHistory.getTradeTime() == null ? consBonusHistory.getCreateTime() : consBonusHistory.getTradeTime();
                    Long shopId = consBonusHistory.getShopId() == null ? 0 : consBonusHistory.getShopId();

                    //释放积分上限历史
                    boolean isLimitDeduct = consBonusHistory.getRealAmount().equals(BigDecimal.ZERO);
                    BonusTacticSuper bonusTacticSuper = bonusTacticFactory.handlerFactory(project.getId(), BonusActionEnum.COST, false, true);
//                    bonusTacticSuper.updateBonusHistoryLimit(project.getBonusPoolId(), project.getGroupId(), project.getId(),
//                            member.getUserId(), BonusActionEnum.COST, returnPoints.multiply(new BigDecimal(-1)), tradeTime, shopId, true, consBonusHistory.getRealBonus().compareTo(BigDecimal.ZERO) == 0);
//
                    var shopItem = shopRepository.getShopById(shopId);

                    //bonusTacticSuper.updateConsBonusLimit_return(project.getId(), member.getUserId(), returnPoints.multiply(new BigDecimal(-1)), returnAmount.multiply(new BigDecimal(-1)), tradeTime, shopItem, consBonusHistory.getRealBonus().compareTo(BigDecimal.ZERO) == 0);

                    BigDecimal finalReturnPoints = returnPoints;

                    CompletableFuture<Boolean> updateBonusHistoryLimit = CompletableFuture.supplyAsync(() -> {
                        return bonusTacticSuper.updateBonusHistoryLimit(project.getBonusPoolId(), project.getGroupId(), project.getId(),
                                member.getUserId(), BonusActionEnum.COST, finalReturnPoints.multiply(new BigDecimal(-1)), tradeTime, shopId, true, consBonusHistory.getRealAmount().compareTo(BigDecimal.ZERO) == 0);
                    }, coreThreadPool);

                    CompletableFuture<Boolean> updateConsBonusLimit_return = CompletableFuture.supplyAsync(() -> {
                        return bonusTacticSuper.updateConsBonusLimit_return(project.getId(), member.getUserId(), finalReturnPoints.multiply(new BigDecimal(-1)), returnBonusHistory.getReturnAmount().multiply(new BigDecimal(-1)), tradeTime, shopItem, consBonusHistory.getRealAmount().compareTo(BigDecimal.ZERO) == 0);
                    }, coreThreadPool);

                    CompletableFuture.allOf(updateBonusHistoryLimit, updateConsBonusLimit_return).join();
                    var updateBonusHistoryLimit1 = updateBonusHistoryLimit.join();
                    var updateConsBonusLimit_return1 = updateConsBonusLimit_return.join();

                    //全部退时，释放消费活动规则参与次数限制
                    if (consBonusHistory.getRealBonus().compareTo(BigDecimal.ZERO) == 0
                            && !CollectionUtils.isEmpty(bonusHistoryUser.getBonusActivityRuleInfoList())) {
                        LocalDate date = consBonusHistory != null && consBonusHistory.getTradeTime() != null ? consBonusHistory.getTradeTime().toLocalDate() : bonusHistoryUser.getBonusTime().toLocalDate();
                        List<BonusActivityRuleInfo> rules = bonusHistoryUser.getBonusActivityRuleInfoList();
                        for (BonusActivityRuleInfo rule : rules) {
                            consumeBiz.removeLimit(bonusHistoryUser.getGroupId(), bonusHistoryUser.getBonusPoolId(), bonusHistoryUser.getUserId(), rule.getmBonusActivityRuleId(), rule.getBonus(), date, rule.getAdditionalBonus(), 1);
                        }
                    }
                }
            } else {
                result.bizCode = res.bizCode;
                result.msg = res.msg;
                result.data.bonusErrMsg = res.msg;
                result.data.bonusSyncState = SyncStateEnum.FAIL;
            }
        }

        result.data.consumeBonus = returnPoints;
        result.data.realBonus = realBonus;
        return result;
    }

    public BizResult<ModifyMemberBonusDTO> bonusTactic(Project project, Member member, Bonus bonus, Long currentReturnId, BigDecimal realBonus, String rollBackRefID, Long updatorId, String updator) {
        BonusTacticSuper bonusTacticSuper = bonusTacticFactory.handlerFactory(project.getId(), BonusActionEnum.COST_RETURN, false, true);
        bonusTacticContext.initTacticSuper(bonusTacticSuper);
        BonusCenterEntity bonusCenterEntity = new BonusCenterEntity();
        bonusCenterEntity.setGroupID(member.getGroupId());
        bonusCenterEntity.setMemberPoolID(member.getMemberPoolId());
        bonusCenterEntity.setProjectID(project.getId());
        bonusCenterEntity.setShopID(0L);
        bonusCenterEntity.setUserID(member.getUserId());
        bonusCenterEntity.setBonusAction(BonusActionEnum.COST);
        bonusCenterEntity.setRefId(currentReturnId.toString());
        bonusCenterEntity.setBonusPoolID(bonus.getBonusPoolId());
        bonusCenterEntity.setBonus(realBonus.multiply(new BigDecimal(-1)));
        bonusCenterEntity.setCost(BigDecimal.ZERO);
        bonusCenterEntity.setTradeSerialNo("");
        bonusCenterEntity.setBonusTime(LocalDateTime.now());
        bonusCenterEntity.setRollBackRefID(rollBackRefID);
        bonusCenterEntity.setCardTypeId(member.getMemberCardConfigId());
        bonusCenterEntity.setCreator(updator);
        bonusCenterEntity.setCreatorID(updatorId);
        BizResult<ModifyMemberBonusDTO> res = bonusTacticContext.bonusTactic(bonusCenterEntity);
        return res;
    }
}
