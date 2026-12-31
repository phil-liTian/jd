package com.jd.mallcoo.tuan.common.enums;

/**
 * 团购分账类型
 */
public enum TuanShareType implements CommonEnum {
    None(0, ""),
    ShopPayment(1, "商户收款"),
    Commission(2, "抽佣"),
    MallPayment(3, "商场收款");

    private final int code;
    private final String desc;

    TuanShareType(int code, String desc) {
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
