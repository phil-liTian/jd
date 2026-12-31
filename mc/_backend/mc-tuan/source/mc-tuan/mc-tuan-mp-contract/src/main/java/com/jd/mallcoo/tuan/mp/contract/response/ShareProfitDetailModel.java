package com.jd.mallcoo.tuan.mp.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
public class ShareProfitDetailModel {

    @JsonProperty("ID")
    @Schema(description = "ID")
    private String ID;

    /**
     * 商场Id
     */
    @JsonProperty("MallId")
    @Schema(description = "商场Id")
    private Long mallId;

    /**
     * 团购Id
     */
    @JsonProperty("TuanId")
    @Schema(description = "团购Id")
    private Long tuanId;

    /**
     * 支付中心订单号
     */
    @JsonProperty("PayOrderId")
    @Schema(description = "支付中心订单号")
    private String payOrderId;

    /**
     * 团购订单编号
     */
    @JsonProperty("TuanOrderId")
    @Schema(description = "团购订单编号")
    private String tuanOrderId;

    /**
     * 团购订单明细单号
     */
    @JsonProperty("TuanOrderItemId")
    @Schema(description = "团购订单明细单号")
    private String tuanOrderItemId;

    /**
     * 团购分账单号
     */
    @JsonProperty("TuanShareOrderId")
    @Schema(description = "团购分账单号")
    private String tuanShareOrderId;

    /**
     * 支付中心分账单号
     */
    @JsonProperty("PayShareOrderId")
    @Schema(description = "支付中心分账单号")
    private String payShareOrderId;

    /**
     * 支付中心分账单列表地址
     */
    @JsonProperty("PayShareOrderListUrl")
    @Schema(description = "支付中心分账单列表地址")
    private String payShareOrderListUrl;

    // 分账相关信息
    /**
     * 核销商户Id
     */
    @JsonProperty("ShopId")
    @Schema(description = "核销商户Id")
    private Long shopId;

    /**
     * 商户分账金额(分)
     */
    @JsonProperty("ShareAmount")
    @Schema(description = "商户分账金额(分)")
    private Long shareAmount;

    /**
     * 分账收款方名称
     */
    @JsonProperty("SharePayeeName")
    @Schema(description = "分账收款方名称")
    private String sharePayeeName;

    /**
     * 商场抽佣比例（百分比）,计算的抽佣金额，向下取整
     */
    @JsonProperty("MallCommissionRate")
    @Schema(description = "商场抽佣比例（百分比）,计算的抽佣金额，向下取整")
    private Double mallCommissionRate;

    /**
     * 商场抽佣比例描述
     */
    @JsonProperty("MallCommissionRateDesc")
    @Schema(description = "商场抽佣比例描述")
    private String mallCommissionRateDesc;

    /**
     * 支付中心商场抽佣账号Id
     */
    @JsonProperty("MallCommissionMchId")
    @Schema(description = "支付中心商场抽佣账号Id")
    private Long mallCommissionMchId;

    /**
     * 商场抽佣金额(分)
     */
    @JsonProperty("MallCommissionAmount")
    @Schema(description = "商场抽佣金额(分)")
    private Long mallCommissionAmount;

    // 券信息
    /**
     * 券单价（分）
     */
    @JsonProperty("CouponAmount")
    @Schema(description = "券单价（分）")
    private Long couponAmount;

    /**
     * 投放Id
     */
    @JsonProperty("CouponPutId")
    @Schema(description = "投放Id")
    private Long couponPutId;

    /**
     * 卡券Id
     */
    @JsonProperty("CouponId")
    @Schema(description = "卡券Id")
    private Long couponId;

    /**
     * 券名称
     */
    @JsonProperty("CouponName")
    @Schema(description = "券名称")
    private String couponName;

    /**
     * 券模板编号
     */
    @JsonProperty("CouponRuleNo")
    @Schema(description = "券模板编号")
    private String couponRuleNo;

    /**
     * 卡券规则Id
     */
    @JsonProperty("CVRID")
    @Schema(description = "卡券规则Id")
    private Long CVRID;

    // 买家信息
    /**
     * 买家Id
     */
    @JsonProperty("UserId")
    @Schema(description = "买家Id")
    private Long userId;

    /**
     * 昵称
     */
    @JsonProperty("NickName")
    @Schema(description = "昵称")
    private String nickName;

    /**
     * 买家手机
     */
    @JsonProperty("UserMobile")
    @Schema(description = "买家手机")
    private String userMobile;

    // 状态相关
    /**
     * 分账状态:0:无需分账  1：待分账 2：分账中  3部分分账  4：已分账
     */
    @JsonProperty("ShareStatusDesc")
    @Schema(description = "分账状态:0:无需分账  1：待分账 2：分账中  3部分分账  4：已分账")
    private String shareStatusDesc;

    /**
     * 是否可提现
     */
    @JsonProperty("WithdrawStatusDesc")
    @Schema(description = "是否可提现")
    private String withdrawStatusDesc;

    /**
     * 券状态
     */
    @JsonProperty("CouponStatusDesc")
    @Schema(description = "券状态")
    private String couponStatusDesc;

    /**
     * 券明细地址
     */
    @JsonProperty("CouponDetailMpUrl")
    @Schema(description = "券明细地址")
    private String couponDetailMpUrl;

    // 时间
    /**
     * 下单时间
     */
    @JsonProperty("OrderTime")
    @Schema(description = "下单时间")
    private String orderTime;

    /**
     * 支付时间
     */
    @JsonProperty("PayTime")
    @Schema(description = "支付时间")
    private String payTime;

    /**
     * 分账完成时间
     */
    @JsonProperty("ShareSuccessTime")
    @Schema(description = "分账完成时间")
    private String shareSuccessTime;

    /**
     * 核销时间
     */
    @JsonProperty("UseTime")
    @Schema(description = "核销时间")
    private String useTime;

    // 冗余字段
    /**
     * 订单名称
     */
    @JsonProperty("OrderName")
    @Schema(description = "订单名称")
    private String orderName;

    /**
     * 支付渠道
     */
    @JsonProperty("Channel")
    @Schema(description = "支付渠道")
    private Integer channel;

    /**
     * 核销类型
     */
    @JsonProperty("VerificationType")
    @Schema(description = "核销类型")
    private Integer verificationType;

    /**
     * 是否有退款
     */
    @JsonProperty("RefundDesc")
    @Schema(description = "是否有退款")
    private String refundDesc;

    /**
     * 错误日志
     */
    @JsonProperty("ErrMsg")
    @Schema(description = "错误日志")
    private String errMsg;
}