package com.jd.mallcoo.custom.contract.base.mq;

import com.jd.mallcoo.custom.contract.base.ICustomValidate;

public class MQTimeOutPayRequest implements ICustomValidate {
    /// <summary>
    /// 卖家账号
    /// </summary>
    public String SellerId;
    /// <summary>
    /// 交易状态
    /// </summary>
    public String TradeState;
    /// <summary>
    /// 交易完成时间
    /// </summary>
    public String TimeEnd;
    /// <summary>
    /// 第三方交易单号
    /// </summary>
    public String TransactionId;
    /**
     * 业务订单号
     */
    public String OrderNo;
    /// <summary>
    /// 购买者ID
    /// </summary>
    public String Buyer;

    /// <summary>
    ///
    /// </summary>
    public String BuyerUid;
    /// <summary>
    /// 支付中心交易流水号
    /// </summary>
    public String FlowId;
    /// <summary>
    /// 商家订单号
    /// </summary>
    public String OutTradeNo;
    /// <summary>
    /// 支付渠道
    /// </summary>
    public Integer Channel;
    /// <summary>
    /// 支付账号版本号
    /// </summary>
    public Integer AccountVersion;
    /// <summary>
    /// 小程序的appid
    /// </summary>
    public String AppId;
    /// <summary>
    /// 应用类型（交易中心）
    /// </summary>
    public Integer PayTarget;

    /// <summary>
    /// 商场ID
    /// </summary>
    public Long MallId;

    @Override
    public String validate() {
        return null;
    }

}
