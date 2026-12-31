package com.jd.mallcoo.crm.enums;

/**
 * @author zzc
 * 应用类型
 */
public enum AppTypeEnum {
    /**
     * 未设置
     */
    NONE(0),
    /**
     * mallcoo应用
     */
    MALL_COO(1),
    /**
     *
     * 支付宝App
     */
    ALI_PAY(2),
    /**
     *平安付
     */
    PING_AN_FU(3),
    /**
     * 新美大
     */
    MEI_TUAN(4);

    private int code;

    AppTypeEnum(int code) {
        this.code = code;
    }

    public int getCode() {
        return this.code;
    }
}
