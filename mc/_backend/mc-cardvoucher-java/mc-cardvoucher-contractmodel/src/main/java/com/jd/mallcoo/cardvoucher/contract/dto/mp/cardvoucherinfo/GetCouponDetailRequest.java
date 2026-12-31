package com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo;

import com.jd.mallcoo.cardvoucher.contract.dto.mp.BaseParam;
import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

import java.io.Serializable;

/**
 * 获取指定券明细接口入参DTO
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Schema(description = "获取指定券明细接口入参DTO")
public class GetCouponDetailRequest extends BaseParam implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 商场ID【商场券必填】
     */
    @Schema(description = "商场ID【商场券必填】")
    @JsonProperty("MallID")
    private Long mallID;

    /**
     * 集团ID【集团券必填】
     */
    @Schema(description = "集团ID【集团券必填】")
    @JsonProperty("GroupID")
    private Long groupID;

    /**
     * 商户ID【商户券必填】
     */
    @Schema(description = "商户ID【商户券必填】")
    @JsonProperty("ShopID")
    private Long shopID;

    /**
     * 券ID
     */
    @Schema(description = "券ID")
    @JsonProperty("CouponID")
    private Long couponID;
}
