package com.jd.mallcoo.tuan.common.enums;

/**
 * 订单支付状态
 */
public enum MoneyPayStatus implements CommonEnum {
    WaitPay(10, "等待支付"),
    Payed(20, "支付成功");

    private final int code;
    private final String desc;

    MoneyPayStatus(int code, String desc) {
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
