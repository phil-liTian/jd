package com.jd.mallcoo.open.api.web.client.paycenter.request;

import lombok.Data;

import java.util.Date;

/**
 * 同步支付结果请求
 */
@Data
public class SyncPayResultRequest {
    /** 订单号 */
    private String orderId;
    /** 支付金额（分） */
    private Integer paymentAmount;
    /** 支付时间 */
    private Date payTime;
    /** 支付渠道 1.支付宝 2.微信支付 3.会员付 4.预付卡 */
    private Integer payMethod;
    /** 交易流水号 */
    private String tradeSerialNo;
    /** 交易类型 1.银行卡 2.现金 3.扫码支付（收款码）4.扫码支付（扫一扫） */
    private Integer payType;
}