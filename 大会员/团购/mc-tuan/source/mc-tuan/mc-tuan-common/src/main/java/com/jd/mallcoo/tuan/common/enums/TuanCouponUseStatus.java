package com.jd.mallcoo.tuan.common.enums;

/**
 * 团购排序枚举
 */
public enum TuanCouponUseStatus implements CommonEnum {
    None(0, ""),
    Normal(1, "未使用"),
    Used(2, "已使用"),
    Expire(3, "已过期"),
    GroupbuyCancel(4, "已作废"),
    Abandoned(5, "废弃");

    private final int code;
    private final String desc;

    TuanCouponUseStatus(int code, String desc) {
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
