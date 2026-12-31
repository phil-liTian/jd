package com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.coupon.param;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.LappBaseParam;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * 小票二维码领券
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class GetCouponParam extends LappBaseParam {

    /**
     * 发券ID
     */
    @JsonProperty("ID")
    @Schema(description = "发券ID")
    private String id;

    /**
     * 发券渠道 1：猫管家 2：小票二维码
     */
    @JsonProperty("sendType")
    @Schema(description = "发券渠道 1：猫管家 2：小票二维码")
    private Integer sendType;
}
