package com.jd.mallcoo.cardvoucher.contract.dto.history;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.BaseParam;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * 核销接口参数
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Schema(description = "核销接口参数")
public class VerificationParam extends BaseParam {

    private static final long serialVersionUID = 1L;

    /**
     * 核销商户ID【商户核销必传】
     */
    @JsonProperty("operatorShopID")
    @Schema(description = "核销商户ID【商户核销必传】")
    private Long operatorShopID;

    /**
     * 核销商户名称【商户核销必传】
     */
    @JsonProperty("operatorShopName")
    @Schema(description = "核销商户名称【商户核销必传】")
    private String operatorShopName;

    /**
     * 核销商场ID【商场核销必传】
     */
    @JsonProperty("operatorMallID")
    @Schema(description = "核销商场ID【商场核销必传】")
    private Long operatorMallID;

    /**
     * 核销商场名称【商场核销必传】
     */
    @JsonProperty("operatorMallName")
    @Schema(description = "核销商场名称【商场核销必传】")
    private String operatorMallName;

    /**
     * 核销人ID【商户和商场核销必传】
     */
    @JsonProperty("operatorID")
    @Schema(description = "核销人ID【商户和商场核销必传】")
    private Long operatorID;

    /**
     * 核销人名称【商户和商场核销必传】
     */
    @JsonProperty("operatorName")
    @Schema(description = "核销人名称【商户和商场核销必传】")
    private String operatorName;

    /**
     * 验证码【必传】
     */
    @JsonProperty("vcode")
    @Schema(description = "验证码【必传】")
    private String vcode;

    /**
     * 手机号【预留】
     */
    @JsonProperty("mobile")
    @Schema(description = "手机号【预留】")
    private String mobile;

    /**
     * 商场ID【必传】
     */
    @JsonProperty("mallID")
    @Schema(description = "商场ID【必传】")
    private Long mallID;

    /**
     * 核销渠道【必传】
     *
     * <p>枚举类型: VerificationSource</p>
     */
    @JsonProperty("verificationSource")
    @Schema(description = "核销渠道【必传】")
    private Integer verificationSource;
}
