package com.jd.mallcoo.tuan.common.enums;

/**
 * 参团状态
 */
public enum OfferedGroupStatus implements CommonEnum {
    None(0, "空"),
    Offering(10, "参团中"),
    OfferedSuccess(20, "参团成功"),
    OfferedFailed(30, "参团失败");

    private final int code;
    private final String desc;

    OfferedGroupStatus(int code, String desc) {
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
