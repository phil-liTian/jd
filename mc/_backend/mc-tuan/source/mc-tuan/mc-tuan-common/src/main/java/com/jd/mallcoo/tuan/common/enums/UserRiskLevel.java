package com.jd.mallcoo.tuan.common.enums;

/**
 * 头图展示类型
 */
public enum UserRiskLevel implements CommonEnum {
    None(0, "用户风险等级0"),
    One(1, "用户风险等级1"),
    Two(2, "用户风险等级2"),
    Three(3, "用户风险等级3"),
    Four(4, "用户风险等级4");

    private final int code;
    private final String desc;

    UserRiskLevel(int code, String desc) {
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
