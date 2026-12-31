package com.jd.paas.custom.service.contract.base.mq;


import com.jd.paas.custom.service.contract.base.ICustomValidate;

public class MQActivityTicketRefundNotifyRequest implements ICustomValidate {
    /// <summary>
    /// 项目ID
    /// </summary>
    public long MallID;
    /// <summary>
    /// 活动ID
    /// </summary>
    public long ActID;

    /// <summary>
    /// 订单ID
    /// </summary>
    public long OrderID;

    /// <summary>
    /// 用户ID
    /// </summary>
    public long UserID;

    public long SessionID;

    public String SignTime;

    public String RefundTime;

    /// <summary>
    /// 购买?份
    /// </summary>
    public int RefundCount;

    @Override
    public String validate() {
        return null;
    }
}
