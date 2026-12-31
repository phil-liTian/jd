package com.jd.mallcoo.mp.common.enums;

/**
 * 支付渠道枚举
 */
public enum PayChannel implements CommonEnum {
    Unknown(0, "未知"),
    WeChatPay(1, "微信支付"),
    Alipay(2, "支付宝"),
    JDWallet(3, "京东钱包");

    private final int code;
    private final String desc;

    PayChannel(int code, String desc) {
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
