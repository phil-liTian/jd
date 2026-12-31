package com.jd.mallcoo.tuan.common.enums;

/**
 * 周期性限购类型
 */
public enum PayState implements CommonEnum {
    None(0, "空"),
    Watting(1, "待支付"),
    Paying(2, "支付中"),
    Success(3, "支付完成"),
    Closed(4, "交易关闭"),
    NoSecAccept(5, "免密提交成功"),
    NoSecFail(6, "免密扣款失败");

    private final int code;
    private final String desc;

    PayState(int code, String desc) {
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
