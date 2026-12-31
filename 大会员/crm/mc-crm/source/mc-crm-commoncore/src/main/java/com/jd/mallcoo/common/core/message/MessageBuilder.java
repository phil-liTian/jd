package com.jd.mallcoo.common.core.message;

import com.jd.mallcoo.common.core.objmapping.EventMapping;
import com.jd.mallcoo.crm.enums.BonusActionEnum;
import com.jd.mallcoo.crm.message.model.*;
import com.jd.mallcoo.crm.pojo.*;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * @author yuanchengman
 * @date 2021-07-28
 */
public class MessageBuilder {
    /**
     * 构建等级变更事件参数
     *
     * @param userId      用户id
     * @param gradeRecord 等级变更记录
     * @return
     */
    public static GradeChangeEvent buildGradeChangeEvent(Long userId, GradeRecord gradeRecord) {
        GradeChangeEvent event = new GradeChangeEvent();
        event.setUserId(userId);
        event.setBeforeCardTypeId(gradeRecord.getCardTypeBeforeId());
        event.setAfterCardTypeId(gradeRecord.getCardTypeAfterId());
        event.setChangeType(gradeRecord.getGradeType());
        event.setChangeTime(LocalDateTime.now());
        event.setRemark(gradeRecord.getRemark());
        event.setGradeChangeRuleId(gradeRecord.getGradeChangeRuleId());
        event.setGradeChangeType(gradeRecord.getGradeChangeType());
        event.setGradeChangeId(gradeRecord.getId());
        event.setGroupId(gradeRecord.getGroupId());
        event.setProjectId(gradeRecord.getProjectId());
        event.setMessageSwitch(true);
        event.setBusinessParameter(gradeRecord.getBusinessParameter());
        event.setBusinessName(gradeRecord.getBusinessName());
        event.setBusinessType(gradeRecord.getBusinessType());
        return event;
    }

    /**
     * 构建会员注册事件参数
     *
     * @param user     用户
     * @param member   会员
     * @param userInfo
     * @return
     */
    public static MemberRegisterEvent buildMemberRegisterEvent(User user, Member member, UserInfo userInfo) {
        MemberRegisterEvent event = new MemberRegisterEvent();
        event.setMemberId(member.getId());
        event.setUserId(user.getId());
        event.setMobile(user.getMobile());
        event.setDataSource(user.getDataSource());
        event.setCardNo(member.getCardNo());
        event.setCardTypeId(member.getMemberCardConfigId());
        event.setCardTypeTitle(member.getTitle());
        event.setCardLevel(member.getCardLevel());
        event.setCreateTime(member.getCreateTime());
        event.setBonus(BigDecimal.ZERO);
        event.setGroupId(member.getGroupId());
        event.setProjectId(member.getProjectId());
        event.setUserInfo(EventMapping.INSTANCE.toUserInfoMsg(userInfo));
        return event;
    }

    /**
     * 构建会员状态变更事件参数
     *
     * @param member 会员
     * @return
     */
    public static MemberStateChangeEvent buildMemeberStateChangeEvent(Member member, long operatorId, String operator, String remark) {
        MemberStateChangeEvent event = new MemberStateChangeEvent();
        event.setUserId(member.getUserId());
        event.setMemberId(member.getId());
        event.setMobile(member.getMobile());
        event.setBizStatus(member.getBizStatus());
        event.setGroupId(member.getGroupId());
        event.setProjectId(member.getProjectId());
        event.setOperatorId(operatorId);
        event.setOperator(operator);
        event.setRemark(remark);
        return event;
    }

    /**
     * 构建用户资料变更事件参数
     *
     * @param projectId 项目Id
     * @param mobile    手机号
     * @param userInfo  用户资料
     * @return
     */
    public static UserInfoUpdateEvent buildUserInfoUpdateEvent(Long projectId, String mobile, UserInfo userInfo) {
        UserInfoUpdateEvent event = new UserInfoUpdateEvent();
        event.setUserId(userInfo.getUserId());
        event.setMobile(mobile);
        event.setUserInfo(EventMapping.INSTANCE.toUserInfoMsg(userInfo));
        event.setGroupId(userInfo.getGroupId());
        event.setProjectId(projectId);

        return event;
    }

    /**
     * 构建用户状态变更事件参数
     *
     * @param user 用户
     * @return
     */
    public static UserStateChangeEvent buildUserStateChangeEvent(User user, String remark) {
        UserStateChangeEvent event = new UserStateChangeEvent();
        event.setUserId(user.getId());
        event.setMobile(user.getMobile());
        event.setBizStatus(user.getBizStatus());
        event.setGroupId(user.getGroupId());
        event.setProjectId(user.getProjectId());
        event.setRemark(remark);
        return event;
    }

    /**
     * 构建手机号变更事件参数
     *
     * @param member    会员
     * @param oldMobile 旧手机号
     * @return
     */
    public static MobileChangeEvent buildMobileChangeEvent(Member member, String oldMobile) {
        MobileChangeEvent event = new MobileChangeEvent();
        event.setUserId(member.getUserId());
        event.setOldMobile(oldMobile);
        event.setNewMobile(member.getMobile());
        event.setGroupId(member.getGroupId());
        event.setProjectId(member.getProjectId());
        return event;
    }

    /**
     * 构建会员状态变更事件参数
     *
     * @param member     会员
     * @param operator   操作人
     * @param operatorId 操作人Id
     * @param remark     备注
     * @return
     */
    public static MemberStateChangeEvent buildMemberStateChangeEvent(Member member, String operator, long operatorId, String remark) {
        MemberStateChangeEvent event = new MemberStateChangeEvent();
        event.setUserId(member.getUserId());
        event.setMemberId(member.getId());
        event.setMobile(member.getMobile());
        event.setBizStatus(member.getBizStatus());
        event.setGroupId(member.getGroupId());
        event.setProjectId(member.getProjectId());
        event.setRemark(remark);
        event.setOperator(operator);
        event.setOperatorId(operatorId);
        return event;
    }

    /**
     * 构建发送短信消息参数
     *
     * @param groupId   集团id
     * @param projectId 项目id
     * @param mobile    手机号
     * @param content   短信内容
     * @return
     */
    public static SmsMsg buildSmsMsg(Long groupId, Long projectId, String mobile, String content) {
        SmsMsg msg = new SmsMsg();
        msg.setMobile(mobile);
        msg.setContent(content);
        msg.setGroupId(groupId);
        msg.setProjectId(projectId);
        return msg;
    }

    /**
     * @param member
     * @param refId
     * @param bonusAction
     * @param discardRemark
     * @return
     */
    public static BonusDiscardEvent buildConsumeBonusDiscardEvent(Member member, String refId, BonusActionEnum bonusAction, String discardRemark,Long projectId) {
        BonusDiscardEvent event = new BonusDiscardEvent();
        event.setUserId(member.getUserId());
        event.setRefId(refId);
        event.setBonusAction(bonusAction.getCode());
        event.setRemark(discardRemark);
        event.setMemeberId(member.getId());
        event.setGroupId(member.getGroupId());
        event.setProjectId(projectId!=null?projectId: member.getProjectId());
        return event;
    }


    /**
     * 构建积分变更事件参数
     *
     * @param groupId            集团id
     * @param projectId          项目id
     * @param userId             用户i
     * @param refId              refId
     * @param bonusAction        积分类型
     * @param changeTime         修改时间
     * @param remark             备注
     * @param updatedBonus       变更的积分
     * @param totalBonus         总共可用的积分
     * @param businessSourceId   业务Id
     * @param businessSourceData 业务参数
     * @param cardTypeId         卡级Id
     * @return
     */
    public static BonusChangeEvent buildBonusChangeEvent(Long groupId, Long projectId,
                                                         Long userId, String refId, Integer bonusAction, LocalDateTime changeTime,
                                                         String remark, BigDecimal updatedBonus, BigDecimal totalBonus,
                                                         String businessSourceId, String businessSourceData, Long cardTypeId) {
        BonusChangeEvent event = new BonusChangeEvent();
        event.setUserId(userId);
        event.setRefId(refId);
        event.setBonusAction(bonusAction);
        event.setUpdatedBonus(updatedBonus);
        event.setUsableBonus(totalBonus);
        event.setChangeTime(changeTime);
        event.setRemark(remark);
        event.setBusinessSourceId(businessSourceId);
        event.setBusinessSourceData(businessSourceData);
        event.setCardTypeId(cardTypeId);
        event.setGroupId(groupId);
        event.setProjectId(projectId);
        return event;
    }

    /**
     * 构建积分审核事件参数
     *
     * @param bonusHistoryUser 积分变更记录
     * @param refId            refId
     * @param usableBonus      当前可用积分
     * @return
     */
    public static BonusAuditEvent buildBonusAuditEvent(BonusHistoryUser bonusHistoryUser, String refId, BigDecimal usableBonus) {
        BonusAuditEvent event = new BonusAuditEvent();
        event.setUserId(bonusHistoryUser.getUserId());
        event.setRefId(refId);
        event.setBonusAction(bonusHistoryUser.getBonusAction());
        event.setBonus(bonusHistoryUser.getBonus());
        event.setCurrentBonus(usableBonus);
        event.setAuditStatus(bonusHistoryUser.getAuditStatus());
        event.setAuditTime(bonusHistoryUser.getAuditTime());
        event.setRemark(bonusHistoryUser.getAuditRemark());
        event.setGroupId(bonusHistoryUser.getGroupId());
        event.setProjectId(bonusHistoryUser.getProjectId());
        return event;
    }

    /**
     * 构建积分上限事件参数
     *
     * @param groupId              集团id
     * @param projectId            项目id
     * @param userId               用户id
     * @param refId                refId
     * @param shopId               商户id
     * @param bonus                本次触发上限的值
     * @param ruleValue            本次触发上限的规则值
     * @param bonusAction          触发积分上限的类型
     * @param currentBonusAction   本次积分类型
     * @param bonusLimitSceneType  积分上限场景类型（1:商场，2:商户，3:业态）
     * @param bonusLimitObjType    积分上限对象类型（1:商场Or商户，2:个人）
     * @param bonusLimitActionType 积分上限动作类型 （1:积分，2:次数，3:金额）
     * @param bonusLimitTimeType   积分上限时间类型 1:每天，2:每月，3:每年）
     * @param desc                 备注
     * @return
     */
    public static BonusLimitEvent buildBonusLimitEvent(Long groupId, Long projectId, Long userId, String refId, Long shopId,
                                                       BigDecimal bonus, String ruleValue, BonusActionEnum bonusAction,
                                                       BonusActionEnum currentBonusAction, int bonusLimitSceneType, int bonusLimitObjType,
                                                       int bonusLimitActionType, int bonusLimitTimeType, String desc) {
        BonusLimitEvent event = new BonusLimitEvent();
        event.setUserId(userId);
        event.setRefId(refId);
        event.setShopId(shopId);
        event.setValue(bonus.toString());
        event.setRuleValue(ruleValue);
        event.setLimitBonusAction(bonusAction.getCode());
        event.setCurrentBonusAction(currentBonusAction.getCode());
        event.setLimitSceneType(bonusLimitSceneType);
        event.setLimitObjType(bonusLimitObjType);
        event.setLimitActionType(bonusLimitActionType);
        event.setLimitTimeType(bonusLimitTimeType);
        event.setRemark(desc);
        event.setGroupId(groupId);
        event.setProjectId(projectId);
        return event;
    }

    public static BonusChangeMsg buildBonusChangeMsg(Long groupId, Long projectId, Long userId, String mobile, String cardNo,
                                                     BigDecimal currentBonus, BigDecimal updateBonus, LocalDateTime bonusTime,
                                                     int bonusEvent, String remark, LocalDateTime sendTime) {
        BonusChangeMsg msg = new BonusChangeMsg();
        msg.setUserId(userId);
        msg.setMobile(mobile);
        msg.setCardNo(cardNo);
        msg.setCurrentBonus(currentBonus);
        msg.setChangeBonus(updateBonus);
        msg.setChangeTime(bonusTime);
        msg.setBonusEvent(bonusEvent);
        msg.setSendTime(sendTime);
        msg.setRemark(remark);
        msg.setGroupId(groupId);
        msg.setProjectId(projectId);
        return msg;
    }

    public static UpgradePreRemindMsg buildUpgradeRemindMsg(Long groupId, Long projectId, Long userId, String mobile,
                                                            String currentGrade, String targetGrade, LocalDateTime gradeUpTime,
                                                            String remark, Long conditionValue, Long currentValue,
                                                            LocalDateTime sendTime) {
        UpgradePreRemindMsg msg = new UpgradePreRemindMsg();
        msg.setUserId(userId);
        msg.setMobile(mobile);
        msg.setCurrentCardTitle(currentGrade);
        msg.setTargetCardTitle(targetGrade);
        msg.setGradeUpTime(gradeUpTime);
        msg.setRemark(remark);
        msg.setConditionValue(String.valueOf(conditionValue));
        msg.setCurrentValue(String.valueOf(currentValue));
        msg.setSendTime(sendTime);
        msg.setGroupId(groupId);
        msg.setProjectId(projectId);
        return msg;
    }

    public static DegradePreRemindMsg buildDegradeRemindMsg(Long groupId, Long projectId, Long userId, String mobile,
                                                            String currentGrade, String targetGrade, LocalDateTime gradeDownTime,
                                                            String remark, Long conditionValue, Long currentValue, LocalDateTime dtSendTime) {
        DegradePreRemindMsg msg = new DegradePreRemindMsg();
        msg.setUserId(userId);
        msg.setMobile(mobile);
        msg.setCurrentCardTitle(currentGrade);
        msg.setTargetCardTitle(targetGrade);
        msg.setGradeDownTime(gradeDownTime);
        msg.setRemark(remark);
        msg.setConditionValue(String.valueOf(conditionValue));
        msg.setCurrentValue(String.valueOf(currentValue));
        msg.setSendTime(dtSendTime);
        msg.setGroupId(groupId);
        msg.setProjectId(projectId);
        return msg;
    }


    public static BonusClearRemindMsg buildBonusClearRemindMsg(BonusClearRemindsendMessageTask obj, Bonus bonus) {
        BonusClearRemindMsg msg = new BonusClearRemindMsg();
        msg.setUserId(obj.getUserId());
        msg.setMobile(obj.getMobile());
        msg.setCurrentExpireBonus(BigDecimal.valueOf(obj.getCurExpireScore()));
        msg.setTotalExpireBonus(BigDecimal.valueOf(obj.getTotalExpireScore()));
        msg.setExpireTime(obj.getExpireTime());
        msg.setSendTime(obj.getSendTime());
        if (bonus == null) {
            msg.setUsableBonus(BigDecimal.ZERO);
        } else {
            msg.setUsableBonus(bonus.getBonus());
        }
        msg.setGroupId(obj.getGroupId());
        msg.setProjectId(obj.getProjectId());
        return msg;
    }

    public static UserRiskTypeChangeEvent buildUserRiskTypeEvent(User user) {
        UserRiskTypeChangeEvent event = new UserRiskTypeChangeEvent();
        event.setUserId(user.getId());
        event.setMobile(user.getMobile());
        event.setRiskType(user.getBlackOrWhite());
        event.setGroupId(user.getGroupId());
        event.setProjectId(user.getProjectId());

        return event;
    }

    public static MemberCardConfigChangeEvent buildMemberCardTypeChangeEvent(MemberCardConfig config) {
        MemberCardConfigChangeEvent event = new MemberCardConfigChangeEvent();
        event.setMemberCardConfigId(config.getId());
        event.setMemberPoolId(config.getMemberPoolId());
        event.setTitle(config.getTitle());
        event.setCode(config.getCode());
        event.setCardLevel(config.getCardLevel());
        event.setIsDefault(config.getIsDefault());
        event.setPhoto(config.getPhoto());
        event.setBizStatus(config.getBizStatus());
        event.setGroupId(config.getGroupId());
        event.setProjectId(0L);

        return event;
    }

    /**
     * 构建消费积分事件参数
     *
     * @param bonusHistoryUser 积分变更记录
     * @param consume          消费
     * @param currentBonus     当前可用积分
     * @return
     */
    public static ConsumeBonusEvent buildConsumeBonusEvent(BonusHistoryUser bonusHistoryUser, Consume consume, BigDecimal currentBonus) {
        ConsumeBonusEvent event = new ConsumeBonusEvent();
        event.setUserId(bonusHistoryUser.getUserId());
        event.setRefId(consume.getRefId());
        event.setMobile(bonusHistoryUser.getMobile());
        event.setUpdatedBonus(bonusHistoryUser.getRealBonus());
        event.setCurrentBonus(currentBonus);
        event.setChangeTime(bonusHistoryUser.getBonusTime());
        event.setShopId(consume.getShopId());
        event.setAmount(consume.getAmount());
        event.setTradeId(consume.getTradeId());
        event.setTradeNo(consume.getTradeNo());
        event.setTradeSerialNo(consume.getTradeSerialNo());
        event.setDeviceId(consume.getDeviceId());
        event.setTradeTime(consume.getTradeTime());
        event.setConsBonusOrigin(consume.getConsBonusorigin());
        event.setAppChannelId(consume.getAppChannelID());
        event.setAppChannelName(consume.getAppChannelName());
        event.setRemark(bonusHistoryUser.getBhuDesc());
        event.setBusinessSourceId(bonusHistoryUser.getBusinessSourceId());
        event.setBusinessSourceData(bonusHistoryUser.getBusinessSourceData());
        event.setConsumePhotoList(consume.getConsumePhotoList());
        event.setCardTypeId(bonusHistoryUser.getCardTypeId());
        event.setGroupId(bonusHistoryUser.getGroupId());
        event.setProjectId(bonusHistoryUser.getProjectId());
        return event;
    }

    public static MemberRetainEvent getMemberRetainEventMsg(GradeRecord objInsert) {
        MemberRetainEvent msg = new MemberRetainEvent();
        msg.setUserId(objInsert.getUserId());
        msg.setCurCardID(objInsert.getCardTypeBeforeId());
        msg.setCurCardTitle(objInsert.getTitleBefore());
        msg.setTargetCardID(objInsert.getCardTypeAfterId());
        msg.setTargetCardTitle(objInsert.getTitleAfter());
        msg.setExecutionTime(objInsert.getCreateTime());
        msg.setRemark(objInsert.getRemark());
        msg.setGroupId(objInsert.getGroupId());
        msg.setProjectId(objInsert.getProjectId());
        msg.setMessageSwitch(false);
        msg.setSendTime(null);
        return msg;
    }
}
