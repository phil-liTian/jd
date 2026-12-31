package com.jd.paas.custom.common.enums;

/**
 * @Author penghaiqing3
 * @Date 2025/2/27 11:40
 * @Desc 认证状态
 */
public enum VerifyStatusEnum implements CommonEnum {

    /**
     * 认证通过
     */
    PASSED(1,"认证通过"),

    /**
     * 认证删除
     */
    DELETE(2,"认证删除"),

    /**
     * 认证过期
     */
    EXPIRED(3,"认证过期");

    private final int code;
    private final String desc;

    VerifyStatusEnum(int code, String desc) {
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
