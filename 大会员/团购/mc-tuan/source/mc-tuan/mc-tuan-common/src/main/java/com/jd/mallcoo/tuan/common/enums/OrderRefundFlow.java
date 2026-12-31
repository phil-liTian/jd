package com.jd.mallcoo.tuan.common.enums;

/**
 * 退款流程
 */
public enum OrderRefundFlow implements CommonEnum {
    TuanManual(0, "团购手动退款"),
    PayCenter(1, "支付中心自动退款"),
    PayCenterManual(2, "支付中心手动退款"),
    FullScore(3, "全积分退积分");
    private final int code;
    private final String desc;

    OrderRefundFlow(int code, String desc) {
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
