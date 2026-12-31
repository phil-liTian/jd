package com.jd.mallcoo.tuan.common.enums;

/**
 * 团购上下架
 */
public enum ShelfStatusType implements CommonEnum {
    ShelfOn(1, "上架"),
    ShelfOff(0, "下架");

    private final int code;
    private final String desc;

    ShelfStatusType(int code, String desc) {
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
