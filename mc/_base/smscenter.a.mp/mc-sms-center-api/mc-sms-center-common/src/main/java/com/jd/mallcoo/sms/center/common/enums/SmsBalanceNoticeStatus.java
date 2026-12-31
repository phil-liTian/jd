package com.jd.mallcoo.sms.center.common.enums;

/**
 * @author liuxiaoqing45
 * @date 2024-01-23
 */
public enum SmsBalanceNoticeStatus implements CommonEnum {
    /**
     * 删除
     */
    DELETED(-1,"删除"),
    /**
     * 冻结
     */
    FREEZE(0,"冻结"),
    /**
     * 正常
     */
    NORMAL(1,"正常"),
    /**
     * 禁用
     */
    DISABLE(2,"禁用");
    private final int code;
    private final String desc;

    SmsBalanceNoticeStatus(int code, String desc) {
        this.code = code;
        this.desc = desc;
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
