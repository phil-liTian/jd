package com.jdd.mallcoo.crm.risk.control.enums;

/**
 * @author yuanchengman
 * @date 2021-01-05
 */
public enum ProcessResultEnum implements CommonEnum {

    NONE(0, "未设置"),
    IGNORE(1, "暂不处理"),
    TO_WHITE(2, "标记为白名单"),
    TO_BLACK(3, "标记为黑名单");

    private final int code;
    private final String desc;

    ProcessResultEnum(int code, String desc) {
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
