package com.jd.mallcoo.cardvoucher.dto.v1.openapi.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;
import java.time.LocalDateTime;

/**
 * [券核销接口]返回结果
 */
@Data
@Schema(description = "[券核销接口]返回结果")
public class UseCouponModel implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 核销方（1:不用核销 2：商场 3：商家）
     */
    @JsonProperty("Verification")
    @Schema(description = "核销方（1:不用核销 2：商场 3：商家）")
    private Integer verification;

    /**
     * 猫酷核销商户ID
     */
    @JsonProperty("McShopID")
    @Schema(description = "猫酷核销商户ID")
    private Long mcShopID;

    /**
     * CRM商户编号
     */
    @JsonProperty("CrmShopID")
    @Schema(description = "CRM商户编号")
    private String crmShopID;

    /**
     * 开发者商户编号
     */
    @JsonProperty("DevShopID")
    @Schema(description = "开发者商户编号")
    private String devShopID;

    /**
     * 核销时间
     */
    @JsonProperty("OperatorTime")
    @Schema(description = "核销时间")
    private LocalDateTime operatorTime;

    /**
     * POS机ID【第三方核销的时候传入的】
     */
    @JsonProperty("POSID")
    @Schema(description = "POS机ID【第三方核销的时候传入的】")
    private String posid;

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
     * 第三方核销人名称【第三方核销的时候传入的】
     */
    @JsonProperty("ThirdOperator")
    @Schema(description = "第三方核销人名称【第三方核销的时候传入的】")
    private String thirdOperator;
}
