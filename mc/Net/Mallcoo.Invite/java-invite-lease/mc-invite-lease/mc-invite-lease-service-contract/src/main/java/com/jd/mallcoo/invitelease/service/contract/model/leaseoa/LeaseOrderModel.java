package com.jd.mallcoo.invitelease.service.contract.model.leaseoa;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * 租借订单模型
 */
@Data
public class LeaseOrderModel {

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    private Long MallID;

    /**
     * 物品ID
     */
    @JsonProperty("LID")
    private Long LID;

    /**
     * 物品名称
     */
    @JsonProperty("LName")
    private String LName;

    /**
     * 订单号
     */
    @JsonProperty("OrderNo")
    private String OrderNo;

    /**
     * 用户ID
     */
    @JsonProperty("UID")
    private Long UID;

    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String Mobile;

    /**
     * 会员卡号
     */
    @JsonProperty("CardNo")
    private String CardNo;

    /**
     * 租借数量
     */
    @JsonProperty("Num")
    private Integer Num;

    /**
     * 押金金额
     */
    @JsonProperty("Amount")
    private Double Amount;

    /**
     * 预约时间
     */
    @JsonProperty("ReservationTime")
    private LocalDateTime ReservationTime;

    /**
     * 支付时间
     */
    @JsonProperty("PayTime")
    private LocalDateTime PayTime;

    /**
     * 租借时间
     */
    @JsonProperty("LeaseTime")
    private LocalDateTime LeaseTime;

    /**
     * 归还时间
     */
    @JsonProperty("RemandTime")
    private LocalDateTime RemandTime;

    /**
     * 限制归还时间
     */
    @JsonProperty("RemandLimitTime")
    private LocalDateTime RemandLimitTime;

    /**
     * 支付方式
     */
    @JsonProperty("PayType")
    private Integer PayType;

    /**
     * 支付单ID
     */
    @JsonProperty("PayOrderID")
    private String PayOrderID;

    /**
     * 退款ID
     */
    @JsonProperty("refundOrderID")
    private String refundOrderID;

    /**
     * 支付平台交易号
     */
    @JsonProperty("PaymentPlatformTradeNo")
    private String PaymentPlatformTradeNo;

    /**
     * 订单状态
     */
    @JsonProperty("Status")
    private Integer Status;

    /**
     * 创建时间
     */
    @JsonProperty("CreateTime")
    private LocalDateTime CreateTime;

    /**
     * 修改时间
     */
    @JsonProperty("UpdateTime")
    private LocalDateTime UpdateTime;

    /**
     * 租借期限 (C# TimeSpan 格式字符串，如 "6.22:00:00" 或 "22:00:00")
     */
    @JsonProperty("LeaseTimeLimit")
    private String LeaseTimeLimit;

    /**
     * 期限临近时间-分
     */
    @JsonProperty("LeaseTimeLimitNear")
    private Integer LeaseTimeLimitNear;

    /**
     * 2021-01-13 增加: 物品租借期限
     */
    @JsonProperty("DateLimitType")
    private Integer DateLimitType;

    /**
     * 损失备注
     */
    @JsonProperty("LossRemark")
    private String LossRemark;

    /**
     * 2.0 改版: 是否开启积分兑换
     */
    @JsonProperty("IsOpenBonusExchange")
    private boolean isOpenBonusExchange;

    /**
     * 2.0 改版: 服务费
     */
    @JsonProperty("ServiceCharge")
    private PayLeaseItemInfoModel.ServiceChargeModel ServiceCharge;

    /**
     * 2.0 改版: 使用费+超时费订单号
     */
    @JsonProperty("UFOrderNo")
    private String UFOrderNo;

    /**
     * 2.0 改版: 使用费金额
     */
    @JsonProperty("UFAmount")
    private Double UFAmount;

    /**
     * 2.0 改版: 支付方式
     */
    @JsonProperty("UFPayType")
    private Integer UFPayType;

    /**
     * 2.0 改版: 支付单ID
     */
    @JsonProperty("UFPayOrderID")
    private String UFPayOrderID;

    /**
     * 2.0 改版: 退款ID
     */
    @JsonProperty("UFRefundOrderID")
    private String UFRefundOrderID;

    /**
     * 2.0 改版: 支付平台交易号
     */
    @JsonProperty("UFPaymentPlatformTradeNo")
    private String UFPaymentPlatformTradeNo;

    /**
     * 2.0 改版: 使用费订单状态
     */
    @JsonProperty("UFStatus")
    private Integer UFStatus;

    /**
     * 2.0 改版: 使用费支付时间
     */
    @JsonProperty("UFPayTime")
    private LocalDateTime UFPayTime;

    /**
     * 2.0 改版: 领取点
     */
    @JsonProperty("ReceivekAddress")
    private StockAddressModel ReceivekAddress;

    /**
     * 2.0 改版: 归还地点
     */
    @JsonProperty("RemandAddress")
    private StockAddressModel RemandAddress;

    /**
     * 2.0 改版: 超时费用
     */
    @JsonProperty("OverTimeMoney")
    private BigDecimal OverTimeMoney;

    /**
     * 退款成功时间
     */
    @JsonProperty("RefundTime")
    private LocalDateTime RefundTime;
}
