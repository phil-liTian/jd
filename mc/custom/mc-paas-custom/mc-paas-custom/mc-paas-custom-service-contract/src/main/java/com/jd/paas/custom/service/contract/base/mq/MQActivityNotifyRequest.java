package com.jd.paas.custom.service.contract.base.mq;


import com.jd.paas.custom.service.contract.base.ICustomValidate;

public class MQActivityNotifyRequest implements ICustomValidate {

    /// <summary>
    /// 商场ID
    /// </summary>
    public Long MallID;
    /// <summary>
    /// 活动ID
    /// </summary>
    public Long ActID;
    /// <summary>
    /// 活动名称
    /// </summary>
    public String ActName;
    /// <summary>
    /// 活动开始时间
    /// </summary>
    public String ActStartTime;
    /// <summary>
    /// 活动结束时间
    /// </summary>
    public String ActEndTime;
    /// <summary>
    /// 报名用户ID
    /// </summary>
    public Long UserID;
    /// <summary>
    /// 用户昵称
    /// </summary>
    public String UserName;
    /// <summary>
    /// 一级分类ID
    /// </summary>
    public Long CategoryID;
    /// <summary>
    /// 二级分类ID
    /// </summary>
    public Long SubCategoryID;
    /// <summary>
    /// 订单ID【未拆分前】
    /// </summary>
    public Long OrderID;

    @Override
    public String validate() {
        return null;
    }
}
