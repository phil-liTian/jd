package com.jd.mallcoo.invitelease.service.core.client.user.dto;

import com.fasterxml.jackson.annotation.JsonFormat;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2023-03-30
 */
public class ConsumeBonusDetail {
    //
    // 摘要:
    //     主键ID
    public long ID ;

    //
    // 摘要:
    //     交易编号
    public String TradeID ;

    //
    // 摘要:
    //     商场ID
    public long MallID ;

    //
    // 摘要:
    //     商家ID
    public Long ShopID;

    //
    // 摘要:
    //     商户编号（ShopID、ShopCode）
    public String ShopCode;

    //
    // 摘要:
    //     用户手机
    public String Mobile ;

    //
    // 摘要:
    //     设备ID（Pos机编号）
    public String DeviceID ;

    //
    // 摘要:
    //     交易单号
    public String TradeNo ;

    //
    // 摘要:
    //     交易流水号（监听盒子生成的唯一的交易流水号）
    public String TradeSerialNo ;

    //
    // 摘要:
    //     交易时间
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    public LocalDateTime TradeTime;

    //
    // 摘要:
    //     消费金额
    public double Amount;

    //
    // 摘要:
    //     消费积分
    public double Bonus;

    //
    // 摘要:
    //     当前可退金额
    public double RealAmount;

    //
    // 摘要:
    //     会员卡No
    public String CardNo ;

    //
    // 摘要:
    //     商家名称
    public String ShopName ;

    //
    // 摘要:
    //     业态ID
    public Integer CommercialTypeID ;

    //
    // 摘要:
    //     业态名称
    public String CommercialTypeName ;

    //
    // 摘要:
    //     实际积分
    public double RealBonus ;

    //
    // 摘要:
    //     退单状态
    public int ConsRefundType;
}
