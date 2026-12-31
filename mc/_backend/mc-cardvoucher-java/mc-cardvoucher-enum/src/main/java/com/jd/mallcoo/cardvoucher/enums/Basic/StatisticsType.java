package com.jd.mallcoo.cardvoucher.enums.Basic;

import com.jd.mallcoo.cardvoucher.enums.CommonEnum;

/**
 * 统计类别
 */
public enum StatisticsType implements CommonEnum {

    /**
     * 无意义的，防止某些序列化工具在序列化时报错
     */
    None(0, "无意义的，防止某些序列化工具在序列化时报错"),

    /**
     * 商场
     */
    Mall(1, "商场"),

    /**
     * 商户
     */
    Shop(2, "商户"),

    /**
     * 总和
     */
    MallShopSum(3, "总和");

    private final int code;
    private final String desc;

    StatisticsType(int code, String desc) {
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
