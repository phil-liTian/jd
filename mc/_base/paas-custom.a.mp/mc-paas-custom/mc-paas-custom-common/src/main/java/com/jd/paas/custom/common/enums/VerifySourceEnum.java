package com.jd.paas.custom.common.enums;

/**
 * @Author penghaiqing3
 * @Date 2025/2/26 20:17
 * @Desc TODO
 */
public enum VerifySourceEnum implements CommonEnum {

    /**
     * 主动认证
     */
    USER(1,"主动认证"),
    /**
     * 邀请认证
     */
    INVITED(2,"邀请认证"),
    /**
     * 扫码认证
     */
    SCAN(3,"扫码认证"),
    /**
     * 批量认证
     */
    BATCH(4,"批量认证"),
    /**
     * 客服认证
     */
    CUSTOMER(5,"客服认证");

    private final int code;
    private final String desc;

    VerifySourceEnum(int code, String desc) {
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
