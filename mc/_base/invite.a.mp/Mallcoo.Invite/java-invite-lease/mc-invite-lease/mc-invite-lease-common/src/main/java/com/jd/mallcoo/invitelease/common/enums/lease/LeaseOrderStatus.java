package com.jd.mallcoo.invitelease.common.enums.lease;

/**
 * 租借订单状态
 */
public enum LeaseOrderStatus {

    /**
     * 无意义
     */
    None(0),

    /**
     * 订单完成
     */
    Success(1),

    /**
     * 订单关闭
     */
    Close(2),

    /**
     * 退款失败
     */
    RefundFailed(3),

    /**
     * 退款中
     */
    Refunding(4),

    /**
     * 待支付
     */
    WaitPay(5),

    /**
     * 已预约
     */
    Reservation(6),

    /**
     * 待出借
     */
    WaitLend(7),

    /**
     * 待归还
     */
    WaitRemand(8),

    /**
     * 待归还（已超时）
     */
    TimeOutWaitRemand(9),

    /**
     * 遗失
     */
    Loss(10),

    /**
     * 已归还，待支付使用费
     */
    WaitUFPay(11);

    private final int value;

    LeaseOrderStatus(int value) {
        this.value = value;
    }

    public int getValue() {
        return value;
    }
}
