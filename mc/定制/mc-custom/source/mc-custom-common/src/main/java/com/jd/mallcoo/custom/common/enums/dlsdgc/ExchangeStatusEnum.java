package com.jd.mallcoo.custom.common.enums.dlsdgc;

import com.jd.mallcoo.custom.common.enums.CommonEnum;

/**
 * @author liuxiaoqing45
 * @date 2022-03-14
 */
public enum ExchangeStatusEnum implements CommonEnum {
    /**
     * 兑换失败
     */
    FAILED(-1,"交易失败"),
    /**
     * 兑换中
     */
    EXCHANGING(0, "交易中"),
    /**
     * 兑换成功
     */
    SUCCESS(1,"交易成功");
    private final int code;
    private final String desc;

    ExchangeStatusEnum(int code, String desc) {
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
