package com.jd.mallcoo.custom.contract.base.mq;

import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.contract.base.ICustomValidate;

import java.time.LocalDateTime;

/**
 * 退货退积分
 */
public class MQReturnBonusHistoryBase implements ICustomValidate {
    /// <summary>
    /// 编号
    /// </summary>
    public Long ID;
    /// <summary>
    /// 渠道
    /// </summary>
    public Integer Channel;
    //region 单据部分
    /// <summary>
    /// 商场ID
    /// </summary>
    public Long MallID;
    /// <summary>
    /// 商场名称
    /// </summary>
    public String MallName;
    /// <summary>
    ///商家ID
    /// </summary>
    public Long ShopID;
    /// <summary>
    /// 商家名称
    /// </summary>
    public String ShopName;
    /// <summary>
    /// 商户编号（ShopID、ShopCode）
    /// </summary>
    public String ShopCode;
    /// <summary>
    ///会员卡No
    /// </summary>
    public String CardNo;
    /// <summary>
    /// 用户手机
    /// </summary>
    public String Mobile;
    /// <summary>
    /// 消费金额
    /// </summary>
    public Double ConsumeAmount;
    /// <summary>
    /// 交易时间
    /// </summary>
    public String TradeTime;
    /// <summary>
    /// 用户ID
    /// </summary>
    public Long UID;
    /// <summary>
    ///用户姓名
    /// </summary>
    public String UserName;
    /// <summary>
    /// 退金额
    /// </summary>
    public Double ReturnAmount;
    /// <summary>
    /// 交易ID
    /// </summary>
    public String TradeID;
    /// <summary>
    /// 交易流水号（监听盒子生成的唯一的交易流水号）
    /// </summary>
    public String TradeSerialNo;
    /// <summary>
    /// 外部退货单号
    /// </summary>
    public String ReturnSerialNo;
    //endregion

    //region 积分部分
    /// <summary>
    /// 消费积分表关联ID
    /// </summary>
    public Long ConsBonusHistoryID;
    /// <summary>
    /// 扣除消费积分
    /// </summary>
    public Double ComsumeBonus;
    /// <summary>
    /// 实际扣除积分
    /// </summary>
    public Double RealBonus;
    //endregion

    /// <summary>
    /// 当前退单ID(亿为开始)
    /// </summary>
    public Long CurrentReturnID;
    /// <summary>
    /// 退货时间（事件发生时间）
    /// </summary>
    public String CreateTime;


    public LocalDateTime TimeTradeTime() {
        return DateTimeUtil.getLocalDateTimeFromStr(TradeTime.replace("T", " ").replace("+08:00", ""), "");
    }

    public LocalDateTime TimeCreateTime() {
        return DateTimeUtil.getLocalDateTimeFromStr(CreateTime.replace("T", " ").replace("+08:00", "").replaceFirst("\\.\\d+",""), "");
    }

    @Override
    public String validate() {
        return null;
    }
}
