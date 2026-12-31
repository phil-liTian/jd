package com.jd.mallcoo.cardvoucher.contract.dto.openapi.coupon.param;

import com.jd.mallcoo.cardvoucher.contract.dto.openapi.BaseParam;
import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * 通过券码获取券信息接口[入参]
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Schema(description = "通过券码获取券信息接口[入参]")
public class GetCouponByVCodeParam extends BaseParam {

    private static final long serialVersionUID = 1L;

    /**
     * 券码【必填】
     */
    @Schema(description = "券码【必填】")
    @JsonProperty("VCode")
    private String VCode;

    /**
     * 商户ID【选填】
     */
    @Schema(description = "商户ID【选填】")
    @JsonProperty("ShopID")
    private Long ShopID;
}
