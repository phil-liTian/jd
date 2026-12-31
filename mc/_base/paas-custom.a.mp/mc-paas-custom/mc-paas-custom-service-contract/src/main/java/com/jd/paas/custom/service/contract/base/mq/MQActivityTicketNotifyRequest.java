package com.jd.paas.custom.service.contract.base.mq;


import com.jd.paas.custom.service.contract.base.ICustomValidate;

public class MQActivityTicketNotifyRequest implements ICustomValidate {
    /// <summary>
    /// 项目ID
    /// </summary>
    public long MallID;
    /// <summary>
    /// 活动ID
    /// </summary>
    public long PromotionID;

    /// <summary>
    /// 订单ID
    /// </summary>
    public long OrderID;

    /// <summary>
    /// 用户ID
    /// </summary>
    public long UID;

    /// <summary>
    /// 购买?份
    /// </summary>
    public int SignedCount;
    public Boolean IsAudit;


    @Override
    public String validate() {
        return null;
    }
}
