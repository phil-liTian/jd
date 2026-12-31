package com.jd.mallcoo.tuan.common.enums;

public enum OrderRefundTarget implements CommonEnum {
    PayChannel(0, "支付渠道（原路退款）"),
    Manual(1, "手动退款");

    private final int code;
    private final String desc;

    OrderRefundTarget(int code, String desc) {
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
