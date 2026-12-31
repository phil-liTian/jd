package com.jd.paas.custom.common.enums;

/**
 * 错误码枚举<br/>
 * 系统错误码：[1,1000)<br/>
 * 业务错误码：[1001,5000)<br/>
 *
 * @author mallcoo
 */
public enum CodeEnum implements CommonEnum {
    // 系统错误码
    /**
     * 参数错误
     */
    SUCCESS(1, "成功"),
    FAIL(2, "失败"),
    SYSTEM_PARAM_ERROR(3, "参数错误"),

    // 业务错误码
    ORDER_PAYING(1001, "订单支付中"),
    ORDER_PAYED(1002, "订单已支付"),
    COUPON_VERIFIED(1003, "该消费单已被核销过");

    private final int code;
    private final String desc;

    CodeEnum(int code, String desc) {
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
