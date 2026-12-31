package com.jdd.mallcoo.crm.risk.control.enums;

/**
 * @author YUANCHENGMAN
 * @date 2020-12-04
 */
public enum BlackWhiteOperateEnum implements CommonEnum {
    NONE(0, "未设置"),
    TO_BLACK(1, "标记为黑名单"),
    TO_WHITE(2, "标记为白名单"),
    LEAVE_BLACK(3, "移出黑名单"),
    LEAVE_WHITE(4, "移出白名单");

    private final int code;
    private final String desc;

    BlackWhiteOperateEnum(int code, String desc) {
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
