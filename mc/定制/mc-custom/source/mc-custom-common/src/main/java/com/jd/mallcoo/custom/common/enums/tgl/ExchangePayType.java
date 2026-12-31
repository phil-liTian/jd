package com.jd.mallcoo.custom.common.enums.tgl;

import com.jd.mallcoo.custom.common.enums.CommonEnum;

/**
 * @Author penghaiqing3
 * @Date 2024/12/30 14:05
 * @Desc
 */
public enum ExchangePayType implements CommonEnum {

    /**
     * 积分兑换
     */
    POINT_EXCHANGE(1, "积分兑换");

    private final int code;
    private final String desc;

    ExchangePayType(int code, String desc) {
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