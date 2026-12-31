package com.jd.mallcoo.tuan.common.enums;

/**
 * 退款状态
 */
public enum OrderRefundStatus implements CommonEnum {
    /**
     * 空
     */
    None(0, "空"),

    /**
     * 审核中
     */
    Auditing(10, "退款审核中"),

    /**
     * 取消退款
     */
    UserCancel(20, "取消退款"),

    /**
     * 退款审核失败
     */
    AuditFail(30, "退款审核失败"),

    /**
     * 退款审核成功
     */
    AuditSuccess(40, "退款审核成功"),

    /**
     * 等待退款
     */
    WaitRefund(50, "等待退款"),

    /**
     * 退款成功
     */
    Refunded(60, "退款成功"),

    /**
     * 退款失败
     */
    RefundFailed(70, "退款失败"),

    /**
     * 手动退款
     */
    ManualRefund(80, "手动退款"),

    /**
     * 退款申请中
     */
    RefundApplying(90, "退款申请中");

    private final int code;
    private final String desc;

    OrderRefundStatus(int code, String desc) {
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
