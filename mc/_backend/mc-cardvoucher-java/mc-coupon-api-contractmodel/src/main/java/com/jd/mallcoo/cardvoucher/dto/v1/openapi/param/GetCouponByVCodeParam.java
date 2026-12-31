package com.jd.mallcoo.cardvoucher.dto.v1.openapi.param;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

import java.io.Serializable;

/**
 * 通过券码获取券信息接口 入参
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Schema(description = "通过券码获取券信息接口入参")
public class GetCouponByVCodeParam extends com.jd.mallcoo.cardvoucher.contract.dto.openapi.BaseParam implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 商场ID【必填】
     */
    @Schema(description = "商场ID【必填】")
    @JsonProperty("MallID")
    private Long mallID;

    /**
     * 券码【必填】
     */
    @Schema(description = "券码【必填】")
    @JsonProperty("VCode")
    private String vCode;

    /**
     * 核销方【必填】
     *
     * <p>枚举类型: VerificationType</p>
     */
    @Schema(description = "核销方【必填】")
    @JsonProperty("Verification")
    private Integer verification;

    /**
     * 商户ID【商户核销必填】
     */
    @Schema(description = "商户ID【商户核销必填】")
    @JsonProperty("ShopID")
    private Long shopID;

    /**
     * 是否需要返回核销规则【选填，默认false】
     */
    @Schema(description = "是否需要返回核销规则【选填，默认false】")
    @JsonProperty("IsNeedUseRole")
    private Boolean isNeedUseRole;

    public GetCouponByVCodeParam() {
        this.isNeedUseRole = false;
    }
}
