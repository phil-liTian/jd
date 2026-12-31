package com.jd.mallcoo.invitelease.mp.contract.response.leaseoa;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.math.BigDecimal;
import java.time.LocalDateTime;

 /**
  * 租借订单模型
  */
@Data
@Schema(description = "租借订单模型")
public class LeaseOrderModel {

     @Schema(description = "ID")
     @JsonProperty("ID")
     private Long id;

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long MallID;

    /**
     * 物品ID
     */
    @JsonProperty("LID")
    @Schema(description = "物品ID")
    private Long LID;

    /**
     * 物品名称
     */
    @JsonProperty("LName")
    @Schema(description = "物品名称")
    private String LName;

    /**
     * 订单号
     */
    @JsonProperty("OrderNo")
    @Schema(description = "订单号")
    private String OrderNo;

    /**
     * 用户ID
     */
    @JsonProperty("UID")
    @Schema(description = "用户ID")
    private Long UID;

    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    @Schema(description = "手机号")
    private String Mobile;

    /**
     * 会员卡号
     */
    @JsonProperty("CardNo")
    @Schema(description = "会员卡号")
    private String CardNo;

    /**
     * 租借数量
     */
    @JsonProperty("Num")
    @Schema(description = "租借数量")
    private Integer Num;

    /**
     * 押金金额
     */
    @JsonProperty("Amount")
    @Schema(description = "押金金额")
    private Double Amount;

    /**
     * 预约时间
     */
    @JsonProperty("ReservationTime")
    @Schema(description = "预约时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime ReservationTime;

    /**
     * 支付时间
     */
    @JsonProperty("PayTime")
    @Schema(description = "支付时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime PayTime;

    /**
     * 租借时间
     */
    @JsonProperty("LeaseTime")
    @Schema(description = "租借时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime LeaseTime;

    /**
     * 归还时间
     */
    @JsonProperty("RemandTime")
    @Schema(description = "归还时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime RemandTime;

    /**
     * 限制归还时间
     */
    @JsonProperty("RemandLimitTime")
    @Schema(description = "限制归还时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime RemandLimitTime;

    /**
     * 支付方式
     */
    @JsonProperty("PayType")
    @Schema(description = "支付方式")
    private Integer PayType;

    /**
     * 支付单ID
     */
    @JsonProperty("PayOrderID")
    @Schema(description = "支付单ID")
    private String PayOrderID;

    /**
     * 退款ID
     */
    @JsonProperty("refundOrderID")
    @Schema(description = "退款ID")
    private String refundOrderID;

    /**
     * 支付平台交易号
     */
    @JsonProperty("PaymentPlatformTradeNo")
    @Schema(description = "支付平台交易号")
    private String PaymentPlatformTradeNo;

    /**
     * 订单状态
     */
    @JsonProperty("Status")
    @Schema(description = "订单状态")
    private Integer Status;

    /**
     * 创建时间
     */
    @JsonProperty("CreateTime")
    @Schema(description = "创建时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime CreateTime;

    /**
     * 修改时间
     */
    @JsonProperty("UpdateTime")
    @Schema(description = "修改时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime UpdateTime;

    /**
     * 租借期限 (C# TimeSpan 格式字符串，如 "6.22:00:00" 或 "22:00:00")
     */
    @JsonProperty("LeaseTimeLimit")
    @Schema(description = "租借期限 (C# TimeSpan 格式字符串)")
    private String LeaseTimeLimit;

    /**
     *期限临近时间-分
     */
    @JsonProperty("LeaseTimeLimitNear")
    @Schema(description = "期限临近时间-分")
    private Integer LeaseTimeLimitNear;

    /**
     * 2021-01-13 增加: 物品租借期限
     */
    @JsonProperty("DateLimitType")
    @Schema(description = "2021-01-13 增加: 物品租借期限")
    private Integer DateLimitType;

    /**
     * 损失备注
     */
    @JsonProperty("LossRemark")
    @Schema(description = "损失备注")
    private String LossRemark;

    /**
     * 2.0 改版: 是否开启积分兑换
     */
    @JsonProperty("IsOpenBonusExchange")
    @Schema(description = "2.0 改版: 是否开启积分兑换")
    private boolean isOpenBonusExchange;

    /**
     * 2.0 改版: 服务费
     */
    @JsonProperty("ServiceCharge")
    @Schema(description = "2.0 改版: 服务费")
    private PayLeaseItemInfoModel.ServiceChargeModel ServiceCharge;

    /**
     * 2.0 改版: 使用费+超时费订单号
     */
    @JsonProperty("UFOrderNo")
    @Schema(description = "2.0 改版: 使用费+超时费订单号")
    private String UFOrderNo;

    /**
     * 2.0 改版: 使用费金额
     */
    @JsonProperty("UFAmount")
    @Schema(description = "2.0 改版: 使用费金额")
    private Double UFAmount;

    /**
     * 2.0 改版: 支付方式
     */
    @JsonProperty("UFPayType")
    @Schema(description = "2.0 改版: 支付方式")
    private Integer UFPayType;

    /**
     * 2.0 改版: 支付单ID
     */
    @JsonProperty("UFPayOrderID")
    @Schema(description = "2.0 改版: 支付单ID")
    private String UFPayOrderID;

    /**
     * 2.0 改版: 退款ID
     */
    @JsonProperty("UFRefundOrderID")
    @Schema(description = "2.0 改版: 退款ID")
    private String UFRefundOrderID;

    /**
     * 2.0 改版: 支付平台交易号
     */
    @JsonProperty("UFPaymentPlatformTradeNo")
    @Schema(description = "2.0 改版: 支付平台交易号")
    private String UFPaymentPlatformTradeNo;

    /**
     * 2.0 改版: 使用费订单状态
     */
    @JsonProperty("UFStatus")
    @Schema(description = "2.0 改版: 使用费订单状态")
    private Integer UFStatus;

    /**
     * 2.0 改版: 使用费支付时间
     */
    @JsonProperty("UFPayTime")
    @Schema(description = "2.0 改版: 使用费支付时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime UFPayTime;

    /**
     * 2.0 改版: 领取点
     */
    @JsonProperty("ReceivekAddress")
    @Schema(description = "2.0 改版: 领取点")
    private StockAddressModel ReceivekAddress;

    /**
     * 2.0 改版: 归还地点
     */
    @JsonProperty("RemandAddress")
    @Schema(description = "2.0 改版: 归还地点")
    private StockAddressModel RemandAddress;

    /**
     * 2.0 改版: 超时费用
     */
    @JsonProperty("OverTimeMoney")
    @Schema(description = "2.0 改版: 超时费用")
    private BigDecimal OverTimeMoney;

    /**
     * 退款成功时间
     */
    @JsonProperty("RefundTime")
    @Schema(description = "退款成功时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime RefundTime;
}
