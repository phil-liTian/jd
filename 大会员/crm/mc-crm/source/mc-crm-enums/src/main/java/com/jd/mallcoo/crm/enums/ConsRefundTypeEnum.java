package com.jd.mallcoo.crm.enums;

/**
 * @Author: zzc
 * @Date: 2020/9/16 21:07
 */
public enum ConsRefundTypeEnum {
    /**
     * NONE
     */
    NONE(0),
    /**
     *未退单
     */
    UnRefund(1),
    /**
     *退单中
     */
    Refunding(2),
    /**
     *退单完成
     */
    Refunded(3);

    /**
     * 枚举值
     */
    private final int code;


    ConsRefundTypeEnum(int code) {
        this.code = code;
    }

    public int getCode() {
        return code;
    }
}
