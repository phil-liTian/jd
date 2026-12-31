package com.jd.mallcoo.sms.center.common.enums;

/**
 * @author lxq
 * @date 2023-04-25
 */
public enum SmsType implements CommonEnum {
    /**
     * 国内
     */
    Home(0, "国内短信"),
    /**
     * 国际
     */
    International(1,"国际短信");
    private final int code;
    private final String desc;

    SmsType(int code, String desc) {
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
