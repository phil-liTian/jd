package com.jd.mallcoo.custom.core.client.thirdapi.request;

import java.time.LocalDate;
import java.time.LocalDateTime;

public class QrCodeBonusParam {
    public long MallID;
    /// <summary>
    /// 店铺号
    /// </summary>
    public String ShopCode;

    /// <summary>
    /// 商户ID
    /// </summary>
//    public long ShopID;
    /// <summary>
    /// 店铺名称
    /// </summary>
//    public String ShopName;

    /// <summary>
    /// 消费金额
    /// </summary>
    public double Amount;

    /// <summary>
    /// 交易时间
    /// </summary>
    public LocalDateTime TranslateTime;

    /// <summary>
    /// 流水号
    /// </summary>
    public String SerialNo;

    /// <summary>
    /// Pos机器号
    /// </summary>
//    public String PosNo;

    /// <summary>
    /// 查询信息
    /// </summary>
    public String Query;

    /// <summary>
    /// 查询类型
    /// </summary>
    public Integer QueryType;

    /// <summary>
    /// 查询会员方式
    /// </summary>
    public QueryMode QueryMode;

    /// <summary>
    /// 扫码积分来源
    /// </summary>
    public Integer Type;

    /// <summary>
    /// 支付方式
    /// </summary>
//    public Integer PayType;

    /// <summary>
    /// 
    /// </summary>
    public String CardNo;

    /// <summary>
    ///订单总金额=应付金额+优惠金额
    /// </summary>
    public double TotalAmount;

    /// <summary>
    /// 交易单号
    /// </summary>
//    public String TradeNO;

}
