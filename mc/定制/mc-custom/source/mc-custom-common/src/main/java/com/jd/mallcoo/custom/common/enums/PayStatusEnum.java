package com.jd.mallcoo.custom.common.enums;


/**
 * 支付状态
 */
public enum PayStatusEnum implements CommonEnum{

    /**
     * 未支付
     */
    PAY_UNPAID(0, "待支付"),
    /**
     * 超时取消
     */
    PAY_CANCEL(1, "超时取消"),
    /**
     * 缴费失败
     */
    PAY_FAIL(2, "缴费失败"),
    /**
     * 缴费成功
     */
    PAY_SUCCESS(3, "缴费成功");

    private final int code;
    private final String desc;

    PayStatusEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public static String getDesc(int code) {
        PayStatusEnum[] prints = PayStatusEnum.values();
        for (PayStatusEnum or : prints) {
            if (or.getCode() == code) {
                return or.getDesc();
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
