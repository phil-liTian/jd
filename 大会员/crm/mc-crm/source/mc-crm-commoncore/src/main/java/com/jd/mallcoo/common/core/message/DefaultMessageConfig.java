package com.jd.mallcoo.common.core.message;

import com.jd.mallcoo.common.core.message.runner.mq.RabbitMqUtil;
import com.jd.mallcoo.crm.enums.MessageTypeEnum;

import java.util.HashMap;
import java.util.Map;

/**
 * 默认配置
 *
 * @author yuanchengman
 * @date 2021-09-01
 */
class DefaultMessageConfig {
    public static final String EVENT_EXCHANGE_NAME = RabbitMqUtil.EVENT_EXCHANGE_NAME;

    public static final String BIZ_EXCHANGE_NAME = RabbitMqUtil.BIZ_EXCHANGE_NAME;

    /**
     * 事件调用接口时的全局重试次数
     */
    public static final int GLOBAL_RETRY_COUNT = 8;

    /**
     * 事件调用接口时的接口url默认配置，可以是全地址，如http://xxx.com/api/user/get，优先使用全地址；
     * 也可以是相对地址，相对地址会默认拼接上 apiHost。
     */
    public static final Map<Integer, String> DEFAULT_API_URL_MAP = new HashMap<>(MessageTypeEnum.values().length) {{
        put(MessageTypeEnum.BONUS_CLEAR_REMIND_BIZ_MSG.getCode(), "/Message/User/V1/ExpireScore");//清零前提醒
        put(MessageTypeEnum.BONUS_CHANGE_BIZ_MSG.getCode(), "/Message/User/V1/ChangeScore");//清零后提醒
        put(MessageTypeEnum.MEMBER_DEGRADE_REMIND_BIZ_MSG.getCode(), "/Message/Member/v1/DownGrade");
        put(MessageTypeEnum.MEMBER_UPGRADE_REMIND_BIZ_MSG.getCode(), "/Message/Member/v1/UpGrade");
        put(MessageTypeEnum.SMS_BIZ_MSG.getCode(), "http://sms.inner-t.mallcoo.cn/Sms/Send");
        put(MessageTypeEnum.BONUS_LIMIT_EVENT.getCode(), "/Score/v1/OverLimit/Inform");
        put(MessageTypeEnum.MEMBER_GRADE_CHANGE_EVENT.getCode(), "/User/AdvancedInfo/v1/UpdateGrade/Inform");
        put(MessageTypeEnum.BONUS_AUDIT_EVENT.getCode(), "/Score/v1/Bonus/Audit");
        put(MessageTypeEnum.CONSUME_BONUS_DISCARD_EVENT.getCode(), "/Score/v2/Invalid/Inform");
        put(MessageTypeEnum.BONUS_CHANGE_EVENT.getCode(), "/Score/v1/VipBonus/Change");
        put(MessageTypeEnum.MOBILE_CHANGE_EVENT.getCode(), "/User/AdvancedInfo/v1/ChangeUserMobile");
        put(MessageTypeEnum.MEMBER_REGISTER_EVENT.getCode(), "/User/AdvancedInfo/v2/AddMallCard");
        put(MessageTypeEnum.USERINFO_CHANGE_EVENT.getCode(), "/User/AdvancedInfo/v1/ChangeUserInfo");
        put(MessageTypeEnum.USER_STATE_CHANGE_EVENT.getCode(), "/User/AdvancedInfo/v1/ChangeUserStatus");
        put(MessageTypeEnum.MEMBER_STATE_CHANGE_EVENT.getCode(), "/User/AdvancedInfo/v1/ChangeMallCardStatus");
        put(MessageTypeEnum.USER_RISK_TYPE_CHANGE_EVENT.getCode(), "/User/AdvancedInfo/v1/ChangeUserRisk");
        put(MessageTypeEnum.MEMBER_CARD_CONFIG_CHANGE_EVENT.getCode(), "/TODO");
        put(MessageTypeEnum.CONSUME_BONUS_EVENT.getCode(), "/Score/v1/ConsumeBonus");
        put(MessageTypeEnum.MEMBER_RETAIN_MSG.getCode(),"/User/AdvancedInfo/v1/MallCardGradeRetain");
        put(MessageTypeEnum.BONUS_EXDEADLINE_CHANGE_EVENT.getCode(), "/TODO");
    }};

    /**
     * 事件发送到RabbitMq时的默认ExchangeName配置。
     */
    public static final Map<Integer, String> DEFAULT_EXCHANGE_NAME_MAP = new HashMap<>() {{
        put(MessageTypeEnum.MEMBER_REGISTER_EVENT.getCode(), EVENT_EXCHANGE_NAME);
        put(MessageTypeEnum.USERINFO_CHANGE_EVENT.getCode(), EVENT_EXCHANGE_NAME);
        put(MessageTypeEnum.USER_STATE_CHANGE_EVENT.getCode(), EVENT_EXCHANGE_NAME);
        put(MessageTypeEnum.MEMBER_STATE_CHANGE_EVENT.getCode(), EVENT_EXCHANGE_NAME);
        put(MessageTypeEnum.MOBILE_CHANGE_EVENT.getCode(), EVENT_EXCHANGE_NAME);
        put(MessageTypeEnum.MEMBER_GRADE_CHANGE_EVENT.getCode(), EVENT_EXCHANGE_NAME);
        put(MessageTypeEnum.BONUS_LIMIT_EVENT.getCode(), EVENT_EXCHANGE_NAME);
        put(MessageTypeEnum.BONUS_AUDIT_EVENT.getCode(), EVENT_EXCHANGE_NAME);
        put(MessageTypeEnum.CONSUME_BONUS_DISCARD_EVENT.getCode(), EVENT_EXCHANGE_NAME);
        put(MessageTypeEnum.BONUS_CHANGE_EVENT.getCode(), EVENT_EXCHANGE_NAME);
        put(MessageTypeEnum.USER_RISK_TYPE_CHANGE_EVENT.getCode(), EVENT_EXCHANGE_NAME);
        put(MessageTypeEnum.MEMBER_CARD_CONFIG_CHANGE_EVENT.getCode(), EVENT_EXCHANGE_NAME);
        put(MessageTypeEnum.CONSUME_BONUS_EVENT.getCode(), EVENT_EXCHANGE_NAME);
        put(MessageTypeEnum.BONUS_EXDEADLINE_CHANGE_EVENT.getCode(),EVENT_EXCHANGE_NAME);

        put(MessageTypeEnum.BONUS_CLEAR_REMIND_BIZ_MSG.getCode(), BIZ_EXCHANGE_NAME);
        put(MessageTypeEnum.BONUS_CHANGE_BIZ_MSG.getCode(), BIZ_EXCHANGE_NAME);
        put(MessageTypeEnum.MEMBER_DEGRADE_REMIND_BIZ_MSG.getCode(), BIZ_EXCHANGE_NAME);
        put(MessageTypeEnum.MEMBER_UPGRADE_REMIND_BIZ_MSG.getCode(), BIZ_EXCHANGE_NAME);
        put(MessageTypeEnum.MEMBER_RETAIN_MSG.getCode(),BIZ_EXCHANGE_NAME);
        //put(MessageTypeEnum.SMS_BIZ_MSG.getCode(), BIZ_EXCHANGE_NAME);
    }};

    /**
     * 事件发送到RabbitMq时的默认RoutingKey配置。
     */
    public static final Map<Integer, String> DEFAULT_ROUTING_KEY_MAP = new HashMap<>() {{
        put(MessageTypeEnum.MEMBER_REGISTER_EVENT.getCode(), "crm3.register");
        put(MessageTypeEnum.USERINFO_CHANGE_EVENT.getCode(), "crm3.updateuserinfo");
        put(MessageTypeEnum.USER_STATE_CHANGE_EVENT.getCode(), "crm3.userstateupdate");
        put(MessageTypeEnum.MEMBER_STATE_CHANGE_EVENT.getCode(), "crm3.memberstateupdate");
        put(MessageTypeEnum.MOBILE_CHANGE_EVENT.getCode(), "crm3.updatemobile");
        put(MessageTypeEnum.MEMBER_GRADE_CHANGE_EVENT.getCode(), "crm3.gradechange");
        put(MessageTypeEnum.BONUS_LIMIT_EVENT.getCode(), "crm3.bonuslimit");
        put(MessageTypeEnum.BONUS_AUDIT_EVENT.getCode(), "crm3.riskreview");
        put(MessageTypeEnum.CONSUME_BONUS_DISCARD_EVENT.getCode(), "crm3.userbonusdiscard");
        put(MessageTypeEnum.BONUS_CHANGE_EVENT.getCode(), "crm3.bonuschange");
        put(MessageTypeEnum.USER_RISK_TYPE_CHANGE_EVENT.getCode(), "crm3.userrisktypeupdate");
        put(MessageTypeEnum.MEMBER_CARD_CONFIG_CHANGE_EVENT.getCode(), "crm3.updatemembercardtype");
        put(MessageTypeEnum.CONSUME_BONUS_EVENT.getCode(), "crm3.consumebonus");
        put(MessageTypeEnum.BONUS_EXDEADLINE_CHANGE_EVENT.getCode(), "crm3.bonusexdeadlinechange");

        put(MessageTypeEnum.BONUS_CLEAR_REMIND_BIZ_MSG.getCode(), "crm3.bonusclearremind");
        put(MessageTypeEnum.BONUS_CHANGE_BIZ_MSG.getCode(),  "crm3.bonuschange");
        put(MessageTypeEnum.MEMBER_DEGRADE_REMIND_BIZ_MSG.getCode(), "crm3.memberdepreremind");
        put(MessageTypeEnum.MEMBER_UPGRADE_REMIND_BIZ_MSG.getCode(), "crm3.memberuppreremind");
        put(MessageTypeEnum.MEMBER_RETAIN_MSG.getCode(), "crm3.memberretain");
        //put(MessageTypeEnum.SMS_BIZ_MSG.getCode(),  "member.sms");
    }};
}
