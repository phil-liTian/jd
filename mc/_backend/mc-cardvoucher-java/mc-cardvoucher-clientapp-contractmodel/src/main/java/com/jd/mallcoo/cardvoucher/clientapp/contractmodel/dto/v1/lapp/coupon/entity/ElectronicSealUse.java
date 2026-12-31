package com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.coupon.entity;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 电子印章核销详情
 */
@Data
public class ElectronicSealUse {

    /**
     * 券码
     */
    @JsonProperty("VCode")
    @Schema(description = "券码")
    private String vCode;

    /**
     * 券规则ID
     */
    @JsonProperty("CVRID")
    @Schema(description = "券规则ID")
    private long cvrID;

    /**
     * 核销商户ID
     */
    @JsonProperty("UseShopID")
    @Schema(description = "核销商户ID")
    private long useShopID;

    /**
     * 核销商户名称
     */
    @JsonProperty("UseShopName")
    @Schema(description = "核销商户名称")
    private String useShopName;

    /**
     * 核销人ID
     */
    @JsonProperty("OperatorID")
    @Schema(description = "核销人ID")
    private long operatorID;

    /**
     * 核销人名称
     */
    @JsonProperty("OperatorName")
    @Schema(description = "核销人名称")
    private String operatorName;

    /**
     * 核销时间
     */
    @JsonProperty("OperatorTime")
    @Schema(description = "核销时间")
    private LocalDateTime operatorTime;

    /**
     * POS机编号
     */
    @JsonProperty("POSID")
    @Schema(description = "POS机编号")
    private String posID;

    /**
     * 流水号
     */
    @JsonProperty("TradeSerialNo")
    @Schema(description = "流水号")
    private String tradeSerialNo;

    /**
     * 订单编号
     */
    @JsonProperty("OrderNo")
    @Schema(description = "订单编号")
    private String orderNo;

    /**
     * 第三方核销人
     */
    @JsonProperty("ThirdOperator")
    @Schema(description = "第三方核销人")
    private String thirdOperator;

    /**
     * 核销结果代码
     */
    @JsonProperty("Code")
    @Schema(description = "核销结果代码")
    private int code;

    /**
     * 核销结果描述
     */
    @JsonProperty("CodeMsg")
    @Schema(description = "核销结果描述")
    private String codeMsg;
}
