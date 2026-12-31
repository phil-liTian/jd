package com.jd.mallcoo.invitelease.service.core.client.paycenter.dto;

public class RefundResponse {
    //
    // 摘要:
    //     退款单ID
    public String RefundId;

    //
    // 摘要:
    //     退款单号（业务系统）
    public String RefundNo;

    //
    // 摘要:
    //     支付单ID
    public String PayOrderId;

    //
    // 摘要:
    //     退款状态
    public String RefundState;

    //
    // 摘要:
    //     支付单总金额
    public Double PayOrderAmount;

    //
    // 摘要:
    //     退款金额
    public Double RefundAmount;

    //
    // 摘要:
    //     退款申请时间
    public String ApplyTime;

    //
    // 摘要:
    //     退款时间
    public String RefundTime;

    //
    // 摘要:
    //     失败原因
    public String ErrMsg;
}
