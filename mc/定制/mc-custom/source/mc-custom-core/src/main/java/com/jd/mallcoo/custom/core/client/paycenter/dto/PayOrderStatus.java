package com.jd.mallcoo.custom.core.client.paycenter.dto;

import java.math.BigDecimal;
import java.time.LocalDateTime;

public class PayOrderStatus {
    //
    // 摘要:
    // 支付单ID
    public String PayOrderId;

    /**
     * 0:None
     * 1:待支付
     * 2:支付中
     * 3:支付完成
     * 4:交易关闭
     * 5:免密提交成功
     * 6:免密扣款失败
     */
    public int PayOrderState;
    /**
     * 支付金额
     */
    public BigDecimal PayOrderAmount;
    /**
     * 支付结束时间
     */
    public String ExpireTime;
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
     * 支付完成时间
     */
    public String PaymentTime;
    /**
     * 支付人ID
     */
    public String Buyer;
    /**
     * 小程序的appid
     */
    public String AppId;

}
