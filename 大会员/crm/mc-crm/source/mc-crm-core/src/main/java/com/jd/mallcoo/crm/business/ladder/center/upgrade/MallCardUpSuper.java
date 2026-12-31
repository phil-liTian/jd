package com.jd.mallcoo.crm.business.ladder.center.upgrade;

import com.jd.mallcoo.common.core.message.MessageBuilder;
import com.jd.mallcoo.common.core.message.MessageKeeperContext;
import com.jd.mallcoo.crm.business.ladder.center.degrade.MallCardDeSuper;
import com.jd.mallcoo.crm.client.CustomizedApi;
import com.jd.mallcoo.crm.client.vo.GetUpgradeRulesDTO;
import com.jd.mallcoo.crm.client.vo.GetUpgradeRulesRequest;
import com.jd.mallcoo.crm.common.utils.tuple.TupleUtil;
import com.jd.mallcoo.crm.common.utils.tuple.center.ThreeTuple;
import com.jd.mallcoo.crm.contract.response.dto.MallCardUpDeDTO;
import com.jd.mallcoo.crm.domain.GradeConditionUPEntity;
import com.jd.mallcoo.crm.domain.MemberEntity;
import com.jd.mallcoo.crm.enums.*;
import com.jd.mallcoo.crm.message.model.GradeChangeEvent;
import com.jd.mallcoo.crm.pojo.*;
import com.jd.mallcoo.crm.repository.*;
import com.jd.mallcoo.crm.repository.dao.BonusHistoryUserMapper;
import com.jd.mallcoo.crm.repository.dao.GradeRecordMapper;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.mysql.cj.util.StringUtils;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.time.temporal.ChronoUnit;
import java.time.temporal.TemporalAdjusters;
import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

@Component
public class MallCardUpSuper {
    //region 仓储

    @Resource
    private MemberRepository memberRepository;
    @Resource
    private MemberPoolConfigRepository memberPoolConfigRepository;
    @Resource
    private GradeRecordRepository gradeRecordRepository;
    @Resource
    private ConsBonusHistoryRepository consBonusHistoryRepository;
    @Resource
    private BonusHistoryUserMapper bonusHistoryUserMapper;
    @Resource
    private BonusHistoryUserRepository bonusHistoryUserRepository;
    @Resource
    private MemberCardConfigRepository memberCardConfigRepository;
    @Resource
    private GradeRecordMapper gradeRecordMapper;
    @Resource
    private MallCardDeSuper mallCardDeSuper;

    @Autowired
    private CustomizedApi customizedApi;
    @Autowired
    private MessageKeeperContext messageKeeperContext;

    private static final Logger LOGGER = LoggerFactory.getLogger(MallCardUpSuper.class);

    //endregion

    //region 会员卡条件升级运算（积分，消费积分，消费金额）


    /**
     * 会员卡条件升级运算（积分，消费积分，消费金额）
     *
     * @param memberPoolId
     * @param projectId
     * @param mallName
     * @param userId
     * @param currentMemberCardConfigId
     * @param positionMemberCardConfigId
     * @param gradeChangeRuleId
     * @param gradeConditions            *
     * @param isTriggerUp
     * @param mallCard
     * @param orderTime
     * @param calculateTime
     * @param isRecalculate
     * @param islast
     * @param islastRule                 是否最后一条升降级记录
     * @param consumeCreateTime
     * @param consumeBonusId
     * @param gradeRecordList
     * @param triggerMallID
     * @param upgradeMemberCardId        *
     * @return
     */
    public MallCardUpDeDTO mallCardUpByBonus(long memberPoolId, long projectId, String mallName, long userId,
                                             long currentMemberCardConfigId, long positionMemberCardConfigId,
                                             long gradeChangeRuleId,
                                             List<GradeConditionUPEntity> gradeConditions,
//                                             UpGradeTimeConditionEnum upGradeTimeCondition,
//                                             GradeYearConditionEnum gradeYearCondition,
//                                             UpGradeConditionEnum upGradeCondition,
//                                             BigDecimal conditionValue,
                                             boolean isTriggerUp,
                                             MemberEntity mallCard, LocalDateTime orderTime, LocalDateTime calculateTime,
                                             boolean isRecalculate, boolean islast, boolean islastRule, LocalDateTime consumeCreateTime,
                                             Long consumeBonusId, List<GradeRecord> gradeRecordList, long triggerMallID, long upgradeMemberCardId, String strRefId, int businessType, String businessName) {
        MallCardUpDeDTO model = new MallCardUpDeDTO();
        if (mallCard == null) {
            mallCard = memberRepository.getMemberEntityPoolIdAndUserIdNormal(memberPoolId, userId, 0);
        }

        if (mallCard != null) {
            //查询会员池相关设置
            MemberPoolConfig mallcardsetting = memberPoolConfigRepository.selectByMemberPoolId(memberPoolId);
            if (mallcardsetting != null && mallcardsetting.getBizStatus() == BizStatusEnum.NORMAL.getCode()) {

                GradeRecord gradeRecord = null;
                if (isRecalculate) {
                    if (!CollectionUtils.isEmpty(gradeRecordList)) {
                        gradeRecord = gradeRecordList.get(gradeRecordList.size() - 1);
                    }
                } else {
                    gradeRecord = gradeRecordRepository.getGradeRecord(memberPoolId, userId, mallCard.getMemberCardConfigId(), orderTime);
                }


                StringBuffer remark = new StringBuffer();

                //region 注释

                /**
                 LocalDateTime startTime = orderTime;
                 LocalDateTime createEndTime = orderTime;
                 LocalDateTime endTime = orderTime;
                 LocalDateTime bonusConHistoryTime = null;


                 if (upGradeCondition == UpGradeConditionEnum.BONUSGREATER) {
                 BonusHistoryUser bonus = bonusHistoryUserMapper.selectMinBonusHistoryUser(mallCard.getMemberPoolId(), userId, calculateTime);
                 if (bonus != null) {
                 bonusConHistoryTime = bonus.getCalculateTime();
                 }
                 } else {
                 var cons = consBonusHistoryRepository.getUpGradeConsBonusHistory(mallCard.getMemberPoolId(), userId, calculateTime);
                 if (cons != null) {
                 bonusConHistoryTime = cons.getTradeTime();
                 }

                 }


                 //region 时间判断
                 switch (upGradeTimeCondition) {
                 case ALLTIME: {
                 remark.append("无时间条件范围");
                 startTime = mallCard.getCreateTime();
                 if (upGradeCondition == UpGradeConditionEnum.BONUSGREATER) {
                 var minBonus = bonusHistoryUserMapper.selectMinBonusHistoryUser(mallCard.getMemberPoolId(), userId, null);
                 if (minBonus != null && minBonus.getCalculateTime().isBefore(mallCard.getCreateTime())) {
                 startTime = minBonus.getCalculateTime();
                 }
                 } else {
                 ConsBonusHistory minCons = consBonusHistoryRepository.getUpGradeMinConsBonusHistory(mallCard.getMemberPoolId(), userId);
                 if (minCons != null && minCons.getTradeTime().isBefore(mallCard.getCreateTime())) {
                 startTime = minCons.getTradeTime();
                 }
                 }

                 endTime = orderTime;
                 break;
                 }
                 case CURRENTDAY: {
                 remark.append("当天");
                 startTime = calculateTime.toLocalDate().atTime(0, 0, 0);
                 endTime = startTime.plusDays(1).plus(-1, ChronoUnit.MILLIS);
                 break;
                 }
                 case CURRENTMONTH: {
                 remark.append("当月");
                 var myStartTime = calculateTime.toLocalDate().atTime(0, 0, 0);
                 //当月第一天
                 startTime = myStartTime.with((TemporalAdjusters.firstDayOfMonth()));
                 endTime = startTime.plusMonths(1).plus(-1, ChronoUnit.MILLIS);
                 break;
                 }
                 case CURRENTTOTALYEAR: {
                 remark.append("变为当前等级之日起");
                 remark.append(gradeYearCondition.getDesc() + "内");
                 startTime = mallCard.getCreateTime();
                 if (gradeRecord != null) {
                 startTime = gradeRecord.getCreateTime();
                 }
                 //                        if (gradeYearCondition == GradeYearConditionEnum.THREE_MONTH) {
                 //                            endTime = startTime.plusMonths(3);
                 //                        } else if (gradeYearCondition == GradeYearConditionEnum.SIX_MONTH) {
                 //                            endTime = startTime.plusMonths(6);
                 //                        } else if (gradeYearCondition == GradeYearConditionEnum.NINE_MONTH) {
                 //                            endTime = startTime.plusMonths(9);
                 //                        } else {
                 //                            endTime = startTime.plusYears(gradeYearCondition.getCode());
                 //                        }
                 var cycleCalculateTime = currentTotalCycleCalculate(startTime, gradeYearCondition, calculateTime);
                 startTime = cycleCalculateTime.first;
                 endTime = cycleCalculateTime.second.plus(-1, ChronoUnit.MILLIS);

                 if (cycleCalculateTime.third) {
                 if (gradeRecord == null || (gradeRecord != null && gradeRecord.getCardTypeBeforeId() == 0)) {
                 startTime = startTime.plusDays(-30);
                 }
                 }
                 break;
                 }
                 case FISCALYEAR: {
                 remark.append("本财年");

                 var myStartTime = calculateTime.toLocalDate().atTime(0, 0, 0);
                 //月初（1号）
                 LocalDateTime currentTime = myStartTime.plusDays(1 - myStartTime.getDayOfMonth());
                 startTime = currentTime.plusMonths((mallcardsetting.getFiscalStartMonth() - currentTime.getMonth().getValue()));
                 if (startTime.isAfter(calculateTime)) {
                 startTime = startTime.plusYears(-1);
                 }
                 endTime = startTime.plusYears(1).plus(-1, ChronoUnit.MILLIS);
                 break;
                 }
                 case FORTHREEMONTH: {
                 remark.append("连续三个月");
                 if (bonusConHistoryTime != null) {
                 calculateTime = bonusConHistoryTime;
                 }
                 var myStartTime = calculateTime.toLocalDate().atTime(0, 0, 0);
                 startTime = myStartTime.plusDays(1 - calculateTime.getDayOfMonth());
                 startTime = startTime.plusMonths(-2);
                 endTime = startTime.plusMonths(3).plus(-1, ChronoUnit.MILLIS);
                 break;
                 }
                 case RECENTLYONENINETYDAYS: {
                 remark.append("最近90天");
                 if (bonusConHistoryTime != null) {
                 calculateTime = bonusConHistoryTime;
                 }//CalculateTime;
                 var myStartTime = calculateTime.toLocalDate().atTime(0, 0, 0);
                 startTime = myStartTime.plusDays(-89);
                 endTime = myStartTime.plusDays(1).plus(-1, ChronoUnit.MILLIS);
                 break;
                 }
                 case RECENTLYONETHIRTYDAYS: {
                 remark.append("最近30天");
                 if (bonusConHistoryTime != null) {
                 calculateTime = bonusConHistoryTime;
                 }

                 var myStartTime = calculateTime.toLocalDate().atTime(0, 0, 0);
                 startTime = myStartTime.plusDays(-29);
                 endTime = myStartTime.plusDays(1).plus(-1, ChronoUnit.MILLIS);
                 break;
                 }
                 case RECENTLYONEYEAR: {
                 remark.append("最近一年");
                 if (bonusConHistoryTime != null) {
                 calculateTime = bonusConHistoryTime;
                 }
                 var myStartTime = calculateTime.toLocalDate().atTime(0, 0, 0);
                 startTime = myStartTime.plusYears(-1);
                 endTime = myStartTime.plusDays(1).plus(-1, ChronoUnit.MILLIS);
                 break;
                 }
                 case TOTALYEAR: {
                 remark.append("办卡之日起");
                 remark.append(gradeYearCondition.getDesc() + "内");
                 startTime = mallCard.getCreateTime();
                 ////                        if (gradeRecord != null) {
                 ////                            startTime = gradeRecord.getCreateTime();
                 ////                        }
                 //                        if (gradeYearCondition == GradeYearConditionEnum.THREE_MONTH) {
                 //                            endTime = startTime.plusMonths(3);
                 //                        } else if (gradeYearCondition == GradeYearConditionEnum.SIX_MONTH) {
                 //                            endTime = startTime.plusMonths(6);
                 //                        } else if (gradeYearCondition == GradeYearConditionEnum.NINE_MONTH) {
                 //                            endTime = startTime.plusMonths(9);
                 //                        } else {
                 //                            endTime = startTime.plusYears(gradeYearCondition.getCode());
                 //                        }
                 var cycleCalculateTime2 = currentTotalCycleCalculate(startTime, gradeYearCondition, calculateTime);
                 startTime = cycleCalculateTime2.first;
                 endTime = cycleCalculateTime2.second.plus(-1, ChronoUnit.MILLIS);
                 if (cycleCalculateTime2.third) {
                 if (gradeRecord == null || (gradeRecord != null && gradeRecord.getCardTypeBeforeId() == 0)) {
                 startTime = startTime.plusDays(-30);
                 }
                 }
                 break;
                 }
                 default:
                 break;
                 }
                 //endregion


                 BigDecimal bonusTotal = new BigDecimal("0");

                 if (upGradeCondition == UpGradeConditionEnum.BONUSGREATER) {
                 //region 获得积分值大于等于
                 remark.append("获得积分值大于等于");
                 remark.append(conditionValue.longValue());
                 List<BonusHistoryUser> bonusHistoryList = new ArrayList<>();
                 //当前有明确等级时&&变更为当前等级的时间大于正常的统计开始时间
                 if (currentMemberCardConfigId != -1 && gradeRecord != null && gradeRecord.getCreateTime().isAfter(startTime)) {
                 if ((upGradeTimeCondition == UpGradeTimeConditionEnum.CURRENTTOTALYEAR || upGradeTimeCondition == UpGradeTimeConditionEnum.TOTALYEAR) && gradeRecord.getCardTypeBeforeId() == 0) {
                 bonusHistoryList = bonusHistoryUserRepository.getUpgradeBonusHistoryList(mallCard.getMemberPoolId(), userId, startTime, createEndTime);
                 } else {
                 if (upGradeTimeCondition == UpGradeTimeConditionEnum.FISCALYEAR) {
                 bonusHistoryList = bonusHistoryUserRepository.getUpgradeBonusHistoryList(mallCard.getMemberPoolId(), userId, startTime, createEndTime);
                 } else {
                 bonusHistoryList = bonusHistoryUserRepository.getUpgradeBonusHistoryList(mallCard.getMemberPoolId(), userId, gradeRecord.getCreateTime(), createEndTime);
                 }
                 }
                 } else {
                 bonusHistoryList = bonusHistoryUserRepository.getUpgradeBonusHistoryList(mallCard.getMemberPoolId(), userId, startTime, createEndTime);
                 }
                 if (!CollectionUtils.isEmpty(bonusHistoryList)) {
                 LocalDateTime finalStartTime = startTime.plus(-1, ChronoUnit.MILLIS);
                 LocalDateTime finalEndTime = endTime.plus(1, ChronoUnit.MILLIS);
                 bonusHistoryList = bonusHistoryList.stream().filter(f -> f.getCalculateTime().isAfter(finalStartTime) && f.getCalculateTime().isBefore(finalEndTime)).collect(Collectors.toList());
                 }
                 bonusTotal = CollectionUtils.isEmpty(bonusHistoryList) ? new BigDecimal("0") : bonusHistoryList.stream().map(BonusHistoryUser::getRealBonus).reduce(BigDecimal::add).get();
                 //endregion
                 } else if (upGradeCondition == UpGradeConditionEnum.CONSUMEBONUSGREATER) {
                 //region 消费积分大于等于
                 remark.append("消费积分大于等于");
                 remark.append(conditionValue.longValue());
                 List<ConsBonusHistory> consBonusHistoryList = new ArrayList<>();
                 if (currentMemberCardConfigId != -1 && gradeRecord != null && gradeRecord.getCreateTime().isAfter(startTime)) {
                 if ((upGradeTimeCondition == UpGradeTimeConditionEnum.CURRENTTOTALYEAR || upGradeTimeCondition == UpGradeTimeConditionEnum.TOTALYEAR) && gradeRecord.getCardTypeBeforeId() == 0) {
                 consBonusHistoryList = consBonusHistoryRepository.getUpgradeBonusHistoryList(mallCard.getMemberPoolId(), userId, startTime, createEndTime, (long) 0, null);
                 } else {
                 if (upGradeTimeCondition == UpGradeTimeConditionEnum.FISCALYEAR) {
                 consBonusHistoryList = consBonusHistoryRepository.getUpgradeBonusHistoryList(mallCard.getMemberPoolId(), userId, startTime, createEndTime, (long) 0, null);
                 } else {
                 consBonusHistoryList = consBonusHistoryRepository.getUpgradeBonusHistoryList(mallCard.getMemberPoolId(), userId, gradeRecord.getCreateTime(), createEndTime, (long) 0, null);
                 }
                 }
                 } else {
                 consBonusHistoryList = consBonusHistoryRepository.getUpgradeBonusHistoryList(mallCard.getMemberPoolId(), userId, startTime, createEndTime, (long) 0, null);
                 }
                 if (!CollectionUtils.isEmpty(consBonusHistoryList)) {
                 LocalDateTime finalStartTime = startTime.plus(-1, ChronoUnit.MILLIS);
                 LocalDateTime finalEndTime = endTime.plus(1, ChronoUnit.MILLIS);
                 if (!CollectionUtils.isEmpty(shopIds) && shopIds.stream().count() > 0) {
                 consBonusHistoryList = consBonusHistoryList.stream().filter(f -> f.getTradeTime().isAfter(finalStartTime) && f.getTradeTime().isBefore(finalEndTime) && shopIds.contains(f.getShopId())).collect(Collectors.toList());
                 } else {
                 consBonusHistoryList = consBonusHistoryList.stream().filter(f -> f.getTradeTime().isAfter(finalStartTime) && f.getTradeTime().isBefore(finalEndTime)).collect(Collectors.toList());
                 }
                 }
                 bonusTotal = CollectionUtils.isEmpty(consBonusHistoryList) ? new BigDecimal("0") : consBonusHistoryList.stream().map(ConsBonusHistory::getRealBonus).reduce(BigDecimal::add).get();
                 //endregion
                 } else if (upGradeCondition == UpGradeConditionEnum.MONEYGREATER) {
                 //region 消费金额大于等于
                 remark.append("消费金额大于等于");
                 remark.append(conditionValue.longValue());
                 List<ConsBonusHistory> consBonusHistoryList = new ArrayList<>();
                 if (currentMemberCardConfigId != -1 && gradeRecord != null && gradeRecord.getCreateTime().isAfter(startTime)) {
                 if ((upGradeTimeCondition == UpGradeTimeConditionEnum.CURRENTTOTALYEAR || upGradeTimeCondition == UpGradeTimeConditionEnum.TOTALYEAR) && gradeRecord.getCardTypeBeforeId() == 0) {
                 consBonusHistoryList = consBonusHistoryRepository.getUpgradeBonusHistoryList(mallCard.getMemberPoolId(), userId, startTime, createEndTime, null, (long) 0);
                 } else {
                 if (upGradeTimeCondition == UpGradeTimeConditionEnum.FISCALYEAR) {
                 consBonusHistoryList = consBonusHistoryRepository.getUpgradeBonusHistoryList(mallCard.getMemberPoolId(), userId, startTime, createEndTime, null, (long) 0);
                 } else {
                 consBonusHistoryList = consBonusHistoryRepository.getUpgradeBonusHistoryList(mallCard.getMemberPoolId(), userId, gradeRecord.getCreateTime(), createEndTime, null, (long) 0);
                 }
                 }
                 } else {
                 consBonusHistoryList = consBonusHistoryRepository.getUpgradeBonusHistoryList(mallCard.getMemberPoolId(), userId, startTime, createEndTime, null, (long) 0);
                 }
                 if (!CollectionUtils.isEmpty(consBonusHistoryList)) {
                 LocalDateTime finalStartTime = startTime.plus(-1, ChronoUnit.MILLIS);
                 LocalDateTime finalEndTime = endTime.plus(1, ChronoUnit.MILLIS);

                 if (!CollectionUtils.isEmpty(shopIds) && shopIds.stream().count() > 0) {
                 consBonusHistoryList = consBonusHistoryList.stream().filter(f -> f.getTradeTime().isAfter(finalStartTime) && f.getTradeTime().isBefore(finalEndTime) && shopIds.contains(f.getShopId())).collect(Collectors.toList());
                 } else {
                 consBonusHistoryList = consBonusHistoryList.stream().filter(f -> f.getTradeTime().isAfter(finalStartTime) && f.getTradeTime().isBefore(finalEndTime)).collect(Collectors.toList());
                 }
                 }
                 bonusTotal = CollectionUtils.isEmpty(consBonusHistoryList) ? new BigDecimal("0") : consBonusHistoryList.stream().map(ConsBonusHistory::getRealAmount).reduce(BigDecimal::add).get();
                 //endregion
                 }

                 model.setTotalNumber(bonusTotal);*/
                //endregion

                doMemberCalculation(gradeConditions, mallcardsetting, userId, currentMemberCardConfigId, mallCard, orderTime, calculateTime, gradeRecord, remark, false);

                if (!isTriggerUp) {
                    return model;
                }
                var res = addMallCardUpDe(projectId, mallName, gradeChangeRuleId, remark.toString(), memberPoolId, userId, mallCard, gradeConditions, positionMemberCardConfigId, isRecalculate, islast, islastRule, consumeCreateTime, orderTime, calculateTime, consumeBonusId, gradeRecordList, triggerMallID, upgradeMemberCardId, strRefId, businessType, businessName);
                if (res != null) {
                    model.setUp(res.isUp());
                    model.setCardTypeBefore(res.getCardTypeBefore());
                    model.setCardTypeAfter(res.getCardTypeAfter());
                    model.setIsCallUpgradeRules(res.getIsCallUpgradeRules());
                }
                model.setDesc(remark.toString());
            }
        }

        return model;
    }

    public void doMemberCalculation(List<GradeConditionUPEntity> gradeConditions, MemberPoolConfig mallcardsetting,
                                    long userId, long currentMemberCardConfigId, MemberEntity mallCard,
                                    LocalDateTime orderTime, LocalDateTime calculateTime,
                                    GradeRecord gradeRecord,
                                    StringBuffer remark1, boolean isRecalculate) {

        if (CollectionUtils.isEmpty(gradeConditions)) {
            return;
        }
        if (gradeRecord != null) {
            if (gradeRecord.getEndTime() == null) {
                gradeRecord.setEndTime(gradeRecord.getCreateTime());
            }
        }


        int i = 0;
        int total = gradeConditions.size();

        for (GradeConditionUPEntity gradeConditionUPEntity : gradeConditions) {
            i++;
            StringBuffer remark = new StringBuffer();
            UpGradeTimeConditionEnum upGradeTimeCondition = UpGradeTimeConditionEnum.getEnum(gradeConditionUPEntity.getUpgradeTimeCondition());
            GradeYearConditionEnum gradeYearCondition = GradeYearConditionEnum.getEnum(gradeConditionUPEntity.getGradetimeYearCondition());
            UpGradeConditionEnum upGradeCondition = UpGradeConditionEnum.getEnum(gradeConditionUPEntity.getUpgradeCondition());
            BigDecimal conditionValue = gradeConditionUPEntity.getConditionValue();

            LocalDateTime startTime = orderTime;
            LocalDateTime createEndTime = calculateTime; //orderTime;
            LocalDateTime endTime = orderTime;
            LocalDateTime bonusConHistoryTime = null;
            if (!isRecalculate) {
                if (upGradeCondition == UpGradeConditionEnum.BONUSGREATER) {
                    BonusHistoryUser bonus = bonusHistoryUserMapper.selectMinBonusHistoryUser(mallCard.getMemberPoolId(), userId, calculateTime);
                    if (bonus != null) {
                        bonusConHistoryTime = bonus.getCalculateTime();
                    }
                } else {
                    var cons = consBonusHistoryRepository.getUpGradeConsBonusHistory(mallCard.getMemberPoolId(), userId, calculateTime);
                    if (cons != null) {
                        bonusConHistoryTime = cons.getTradeTime();
                    }

                }
            }


            //region 时间判断
            switch (upGradeTimeCondition) {
                case ALLTIME: {
                    remark.append("无时间条件范围");
                    startTime = mallCard.getCreateTime();
                    if (upGradeCondition == UpGradeConditionEnum.BONUSGREATER) {
                        var minBonus = bonusHistoryUserMapper.selectMinBonusHistoryUser(mallCard.getMemberPoolId(), userId, null);
                        if (minBonus != null && minBonus.getCalculateTime().isBefore(mallCard.getCreateTime())) {
                            startTime = minBonus.getCalculateTime();
                        }
                    } else {
                        ConsBonusHistory minCons = consBonusHistoryRepository.getUpGradeMinConsBonusHistory(mallCard.getMemberPoolId(), userId);
                        if (minCons != null && minCons.getTradeTime().isBefore(mallCard.getCreateTime())) {
                            startTime = minCons.getTradeTime();
                        }
                    }

                    endTime = orderTime;
                    break;
                }
                case CURRENTDAY: {
                    remark.append("当天");
                    startTime = calculateTime.toLocalDate().atTime(0, 0, 0);
                    endTime = startTime.plusDays(1).plus(-1, ChronoUnit.MILLIS);
                    break;
                }
                case CURRENTMONTH: {
                    remark.append("当月");
                    var myStartTime = calculateTime.toLocalDate().atTime(0, 0, 0);
                    //当月第一天
                    startTime = myStartTime.with((TemporalAdjusters.firstDayOfMonth()));
                    endTime = startTime.plusMonths(1).plus(-1, ChronoUnit.MILLIS);
                    break;
                }
                case CURRENTTOTALYEAR: {
                    remark.append("变为当前等级之日起");
                    remark.append(gradeYearCondition.getDesc() + "内");
                    startTime = mallCard.getCreateTime();
                    if (gradeRecord != null) {
                        startTime = gradeRecord.getEndTime(); //gradeRecord.getCreateTime();
                    }
                    var cycleCalculateTime = currentTotalCycleCalculate(startTime, gradeYearCondition, calculateTime);
                    startTime = cycleCalculateTime.first;
                    endTime = cycleCalculateTime.second.plus(-1, ChronoUnit.MILLIS);

                    if (cycleCalculateTime.third) {
                        if (gradeRecord == null || (gradeRecord != null && gradeRecord.getCardTypeBeforeId() == 0)) {
                            startTime = startTime.plusDays(-30);
                        }
                    }
                    break;
                }
                case FISCALYEAR: {
                    remark.append("本财年");

                    var myStartTime = calculateTime.toLocalDate().atTime(0, 0, 0);
                    //月初（1号）
                    LocalDateTime currentTime = myStartTime.plusDays(1 - myStartTime.getDayOfMonth());
                    startTime = currentTime.plusMonths((mallcardsetting.getFiscalStartMonth() - currentTime.getMonth().getValue()));
                    if (startTime.isAfter(calculateTime)) {
                        startTime = startTime.plusYears(-1);
                    }
                    endTime = startTime.plusYears(1).plus(-1, ChronoUnit.MILLIS);
                    break;
                }
                case FORTHREEMONTH: {
                    remark.append("连续三个月");
                    if (bonusConHistoryTime != null) {
                        calculateTime = bonusConHistoryTime;
                    }
                    var myStartTime = calculateTime.toLocalDate().atTime(0, 0, 0);
                    startTime = myStartTime.plusDays(1 - calculateTime.getDayOfMonth());
                    startTime = startTime.plusMonths(-2);
                    endTime = startTime.plusMonths(3).plus(-1, ChronoUnit.MILLIS);
                    break;
                }
                case RECENTLYONENINETYDAYS: {
                    remark.append("最近90天");
                    if (bonusConHistoryTime != null) {
                        calculateTime = bonusConHistoryTime;
                    }//CalculateTime;
                    var myStartTime = calculateTime.toLocalDate().atTime(0, 0, 0);
                    startTime = myStartTime.plusDays(-89);
                    endTime = myStartTime.plusDays(1).plus(-1, ChronoUnit.MILLIS);
                    break;
                }
                case RECENTLYONE180DAYS: {
                    remark.append("最近180天");
                    if (bonusConHistoryTime != null) {
                        calculateTime = bonusConHistoryTime;
                    }//CalculateTime;
                    var myStartTime = calculateTime.toLocalDate().atTime(0, 0, 0);
                    startTime = myStartTime.plusDays(-179);
                    endTime = myStartTime.plusDays(1).plus(-1, ChronoUnit.MILLIS);
                    break;
                }
                case RECENTLYONETHIRTYDAYS: {
                    remark.append("最近30天");
                    if (bonusConHistoryTime != null) {
                        calculateTime = bonusConHistoryTime;
                    }

                    var myStartTime = calculateTime.toLocalDate().atTime(0, 0, 0);
                    startTime = myStartTime.plusDays(-29);
                    endTime = myStartTime.plusDays(1).plus(-1, ChronoUnit.MILLIS);
                    break;
                }
                case RECENTLYONEYEAR: {
                    remark.append("最近一年");
                    if (bonusConHistoryTime != null) {
                        calculateTime = bonusConHistoryTime;
                    }
                    var myStartTime = calculateTime.toLocalDate().atTime(0, 0, 0);
                    startTime = myStartTime.plusYears(-1);
                    endTime = myStartTime.plusDays(1).plus(-1, ChronoUnit.MILLIS);
                    break;
                }
                case TOTALYEAR: {
                    remark.append("办卡之日起");
                    remark.append(gradeYearCondition.getDesc() + "内");
                    startTime = mallCard.getCreateTime();
                    var cycleCalculateTime2 = currentTotalCycleCalculate(startTime, gradeYearCondition, calculateTime);
                    startTime = cycleCalculateTime2.first;
                    endTime = cycleCalculateTime2.second.plus
                            (-1, ChronoUnit.MILLIS);
                    if (cycleCalculateTime2.third) {
                        //if (gradeRecord == null || (gradeRecord != null && gradeRecord.getCardTypeBeforeId() == 0)) {
                        startTime = startTime.plusDays(-30);
                        //}
                    }
                    break;
                }
                default:
                    break;
            }
            //endregion

            BigDecimal bonusTotal = new BigDecimal("0");

            if (upGradeCondition == UpGradeConditionEnum.BONUSGREATER) {
                //region 获得积分值大于等于
                remark.append("获得积分值大于等于");
                remark.append(conditionValue.longValue());
                List<BonusHistoryUser> bonusHistoryList = new ArrayList<>();
                //当前有明确等级时&&变更为当前等级的时间大于正常的统计开始时间
                if (currentMemberCardConfigId != -1 && gradeRecord != null && gradeRecord.getCreateTime().isAfter(startTime)) {
                    if ((upGradeTimeCondition == UpGradeTimeConditionEnum.CURRENTTOTALYEAR || upGradeTimeCondition == UpGradeTimeConditionEnum.TOTALYEAR) && gradeRecord.getCardTypeBeforeId() == 0) {
                        bonusHistoryList = bonusHistoryUserRepository.getUpgradeBonusHistoryList(mallCard.getMemberPoolId(), userId, startTime, createEndTime);
                    } else {
                        if (upGradeTimeCondition == UpGradeTimeConditionEnum.FISCALYEAR) {
                            bonusHistoryList = bonusHistoryUserRepository.getUpgradeBonusHistoryList(mallCard.getMemberPoolId(), userId, startTime, createEndTime);
                        } else {
                            //bonusHistoryList = bonusHistoryUserRepository.getUpgradeBonusHistoryList(mallCard.getMemberPoolId(), userId, gradeRecord.getCreateTime(), createEndTime);
                            if (gradeRecord.getIsCreateCard().equals(1)) {
                                bonusHistoryList = bonusHistoryUserRepository.getUpgradeBonusHistoryList(mallCard.getMemberPoolId(), userId, startTime, createEndTime);

                            } else {
                                bonusHistoryList = bonusHistoryUserRepository.getUpgradeBonusHistoryList(mallCard.getMemberPoolId(), userId, gradeRecord.getEndTime(), createEndTime);
                            }
                        }
                    }
                } else {
                    bonusHistoryList = bonusHistoryUserRepository.getUpgradeBonusHistoryList(mallCard.getMemberPoolId(), userId, startTime, createEndTime);
                }
                if (!CollectionUtils.isEmpty(bonusHistoryList)) {
                    LocalDateTime finalStartTime = startTime.plus(-1, ChronoUnit.MILLIS);
                    LocalDateTime finalEndTime = endTime.plus(1, ChronoUnit.MILLIS);
                    bonusHistoryList = bonusHistoryList.stream().filter(f -> f.getCalculateTime().isAfter(finalStartTime) && f.getCalculateTime().isBefore(finalEndTime)).collect(Collectors.toList());
                }
                bonusTotal = CollectionUtils.isEmpty(bonusHistoryList) ? new BigDecimal("0") : bonusHistoryList.stream().map(BonusHistoryUser::getRealBonus).reduce(BigDecimal::add).get();
                //endregion
            } else if (upGradeCondition == UpGradeConditionEnum.CONSUMEBONUSGREATER) {
                //region 消费积分大于等于
                remark.append("消费积分大于等于");
                remark.append(conditionValue.longValue());
                List<ConsBonusHistory> consBonusHistoryList = new ArrayList<>();
                if (currentMemberCardConfigId != -1 && gradeRecord != null && gradeRecord.getCreateTime().isAfter(startTime)) {
                    if ((upGradeTimeCondition == UpGradeTimeConditionEnum.CURRENTTOTALYEAR || upGradeTimeCondition == UpGradeTimeConditionEnum.TOTALYEAR) && gradeRecord.getCardTypeBeforeId() == 0) {
                        consBonusHistoryList = consBonusHistoryRepository.getUpgradeBonusHistoryList(mallCard.getMemberPoolId(), userId, startTime, createEndTime, (long) 0, null);
                    } else {
                        if (upGradeTimeCondition == UpGradeTimeConditionEnum.FISCALYEAR) {
                            consBonusHistoryList = consBonusHistoryRepository.getUpgradeBonusHistoryList(mallCard.getMemberPoolId(), userId, startTime, createEndTime, (long) 0, null);
                        } else {
                            if (gradeRecord.getIsCreateCard().equals(1)) {
                                consBonusHistoryList = consBonusHistoryRepository.getUpgradeBonusHistoryList(mallCard.getMemberPoolId(), userId, startTime, createEndTime, (long) 0, null);
                            } else {
                                consBonusHistoryList = consBonusHistoryRepository.getUpgradeBonusHistoryList(mallCard.getMemberPoolId(), userId, gradeRecord.getEndTime(), createEndTime, (long) 0, null);
                            }
                        }
                    }
                } else {
                    consBonusHistoryList = consBonusHistoryRepository.getUpgradeBonusHistoryList(mallCard.getMemberPoolId(), userId, startTime, createEndTime, (long) 0, null);
                }
                if (!CollectionUtils.isEmpty(consBonusHistoryList)) {
                    LocalDateTime finalStartTime = startTime.plus(-1, ChronoUnit.MILLIS);
                    LocalDateTime finalEndTime = endTime.plus(1, ChronoUnit.MILLIS);
                    consBonusHistoryList = consBonusHistoryList.stream().filter(f -> f.getTradeTime().isAfter(finalStartTime) && f.getTradeTime().isBefore(finalEndTime)).collect(Collectors.toList());
                    if (!CollectionUtils.isEmpty(gradeConditionUPEntity.getShopIds()) && !CollectionUtils.isEmpty(gradeConditionUPEntity.getProjectIds())) {
                        consBonusHistoryList = consBonusHistoryList.stream().filter(f -> gradeConditionUPEntity.getShopIds().contains(f.getShopId()) || gradeConditionUPEntity.getProjectIds().contains(f.getProjectId())).collect(Collectors.toList());
                    } else if (!CollectionUtils.isEmpty(gradeConditionUPEntity.getShopIds())) {
                        consBonusHistoryList = consBonusHistoryList.stream().filter(f -> gradeConditionUPEntity.getShopIds().contains(f.getShopId())).collect(Collectors.toList());
                    } else if (!CollectionUtils.isEmpty(gradeConditionUPEntity.getProjectIds())) {
                        consBonusHistoryList = consBonusHistoryList.stream().filter(f -> gradeConditionUPEntity.getProjectIds().contains(f.getProjectId())).collect(Collectors.toList());
                    }
                    if (!CollectionUtils.isEmpty(gradeConditionUPEntity.getNotShopIds())) {
                        consBonusHistoryList = consBonusHistoryList.stream().filter(f -> !gradeConditionUPEntity.getNotShopIds().contains(f.getShopId())).collect(Collectors.toList());
                    }
                    if (!CollectionUtils.isEmpty(gradeConditionUPEntity.getNotProjectIds())) {
                        consBonusHistoryList = consBonusHistoryList.stream().filter(f -> !gradeConditionUPEntity.getNotProjectIds().contains(f.getProjectId())).collect(Collectors.toList());
                    }
//                    if (!CollectionUtils.isEmpty(gradeConditionUPEntity.getShopIds()) && gradeConditionUPEntity.getShopIds().stream().count() > 0) {
//                        consBonusHistoryList = consBonusHistoryList.stream().filter(f -> f.getTradeTime().isAfter(finalStartTime) && f.getTradeTime().isBefore(finalEndTime) && gradeConditionUPEntity.getShopIds().contains(f.getShopId())).collect(Collectors.toList());
//                    } else {
//                        consBonusHistoryList = consBonusHistoryList.stream().filter(f -> f.getTradeTime().isAfter(finalStartTime) && f.getTradeTime().isBefore(finalEndTime)).collect(Collectors.toList());
//                    }

                }
                bonusTotal = CollectionUtils.isEmpty(consBonusHistoryList) ? new BigDecimal("0") : consBonusHistoryList.stream().map(ConsBonusHistory::getRealBonus).reduce(BigDecimal::add).get();
                //endregion
            } else if (upGradeCondition == UpGradeConditionEnum.MONEYGREATER) {
                //region 消费金额大于等于
                remark.append("消费金额大于等于");
                remark.append(conditionValue.longValue());
                List<ConsBonusHistory> consBonusHistoryList = new ArrayList<>();
                if (currentMemberCardConfigId != -1 && gradeRecord != null && gradeRecord.getCreateTime().isAfter(startTime)) {
                    if ((upGradeTimeCondition == UpGradeTimeConditionEnum.CURRENTTOTALYEAR || upGradeTimeCondition == UpGradeTimeConditionEnum.TOTALYEAR) && gradeRecord.getCardTypeBeforeId() == 0) {
                        consBonusHistoryList = consBonusHistoryRepository.getUpgradeBonusHistoryList(mallCard.getMemberPoolId(), userId, startTime, createEndTime, null, (long) 0);
                    } else {
                        if (upGradeTimeCondition == UpGradeTimeConditionEnum.FISCALYEAR) {
                            consBonusHistoryList = consBonusHistoryRepository.getUpgradeBonusHistoryList(mallCard.getMemberPoolId(), userId, startTime, createEndTime, null, (long) 0);
                        } else {
                            if (gradeRecord.getIsCreateCard().equals(1)) {
                                consBonusHistoryList = consBonusHistoryRepository.getUpgradeBonusHistoryList(mallCard.getMemberPoolId(), userId, startTime, createEndTime, null, (long) 0);
                            } else {
                                consBonusHistoryList = consBonusHistoryRepository.getUpgradeBonusHistoryList(mallCard.getMemberPoolId(), userId, gradeRecord.getEndTime(), createEndTime, null, (long) 0);
                            }
                        }
                    }
                } else {
                    consBonusHistoryList = consBonusHistoryRepository.getUpgradeBonusHistoryList(mallCard.getMemberPoolId(), userId, startTime, createEndTime, null, (long) 0);
                }
                if (!CollectionUtils.isEmpty(consBonusHistoryList)) {
                    LocalDateTime finalStartTime = startTime.plus(-1, ChronoUnit.MILLIS);
                    LocalDateTime finalEndTime = endTime.plus(1, ChronoUnit.MILLIS);

                    consBonusHistoryList = consBonusHistoryList.stream().filter(f -> f.getTradeTime().isAfter(finalStartTime) && f.getTradeTime().isBefore(finalEndTime)).collect(Collectors.toList());
                    if (!CollectionUtils.isEmpty(gradeConditionUPEntity.getShopIds()) && !CollectionUtils.isEmpty(gradeConditionUPEntity.getProjectIds())) {
                        consBonusHistoryList = consBonusHistoryList.stream().filter(f -> gradeConditionUPEntity.getShopIds().contains(f.getShopId()) || gradeConditionUPEntity.getProjectIds().contains(f.getProjectId())).collect(Collectors.toList());
                    } else if (!CollectionUtils.isEmpty(gradeConditionUPEntity.getShopIds())) {
                        consBonusHistoryList = consBonusHistoryList.stream().filter(f -> gradeConditionUPEntity.getShopIds().contains(f.getShopId())).collect(Collectors.toList());
                    } else if (!CollectionUtils.isEmpty(gradeConditionUPEntity.getProjectIds())) {
                        consBonusHistoryList = consBonusHistoryList.stream().filter(f -> gradeConditionUPEntity.getProjectIds().contains(f.getProjectId())).collect(Collectors.toList());
                    }

                    if (!CollectionUtils.isEmpty(gradeConditionUPEntity.getNotShopIds())) {
                        consBonusHistoryList = consBonusHistoryList.stream().filter(f -> !gradeConditionUPEntity.getNotShopIds().contains(f.getShopId())).collect(Collectors.toList());
                    }
                    if (!CollectionUtils.isEmpty(gradeConditionUPEntity.getNotProjectIds())) {
                        consBonusHistoryList = consBonusHistoryList.stream().filter(f -> !gradeConditionUPEntity.getNotProjectIds().contains(f.getProjectId())).collect(Collectors.toList());
                    }

//                    if (!CollectionUtils.isEmpty(gradeConditionUPEntity.getShopIds()) && gradeConditionUPEntity.getShopIds().stream().count() > 0) {
//                        consBonusHistoryList = consBonusHistoryList.stream().filter(f -> f.getTradeTime().isAfter(finalStartTime) && f.getTradeTime().isBefore(finalEndTime) && gradeConditionUPEntity.getShopIds().contains(f.getShopId())).collect(Collectors.toList());
//                    } else {
//                        consBonusHistoryList = consBonusHistoryList.stream().filter(f -> f.getTradeTime().isAfter(finalStartTime) && f.getTradeTime().isBefore(finalEndTime)).collect(Collectors.toList());
//                    }
                }
                bonusTotal = CollectionUtils.isEmpty(consBonusHistoryList) ? new BigDecimal("0") : consBonusHistoryList.stream().map(ConsBonusHistory::getRealAmount).reduce(BigDecimal::add).get();
                //endregion
            }
            remark1.append(remark);
            if (i != total) {
                remark1.append("并且");
            }
            if (endTime.isAfter(createEndTime)) {
                gradeConditionUPEntity.setEndTime(createEndTime);
            } else {
                gradeConditionUPEntity.setEndTime(endTime);
            }
            gradeConditionUPEntity.setUpRemark(remark.toString());
            gradeConditionUPEntity.setMemberTotalValue(bonusTotal);
        }
    }


    //endregion

    //region 重算升级(预计算) recalculateMallCardUpBy

    /**
     * 重算升级(预计算) recalculateMallCardUpBy
     */
    public GradeRecord recalculateMallCardUpBy(GradeRecord gradeRecord, long memberPoolId, long projectId, String mallName, long userId,
                                               long currentMemberCardConfigId, long positionMemberCardConfigId, long gradeChangeRuleId,
//                                               UpGradeTimeConditionEnum upGradeTimeCondition,
//                                               GradeYearConditionEnum gradeYearCondition,
//                                               UpGradeConditionEnum upGradeCondition,
                                               //BigDecimal conditionValue,
                                               List<GradeConditionUPEntity> gradeConditions,
                                               MemberEntity mallCard, LocalDateTime orderTime, LocalDateTime calculateTime) {
        MallCardUpDeDTO model = new MallCardUpDeDTO();
        if (mallCard == null) {
            mallCard = memberRepository.getMemberEntityPoolIdAndUserIdNormal(memberPoolId, userId, 0);
        }

        if (mallCard != null) {
            var mallcardsetting = memberPoolConfigRepository.selectByMemberPoolId(memberPoolId);
            if (mallcardsetting != null && mallcardsetting.getBizStatus() == BizStatusEnum.NORMAL.getCode()) {
                StringBuffer remark = new StringBuffer();

                doMemberCalculation(gradeConditions, mallcardsetting, userId, currentMemberCardConfigId, mallCard, orderTime, calculateTime, gradeRecord, remark, true);


                /*
                LocalDateTime startTime = orderTime;
                LocalDateTime createEndTime = orderTime;
                LocalDateTime endTime = orderTime;
                LocalDateTime bonusConHistoryTime = null;

                if (upGradeCondition == UpGradeConditionEnum.BONUSGREATER) {
                    BonusHistoryUser bonus = bonusHistoryUserMapper.selectMinBonusHistoryUser(mallCard.getMemberPoolId(), userId, calculateTime);
                    if (bonus != null) {
                        bonusConHistoryTime = bonus.getCalculateTime();
                    }
                } else {
                    var cons = consBonusHistoryRepository.getUpGradeConsBonusHistory(mallCard.getMemberPoolId(), userId, calculateTime);
                    if (cons != null) {
                        bonusConHistoryTime = cons.getTradeTime();
                    }
                }
                //region 计算时间
                switch (upGradeTimeCondition) {
                    case ALLTIME: {
                        remark.append("无时间条件范围");
                        startTime = mallCard.getCreateTime();
                        if (upGradeCondition == UpGradeConditionEnum.BONUSGREATER) {
                            var minBonus = bonusHistoryUserMapper.selectMinBonusHistoryUser(mallCard.getMemberPoolId(), userId, null);
                            if (minBonus != null && minBonus.getCalculateTime().isBefore(mallCard.getCreateTime())) {
                                startTime = minBonus.getCalculateTime();
                            }
                        } else {
                            ConsBonusHistory minCons = consBonusHistoryRepository.getUpGradeMinConsBonusHistory(mallCard.getMemberPoolId(), userId);
                            if (minCons != null && minCons.getTradeTime().isBefore(mallCard.getCreateTime())) {
                                startTime = minCons.getTradeTime();
                            }
                        }

                        endTime = orderTime;
                        break;
                    }
                    case CURRENTDAY: {
                        remark.append("当天");
                        startTime = calculateTime.toLocalDate().atTime(0, 0, 0);
                        endTime = startTime.plusDays(1).plus(-1, ChronoUnit.MILLIS);
                        break;
                    }
                    case CURRENTMONTH: {
                        remark.append("当月");
                        var myStartTime = calculateTime.toLocalDate().atTime(0, 0, 0);
                        //当月第一天
                        startTime = myStartTime.with((TemporalAdjusters.firstDayOfMonth()));
                        endTime = startTime.plusMonths(1).plus(-1, ChronoUnit.MILLIS);
                        break;
                    }
                    case CURRENTTOTALYEAR: {
                        remark.append("变为当前等级之日起");
                        remark.append(gradeYearCondition.getDesc() + "内");
                        startTime = mallCard.getCreateTime();
                        if (gradeRecord != null) {
                            startTime = gradeRecord.getCreateTime();
                        }
                        var cycleCalculateTime = currentTotalCycleCalculate(startTime, gradeYearCondition, calculateTime);
                        startTime = cycleCalculateTime.first;
                        endTime = cycleCalculateTime.second.plus(-1, ChronoUnit.MILLIS);

//                        if (gradeYearCondition == GradeYearConditionEnum.THREE_MONTH) {
//                            endTime = startTime.plusMonths(3);
//                        } else if (gradeYearCondition == GradeYearConditionEnum.SIX_MONTH) {
//                            endTime = startTime.plusMonths(6);
//                        } else if (gradeYearCondition == GradeYearConditionEnum.NINE_MONTH) {
//                            endTime = startTime.plusMonths(9);
//                        } else {
//                            endTime = startTime.plusYears(gradeYearCondition.getCode());
//                        }
                        if (cycleCalculateTime.third) {
                            if (gradeRecord == null || (gradeRecord != null && gradeRecord.getCardTypeBeforeId() == 0)) {
                                startTime = startTime.plusDays(-30);
                            }
                        }
                        break;
                    }
                    case FISCALYEAR: {
                        remark.append("本财年");

                        var myStartTime = calculateTime.toLocalDate().atTime(0, 0, 0);
                        //月初（1号）
                        LocalDateTime currentTime = myStartTime.plusDays(1 - myStartTime.getDayOfMonth());
                        startTime = currentTime.plusMonths((mallcardsetting.getFiscalStartMonth() - currentTime.getMonth().getValue()));
                        if (startTime.isAfter(calculateTime)) {
                            startTime = startTime.plusYears(-1);
                        }
                        endTime = startTime.plusYears(1).plus(-1, ChronoUnit.MILLIS);
                        break;
                    }
                    case FORTHREEMONTH: {
                        remark.append("连续三个月");
                        if (bonusConHistoryTime != null) {
                            calculateTime = bonusConHistoryTime;
                        }
                        var myStartTime = calculateTime.toLocalDate().atTime(0, 0, 0);
                        startTime = myStartTime.plusDays(1 - calculateTime.getDayOfMonth());
                        startTime = startTime.plusMonths(-2);
                        endTime = startTime.plusMonths(3).plus(-1, ChronoUnit.MILLIS);
                        break;
                    }
                    case RECENTLYONENINETYDAYS: {
                        remark.append("最近90天");
                        if (bonusConHistoryTime != null) {
                            calculateTime = bonusConHistoryTime;
                        }//CalculateTime;
                        var myStartTime = calculateTime.toLocalDate().atTime(0, 0, 0);
                        startTime = myStartTime.plusDays(-89);
                        endTime = myStartTime.plusDays(1).plus(-1, ChronoUnit.MILLIS);
                        break;
                    }
                    case RECENTLYONETHIRTYDAYS: {
                        remark.append("最近30天");
                        if (bonusConHistoryTime != null) {
                            calculateTime = bonusConHistoryTime;
                        }

                        var myStartTime = calculateTime.toLocalDate().atTime(0, 0, 0);
                        startTime = myStartTime.plusDays(-29);
                        endTime = myStartTime.plusDays(1).plus(-1, ChronoUnit.MILLIS);
                        break;
                    }
                    case RECENTLYONEYEAR: {
                        remark.append("最近一年");
                        if (bonusConHistoryTime != null) {
                            calculateTime = bonusConHistoryTime;
                        }
                        var myStartTime = calculateTime.toLocalDate().atTime(0, 0, 0);
                        startTime = myStartTime.plusYears(-1);
                        endTime = myStartTime.plusDays(1).plus(-1, ChronoUnit.MILLIS);
                        break;
                    }
                    case TOTALYEAR: {
                        remark.append("办卡之日起");
                        remark.append(gradeYearCondition.getDesc() + "内");
                        startTime = mallCard.getCreateTime();
////                        if (gradeRecord != null) {
////                            startTime = gradeRecord.getCreateTime();
////                        }
//                        if (gradeYearCondition == GradeYearConditionEnum.THREE_MONTH) {
//                            endTime = startTime.plusMonths(3);
//                        } else if (gradeYearCondition == GradeYearConditionEnum.SIX_MONTH) {
//                            endTime = startTime.plusMonths(6);
//                        } else if (gradeYearCondition == GradeYearConditionEnum.NINE_MONTH) {
//                            endTime = startTime.plusMonths(9);
//                        } else {
//                            endTime = startTime.plusYears(gradeYearCondition.getCode());
//                        }
                        var cycleCalculateTime2 = currentTotalCycleCalculate(startTime, gradeYearCondition, calculateTime);
                        startTime = cycleCalculateTime2.first;
                        endTime = cycleCalculateTime2.second.plus(-1, ChronoUnit.MILLIS);
                        if (cycleCalculateTime2.third) {
                            if (gradeRecord == null || (gradeRecord != null && gradeRecord.getCardTypeBeforeId() == 0)) {
                                startTime = startTime.plusDays(-30);
                            }
                        }
                        break;
                    }
                    default:
                        break;
                }

                //endregion
                BigDecimal bonusTotal = new BigDecimal("0");

                if (upGradeCondition == UpGradeConditionEnum.BONUSGREATER) {
                    //region 获得积分值大于等于
                    remark.append("获得积分值大于等于");
                    remark.append(conditionValue.longValue());
                    List<BonusHistoryUser> bonusHistoryList = new ArrayList<>();
                    //当前有明确等级时&&变更为当前等级的时间大于正常的统计开始时间
                    if (currentMemberCardConfigId != -1 && gradeRecord != null && gradeRecord.getCreateTime().isAfter(startTime)) {
                        if ((upGradeTimeCondition == UpGradeTimeConditionEnum.CURRENTTOTALYEAR || upGradeTimeCondition == UpGradeTimeConditionEnum.TOTALYEAR) && gradeRecord.getCardTypeBeforeId() == 0) {
                            bonusHistoryList = bonusHistoryUserRepository.getUpgradeBonusHistoryList(mallCard.getMemberPoolId(), userId, startTime, createEndTime);
                        } else {
                            if (upGradeTimeCondition == UpGradeTimeConditionEnum.FISCALYEAR) {
                                bonusHistoryList = bonusHistoryUserRepository.getUpgradeBonusHistoryList(mallCard.getMemberPoolId(), userId, startTime, createEndTime);
                            } else {
                                bonusHistoryList = bonusHistoryUserRepository.getUpgradeBonusHistoryList(mallCard.getMemberPoolId(), userId, gradeRecord.getCreateTime(), createEndTime);
                            }

                        }
                    } else {
                        bonusHistoryList = bonusHistoryUserRepository.getUpgradeBonusHistoryList(mallCard.getMemberPoolId(), userId, startTime, createEndTime);
                    }
                    if (!CollectionUtils.isEmpty(bonusHistoryList)) {
                        LocalDateTime finalStartTime = startTime.plus(-1, ChronoUnit.MILLIS);
                        LocalDateTime finalEndTime = endTime.plus(1, ChronoUnit.MILLIS);
                        bonusHistoryList = bonusHistoryList.stream().filter(f -> f.getCalculateTime().isAfter(finalStartTime) && f.getCalculateTime().isBefore(finalEndTime)).collect(Collectors.toList());
                    }
                    bonusTotal = CollectionUtils.isEmpty(bonusHistoryList) ? new BigDecimal("0") : bonusHistoryList.stream().map(BonusHistoryUser::getRealBonus).reduce(BigDecimal::add).get();
                    //endregion
                } else if (upGradeCondition == UpGradeConditionEnum.CONSUMEBONUSGREATER) {
                    //region 消费积分大于等于
                    remark.append("消费积分大于等于");
                    remark.append(conditionValue.longValue());
                    List<ConsBonusHistory> consBonusHistoryList = new ArrayList<>();
                    if (currentMemberCardConfigId != -1 && gradeRecord != null && gradeRecord.getCreateTime().isAfter(startTime)) {
                        if ((upGradeTimeCondition == UpGradeTimeConditionEnum.CURRENTTOTALYEAR || upGradeTimeCondition == UpGradeTimeConditionEnum.TOTALYEAR) && gradeRecord.getCardTypeBeforeId() == 0) {
                            consBonusHistoryList = consBonusHistoryRepository.getUpgradeBonusHistoryList(mallCard.getMemberPoolId(), userId, startTime, createEndTime, (long) 0, null);
                        } else {
                            if (upGradeTimeCondition == UpGradeTimeConditionEnum.FISCALYEAR) {
                                consBonusHistoryList = consBonusHistoryRepository.getUpgradeBonusHistoryList(mallCard.getMemberPoolId(), userId, startTime, createEndTime, (long) 0, null);
                            } else {
                                consBonusHistoryList = consBonusHistoryRepository.getUpgradeBonusHistoryList(mallCard.getMemberPoolId(), userId, gradeRecord.getCreateTime(), createEndTime, (long) 0, null);
                            }
                        }
                    } else {
                        consBonusHistoryList = consBonusHistoryRepository.getUpgradeBonusHistoryList(mallCard.getMemberPoolId(), userId, startTime, createEndTime, (long) 0, null);
                    }
                    if (!CollectionUtils.isEmpty(consBonusHistoryList)) {
                        LocalDateTime finalStartTime = startTime.plus(-1, ChronoUnit.MILLIS);
                        LocalDateTime finalEndTime = endTime.plus(1, ChronoUnit.MILLIS);

                        if (!CollectionUtils.isEmpty(shopIds) && shopIds.stream().count() > 0) {
                            consBonusHistoryList = consBonusHistoryList.stream().filter(f -> f.getTradeTime().isAfter(finalStartTime) && f.getTradeTime().isBefore(finalEndTime) && shopIds.contains(f.getShopId())).collect(Collectors.toList());
                        } else {
                            consBonusHistoryList = consBonusHistoryList.stream().filter(f -> f.getTradeTime().isAfter(finalStartTime) && f.getTradeTime().isBefore(finalEndTime)).collect(Collectors.toList());
                        }
                    }
                    bonusTotal = CollectionUtils.isEmpty(consBonusHistoryList) ? new BigDecimal("0") : consBonusHistoryList.stream().map(ConsBonusHistory::getRealBonus).reduce(BigDecimal::add).get();
                    //endregion
                } else if (upGradeCondition == UpGradeConditionEnum.MONEYGREATER) {
                    //region 消费金额大于等于
                    remark.append("消费金额大于等于");
                    remark.append(conditionValue.longValue());
                    List<ConsBonusHistory> consBonusHistoryList = new ArrayList<>();
                    if (currentMemberCardConfigId != -1 && gradeRecord != null && gradeRecord.getCreateTime().isAfter(startTime)) {
                        if ((upGradeTimeCondition == UpGradeTimeConditionEnum.CURRENTTOTALYEAR || upGradeTimeCondition == UpGradeTimeConditionEnum.TOTALYEAR) && gradeRecord.getCardTypeBeforeId() == 0) {
                            consBonusHistoryList = consBonusHistoryRepository.getUpgradeBonusHistoryList(mallCard.getMemberPoolId(), userId, startTime, createEndTime, null, (long) 0);
                        } else {
                            if (upGradeTimeCondition == UpGradeTimeConditionEnum.FISCALYEAR) {
                                consBonusHistoryList = consBonusHistoryRepository.getUpgradeBonusHistoryList(mallCard.getMemberPoolId(), userId, startTime, createEndTime, null, (long) 0);
                            } else {
                                consBonusHistoryList = consBonusHistoryRepository.getUpgradeBonusHistoryList(mallCard.getMemberPoolId(), userId, gradeRecord.getCreateTime(), createEndTime, null, (long) 0);
                            }
                        }
                    } else {
                        consBonusHistoryList = consBonusHistoryRepository.getUpgradeBonusHistoryList(mallCard.getMemberPoolId(), userId, startTime, createEndTime, null, (long) 0);
                    }
                    if (!CollectionUtils.isEmpty(consBonusHistoryList)) {
                        LocalDateTime finalStartTime = startTime.plus(-1, ChronoUnit.MILLIS);
                        LocalDateTime finalEndTime = endTime.plus(1, ChronoUnit.MILLIS);

                        if (!CollectionUtils.isEmpty(shopIds) && shopIds.stream().count() > 0) {
                            consBonusHistoryList = consBonusHistoryList.stream().filter(f -> f.getTradeTime().isAfter(finalStartTime) && f.getTradeTime().isBefore(finalEndTime) && shopIds.contains(f.getShopId())).collect(Collectors.toList());
                        } else {
                            consBonusHistoryList = consBonusHistoryList.stream().filter(f -> f.getTradeTime().isAfter(finalStartTime) && f.getTradeTime().isBefore(finalEndTime)).collect(Collectors.toList());
                        }
                    }
                    bonusTotal = CollectionUtils.isEmpty(consBonusHistoryList) ? new BigDecimal("0") : consBonusHistoryList.stream().map(ConsBonusHistory::getRealAmount).reduce(BigDecimal::add).get();
                    //endregion
                }
                model.setTotalNumber(bonusTotal);
                */

                var res = recalculateAddMallCardUpDe(projectId, mallName, gradeChangeRuleId, remark.toString(), memberPoolId, userId, mallCard, gradeConditions, positionMemberCardConfigId, calculateTime);
                return res;
            }
        }

        return null;

    }
    //endregion

    //region 生成升降级记录(预计算)

    /**
     * 生成升降级记录(预计算)
     *
     * @param projectId
     * @param mallName
     * @param gradeChangeRuleId
     * @param remark
     * @param memberPoolId
     * @param userId
     * @param mallCard
     * @param positionMemberCardConfigId
     * @return
     */
    public GradeRecord recalculateAddMallCardUpDe(long projectId, String mallName, long gradeChangeRuleId, String remark, long memberPoolId, long userId,
                                                  MemberEntity mallCard,
                                                  //BigDecimal total, BigDecimal conditionValue,
                                                  List<GradeConditionUPEntity> gradeConditions,
                                                  long positionMemberCardConfigId, LocalDateTime endTime) {

        boolean isUp = true;//如果存在多个条件，必须全部满足才升级
        for (var gradeCondition : gradeConditions) {
            //用户积分或者消费金额满足升级，条件(total>=conditionValue)
            if (gradeCondition.getMemberTotalValue().compareTo(gradeCondition.getConditionValue()) > -1) {
            } else {
                isUp = false;
                break;
            }
        }

        GradeRecord graderecord = null;
        //用户积分或者消费金额满足升级条件
        //if (total.compareTo(conditionValue) > -1) {
        if (isUp) {
            //商场/商家会员卡配置
            var memberCardConfig = memberCardConfigRepository.getById(positionMemberCardConfigId);
            if (memberCardConfig == null || memberCardConfig.getBizStatus() != BizStatusEnum.NORMAL.getCode()) {
                return graderecord;
            }

            graderecord = recalculateAddUpGradeRecord(projectId, mallName, gradeChangeRuleId, remark, mallCard, memberCardConfig, false, null, null, endTime);
            return graderecord;
        } else //用户积分或者消费金额不满足升级条件
        {
            return null;
        }

    }

    //endregion

    //region 返回添加升级记录（预计算）

    /**
     * 返回添加升级记录（预计算）
     */
    public GradeRecord recalculateAddUpGradeRecord(long projectId, String mallName, long gradeChangeRuleId, String remark, MemberEntity member, MemberCardConfig memberCardConfig, boolean isRecalculate, LocalDateTime consumeCreateTime, Long consumeBonusId, LocalDateTime endTime) {
        var graderecord = new GradeRecord();
        if (isRecalculate == true) {
            //生成升级记录
            graderecord = new GradeRecord();
            graderecord.setCardNo(member.getCardNo());
            graderecord.setProjectId(projectId);
            //graderecord.setm() = mallName;
            graderecord.setCardTypeBeforeId(member.getMemberCardConfigId());
            graderecord.setCardTypeAfterId(memberCardConfig.getId());
            graderecord.setMemberId(member.getId());
            graderecord.setGroupId(member.getGroupId());
            graderecord.setMemberPoolId(member.getMemberPoolId());
            graderecord.setMobile(member.getMobile());
            graderecord.setUserId(member.getUserId());
            graderecord.setConsumeBonusId(consumeBonusId);
            graderecord.setTitleAfter(memberCardConfig.getTitle());
            graderecord.setTitleBefore(member.getTitle());
            graderecord.setGradeType(GradeTypeEnum.UPGRADE.getCode());
            graderecord.setBonus(member.getBonus());
            graderecord.setIsRecalculateCreate(1);
            graderecord.setIsInvalid(0);
            graderecord.setCreateTime(consumeCreateTime);
            graderecord.setRemark(remark);
            graderecord.setGradeChangeRuleId(gradeChangeRuleId);
            graderecord.setGradeChangeType(GradeChangeTypeEnum.AUTO_GRADE.getCode());

        } else {
            //生成升级记录
            graderecord = new GradeRecord();
            graderecord.setCardNo(member.getCardNo());
            graderecord.setCardTypeBeforeId(member.getMemberCardConfigId());
            graderecord.setCardTypeAfterId(memberCardConfig.getId());

            graderecord.setMemberId(member.getId());
            graderecord.setProjectId(projectId);
            //graderecord.setMallName(mallName);
            graderecord.setGroupId(member.getGroupId());
            graderecord.setMemberPoolId(member.getMemberPoolId());
            graderecord.setMobile(member.getMobile());
            graderecord.setUserId(member.getUserId());
            graderecord.setTitleAfter(memberCardConfig.getTitle());
            graderecord.setTitleBefore(member.getTitle());
            graderecord.setGradeType(GradeTypeEnum.UPGRADE.getCode());
            graderecord.setBonus(member.getBonus());
            graderecord.setIsRecalculateCreate(0);
            graderecord.setIsInvalid(0);
            graderecord.setCreateTime(LocalDateTime.now().plus(1, ChronoUnit.MILLIS));
            graderecord.setRemark(remark);
            graderecord.setGradeChangeRuleId(gradeChangeRuleId);
            graderecord.setGradeChangeType(GradeChangeTypeEnum.AUTO_GRADE.getCode());

            //升级
            member.setMemberCardConfigId(memberCardConfig.getId());
            member.setTitle(memberCardConfig.getTitle());
            member.setUpdateTime(LocalDateTime.now());
        }
        if (endTime != null) {
            if (endTime.isBefore(graderecord.getCreateTime())) {
                //graderecord.setEndTime(endTime.plus(1, ChronoUnit.MILLIS));
                graderecord.setEndTime(endTime.plus(1, ChronoUnit.MILLIS));
            } else {
                graderecord.setEndTime(graderecord.getCreateTime());
            }
        }
        return graderecord;
    }


    //endregion

    //region 升降级升级动作

    /**
     * 升降级升级动作
     */
    public MallCardUpDeDTO addMallCardUpDe(long projectId, String mallName, long gradeChangeRuleId, String remark, long memberPoolId,
                                           long userId, MemberEntity mallCard,
                                           //BigDecimal total, BigDecimal conditionValue,
                                           List<GradeConditionUPEntity> gradeConditions,
                                           long positionMemberCardConfigId,
                                           boolean isRecalculate, boolean islast, boolean islastRule, LocalDateTime consumeCreateTime,
                                           LocalDateTime orderTime, LocalDateTime calculateTime, Long consumeBonusId, List<GradeRecord> gradeRecordList, long triggerMallID, long upgradeMemberCardId, String strRefId, int businessType, String businessName) {
        MallCardUpDeDTO model = new MallCardUpDeDTO();
        GradeRecord graderecord = null;
        boolean isUp = true;//如果存在多个条件，必须全部满足才升级
        LocalDateTime myEndTime = null;
        for (var gradeCondition : gradeConditions) {
            if (myEndTime == null) {
                myEndTime = gradeCondition.getEndTime();
            } else {
                if (myEndTime.isBefore(gradeCondition.getEndTime())) {
                    myEndTime = gradeCondition.getEndTime();
                }
            }

            //用户积分或者消费金额满足升级，条件(total>=conditionValue)
            if (gradeCondition.getMemberTotalValue().compareTo(gradeCondition.getConditionValue()) > -1) {
            } else {
                isUp = false;
                //break;
            }
        }

        //用户积分或者消费金额满足升级，条件(total>=conditionValue)
        //if (total.compareTo(conditionValue) > -1) {
        if (isUp) {
            //商场/商家会员卡配置
            var memberCardConfig = memberCardConfigRepository.getById(positionMemberCardConfigId);
            if (memberCardConfig == null || memberCardConfig.getBizStatus() != BizStatusEnum.NORMAL.getCode()) {
                return model;
            }

            //属于重算升级
            if (isRecalculate == true) {
                //region 属于重算升级
                //是最后一条消费记录
                if (islast == true) {
                    //获取用户当前实际会员卡信息
                    var mc = memberRepository.getMemberEntityPoolIdAndUserIdNormal(memberPoolId, userId, 0);
                    if (mc == null) {
                        return model;
                    }

                    //商场/商家会员卡配置
                    var mcConfig = memberCardConfigRepository.getById(mc.getMemberCardConfigId());
                    if (mcConfig == null || mcConfig.getBizStatus() != BizStatusEnum.NORMAL.getCode()) {
                        return model;
                    }
                    GradeRecord graderecord_History = gradeRecordRepository.getGradeRecord(mallCard.getMemberPoolId(), mallCard.getUserId(), null, null);
                    String strRemark = "";
                    if (graderecord_History != null) {
                        if (graderecord_History.getGradeType() == GradeTypeEnum.UPGRADE.getCode()) {
                            strRemark = graderecord_History.getRemark();
                        }
                    }
                    MemberCardConfig upgradeMemberCardConfig = new MemberCardConfig();
                    GetUpgradeRulesDTO upgradeRules = getUpgradeRules(mallCard.getMemberPoolId(), mallCard.getUserId(), projectId, calculateTime, upgradeMemberCardId, upgradeMemberCardConfig, isRecalculate);

                    String remark_De = "退货退积分后等级重算，用户未满足以下条件导致降级：“" + remark + "”";
                    if (!StringUtils.isNullOrEmpty(strRemark)) {
                        remark_De = "退货退积分后等级重算，用户未满足以下条件导致降级：“" + strRemark + "”";
                    }
                    //调用第三方规则，当第三方升级规则存在的时候
                    if (upgradeRules != null) {
                        //当第三方规则的权重高的时候
                        if (upgradeRules.getWeight() > 0) {
                            memberCardConfig = upgradeMemberCardConfig;
                            remark_De = upgradeRules.getRemark();
                            gradeChangeRuleId = 0;
                        }
                        //当第三方权重和当前规则相同的时候
                        else if (upgradeRules.getWeight() == 0) {
                            if (upgradeMemberCardConfig.getCardLevel() > memberCardConfig.getCardLevel()) {
                                memberCardConfig = upgradeMemberCardConfig;
                                remark_De = upgradeRules.getRemark();
                                gradeChangeRuleId = 0;
                            }
                        }
                    }
                    model.setIsCallUpgradeRules(true);

                    //用户当前会员卡等级大于升级规则目标等级发生降级操作
                    if (mcConfig.getCardLevel() > memberCardConfig.getCardLevel()) {
                        //remark_De = "退货退积分后等级重算，用户未满足以下条件导致降级：“" + remark + "”";
                        //生成降级记录
                        if (myEndTime != null) {
                            if (myEndTime.isBefore(LocalDateTime.now())) {
                                myEndTime = myEndTime.plus(1, ChronoUnit.MILLIS);
                                //graderecord.setEndTime(endTime.plus(1, ChronoUnit.MILLIS));
                            } else {
                                myEndTime = null;
                            }
                        }
                        graderecord = mallCardDeSuper.addDeGradeRecord(gradeChangeRuleId, remark_De, mc, memberCardConfig, projectId, mallName, null, myEndTime, triggerMallID, false, remark_De, businessType, businessName);
                    }
                    //用户当前会员卡等级小于升级规则目标等级发生升级操作
                    else if (mcConfig.getCardLevel() < memberCardConfig.getCardLevel()) {
                        remark = "退货退积分重算：“" + remark + "”";
                        graderecord = addUpGradeRecord(projectId, mallName, gradeChangeRuleId, remark, mc, memberCardConfig, false, null, null, triggerMallID, myEndTime, false, remark, strRefId, businessType, businessName);

                    } else {
                        graderecord = new GradeRecord();
                        graderecord.setTitleBefore(memberCardConfig.getTitle());
                        graderecord.setTitleAfter(memberCardConfig.getTitle());
                    }
                } else {
                    //生成临时升级记录
                    if (gradeRecordList == null) {
                        gradeRecordList = new ArrayList<>();
                    }
                    //region graderecord赋值
                    //生成升级记录
                    graderecord = new GradeRecord();
                    graderecord.setCardNo(mallCard.getCardNo());
                    graderecord.setCardTypeBeforeId(mallCard.getMemberCardConfigId());
                    graderecord.setMemberPoolId(mallCard.getMemberPoolId());
                    graderecord.setCardTypeAfterId(memberCardConfig.getId());
                    graderecord.setMemberId(mallCard.getId());
                    graderecord.setUserId(mallCard.getUserId());
                    graderecord.setConsumeBonusId(consumeBonusId);
                    graderecord.setTitleAfter(memberCardConfig.getTitle());
                    graderecord.setTitleBefore(mallCard.getTitle());
                    graderecord.setGradeType(GradeTypeEnum.UPGRADE.getCode());
                    graderecord.setIsRecalculateCreate(1);
                    graderecord.setIsInvalid(0);
                    graderecord.setCreateTime(consumeCreateTime);
                    graderecord.setRemark(remark);
                    graderecord.setGradeChangeRuleId(gradeChangeRuleId);
                    graderecord.setGradeChangeType(GradeChangeTypeEnum.AUTO_GRADE.getCode());
                    graderecord.setMobile(mallCard.getMobile());
                    graderecord.setBonus(mallCard.getBonus());
                    graderecord.setProjectId(projectId);
                    //endregion

                    MemberCardConfig upgradeMemberCardConfig = new MemberCardConfig();
                    GetUpgradeRulesDTO upgradeRules = getUpgradeRules(mallCard.getMemberPoolId(), mallCard.getUserId(), projectId, calculateTime, upgradeMemberCardId, upgradeMemberCardConfig, isRecalculate);

                    //调用第三方规则，当第三方升级规则存在的时候
                    if (upgradeRules != null) {
                        //当第三方规则的权重高的时候
                        if (upgradeRules.getWeight() > 0) {
                            graderecord.setCardTypeAfterId(upgradeMemberCardConfig.getId());
                            graderecord.setTitleAfter(upgradeMemberCardConfig.getTitle());
                        }
                        //当第三方权重和当前规则相同的时候
                        else if (upgradeRules.getWeight() == 0) {
                            if (upgradeMemberCardConfig.getCardLevel() > memberCardConfig.getCardLevel()) {
                                graderecord.setCardTypeAfterId(upgradeMemberCardConfig.getId());
                                graderecord.setTitleAfter(upgradeMemberCardConfig.getTitle());
                            }
                        }
                    }

                    gradeRecordList.add(graderecord);
                    model.setIsCallUpgradeRules(true);
                }
                //endregion
            } else {
                MemberCardConfig memberConfigItem = memberCardConfigRepository.getById(mallCard.getMemberCardConfigId());
                if (memberConfigItem == null || memberConfigItem.getBizStatus() != BizStatusEnum.NORMAL.getCode()) {
                    return model;
                }
                MemberCardConfig upgradeMemberCardConfig = new MemberCardConfig();
                GetUpgradeRulesDTO upgradeRules = getUpgradeRules(mallCard.getMemberPoolId(), mallCard.getUserId(), projectId, calculateTime, mallCard.getMemberCardConfigId(), upgradeMemberCardConfig, isRecalculate);
                //调用第三方规则，当第三方升级规则存在的时候
                if (upgradeRules != null) {
                    //当第三方规则的权重高的时候
                    //region 当第三方规则的权重高的时候
                    if (upgradeRules.getWeight() > 0) {

                        if (upgradeMemberCardConfig.getCardLevel() > memberConfigItem.getCardLevel()) {
                            graderecord = addUpGradeRecord(projectId, mallName, 0, "R1:" + upgradeRules.getRemark(), mallCard, upgradeMemberCardConfig, false, null, null, triggerMallID, null, false, "", strRefId, businessType, businessName);
                        }
                    }
                    //当第三方权重和当前规则相同的时候
                    else if (upgradeRules.getWeight() == 0) {
                        if (upgradeMemberCardConfig.getCardLevel() > memberCardConfig.getCardLevel()) {
                            if (upgradeMemberCardConfig.getCardLevel() > memberConfigItem.getCardLevel()) {
                                graderecord = addUpGradeRecord(projectId, mallName, 0, "R2:" + upgradeRules.getRemark(), mallCard, upgradeMemberCardConfig, false, null, null, triggerMallID, null, false, "", strRefId, businessType, businessName);
                            }
                        } else {
                            if (memberCardConfig.getCardLevel() > memberConfigItem.getCardLevel()) {
                                graderecord = addUpGradeRecord(projectId, mallName, gradeChangeRuleId, remark, mallCard, memberCardConfig, false, null, null, triggerMallID, myEndTime, false, "", strRefId, businessType, businessName);
                            }
                        }
                    }
                    //当第三方权重比当前规则权重低的时候
                    else {
                        if (memberCardConfig.getCardLevel() > memberConfigItem.getCardLevel()) {
                            graderecord = addUpGradeRecord(projectId, mallName, gradeChangeRuleId, remark, mallCard, memberCardConfig, false, null, null, triggerMallID, myEndTime, false, "", strRefId, businessType, businessName);
                        }
                    }
                    //endregion
                }
                //当第三方规则不存在的时候
                else {
                    graderecord = addUpGradeRecord(projectId, mallName, gradeChangeRuleId, remark, mallCard, memberCardConfig, false, null, null, triggerMallID, myEndTime, false, "", strRefId, businessType, businessName);
                }
                model.setIsCallUpgradeRules(true);
            }
            // 正常升级处理方式（不属于退货退积分重算升级）
        } else {
            //用户积分或者消费金额不满足升级条件
            //不属于重算升级
            if (isRecalculate == false) {
                return model;
            }

            //不是最后一条消费记录
            if (islast == false) {
                return model;
            }

            if (islastRule == false) {
                return model;
            }

            //获取本次消费记录时间之前最新的等级变更信息
            GradeRecord gradeRecord = null;
            if (!CollectionUtils.isEmpty(gradeRecordList)) {
                gradeRecord = gradeRecordList.get(gradeRecordList.size() - 1);
            }
            if (gradeRecord == null) {
                return model;
            }

            var memberCardConfig = memberCardConfigRepository.getById(gradeRecord.getCardTypeAfterId());
            if (memberCardConfig == null) {
                return model;
            }

            //获取用户当前实际会员卡信息
            var mc = memberRepository.getMemberEntityPoolIdAndUserIdNormal(memberPoolId, userId, 0);
            if (mc == null) {
                return model;
            }

            //商场/商家会员卡配置
            var mcConfig = memberCardConfigRepository.getById(mc.getMemberCardConfigId());
            if (mcConfig == null || mcConfig.getBizStatus() != BizStatusEnum.NORMAL.getCode()) {
                return model;
            }
            GradeRecord graderecord_History = gradeRecordRepository.getGradeRecord(mallCard.getMemberPoolId(), mallCard.getUserId(), null, null);
            String strRemark = "";
            if (graderecord_History != null) {
                if (graderecord_History.getGradeType() == GradeTypeEnum.UPGRADE.getCode()) {
                    strRemark = graderecord_History.getRemark();
                }
            }

            MemberCardConfig upgradeMemberCardConfig = new MemberCardConfig();
            GetUpgradeRulesDTO upgradeRules = getUpgradeRules(mallCard.getMemberPoolId(), mallCard.getUserId(), projectId, calculateTime, upgradeMemberCardId, upgradeMemberCardConfig, isRecalculate);

            String remark_De = "退货退积分后等级重算，用户未满足以下条件导致降级：“" + remark + "”";
            if (!StringUtils.isNullOrEmpty(strRemark)) {
                remark_De = "退货退积分后等级重算，用户未满足以下条件导致降级：“" + strRemark + "”";
            }
            //调用第三方规则，当第三方升级规则存在的时候
            if (upgradeRules != null) {
                //当第三方规则的权重高的时候
                if (upgradeRules.getWeight() > 0) {
                    memberCardConfig = upgradeMemberCardConfig;
                    remark_De = upgradeRules.getRemark();
                    gradeChangeRuleId = 0;
                }
                //当第三方权重和当前规则相同的时候
                else if (upgradeRules.getWeight() == 0) {
                    if (upgradeMemberCardConfig.getCardLevel() > memberCardConfig.getCardLevel()) {
                        memberCardConfig = upgradeMemberCardConfig;
                        remark_De = upgradeRules.getRemark();
                        gradeChangeRuleId = 0;
                    }
                }
            }
            model.setIsCallUpgradeRules(true);

            //用户当前会员卡等级大于升级规则目标等级发生降级操作
            if (mcConfig.getCardLevel() > memberCardConfig.getCardLevel()) {
                //remark_De = "退货退积分后等级重算，用户未满足以下条件导致降级：“" + remark + "”";
                if (myEndTime != null) {
                    if (myEndTime.isBefore(LocalDateTime.now())) {
                        myEndTime = myEndTime.plus(1, ChronoUnit.MILLIS);
                        //graderecord.setEndTime(endTime.plus(1, ChronoUnit.MILLIS));
                    } else {
                        myEndTime = null;
                    }
                }
                graderecord = mallCardDeSuper.addDeGradeRecord(gradeChangeRuleId, remark_De, mc, memberCardConfig, projectId, mallName, null, myEndTime, triggerMallID, false, "", businessType, businessName);

            }
            //用户当前会员卡等级小于升级规则目标等级发生升级操作
            else if (mcConfig.getCardLevel() < memberCardConfig.getCardLevel()) {
                remark = "退货退积分重算：“" + remark + "”";
                graderecord = addUpGradeRecord(projectId, mallName, gradeChangeRuleId, remark, mc, memberCardConfig, false, null, null, triggerMallID, myEndTime, false, "", strRefId, businessType, businessName);

            }
        }

        if (graderecord != null) {
            model.setUp(true);
            model.setCardTypeBefore(graderecord.getTitleBefore());
            model.setCardTypeAfter(graderecord.getTitleAfter());
        }

        return model;
    }

    //endregion

    //region 添加升级记录

    /**
     * 添加升级记录
     *
     * @param projectId
     * @param mallName
     * @param gradeChangeRuleId
     * @param remark
     * @param mallcard
     * @param memberCardConfig
     * @param isRecalculate
     * @param consumeCreateTime
     * @param consumeBonusId
     * @return
     */
    public GradeRecord addUpGradeRecord(long projectId, String mallName, long gradeChangeRuleId, String remark, MemberEntity mallcard, MemberCardConfig memberCardConfig,
                                        boolean isRecalculate, LocalDateTime consumeCreateTime, Long consumeBonusId, Long triggerMallID, LocalDateTime endTime, Boolean isBackroll, String biRemark,
                                        String strRefId, int businessType, String businessName) {
        if (consumeBonusId == null) {
            consumeBonusId = Long.valueOf(0);
        }
        var graderecord = new GradeRecord();
        if (isRecalculate == true) {
            //生成升级记录
            graderecord = new GradeRecord();
            graderecord.setCardNo(mallcard.getCardNo());
            graderecord.setMemberPoolId(mallcard.getMemberPoolId());
            graderecord.setCardTypeBeforeId(mallcard.getMemberCardConfigId());
            graderecord.setCardTypeAfterId(memberCardConfig.getId());
            graderecord.setMemberId(mallcard.getId());
            graderecord.setGroupId(mallcard.getGroupId());
            graderecord.setMobile(mallcard.getMobile());
            graderecord.setUserId(mallcard.getUserId());
            graderecord.setConsumeBonusId(consumeBonusId);
            graderecord.setTitleAfter(memberCardConfig.getTitle());
            graderecord.setTitleBefore(mallcard.getTitle());
            graderecord.setGradeType(GradeTypeEnum.UPGRADE.getCode());
            graderecord.setBonus(mallcard.getBonus());
            graderecord.setIsRecalculateCreate(1);
            graderecord.setIsInvalid(0);
            graderecord.setCreateTime((consumeCreateTime == null ? LocalDateTime.now() : consumeCreateTime));
            graderecord.setRemark(remark);
            graderecord.setGradeChangeRuleId(gradeChangeRuleId);
            graderecord.setGradeChangeType(GradeChangeTypeEnum.AUTO_GRADE.getCode());
            graderecord.setUpdateTime(LocalDateTime.now());
            graderecord.setProjectId(projectId);
            graderecord.setTriggerProjectId(triggerMallID);
            graderecord.setBusinessParameter(strRefId);
            graderecord.setBusinessType(businessType);
            graderecord.setBusinessName(businessName);
            if (endTime != null) {
                if (endTime.isBefore(graderecord.getCreateTime())) {
                    //graderecord.setEndTime(endTime.plus(1, ChronoUnit.MILLIS));
                    graderecord.setEndTime(endTime.plus(1, ChronoUnit.MILLIS));
                } else {
                    graderecord.setEndTime(graderecord.getCreateTime());
                }
            }

            gradeRecordMapper.insert(graderecord);
        } else {
            //生成升级记录

            graderecord = new GradeRecord();
            graderecord.setCardNo(mallcard.getCardNo());
            graderecord.setCardTypeBeforeId(mallcard.getMemberCardConfigId());
            graderecord.setCardTypeAfterId(memberCardConfig.getId());
            graderecord.setMemberPoolId(mallcard.getMemberPoolId());
            graderecord.setMemberId(mallcard.getId());
            graderecord.setGroupId(mallcard.getGroupId());
            graderecord.setMobile(mallcard.getMobile());
            graderecord.setUserId(mallcard.getUserId());
            graderecord.setConsumeBonusId(consumeBonusId);
            graderecord.setTitleAfter(memberCardConfig.getTitle());
            graderecord.setTitleBefore(mallcard.getTitle());
            graderecord.setGradeType(GradeTypeEnum.UPGRADE.getCode());
            graderecord.setBonus(BigDecimal.ZERO);
            graderecord.setIsRecalculateCreate(0);
            graderecord.setIsInvalid(0);
            graderecord.setCreateTime(LocalDateTime.now().plus(1, ChronoUnit.MILLIS));
            graderecord.setRemark(remark);
            graderecord.setGradeChangeRuleId(gradeChangeRuleId);
            graderecord.setGradeChangeType(GradeChangeTypeEnum.AUTO_GRADE.getCode());
            graderecord.setProjectId(projectId);
            graderecord.setTriggerProjectId(triggerMallID);
            graderecord.setBusinessParameter(strRefId);
            graderecord.setBusinessType(businessType);
            graderecord.setBusinessName(businessName);
            //升级
            mallcard.setMemberCardConfigId(memberCardConfig.getId());
            mallcard.setTitle(memberCardConfig.getTitle());
            mallcard.setUpdateTime(LocalDateTime.now());

            graderecord.setBizStatus(BizStatusEnum.NORMAL.getCode());
            graderecord.setIsDelete(0);
            if (endTime != null) {
                if (endTime.isBefore(graderecord.getCreateTime())) {
                    graderecord.setEndTime(endTime.plus(1, ChronoUnit.MILLIS));
                } else {
                    graderecord.setEndTime(graderecord.getCreateTime());
                }
            }

            if (!isBackroll) {
                LocalDateTime myCreateTime = graderecord.getCreateTime();
                if (graderecord.getEndTime() != null) {
                    myCreateTime = graderecord.getEndTime();
                }
                graderecord.setRemark("自动升级，\r\n1、动作：升级；规则：" + remark + "；结果：" + graderecord.getTitleBefore() + "调整至" + graderecord.getTitleAfter() + "；时间：" + myCreateTime.format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")) + "。");
                biRemark = remark;
            } else {
                graderecord.setRemark(remark);
            }


            gradeRecordRepository.insertGradeRecordAndUpdateMember(graderecord, mallcard.getId(), mallcard.getMemberCardConfigId(), mallcard.getTitle(), biRemark);

            //apiInvokeTaskBiz.addGradeChangeMsg(mallcard, graderecord, triggerMallID);
            GradeChangeEvent msg = MessageBuilder.buildGradeChangeEvent(mallcard.getUserId(), graderecord);
            messageKeeperContext.getKeeper(MessageTypeEnum.MEMBER_GRADE_CHANGE_EVENT).save(msg);

            //apiInvokeTaskBiz.addMemberAddOrUpdateMsg(mallcard);
        }

        return graderecord;
    }
    //endregion

    //region 计算周期-变更为当前之日起....

    /// <summary>
    /// 计算周期-变更为当前之日起....
    /// </summary>
    /// <param name="startTime"></param>
    /// <param name="gradeYearCondition"></param>
    /// <param name="calculateTime"></param>
    /// <returns></returns>
    private static ThreeTuple<LocalDateTime, LocalDateTime, Boolean> currentTotalCycleCalculate(LocalDateTime startTime, GradeYearConditionEnum gradeYearCondition, LocalDateTime calculateTime) {
        LocalDateTime benginTime = startTime;
        LocalDateTime endTime;
        int addMonth = toGradeYearConditionAddMonth(gradeYearCondition);
        endTime = benginTime.plusMonths(addMonth);
        //当开始时间（升降级时间）大于 计算时间的时候
        //if (benginTime > calculateTime)
        Boolean isPutItBach = true;
        if (benginTime.isAfter(calculateTime)) {
            return TupleUtil.tuple(benginTime, endTime, isPutItBach);
        } else {
            while (true) {
                //if (calculateTime >= benginTime && calculateTime < endTime) {
                if (calculateTime.isAfter(benginTime.plus(-1, ChronoUnit.MILLIS)) && calculateTime.isBefore(endTime)) {
                    break;
                }
                isPutItBach = false;
                benginTime = benginTime.plusMonths(addMonth);
                endTime = benginTime.plusMonths(addMonth);
            }
            return TupleUtil.tuple(benginTime, endTime, isPutItBach);
        }
    }

    //endregion

    //region 根据升级时间条件返回月数

    /// <summary>
    /// 根据升级时间条件返回月数
    /// </summary>
    /// <param name="gradeYearCondition"></param>
    /// <returns></returns>
    private static int toGradeYearConditionAddMonth(GradeYearConditionEnum gradeYearCondition) {
        if (gradeYearCondition == GradeYearConditionEnum.THREE_MONTH) {
            return 3;
        } else if (gradeYearCondition == GradeYearConditionEnum.SIX_MONTH) {
            return 6;
        } else if (gradeYearCondition == GradeYearConditionEnum.NINE_MONTH) {
            return 9;
        } else {
            return gradeYearCondition.getCode() * 12;
        }
    }

    //endregion

    //region 调用第三方升级计算

    /**
     * 调用第三方升级计算
     *
     * @param memberPoolId
     * @param userId
     * @param projectId
     * @param calculateTime
     * @param cardTypeId
     * @return
     */
    public GetUpgradeRulesDTO getUpgradeRules(long memberPoolId, Long userId, Long projectId, LocalDateTime calculateTime, Long cardTypeId, MemberCardConfig upgradeMemberCardConfig, boolean isRecalculate) {
        try {
            MemberPoolConfig mallcardsetting = memberPoolConfigRepository.selectByMemberPoolId(memberPoolId);
            if (mallcardsetting == null || mallcardsetting.getBizStatus() != BizStatusEnum.NORMAL.getCode() ||
                    !mallcardsetting.getIsCustomizedUpgrade().equals(1) || StringUtils.isNullOrEmpty(mallcardsetting.getCustomizedUrl())) {
                return null;
            }
            //"http://openapiext.crm-t.mallcoo.cn/member/GetUpgradeRules";

            String url = mallcardsetting.getCustomizedUrl();
            GetUpgradeRulesRequest request = new GetUpgradeRulesRequest();
            request.setCalculateTime(calculateTime);
            request.setCardTypeId(cardTypeId);
            request.setUserId(userId);
            request.setProjectId(projectId);
            request.setIsRecalculate(isRecalculate);

            ResultVO<BizResult<GetUpgradeRulesDTO>> upgradeRules = customizedApi.getUpgradeRules(url, request);
            if (!upgradeRules.code.equals(1)) {
                LOGGER.info("getUpgradeRules url:" + url, 1);
                return null;
            }
            if (upgradeRules.data == null) {
                LOGGER.info("getUpgradeRules url:" + url, upgradeRules);
                return null;
            }
            if (upgradeRules.data.bizCode != 1) {
                LOGGER.info("getUpgradeRules url:" + url, upgradeRules);
                return null;
            }
            if (upgradeRules.data.data == null) {
                LOGGER.info("getUpgradeRules url:" + url, upgradeRules);
                return null;
            }
            if (upgradeRules.data.data.getCardTypeAfterId() == null) {
                LOGGER.info("upgradeRules.data.data.getCardTypeAfterId() == null url:" + url);
                return null;
            }

            GetUpgradeRulesDTO dto = upgradeRules.data.data;

            MemberCardConfig mobj = memberCardConfigRepository.getById(dto.getCardTypeAfterId());
            if (mobj == null || !mobj.getMemberPoolId().equals(memberPoolId)
                    || mobj.getBizStatus() != BizStatusEnum.NORMAL.getCode()) {
                LOGGER.info("mobj == null || !mobj.getMemberPoolId().equals(memberPoolId) || mobj.getBizStatus() != BizStatusEnum.NORMAL.getCode()  url:" + url);
                return null;
            }
            //region 赋值upgradeMemberCardConfig
            upgradeMemberCardConfig.setId(mobj.getId());
            upgradeMemberCardConfig.setGroupId(mobj.getGroupId());
            upgradeMemberCardConfig.setMemberPoolId(mobj.getMemberPoolId());
            upgradeMemberCardConfig.setTitle(mobj.getTitle());
            upgradeMemberCardConfig.setCode(mobj.getCode());
            upgradeMemberCardConfig.setCardLevel(mobj.getCardLevel());
            upgradeMemberCardConfig.setIsDefault(mobj.getIsDefault());
            upgradeMemberCardConfig.setCreaterId(mobj.getCreaterId());
            upgradeMemberCardConfig.setCreater(mobj.getCreater());
            upgradeMemberCardConfig.setCreateTime(mobj.getCreateTime());
            upgradeMemberCardConfig.setUpdaterId(mobj.getUpdaterId());
            upgradeMemberCardConfig.setUpdater(mobj.getUpdater());
            upgradeMemberCardConfig.setUpdateTime(mobj.getUpdateTime());
            upgradeMemberCardConfig.setBizStatus(mobj.getBizStatus());
            upgradeMemberCardConfig.setIsDelete(mobj.getIsDelete());
            //endregion

            return dto;

        } catch (Exception ex) {
            LOGGER.error("getUpgradeRulesError", ex);
            return null;
        }
    }
    //endregion
}