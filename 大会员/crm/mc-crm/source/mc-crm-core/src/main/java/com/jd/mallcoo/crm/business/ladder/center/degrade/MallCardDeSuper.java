package com.jd.mallcoo.crm.business.ladder.center.degrade;

import com.jd.mallcoo.common.core.message.MessageBuilder;
import com.jd.mallcoo.common.core.message.MessageKeeperContext;
import com.jd.mallcoo.crm.contract.response.dto.MallCardUpDeDTO;
import com.jd.mallcoo.crm.domain.ConsBonusHistoryUserDayCountEntity;
import com.jd.mallcoo.crm.domain.MemberEntity;
import com.jd.mallcoo.crm.enums.*;
import com.jd.mallcoo.crm.message.model.GradeChangeEvent;
import com.jd.mallcoo.crm.message.model.MemberRetainEvent;
import com.jd.mallcoo.crm.pojo.*;
import com.jd.mallcoo.crm.pojo.json.MallCardPreDeDetail;
import com.jd.mallcoo.crm.repository.*;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import javax.annotation.Resource;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.time.temporal.ChronoUnit;
import java.util.List;
import java.util.stream.Collectors;

@Service
public class MallCardDeSuper {

    @Resource
    private ConsBonusHistoryRepository consBonusHistoryRepository;
    @Resource
    private BonusHistoryUserRepository bonusHistoryUserRepository;
    @Resource
    private MemberRepository memberRepository;
    @Resource
    private MemberCardConfigRepository memberCardConfigRepository;
    @Resource
    private GradeRecordRepository gradeRecordRepository;
    @Autowired
    private MessageKeeperContext messageKeeperContext;
    @Resource
    private MemberGradingMessageSettingRepository memberGradingMessageSettingRepository;


    //region 修改会员卡信息并添加降级记录(预降级记录)

    /**
     * 修改会员卡信息并添加降级记录(预降级记录)
     *
     * @param gradeChangeRuleId
     * @param remark
     * @param mallcard
     * @param memberCardConfig
     * @param projectId
     * @param mallName
     * @param startTime
     * @param endTime
     * @return
     */
    public static GradeRecord addDeGradeRecordPre(long gradeChangeRuleId, String remark, MemberEntity mallcard, MemberCardConfig memberCardConfig, long projectId, String mallName, LocalDateTime startTime, LocalDateTime endTime) {
        //生成降级记录
        var graderecord = new GradeRecord();
        graderecord.setCardNo(mallcard.getCardNo());
        graderecord.setCardTypeBeforeId(mallcard.getMemberCardConfigId());
        graderecord.setCardTypeAfterId(memberCardConfig.getId());
        graderecord.setMemberId(mallcard.getId());
        graderecord.setGroupId(mallcard.getGroupId());
        graderecord.setMemberPoolId(mallcard.getMemberPoolId());
        graderecord.setProjectId(mallcard.getProjectId());
        graderecord.setMobile(mallcard.getMobile());
        graderecord.setUserId(mallcard.getUserId());
        graderecord.setTitleAfter(memberCardConfig.getTitle());
        graderecord.setTitleBefore(mallcard.getTitle());
        graderecord.setGradeType(GradeTypeEnum.DEGRADE.getCode());
        graderecord.setBonus(mallcard.getBonus());
        graderecord.setGradeChangeRuleId(gradeChangeRuleId);
        graderecord.setRemark(remark);
        graderecord.setGradeChangeType(GradeChangeTypeEnum.AUTO_GRADE.getCode());
        graderecord.setEndTime(startTime);
        graderecord.setStartTime(startTime);
        graderecord.setCreateTime(LocalDateTime.now());
        graderecord.setUpdateTime(LocalDateTime.now());
        graderecord.setBizStatus(BizStatusEnum.NORMAL.getCode());
        graderecord.setBusinessParameter("");
        return graderecord;
    }
    //endregion

    //region 降级预计算

    /**
     * 降级预计算
     *
     * @param memberPoolId
     * @param bonusPoolId
     * @param userId
     * @param conditionValue
     * @param mallCardPreDeDetail
     * @return
     */
    public MallCardUpDeDTO mallCardDeByPreAsync(long memberPoolId, long bonusPoolId, long userId, BigDecimal conditionValue, MallCardPreDeDetail mallCardPreDeDetail) {
        MallCardUpDeDTO model = new MallCardUpDeDTO();

        BigDecimal amountTotalCount = BigDecimal.valueOf(0);
        switch (DeGradeConditionEnum.getEnum(mallCardPreDeDetail.getDeGradeCondition())) {
            case CONSUMETIMELESS: {
                var consBonusHistoryList1 = consBonusHistoryRepository.getDegradeBonusHistoryList(memberPoolId, userId, mallCardPreDeDetail.getStartTime(), mallCardPreDeDetail.getEndTime(), null, Long.valueOf(0));
                var consBonusHistoryList = getUserConsBonusHistoryList(consBonusHistoryList1, mallCardPreDeDetail);
                amountTotalCount = CollectionUtils.isEmpty(consBonusHistoryList) ? new BigDecimal("0") : BigDecimal.valueOf(consBonusHistoryList.size());
                //amountTotalCount = BigDecimal.valueOf(consBonusHistoryRepository.getDeConsBonusHistoryCount(memberPoolId, userId, mallCardPreDeDetail.getStartTime(), mallCardPreDeDetail.getEndTime(), null, Long.valueOf(0), shopList));
                mallCardPreDeDetail.setRemark(mallCardPreDeDetail.getRemark() + "消费次数小于");
                break;
            }
            case BONUSLESS: {
                //获取会员积分变更历史
                var bonusHistoryList = bonusHistoryUserRepository.getDegradeBonusHistoryList(memberPoolId, userId, mallCardPreDeDetail.getStartTime(), mallCardPreDeDetail.getEndTime());
                amountTotalCount = CollectionUtils.isEmpty(bonusHistoryList) ? new BigDecimal("0") : bonusHistoryList.stream().map(BonusHistoryUser::getRealBonus).reduce(BigDecimal::add).get();
                mallCardPreDeDetail.setRemark(mallCardPreDeDetail.getRemark() + "获得积分值小于");
                break;
            }
            case MONEYLESS: {
                //获取会员消费积分历史
                var consBonusHistoryList1 = consBonusHistoryRepository.getDegradeBonusHistoryList(memberPoolId, userId, mallCardPreDeDetail.getStartTime(), mallCardPreDeDetail.getEndTime(), null, Long.valueOf(0));
                var consBonusHistoryList = getUserConsBonusHistoryList(consBonusHistoryList1, mallCardPreDeDetail);
                amountTotalCount = CollectionUtils.isEmpty(consBonusHistoryList) ? new BigDecimal("0") : consBonusHistoryList.stream().map(ConsBonusHistory::getRealAmount).reduce(BigDecimal::add).get();
                mallCardPreDeDetail.setRemark(mallCardPreDeDetail.getRemark() + "消费金额小于");
                break;
            }
            case CONSUMEBONUSLESS: {
                var consBonusHistoryList1 = consBonusHistoryRepository.getDegradeBonusHistoryList(memberPoolId, userId, mallCardPreDeDetail.getStartTime(), mallCardPreDeDetail.getEndTime(), Long.valueOf(0), null);
                var consBonusHistoryList = getUserConsBonusHistoryList(consBonusHistoryList1, mallCardPreDeDetail);
                amountTotalCount = CollectionUtils.isEmpty(consBonusHistoryList) ? new BigDecimal("0") : consBonusHistoryList.stream().map(ConsBonusHistory::getRealBonus).reduce(BigDecimal::add).get();
                mallCardPreDeDetail.setRemark(mallCardPreDeDetail.getRemark() + "消费积分小于");
                break;
            }
            case DAYCONSUMELESS: {
                ConsBonusHistoryUserDayCountEntity consBonusHistoryUserDayCount = consBonusHistoryRepository.getConsBonusHistoryUserDayCount(memberPoolId, userId, mallCardPreDeDetail.getStartTime(), mallCardPreDeDetail.getEndTime(), mallCardPreDeDetail.getShopIds(), mallCardPreDeDetail.getProjectIds(), mallCardPreDeDetail.getNotShopIds(), mallCardPreDeDetail.getNotProjectIds());
                amountTotalCount = BigDecimal.ZERO;
                LocalDateTime myStartTime = LocalDateTime.now().toLocalDate().atTime(0, 0, 0);
                if (consBonusHistoryUserDayCount != null) {
                    amountTotalCount = consBonusHistoryUserDayCount.getAmountTotal();
                    //如果发现没有符合必须要降级的，反查一下当天的消费情况；
                    if (amountTotalCount.compareTo(conditionValue) == -1 && myStartTime.isAfter(mallCardPreDeDetail.getStartTime())) {
                        ConsBonusHistoryUserDayCountEntity consBonusHistoryUserDayCount2 = null;
//                        if (myStartTime.isBefore(mallCardPreDeDetail.getStartTime())) {
//                            //var consBonusHistoryUserDayCount2 = //consBonusHistoryRepository.getConsBonusHistoryUserDayCount(memberPoolId, userId, myStartTime, LocalDateTime.now().toLocalDate().atTime(0, 0, 0).plusDays(1).plus(-1, ChronoUnit.MILLIS), mallCardPreDeDetail.getShopIds(), mallCardPreDeDetail.getProjectIds(), mallCardPreDeDetail.getNotShopIds(), mallCardPreDeDetail.getNotProjectIds());
//
//                            consBonusHistoryUserDayCount2 = consBonusHistoryRepository.getConsBonusHistoryUserDayCount(memberPoolId, userId, mallCardPreDeDetail.getStartTime(), mallCardPreDeDetail.getEndTime(), mallCardPreDeDetail.getShopIds(), mallCardPreDeDetail.getProjectIds(), mallCardPreDeDetail.getNotShopIds(), mallCardPreDeDetail.getNotProjectIds());
//                        } else {
                        consBonusHistoryUserDayCount2 = consBonusHistoryRepository.getConsBonusHistoryUserDayCount(memberPoolId, userId, myStartTime, mallCardPreDeDetail.getEndTime(), mallCardPreDeDetail.getShopIds(), mallCardPreDeDetail.getProjectIds(), mallCardPreDeDetail.getNotShopIds(), mallCardPreDeDetail.getNotProjectIds());
//                        }

                        if (consBonusHistoryUserDayCount2 != null) {
                            amountTotalCount = consBonusHistoryUserDayCount2.getAmountTotal();
                        } else {
                            amountTotalCount = BigDecimal.ZERO;
                        }
                    }
                }
                mallCardPreDeDetail.setRemark(mallCardPreDeDetail.getRemark() + "每日消费金额小于");
                break;
            }
            default:
                break;
        }
        mallCardPreDeDetail.setRemark(mallCardPreDeDetail.getRemark() + conditionValue.longValue());

        mallCardPreDeDetail.setCurrentConditionValue(amountTotalCount);
        //获取会员卡
        MemberEntity mallCard = memberRepository.getMemberEntityPoolIdAndUserIdNormal(memberPoolId, userId, 0);

        //amountTotalCount<conditionValue
        if (amountTotalCount.compareTo(conditionValue) == -1) {
            var memberCardConfig = memberCardConfigRepository.getById(mallCardPreDeDetail.getCardTypeAfterId());
            // var mallcardCardConfig=await memberCardConfigRepo.GetAsync(mallCard.CardTypeID);
            if (memberCardConfig != null && memberCardConfig.getBizStatus() == BizStatusEnum.NORMAL.getCode()) {
                //生成降级记录
                var graderecord = addDeGradeRecordPre(mallCardPreDeDetail.getGradeChangeRuleId(), mallCardPreDeDetail.getRemark(), mallCard, memberCardConfig, 0, "", mallCardPreDeDetail.getStartTime(), mallCardPreDeDetail.getEndTime());
                model.setUp(true);
                model.setCardTypeBefore(graderecord.getTitleBefore());
                model.setCardTypeAfter(graderecord.getTitleAfter());
                mallCardPreDeDetail.setDe(true);
            }
        }

        return model;
    }

    private List<ConsBonusHistory> getUserConsBonusHistoryList(List<ConsBonusHistory> consBonusHistoryList, MallCardPreDeDetail mallCardPreDeDetail) {
        if (!CollectionUtils.isEmpty(mallCardPreDeDetail.getShopIds()) && !CollectionUtils.isEmpty(mallCardPreDeDetail.getProjectIds())) {
            consBonusHistoryList = consBonusHistoryList.stream().filter(f -> mallCardPreDeDetail.getShopIds().contains(f.getShopId()) || mallCardPreDeDetail.getProjectIds().contains(f.getProjectId())).collect(Collectors.toList());
        } else if (!CollectionUtils.isEmpty(mallCardPreDeDetail.getShopIds())) {
            consBonusHistoryList = consBonusHistoryList.stream().filter(f -> mallCardPreDeDetail.getShopIds().contains(f.getShopId())).collect(Collectors.toList());
        } else if (!CollectionUtils.isEmpty(mallCardPreDeDetail.getProjectIds())) {
            consBonusHistoryList = consBonusHistoryList.stream().filter(f -> mallCardPreDeDetail.getProjectIds().contains(f.getProjectId())).collect(Collectors.toList());
        }

        if (!CollectionUtils.isEmpty(mallCardPreDeDetail.getNotShopIds())) {
            consBonusHistoryList = consBonusHistoryList.stream().filter(f -> !mallCardPreDeDetail.getNotShopIds().contains(f.getShopId())).collect(Collectors.toList());
        }
        if (!CollectionUtils.isEmpty(mallCardPreDeDetail.getNotProjectIds())) {
            consBonusHistoryList = consBonusHistoryList.stream().filter(f -> !mallCardPreDeDetail.getNotProjectIds().contains(f.getProjectId())).collect(Collectors.toList());
        }
        return consBonusHistoryList;
    }
    //endregion

    //region 修改会员卡信息并添加降级记录

    /**
     * 修改会员卡信息并添加降级记录
     */
    public GradeRecord addDeGradeRecord(long gradeChangeRuleId, String remark, MemberEntity mallcard, MemberCardConfig memberCardConfig, long projectId, String mallName, LocalDateTime startTime, LocalDateTime endTime, long triggerProjectId, Boolean isBackroll, String biRemark, int businessType, String businessName) {
        //生成降级记录
        var graderecord = new GradeRecord();
        graderecord.setCardNo(mallcard.getCardNo());
        graderecord.setCardTypeBeforeId(mallcard.getMemberCardConfigId());
        graderecord.setCardTypeAfterId(memberCardConfig.getId());
        graderecord.setMemberId(mallcard.getId());
        graderecord.setGroupId(mallcard.getGroupId());
        graderecord.setMemberPoolId(mallcard.getMemberPoolId());
        graderecord.setMobile(mallcard.getMobile());
        graderecord.setUserId(mallcard.getUserId());
        graderecord.setTitleAfter(memberCardConfig.getTitle());
        graderecord.setTitleBefore(mallcard.getTitle());
        graderecord.setGradeType(GradeTypeEnum.DEGRADE.getCode());
        graderecord.setBonus(BigDecimal.ZERO);
        graderecord.setGradeChangeRuleId(gradeChangeRuleId);
        graderecord.setRemark(remark);
        graderecord.setGradeChangeType(GradeChangeTypeEnum.AUTO_GRADE.getCode());
        graderecord.setProjectId(projectId);
        graderecord.setStartTime(startTime);
        graderecord.setEndTime(endTime);
        graderecord.setUpdateTime(LocalDateTime.now());
        graderecord.setCreateTime(LocalDateTime.now());
        graderecord.setBizStatus(BizStatusEnum.NORMAL.getCode());
        graderecord.setIsDelete(0);
        graderecord.setTriggerProjectId(triggerProjectId);
        graderecord.setBusinessParameter("");
        graderecord.setBusinessType(businessType);
        graderecord.setBusinessName(businessName);

        if (!isBackroll) {
            LocalDateTime myCreateTime = graderecord.getCreateTime();
            if (graderecord.getEndTime() != null) {
                myCreateTime = graderecord.getEndTime();
            }
            graderecord.setRemark("自动降级，\r\n1、动作：降级；规则：" + remark + "；结果：" + graderecord.getTitleBefore() + "调整至" + graderecord.getTitleAfter() + "；时间：" + myCreateTime.format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")) + "。");
            biRemark = remark;
        } else {
            graderecord.setRemark(remark);
        }

        //降级
        mallcard.setMemberCardConfigId(memberCardConfig.getId());
        mallcard.setCardTitle(memberCardConfig.getTitle());
        mallcard.setTitle(memberCardConfig.getTitle());
        mallcard.setUpdateTime(LocalDateTime.now());


        gradeRecordRepository.insertGradeRecordAndUpdateMember(graderecord, mallcard.getId(), mallcard.getMemberCardConfigId(), mallcard.getTitle(), biRemark);

        //apiInvokeTaskBiz.addGradeChangeMsg(mallcard, graderecord,triggerProjectId);
        GradeChangeEvent msg = MessageBuilder.buildGradeChangeEvent(mallcard.getUserId(), graderecord);
        MemberGradingMessageSetting myMallCardGradingMessageSettingObj = memberGradingMessageSettingRepository.getMemberGradingMessageSetting(mallcard.getMemberPoolId(), GradeTypeEnum.DEGRADE);
        if (myMallCardGradingMessageSettingObj != null) {

            if (myMallCardGradingMessageSettingObj.getMessageSwitch().equals(1)) {
                msg.setMessageSwitch(true);
                if (myMallCardGradingMessageSettingObj.getTimes() == null) {
                    myMallCardGradingMessageSettingObj.setTimes(LocalDateTime.now().toLocalDate().atTime(0, 0, 0));
                }
                LocalDateTime mySendTime = LocalDateTime.now().toLocalDate().atTime(myMallCardGradingMessageSettingObj.getTimes().getHour(), myMallCardGradingMessageSettingObj.getTimes().getMinute(), myMallCardGradingMessageSettingObj.getTimes().getSecond());
                if (mySendTime.isBefore(LocalDateTime.now().plus(1, ChronoUnit.MILLIS))) {
                    msg.setSendTime(null);
                } else {
                    msg.setSendTime(mySendTime);
                }
            } else {
                msg.setMessageSwitch(false);
                msg.setSendTime(null);
            }

        } else {
            msg.setMessageSwitch(true);
            msg.setSendTime(null);
        }
        messageKeeperContext.getKeeper(MessageTypeEnum.MEMBER_GRADE_CHANGE_EVENT).save(msg);

        //apiInvokeTaskBiz.addMemberAddOrUpdateMsg(mallcard);

        return graderecord;
    }

    //endregion

    //region 添加保级记录

    /**
     * 添加保级记录
     *
     * @param startTime
     * @param endTime
     * @param memberCardConfig
     * @param mallcard
     * @return
     */
    public GradeRecord addGradingGradeRecord(LocalDateTime startTime, LocalDateTime endTime, MemberCardConfig
            memberCardConfig, Member mallcard, String remark, Boolean isGradeWhiteBj, int businessType, String
                                                     businessName, GradeChangeTypeEnum gradeChangeTypeEnum) {
        var objInsert = new GradeRecord();
        objInsert.setEndTime(endTime);
        objInsert.setCreateTime(endTime);
        objInsert.setStartTime(startTime);
        objInsert.setMemberPoolId(mallcard.getMemberPoolId());
        objInsert.setBonus(BigDecimal.valueOf(0));
        objInsert.setCardNo(mallcard.getCardNo());
        objInsert.setCardTypeAfterId(memberCardConfig.getId());
        objInsert.setTitleAfter(memberCardConfig.getTitle());
        objInsert.setTitleBefore(memberCardConfig.getTitle());
        objInsert.setCardTypeBeforeId(memberCardConfig.getId());
        objInsert.setUpdateTime(LocalDateTime.now());
        //objInsert.setGradeChangeType(GradeChangeTypeEnum.AUTO_GRADE.getCode());
        objInsert.setGradeChangeType(gradeChangeTypeEnum.getCode());
        objInsert.setGradeType(GradeTypeEnum.GRADING.getCode());
        objInsert.setIsCreateCard(0);
        objInsert.setIsInvalid(0);
        objInsert.setGroupId(mallcard.getGroupId());
        objInsert.setMemberId(mallcard.getId());
        //objInsert.setRemark("保级");
        objInsert.setRemark(remark);
        objInsert.setProjectId(mallcard.getProjectId());
        objInsert.setMobile(mallcard.getMobile());
        objInsert.setBizStatus(BizStatusEnum.NORMAL.getCode());
        objInsert.setUserId(mallcard.getUserId());
        LocalDateTime myCreateTime = objInsert.getCreateTime();
        if (objInsert.getEndTime() != null) {
            myCreateTime = objInsert.getEndTime();
        }
        objInsert.setRemark("保级，\r\n1、动作：保级；规则：" + objInsert.getRemark() + "；结果：" + memberCardConfig.getTitle() + "调整至" + memberCardConfig.getTitle() + "；时间：" + myCreateTime.format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")) + "。");
        objInsert.setBusinessParameter("");
        objInsert.setBusinessType(businessType);
        objInsert.setBusinessName(businessName);
        gradeRecordRepository.insert(objInsert, "保级");

        if (!isGradeWhiteBj) {
            MemberRetainEvent msg = MessageBuilder.getMemberRetainEventMsg(objInsert);
            var myMallCardGradingMessageSettingObj = memberGradingMessageSettingRepository.getMemberGradingMessageSetting(mallcard.getMemberPoolId(), GradeTypeEnum.GRADING);
            if (myMallCardGradingMessageSettingObj != null && myMallCardGradingMessageSettingObj.getMessageSwitch().equals(1)) {
                if (myMallCardGradingMessageSettingObj.getTimes() == null) {
                    myMallCardGradingMessageSettingObj.setTimes(LocalDateTime.now().toLocalDate().atTime(0, 0, 0));
                }
                msg.setMessageSwitch(true);
                msg.setSendTime(LocalDateTime.now().toLocalDate().atTime(myMallCardGradingMessageSettingObj.getTimes().getHour(), myMallCardGradingMessageSettingObj.getTimes().getMinute(), myMallCardGradingMessageSettingObj.getTimes().getSecond()));
                if (msg.getSendTime().isBefore(LocalDateTime.now().plus(1, ChronoUnit.MILLIS))) {
                    msg.setSendTime(null);
                }
            }
            messageKeeperContext.getKeeper(MessageTypeEnum.MEMBER_RETAIN_MSG).save(msg);
        }
        return objInsert;
    }


    //endregion
}


