package com.jd.mallcoo.custom.common.enums.hj;

import com.jd.mallcoo.custom.common.enums.CommonEnum;

/**
 * 荟聚服务 订单状态 类型枚举
 */
public enum ServiceOrderRefundStatusEnum implements CommonEnum {

    /**
     * 无意义数据
     */
    None(0,"无意义数据"),
    /**
     * 退款成功
     */
    REFUNDED(1,"退款成功"),
    /**
     * 退款中
     */
    REFUNDING(2,"退款中"),
    /**
     * 退款失败
     */
    REFUND_FAIL(3,"退款失败"),
    /**
     * 发起部分退款
     */
    PARTIAL_REFUNDING(4,"部分退款中"),
    /**
     * 部分退款失败
     */
    PARTIAL_REFUND_FAIL(5,"部分退款失败"),

    /**
     * 退款成功
     */
    PARTIAL_REFUND_SUCCESS(6,"部分退款成功");
    private final int code;
    private final String desc;

    ServiceOrderRefundStatusEnum(int code, String desc) {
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


    public static String getDesc(int code) {
        ServiceOrderRefundStatusEnum[] prints = ServiceOrderRefundStatusEnum.values();
        for (ServiceOrderRefundStatusEnum or : prints) {
            if (or.getCode() == code) {
                return or.getDesc();
            }
        }
        return null;
    }
}
