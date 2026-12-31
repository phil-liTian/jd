package com.jd.mallcoo.custom.common.enums;

/**
 * 缴费状态枚举
 *
 * @author mallcoo
 */
public enum PaymentStatusEnum implements CommonEnum {
    /**
     * 待支付
     */
    PENDING(1, "待支付"),
    /**
     * 支付成功
     */
    SUCCESS(2, "支付成功"),
    /**
     * 支付失败
     */
    FAILED(3, "支付失败");

    private final int code;
    private final String desc;

    PaymentStatusEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public static String getDesc(int code) {
        PaymentStatusEnum[] values = PaymentStatusEnum.values();
        for (PaymentStatusEnum status : values) {
            if (status.getCode() == code) {
                return status.getDesc();
            }
        }
        return null;
    }

    public static PaymentStatusEnum getByCode(int code) {
        PaymentStatusEnum[] values = PaymentStatusEnum.values();
        for (PaymentStatusEnum status : values) {
            if (status.getCode() == code) {
                return status;
            }
        }
        return null;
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