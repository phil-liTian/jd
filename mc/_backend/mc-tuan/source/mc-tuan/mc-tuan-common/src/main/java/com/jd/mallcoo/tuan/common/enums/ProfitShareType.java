package com.jd.mallcoo.tuan.common.enums;

/**
 * 分账类型
 */
public enum ProfitShareType implements CommonEnum {

    None(0, ""),
    ShopPayment(1, "商户收款"),
    Commission(2, "第三方抽佣"),
    TradeCharge(3, "交易手续费"),
    FundClear(4, "资金清分");

    private final int code;
    private final String desc;

    ProfitShareType(int code, String desc) {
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
