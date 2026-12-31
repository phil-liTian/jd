package com.jd.mallcoo.tuan.common.enums;

/**
 * 页面位置类型
 */
public enum PageLocationType implements CommonEnum {
    None(0, "未知"),
    OrderDetail(1, "订单详情页"),
    PayResult(2, "支付结果页");

    private final int code;
    private final String desc;

    PageLocationType(int code, String desc) {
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
