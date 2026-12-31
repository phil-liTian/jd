package com.jd.mallcoo.cardvoucher.dto.v1.openapi.param;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

import java.io.Serializable;
import java.util.ArrayList;
import java.util.List;

/**
 * 开放平台 批量核销卡券接口 入参
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Schema(description = "批量核销卡券接口入参")
public class BatchUseCouponParam extends com.jd.mallcoo.cardvoucher.contract.dto.openapi.BaseParam implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 商场ID【必传】
     */
    @Schema(description = "商场ID【必传】")
    @JsonProperty("MallID")
    private Long mallID;

    /**
     * 核销方【必传】
     *
     * <p>枚举类型: VerificationType</p>
     */
    @Schema(description = "核销方【必传】")
    @JsonProperty("Verification")
    private Integer verification;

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
     * 是否必须全部成功（如果此字段等于true，有一张券核销失败则全部券都将核销失败）【必填】
     */
    @Schema(description = "是否必须全部成功（如果此字段等于true，有一张券核销失败则全部券都将核销失败）【必填】")
    @JsonProperty("IsAllSuccess")
    private Boolean isAllSuccess;

    /**
     * 核销详情集合【必传】
     */
    @Schema(description = "核销详情集合【必传】")
    @JsonProperty("UseInfoList")
    private List<BatchUseCouponIn> useInfoList;

    /**
     * 核销人ID【必传】
     */
    @Schema(description = "核销人ID【必传】")
    @JsonProperty("OperatorID")
    private Long operatorID;

    /**
     * 核销人名称【必传】
     */
    @Schema(description = "核销人名称【必传】")
    @JsonProperty("OperatorName")
    private String operatorName;

    /**
     * POS机编号【选填】
     */
    @Schema(description = "POS机编号【选填】")
    @JsonProperty("POSID")
    private String posID;

    /**
     * 流水号【选填】
     */
    @Schema(description = "流水号【选填】")
    @JsonProperty("TradeSerialNo")
    private String tradeSerialNo;

    /**
     * 订单编号【选填】
     */
    @Schema(description = "订单编号【选填】")
    @JsonProperty("OrderNo")
    private String orderNo;

    /**
     * 第三方核销人【选填】
     */
    @Schema(description = "第三方核销人【选填】")
    @JsonProperty("ThirdOperator")
    private String thirdOperator;

    public BatchUseCouponParam() {
        this.useInfoList = new ArrayList<>();
    }
}
