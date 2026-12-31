package com.jd.mallcoo.invitelease.service.core.client.paycenter.dto;

public class RefundRequest {
    public RefundRequest(){

    }

    public RefundRequest(Double Amount,Long OperatorUserId,String OrderNo,String RefundDes,String RefundNo) {
        this.Amount = Amount;
        this.OperatorUserId = OperatorUserId;
        this.OrderNo = OrderNo;
        this.RefundDes = RefundDes;
        this.RefundNo = RefundNo;
    }

    //
    // 摘要:
    //     退款单号
    public String RefundNo;

    //
    // 摘要:
    //     支付单号
    public String OrderNo;

    //
    // 摘要:
    //     退款金额
    public Double Amount;

    //
    // 摘要:
    //     操作员用户ID
    public long OperatorUserId;

    //
    // 摘要:
    //     操作员名字
    public String OperatorName;

    //
    // 摘要:
    //     退款原因
    public String RefundDes;

    //
    // 摘要:
    //     发起退款的应用ID
    public int AppId;
}
