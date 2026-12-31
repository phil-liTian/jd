package com.jd.mallcoo.cardvoucher.enums.Basic;

import com.jd.mallcoo.cardvoucher.enums.CommonEnum;

/**
 * 相对有效期周期类别
 */
public enum DateCycleType implements CommonEnum {

    /**
     * 无意义的，防止某些序列化工具在序列化时报错
     */
    None(0, "无意义的，防止某些序列化工具在序列化时报错"),

    /**
     * 当周
     */
    ThisWeek(1, "当周"),

    /**
     * 当月
     */
    ThisMonth(2, "当月"),

    /**
     * 当年
     */
    ThisYear(3, "当年");

    private final int code;
    private final String desc;

    DateCycleType(int code, String desc) {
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
