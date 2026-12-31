package com.jd.mallcoo.crm.enums;

/**
 * 用户注销类型
 *
 * @author wcf
 * @date 2025-06-20
 */
public enum UserLoginOffTypeEnum implements CommonEnum {
    /**
     * 未知
     */
    NONE(0, "未知"),
    /**
     * 注销
     */
    LoginOffMALE(1, "注销"),
    /**
     * 注销并清除用户数据
     */
    FEMALE(2, "注销并清除用户数据");

    private final int code;

    private final String desc;

    UserLoginOffTypeEnum(int code, String desc) {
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
