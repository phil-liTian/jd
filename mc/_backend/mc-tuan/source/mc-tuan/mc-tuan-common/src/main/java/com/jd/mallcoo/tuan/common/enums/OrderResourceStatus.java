package com.jd.mallcoo.tuan.common.enums;

/**
 * 订单资源状态
 */
public enum OrderResourceStatus implements CommonEnum {
    /**
     * 空
     */
    None(0, "空"),

    /**
     * 等待预约
     */
    WaitBook(10, "等待预约"),

    /**
     * 已经预约
     */
    Booked(20, "已经预约"),

    /**
     * 预约失败
     */
    BookFailed(30, "预约失败"),

    /**
     * 等待取消预约
     */
    WaitReturnBook(40, "等待取消预约"),

    /**
     * 预约已取消
     */
    BookReturned(50, "预约已取消"),

    /**
     * 预约取消失败
     */
    BookReturnFailed(60, "预约取消失败"),

    /**
     * 等待消费
     */
    WaitConsume(70, "等待消费"),

    /**
     * 已消费
     */
    Consumed(80, "已消费"),

    /**
     * 消费失败
     */
    ConsumeFailed(90, "消费失败"),

    /**
     * 等待退回
     */
    WaitReturn(100, "等待退回"),

    /**
     * 已退回
     */
    Returned(110, "已退回"),

    /**
     * 退回失败
     */
    ReturnFailed(120, "退回失败"),

    /**
     * 退还中
     */
    Returning(130, "退还中");

    private final int code;
    private final String desc;

    OrderResourceStatus(int code, String desc) {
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
