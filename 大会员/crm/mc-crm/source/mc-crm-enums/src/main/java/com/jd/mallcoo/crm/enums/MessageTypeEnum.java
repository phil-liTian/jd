package com.jd.mallcoo.crm.enums;

/**
 * 消息类型枚举
 *
 * @author zzc
 */
public enum MessageTypeEnum {
    /**
     * 积分清零提醒消息
     */
    BONUS_CLEAR_REMIND_BIZ_MSG(3, "积分清零提醒消息"),
    /**
     * 积分变更消息
     */
    BONUS_CHANGE_BIZ_MSG(4, "积分变更消息"),
    /**
     * 降级预提醒消息
     */
    MEMBER_DEGRADE_REMIND_BIZ_MSG(6, "降级预提醒消息"),
    /**
     * 升级预提醒消息
     */
    MEMBER_UPGRADE_REMIND_BIZ_MSG(7, "升级预提醒消息"),
    /**
     * 短信消息
     */
    SMS_BIZ_MSG(12, "短信消息"),
    /**
     * 积分超上限事件
     */
    BONUS_LIMIT_EVENT(5, "积分超上限事件"),
    /**
     * 会员等级变更事件
     */
    MEMBER_GRADE_CHANGE_EVENT(10, "会员等级变更事件"),
    /**
     * 积分审核结果事件
     */
    BONUS_AUDIT_EVENT(15, "积分审核结果事件"),
    /**
     * 消费积分作废事件
     */
    CONSUME_BONUS_DISCARD_EVENT(16, "消费积分作废事件"),
    /**
     * 积分变更事件
     */
    BONUS_CHANGE_EVENT(18, "积分变更事件"),
    /**
     * 手机号变更事件
     */
    MOBILE_CHANGE_EVENT(19, "手机号变更事件"),
    /**
     * 会员注册事件
     */
    MEMBER_REGISTER_EVENT(20, "会员注册事件"),
    /**
     * 用户资料变更事件
     */
    USERINFO_CHANGE_EVENT(21, "用户资料变更事件"),
    /**
     * 用户状态变更事件
     */
    USER_STATE_CHANGE_EVENT(22, "用户状态变更事件"),
    /**
     * 会员状态变更事件
     */
    MEMBER_STATE_CHANGE_EVENT(23, "会员状态变更事件"),
    /**
     * 用户黑白名单变更事件
     */
    USER_RISK_TYPE_CHANGE_EVENT(24, "用户黑白名单变更事件"),
    /**
     * 会员卡等级变更事件
     */
    MEMBER_CARD_CONFIG_CHANGE_EVENT(25, "卡样变更事件"),
    /**
     * 消费积分事件
     */
    CONSUME_BONUS_EVENT(26, "消费积分事件"),

    /**
     * 保级消息
     */
    MEMBER_RETAIN_MSG(27,"保级消息"),

    /**
     * 积分兑换期限变更事件
     */
    BONUS_EXDEADLINE_CHANGE_EVENT(28, "积分兑换期限变更事件");


    MessageTypeEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    private final int code;
    private final String desc;

    public int getCode() {
        return this.code;
    }

    public String getDesc() {
        return this.desc;
    }

    public static MessageTypeEnum getEnum(int code) {
        for (MessageTypeEnum e : MessageTypeEnum.values()) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException();
    }
}
