package com.jd.mallcoo.custom.common.enums.hj;

import com.jd.mallcoo.custom.common.enums.CommonEnum;

public enum LeaseOrderStatusEnum implements CommonEnum {

    None(0,"无意义数据"),
    SUCCESS(1,"交易完成"),
    CLOSE(2,"交易关闭"),
    WAIT_PAY(3, "需归还，待支付押金"),
    WAIT_PAY_USE_FEE(4, "无需归还，待支付费用"),
    WAIT_LEND(5, "待出借"),
    WAIT_REMAND(6,"已出借，待归还"),
    WAIT_UF_PAY(7,"已归还，待支付使用费"),
    UF_PAYING(8,"使用费支付中"),
    REFUNDING(9, "押金退款中"),
    REFUND_FAILED(10, "押金退款失败"),//正常 完结订单，退还押金
    LOSS(11, "遗失"),
    CLOSE_REFUND_FAILED(12, "异常订单，押金退款失败"),//异常订单，超时关闭，押金退款失败
    OPEN_DEVICE_TIMEOUT(13, "异常订单，开锁超时"),//异常订单, 开锁超时
    PAYING_USE_FEE(14, "无需归还，使用费支付中"),
    ;

    private final int code;
    private final String desc;

    LeaseOrderStatusEnum(int code, String desc) {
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
        LeaseOrderStatusEnum[] prints = LeaseOrderStatusEnum.values();
        for (LeaseOrderStatusEnum or : prints) {
            if (or.getCode() == code) {
                return or.getDesc();
            }
        }
        return null;
    }


    public static LeaseOrderStatusEnum getEnum(int code) {
        LeaseOrderStatusEnum[] o = LeaseOrderStatusEnum.values();
        for (LeaseOrderStatusEnum or : o) {
            if (or.getCode() == code) {
                return or;
            }
        }
        return null;
    }

}
