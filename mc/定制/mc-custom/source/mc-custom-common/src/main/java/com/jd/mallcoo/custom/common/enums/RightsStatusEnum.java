package com.jd.mallcoo.custom.common.enums;


/**
 * 权益状态
 */
public enum RightsStatusEnum implements CommonEnum{
    /**
     * 未购买
     */
    NOT_PURCHASED(0, "未购买"),
    /**
     * 已过期
     */
    EXPIRED(1, "已过期"),
    /**
     * 待生效
     */
    FOR_EFFECT(2, "待生效"),
    /**
     * 生效中
     */
    EFFECT(3, "生效中");

    private final int code;
    private final String desc;

    RightsStatusEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public static String getDesc(int code) {
        RightsStatusEnum[] prints = RightsStatusEnum.values();
        for (RightsStatusEnum or : prints) {
            if (or.getCode() == code) {
                return or.getDesc();
            }
        }
        return null;
    }

    public static RightsStatusEnum getEnum(int code) {
        RightsStatusEnum[] o = RightsStatusEnum.values();
        for (RightsStatusEnum or : o) {
            if (or.getCode() == code) {
                return or;
            }
        }
        return null;
    }

    @Override
    public int getCode() {
        return code;
    }

    @Override
    public String getDesc() {
        return desc;
    }
}
