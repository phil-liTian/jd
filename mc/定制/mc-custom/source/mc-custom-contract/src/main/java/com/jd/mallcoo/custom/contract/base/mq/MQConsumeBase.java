package com.jd.mallcoo.custom.contract.base.mq;

import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.contract.base.ICustomValidate;

import java.time.LocalDateTime;

public class MQConsumeBase implements ICustomValidate {
    /// <summary>
    ///内部交易编号
    /// </summary>
    public String TradeID ;
    /// <summary>
    /// 业务关联ID
    /// </summary>
    public String RefID ;
    /// <summary>
    /// 商场ID
    /// </summary>
    public long MallID ;
    /// <summary>
    /// 用户ID
    /// </summary>
    public long UserID ;
    /// <summary>
    /// 商户ID
    /// </summary>
    public long ShopID ;
    /// <summary>
    /// 第三方商户编号
    /// </summary>
    public String ShopCode ;
    /// <summary>
    /// 交易金额
    /// </summary>
    public double Amount ;

    /// <summary>
    /// 交易流水号
    /// </summary>
    public String TradeSerialNo ;
    /// <summary>
    /// 交易单号
    /// </summary>
    public String TradeNO ;
    /// <summary>
    /// 设备ID
    /// </summary>
    public String DeviceID ;
    /// <summary>
    /// 交易时间
    /// </summary>
    public String TradeTime ;
    /// <summary>
    ///是否整单
    /// </summary>
    public Boolean IsComplate ;
    /// <summary>
    /// 渠道（1：平安付线上支付，2：pos，3：猫酷Pos盒子，4：CRM后台，5：口碑线上支付,6：线下CRM，7：新美大(美团)）
    /// </summary>
    public int Channel ;
    /// <summary>
    /// 消费积分来源
    /// </summary>
    public Integer ConsBonusOrigin ;
    /// <summary>
    /// 支付方式
    /// </summary>
    public Integer PayType ;
    /// 应用渠道ID
    /// </summary>
    public String AppChannelID ;
    /// <summary>
    /// 应用渠道名称
    /// </summary>
    public String AppChannelName ;
    /// <summary>
    /// 业务来源ID{开放平台：1}
    /// </summary>
    public int BusinessSourceID ;
    /// <summary>
    /// 业务来源自定义数据
    /// </summary>
    public String BusinessSourceData ;
    /// <summary>
    /// 描述
    /// </summary>
    public String Desc ;
    /// <summary>
    /// 预留拓展字段
    /// </summary>
    public String Other ;
    public LocalDateTime TimeTradeTime() {
        return DateTimeUtil.getLocalDateTimeFromStr(TradeTime.replace("T", " ").replace("+08:00", ""), "");
    }

    @Override
    public String validate() {
        return null;
    }
}
