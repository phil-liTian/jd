package com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;
import java.time.LocalDateTime;

/**
 * 口令核销返回
 */
@Data
@Schema(description = "口令核销返回")
public class PasswordUseModel implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 核销来源
     *
     * <p>枚举类型: CouponChangeChannelV2</p>
     */
    @JsonProperty("VerificationSource")
    @Schema(description = "核销来源")
    private Integer verificationSource;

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
     * 核销人ID【如果核销渠道为开放平台，则这里存储的将是开发者ID】
     */
    @JsonProperty("OperatorID")
    @Schema(description = "核销人ID【如果核销渠道为开放平台，则这里存储的将是开发者ID】")
    private Long operatorID;

    /**
     * 核销人名称【如果核销渠道为开放平台，则这里存储的将是开发者名称】
     */
    @JsonProperty("OperatorName")
    @Schema(description = "核销人名称【如果核销渠道为开放平台，则这里存储的将是开发者名称】")
    private String operatorName;

    /**
     * 核销时间
     */
    @JsonProperty("OperatorTime")
    @Schema(description = "核销时间")
    private LocalDateTime operatorTime;

    /**
     * 使用状态（单券状态）
     *
     * <p>枚举类型: UseCouponState</p>
     */
    @JsonProperty("UseState")
    @Schema(description = "使用状态（单券状态）")
    private Integer useState;
}
