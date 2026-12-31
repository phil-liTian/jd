package com.jd.mallcoo.cardvoucher.contract.dto.taskz.coupon;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * 券核销消息队列通知实体
 */
@Data
public class UseNotifyInfo {

    /**
     * 商场ID
     *
     * @deprecated V2 已废弃，改用 SendNodeID / UseNodeID（发放方/核销方节点ID）
     */
    @Deprecated
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 发放方节点ID（取自 CardVoucherInfoV2.SendNodeID）
     */
    @JsonProperty("SendNodeID")
    @Schema(description = "发放方节点ID")
    private Long sendNodeID;

    /**
     * 核销方节点ID（取自 CardVoucherInfoV2.UseNodeID）
     */
    @JsonProperty("UseNodeID")
    @Schema(description = "核销方节点ID")
    private Long useNodeID;

    /**
     * 用户ID
     */
    @JsonProperty("UserID")
    @Schema(description = "用户ID")
    private Long userID;

    /**
     * 券ID
     */
    @JsonProperty("CouponID")
    @Schema(description = "券ID")
    private Long couponID;

    /**
     * 券模板ID
     */
    @JsonProperty("CVRID")
    @Schema(description = "券模板ID")
    private Long cvrid;

    /**
     * 卡券模板编号
     */
    @JsonProperty("RuleNo")
    @Schema(description = "卡券模板编号")
    private String ruleNo;

    /**
     * 券码
     */
    @JsonProperty("VCode")
    @Schema(description = "券码")
    private String vCode;

    /**
     * 券平台类别（Mc.CouponCenter.Enum.PlatformType枚举）
     */
    @JsonProperty("PlatformType")
    @Schema(description = "券平台类别（Mc.CouponCenter.Enum.PlatformType枚举）")
    private Integer platformType;

    /**
     * 卡券名称
     */
    @JsonProperty("Name")
    @Schema(description = "卡券名称")
    private String name;

    /**
     * 卡券类型
     * <p>枚举类型: CardVoucherType</p>
     */
    @JsonProperty("Type")
    @Schema(description = "卡券类型")
    private Integer type;

    /**
     * 券投放渠道枚举
     * <p>枚举类型: CouponChangeChannelV2</p>
     */
    @JsonProperty("ChannelEnumValue")
    @Schema(description = "券投放渠道枚举")
    private Integer channelEnumValue;

    /**
     * 核销方（1:不用核销 2：商场 3：商家）
     * <p>枚举类型: VerificationType</p>
     */
    @JsonProperty("Verification")
    @Schema(description = "核销方（1:不用核销 2：商场 3：商家）")
    private Integer verification;

    /**
     * 核销来源（1:猫管家 2：后台 3：口令核销 4 系统）
     * <p>枚举类型: CouponChangeChannelV2</p>
     */
    @JsonProperty("VerificationSource")
    @Schema(description = "核销来源（1:猫管家 2：后台 3：口令核销 4 系统）")
    private Integer verificationSource;

    /**
     * 核销时间
     */
    @JsonProperty("OperatorTime")
    @Schema(description = "核销时间")
    private LocalDateTime operatorTime;

    /**
     * 核销商户ID
     */
    @JsonProperty("OperatorShopID")
    @Schema(description = "核销商户ID")
    private Long operatorShopID;

    /**
     * 核销商户名称
     */
    @JsonProperty("OperatorShopName")
    @Schema(description = "核销商户名称")
    private String operatorShopName;

    /**
     * 核销商场ID
     */
    @JsonProperty("OperatorMallID")
    @Schema(description = "核销商场ID")
    private Long operatorMallID;

    /**
     * 核销商场名称
     */
    @JsonProperty("OperatorMallName")
    @Schema(description = "核销商场名称")
    private String operatorMallName;

    /**
     * 核销人名称
     */
    @JsonProperty("OperatorName")
    @Schema(description = "核销人名称")
    private String operatorName;

    /**
     * 第三方ID【一级渠道ID】
     */
    @JsonProperty("ThirdPartyID")
    @Schema(description = "第三方ID【一级渠道ID】")
    private String thirdPartyID;

    /**
     * 第三方ID子项ID(比如优惠的奖励计划ID)【二级渠道ID】
     */
    @JsonProperty("ThirdPartyItemID")
    @Schema(description = "第三方ID子项ID(比如优惠的奖励计划ID)【二级渠道ID】")
    private String thirdPartyItemID;

    /**
     * 事务ID【三级渠道ID】
     */
    @JsonProperty("BussinessID")
    @Schema(description = "事务ID【三级渠道ID】")
    private String bussinessID;

    /**
     * 追踪ID【四级渠道ID】
     */
    @JsonProperty("TraceID")
    @Schema(description = "追踪ID【四级渠道ID】")
    private String traceID;

    /**
     * 投放ID
     */
    @JsonProperty("PICMID")
    @Schema(description = "投放ID")
    private Long picmid;

    /**
     * 投放ID加密值（与开放平台一致）
     */
    @JsonProperty("PICMIDEncrypt")
    @Schema(description = "投放ID加密值（与开放平台一致）")
    private String picmidEncrypt;

    /**
     * 发券时间
     */
    @JsonProperty("SendTime")
    @Schema(description = "发券时间")
    private LocalDateTime sendTime;

    /**
     * 流水号【第三方核销的时候传入的】
     */
    @JsonProperty("TradeSerialNo")
    @Schema(description = "流水号【第三方核销的时候传入的】")
    private String tradeSerialNo;

    /**
     * 订单编号【第三方核销的时候传入的】
     */
    @JsonProperty("OrderNo")
    @Schema(description = "订单编号【第三方核销的时候传入的】")
    private String orderNo;

    /**
     * 订单金额【第三方核销的时候传入的】
     */
    @JsonProperty("OrderAmount")
    @Schema(description = "订单金额【第三方核销的时候传入的】")
    private Double orderAmount;

    /**
     * 支付方式（定制字段）
     */
    @JsonProperty("PayWay")
    @Schema(description = "支付方式（定制字段）")
    private Integer payWay;

    /**
     * 支付币种（定制字段）
     */
    @JsonProperty("PayCurrency")
    @Schema(description = "支付币种（定制字段）")
    private Integer payCurrency;

    /**
     * 支付人名币金额（定制字段）
     */
    @JsonProperty("PayRMBAmount")
    @Schema(description = "支付人名币金额（定制字段）")
    private BigDecimal payRMBAmount;

    /**
     * 支付港币金额（定制字段）
     */
    @JsonProperty("PayHKDAmount")
    @Schema(description = "支付港币金额（定制字段）")
    private BigDecimal payHKDAmount;
}
