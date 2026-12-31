package com.jd.mallcoo.custom.core.client.thirdapi.request;

import java.time.LocalDateTime;

public class ReturnConsumeParam {
    public long MallID;
    /// <summary>
    /// 查询会员方式
    /// </summary>
    public QueryMode QueryMode;

    /// <summary>
    /// 店铺号
    /// </summary>
    public String ShopCode;

    /// <summary>
    /// 商户ID
    /// </summary>
    public long ShopID;

    /// <summary>
    /// 消费金额
    /// </summary>
    public double Amount;

    /// <summary>
    /// 交易时间
    /// </summary>
    public LocalDateTime TranslateTime;

    /// <summary>
    /// 退还金额
    /// </summary>
    public double ReturnAmount;

    /// <summary>
    /// 原流水号
    /// </summary>
    public String SerialNo;

    /// <summary>
    /// 退货流水号（退货生成流水号）
    /// </summary>
//    public String ReturnSerialNo;

    /// <summary>
    /// Pos机器号
    /// </summary>
//    public String PosNo;

}
