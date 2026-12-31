package com.jd.mallcoo.tuan.common.enums;

/**
 * 头图展示类型
 */
public enum TuanImageShowType implements CommonEnum {
    None(0, "空"),
    Rectangle(1, "长方形"),
    Square(2, "正方形");

    private final int code;
    private final String desc;

    TuanImageShowType(int code, String desc) {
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
