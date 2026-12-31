package com.jd.mallcoo.custom.contract.dto;

public class AppRefundNotify {
    /**
     * 支付中心退款单ID
     */
    public String RefundId;

    /**
     * 退款单号
     */
    public String RefundNo;

    /**
     * 第三方退款单号
     */
    public String TransactionId;

    /**
     * 退款时间
     */
    public String RefundTime;

    /**
     * 退款是否成功
     */
    public Boolean Success;

    /**
     * 退款失败原因
     */
    public String ErrMsg;
}
