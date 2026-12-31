package com.jd.mallcoo.crm.code.api;

/**
 * 2001-3000
 * 会员异常码
 *
 * @author zzc
 */
public enum MemberCodeEnum {

    /**
     * 会员不存在
     */
    MEMBER_NOT_EXIST(9001, "会员不存在"),
    /**
     * 会员卡等级不存在
     */
    CARD_CONFIG_NOT_EXIST(9002, "会员卡等级不存在"),
    /**
     * 该手机号已被注册
     */
    MOBILE_IS_REGISTERED(9003, "该手机号已被注册"),

    MEMBER_FREEZED(9004, "会员已冻结"),

    MEMBER_NOT_NORMAL(9005, "会员不存在或已冻结");

    /**
     * 枚举值
     */
    private final int code;
    /**
     * 枚举描述
     */
    private final String desc;

    MemberCodeEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public int getCode() {
        return code;
    }

    public String getDesc() {
        return desc;
    }
}
