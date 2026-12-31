package com.jd.paas.custom.common.enums;

/**
 * @Author penghaiqing3
 * @Date 2025/2/27 11:40
 * @Desc 认证状态check 认证状态 0:未认证 1:已认证 2:用户不存在 3:会员卡不存在
 */
public enum VerifyStatusCheckEnum implements CommonEnum {

    /**
     * 未认证
     */
    NOT(0,"未认证"),

    /**
     * 已认证
     */
    VERIFIED(1,"已认证"),

    /**
     * 用户不存在
     */
    USER_NOT_EXIST(2,"用户不存在"),

    /**
     * 会员卡不存在
     */
    MEMBER_NOT_EXIST(4,"会员卡不存在");

    private final int code;
    private final String desc;

    VerifyStatusCheckEnum(int code, String desc) {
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
