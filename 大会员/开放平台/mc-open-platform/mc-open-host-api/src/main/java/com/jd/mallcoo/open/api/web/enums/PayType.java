package com.jd.mallcoo.open.api.web.enums;

import lombok.AllArgsConstructor;
import lombok.Getter;

/**
 * 支付方式枚举
 */
@Getter
@AllArgsConstructor
public enum PayType {
    /**
     * 未知
     */
    UNKNOWN(0, "未知"),

    /**
     * 现金
     */
    CASH(1, "现金"),

    /**
     * 银行卡
     */
    BANK_CARD(2, "银行卡"),

    /**
     * 微信
     */
    WECHAT(3, "微信"),

    /**
     * 支付宝
     */
    ALIPAY(4, "支付宝"),

    /**
     * 其他
     */
    OTHER(99, "其他");

    private final int code;
    private final String description;

    public static PayType fromCode(int code) {
        for (PayType payType : values()) {
            if (payType.getCode() == code) {
                return payType;
            }
        }
        return UNKNOWN;
    }
}
