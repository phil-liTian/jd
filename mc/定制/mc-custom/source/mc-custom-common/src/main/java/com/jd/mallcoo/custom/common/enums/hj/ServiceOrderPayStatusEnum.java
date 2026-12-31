package com.jd.mallcoo.custom.common.enums.hj;

import com.jd.mallcoo.custom.common.enums.CommonEnum;

/**
 * 荟聚服务 订单状态 类型枚举
 */
public enum ServiceOrderPayStatusEnum implements CommonEnum {

    /**
     * 无意义数据
     */
    None(0,"无意义数据"),

    /**
     * 支付成功,发券成功
     */
    Success(1,"已完成"),
    /**
     * 待支付
     */
    PAY_WAIT(2,"待支付"),
    /**
     * 支付成功
     */
    PAY_SUCCESS(3,"支付成功"),
    /**
     * 支付失败
     */
    PAY_FAIL(4,"支付失败"),
    /**
     * 支付取消
     */
    PAY_CANCEL(5,"支付取消");
    private final int code;
    private final String desc;

    ServiceOrderPayStatusEnum(int code, String desc) {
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
        ServiceOrderPayStatusEnum[] prints = ServiceOrderPayStatusEnum.values();
        for (ServiceOrderPayStatusEnum or : prints) {
            if (or.getCode() == code) {
                return or.getDesc();
            }
        }
        return null;
    }
}
