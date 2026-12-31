package com.jd.mallcoo.cardvoucher.dto.v1.openapi.param;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.contract.dto.openapi.BaseParam;
import com.jd.mallcoo.cardvoucher.enums.Basic.VerificationType;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

import java.io.Serializable;

/**
 * [券核销接口]参数
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Schema(description = "券核销接口参数")
public class UseCouponParam extends BaseParam implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 验证码
     */
    @Schema(description = "验证码")
    @JsonProperty("VCode")
    private String vCode;

    /**
     * 核销方
     */
    @Schema(description = "核销方")
    @JsonProperty("Verification")
    private VerificationType verification;

    /**
     * 猫酷核销商户ID【商户核销三选一】
     */
    @Schema(description = "猫酷核销商户ID【商户核销三选一】")
    @JsonProperty("McShopID")
    private Long mcShopID;

    /**
     * CRM商户编号【商户核销三选一】
     */
    @Schema(description = "CRM商户编号【商户核销三选一】")
    @JsonProperty("CrmShopID")
    private String crmShopID;

    /**
     * 开发者商户编号【商户核销三选一】
     */
    @Schema(description = "开发者商户编号【商户核销三选一】")
    @JsonProperty("DevShopID")
    private String devShopID;

    /**
     * 核销人ID【必传】【开发者ID】
     */
    @Schema(description = "核销人ID【必传】【开发者ID】")
    @JsonProperty("OperatorID")
    private Long operatorID;

    /**
     * 核销人名称【必传】【开发者名称】
     */
    @Schema(description = "核销人名称【必传】【开发者名称】")
    @JsonProperty("OperatorName")
    private String operatorName;

    /**
     * POS机编号【选填】【第三方核销的时候传入的】
     */
    @Schema(description = "POS机编号【选填】【第三方核销的时候传入的】")
    @JsonProperty("POSID")
    private String posID;

    /**
     * 流水号【选填】【第三方核销的时候传入的】
     */
    @Schema(description = "流水号【选填】【第三方核销的时候传入的】")
    @JsonProperty("TradeSerialNo")
    private String tradeSerialNo;

    /**
     * 订单编号【选填】【第三方核销的时候传入的】
     */
    @Schema(description = "订单编号【选填】【第三方核销的时候传入的】")
    @JsonProperty("OrderNo")
    private String orderNo;

    /**
     * 第三方核销人【选填】【第三方核销的时候传入的】
     */
    @Schema(description = "第三方核销人【选填】【第三方核销的时候传入的】")
    @JsonProperty("ThirdOperator")
    private String thirdOperator;
}