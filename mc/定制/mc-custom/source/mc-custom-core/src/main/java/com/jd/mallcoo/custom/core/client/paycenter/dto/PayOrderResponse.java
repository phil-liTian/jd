package com.jd.mallcoo.custom.core.client.paycenter.dto;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.HashMap;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;

public class PayOrderResponse {
    /**
     * 支付单ID
     */

    public String PayOrderId;

    /**
     * 订单号
     */

    public String OrderNo;

    /**
     * 支付状态
     * 0:none
     * 1:待支付
     * 2：支付中
     * 3：支付完成
     * 4：交易关闭
     *
     */

    public int PayOrderState;

    /**
     * 支付金额
     */

    public BigDecimal PayOrderAmount;

    /**
     * 支付开始时间
     */

    // @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    public String StartTime;

    /**
     * 支付结束时间
     */

    // @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    public String ExpireTime;

    /**
     * 可退余额
     */

    public BigDecimal RefundableAmonut;

    /**
     * 集团ID
     */

    public long ProjectId;

    /**
     * 商场ID
     */

    public long MallId;

    /**
     * 商户ID
     */

    public long ShopId;

    /**
     * 订单描述
     */

    public String OrderDes;

    /**
     * 交易发起人
     */

    public long UserId;

    /**
     * 应用类型（交易中心）
     */

    public int PayTarget;

    /**
     * 支付渠道
     * None = 0,
     * WxMpPay = 8,
     * AliWapPay = 89,
     * WxOpenPay = 9,
     * AliAppPay = 88,
     * AliWapPayV1 = 10,
     * AliAppPayV1 = 2,
     * UnionPay = 13,
     * PaPay = 18,
     * PaOffLine = 99999,
     * UmsWxPay = 19,
     * AliNoSec = 20,
     * AliJsPay = 21,
     * WftWx = 22,
     * WxNoSec = 23,
     * UmsAliPay = 24,
     * WxMin = 25,
     * CmbPay = 26,
     * CmbNoSecPay = 29,
     * UmsMinPay = 30,
     * JdPay = 0x20,
     * WxPayNew = 33,
     * WxBusinessPay = 100,
     * JdNoSecPay = 34,
     * CCBWxMinPay = 35,
     * AllInWxPay = 36,
     * CmbQRPay = 0x1F,
     * JdaWhiteBill = 38,
     * QmfMinPay = 39,
     * JdaHeLiQrPay = 40,
     * JdaHeLiPosPay = 41,
     * JdaWxPay = 42,
     * JdaAliPay = 43,
     * JdaWxMinPay = 44,
     * JdaUmsPay = 45,
     * JdAggregate = 46,
     * WxBusinessCirclePay = 47,
     * WxPointNoSec = 49
     */

    public int Channel;

    /**
     * 第三方支付单号
     */

    public String TransactionId;

    /**
     * 支付完成时跳转页面
     */

    public String ReturnUrl;

    /**
     * 支付完成时间
     */

    // @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    public String PaymentTime;

    /**
     * 扩展字段，比如停车的时长等信息序列化后的字符串
     */

    public String ExtendStr;

    /**
     * 折扣信息
     */

    public HashMap<String, BigDecimal> DiscountList;
}
