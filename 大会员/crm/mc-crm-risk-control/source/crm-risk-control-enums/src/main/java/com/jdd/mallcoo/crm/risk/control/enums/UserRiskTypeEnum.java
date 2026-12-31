package com.jdd.mallcoo.crm.risk.control.enums;

/**
 * 用户风险类型
 *
 * @author YUANCHENGMAN
 * @date 2020-12-04
 */
public enum UserRiskTypeEnum implements CommonEnum {
    NONE(0, "未设置"),
    BLACK(1, "黑名单"),
    WHITE(2, "白名单");

    private final int code;
    private final String desc;

    UserRiskTypeEnum(int code, String desc) {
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
