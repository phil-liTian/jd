package com.jd.mallcoo.custom.common.enums.hj;

import com.jd.mallcoo.custom.common.enums.CommonEnum;

public enum CarOrderStatusEnum implements CommonEnum {

    None(0,"无意义数据"),
    /**
     * 租期完成
     */
    SUCCESS(1,"已完成"),
    CLOSE(2,"已取消"),
    /**
     * 下单，并成功创建支付单
     */
    WAIT_PAY(3, "待支付"),
    WAIT_USE(4, "待生效"),
    USING(5, "生效中"),

    REFUNDING(6, "退款中"),
    REFUNDED(7, "已退款"),

    REFUND_FAILED(8, "退款失败"),//未生效订单，主动退款
    CREATE_REFUND_FAILED(9, "创建退款单失败"),
    ;

    private final int code;
    private final String desc;

    CarOrderStatusEnum(int code, String desc) {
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
        CarOrderStatusEnum[] prints = CarOrderStatusEnum.values();
        for (CarOrderStatusEnum or : prints) {
            if (or.getCode() == code) {
                return or.getDesc();
            }
        }
        return null;
    }


    public static CarOrderStatusEnum getEnum(int code) {
        CarOrderStatusEnum[] o = CarOrderStatusEnum.values();
        for (CarOrderStatusEnum or : o) {
            if (or.getCode() == code) {
                return or;
            }
        }
        return null;
    }

}
