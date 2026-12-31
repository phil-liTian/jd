package com.jd.mallcoo.tuan.common.enums;

/**
 * 团购排序枚举
 */
public enum TuanSort implements CommonEnum {
    None(0, "未知"),
    Hot(1, "默认权重，创建时间"),
    Newest(2, "创建时间，倒序"),
    oldest(3, "创建时间，顺序"),
    PriceDown(4, "价格，从高到低"),
    PriceUp(5, "价格，从低到高");

    private final int code;
    private final String desc;

    TuanSort(int code, String desc) {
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
