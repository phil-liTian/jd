package com.jd.mallcoo.custom.core.client.tuan.dto;

public class OrderDetail {
    /**
     * 订单号（支付单号）
     */
    public String Id;
    /**
     * 团购ID
     */
    public Long TuanId;
    /**
     * 订单名称
     */
    public String OrderName;

    /**
     * 订单实付金额
     */
    public Double PayCash;
    /**
     * 抵扣积分
     */
    public Double UsedScore;

    //region 买家信息

    /**
     * 商场Id
     */
    public Long MallId;
    /**
     * 买家Id
     */
    public Long UserId;
    /**
     * 昵称
     */
    public String NickName;
    /**
     * 买家手机
     */
    public String UserMobile;

    //endregion

    /**
     * 创建时间戳
     */
    public Long CreateTimestamp;
    /**
     * 支付时间戳
     */
    public Long PayTimestamp;
    public  Integer PayChannel;

    //region 状态

    /**
     * 现金支付状态
     */
    public Integer CashPayStatus;
    /**
     * 订单状态
     */
    public Integer OrderStatus;

    /**
     * 拼单状态
     */
    public Integer GroupStatus;
    /**
     * 积分扣减状态
     */
    public Integer ScoreStatus;
    //endregion


    //region 拓展
    /**
     * 团购类型
     */
    public Integer TuanType;
    /**
     * 购买数量
     */
    public Integer Count;
    /**
     * 积分抵扣金额
     */
    public Double ScorePrice;
    /**
     * 总价
     */
    public Double TotalPrice;
    //endregion

    /**
     * 退款编号
     */
    public String RefundOrderId;
}
