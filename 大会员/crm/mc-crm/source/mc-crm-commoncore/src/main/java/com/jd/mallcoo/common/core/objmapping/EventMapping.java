package com.jd.mallcoo.common.core.objmapping;

import com.jd.mallcoo.crm.message.api.*;
import com.jd.mallcoo.crm.message.model.*;
import com.jd.mallcoo.crm.message.mq.*;
import com.jd.mallcoo.crm.pojo.UserInfo;
import org.mapstruct.Mapper;
import org.mapstruct.Mapping;
import org.mapstruct.factory.Mappers;

/**
 * @author yuanchengman
 * @date 2021-08-02
 */
@Mapper
public interface EventMapping {
    EventMapping INSTANCE = Mappers.getMapper(EventMapping.class);

    MemberRegisterMqEvent toMemberRegisterMqEvent(MemberRegisterEvent event);

    MemberRegisterApiEvent toMemberRegisterApiEvent(MemberRegisterEvent event);

    UserInfoInnerMsg toUserInfoMsg(UserInfo userInfo);

    BonusLimitApiEvent toBonusLimitApiEvent(BonusLimitEvent event);

    BonusLimitMqEvent toBonusLimitMqEvent(BonusLimitEvent event);

    BonusAuditApiEvent toBonusAuditApiEvent(BonusAuditEvent event);

    BonusAuditMqEvent toBonusAuditMqEvent(BonusAuditEvent event);

    BonusDiscardMqEvent toBonusDiscardMqEvent(BonusDiscardEvent event);

    BonusDiscardApiEvent toBonusDiscardApiEvent(BonusDiscardEvent event);

    BonusChangeApiEvent toBonusChangeApiEvent(BonusChangeEvent event);

    BonusChangeMqEvent toBonusChangeMqEvent(BonusChangeEvent event);

    BonusClearRemindApiMsg toBonusClearRemindApiMsg(BonusClearRemindMsg event);

    BonusClearRemindMqMsg toBonusClearRemindMqMsg(BonusClearRemindMsg event);

    BonusChangeApiMsg toBonusChangeApiMsg(BonusChangeMsg event);

    BonusChangeMqMsg toBonusChangeMqMsg(BonusChangeMsg event);

    DegradePreRemindApiMsg toDegradePreRemindApiMsg(DegradePreRemindMsg event);

    DegradePreRemindMqMsg toDegradePreRemindMqMsg(DegradePreRemindMsg event);

    UpgradePreRemindApiMsg toUpgradePreRemindApiMsg(UpgradePreRemindMsg event);

    UpgradePreRemindMqMsg toUpgradePreRemindMqMsg(UpgradePreRemindMsg event);

    GradeChangeMqEvent toGradeChangeMqEvent(GradeChangeEvent event);

    UserInfoUpdateMqEvent toUserInfoUpdateMqEvent(UserInfoUpdateEvent event);

    UserStateChangeMqEvent toUserStateChangeMqEvent(UserStateChangeEvent event);

    UserStateChangeApiEvent toUserStateChangeApiEvent(UserStateChangeEvent event);

    MemberStateChangeMqEvent toMemberStateChangeMqEvent(MemberStateChangeEvent event);

    MemberStateChangeApiEvent toMemberStateChangeApiEvent(MemberStateChangeEvent event);

    MobileChangeMqEvent toMobileChangeMqEvent(MobileChangeEvent event);

    MobileChangeApiEvent toMobileChangeApiEvent(MobileChangeEvent event);

    UserRiskTypeChangeMqEvent toUserRiskTypeChangeMqEvent(UserRiskTypeChangeEvent event);

    UserRiskTypeChangeApiEvent toUserRiskTypeChangeApiEvent(UserRiskTypeChangeEvent event);

    MemberCardConfigChangeMqEvent toMemberCardConfigChangeMqEvent(MemberCardConfigChangeEvent event);

    MemberCardConfigChangeApiEvent toMemberCardConfigChangeApiEvent(MemberCardConfigChangeEvent event);

    @Mapping(target = "bonusActivityRuleInfoList",ignore = true)
    ConsumeBonusMqEvent toConsumeBonusMqEvent(ConsumeBonusEvent event);

    @Mapping(target = "bonusActivityRuleInfoList",ignore = true)
    ConsumeBonusApiEvent toConsumeBonusApiEvent(ConsumeBonusEvent event);

    MemberRetainApiEvent toMemberRetainApiEvent(MemberRetainEvent event);

    MemberRetainMqEvent toMemberRetainMqEvent(MemberRetainEvent event);

    BonusExDeadLineChangeMqEvent toBonusExDeadLineChangeMqEvent(BonusExDeadLineChangeEvent event);

    BonusExDeadLineChangeApiEvent toBonusExDeadLineChangeApiEvent(BonusExDeadLineChangeEvent event);

    UserInfoUpdateApiEvent toUserInfoUpdateApiEvent(UserInfoInnerMsg userInfo);
}
