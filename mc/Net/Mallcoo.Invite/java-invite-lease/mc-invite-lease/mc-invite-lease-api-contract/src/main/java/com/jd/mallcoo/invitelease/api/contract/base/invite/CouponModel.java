package com.jd.mallcoo.invitelease.api.contract.base.invite;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
@Schema(description = "券")
public class CouponModel {
    /**
     * 券ID
     */
    @JsonProperty("ID")
    @Schema(description = "券ID")
    private Long id;

    /**
     * 券码
     */
    @JsonProperty("VCode")
    @Schema(description = "券码")
    private String vCode;

    /**
     * 启用时间
     */
    @JsonProperty("EnableTime")
    @Schema(description = "启用时间")
    private String enableTime;

    /**
     * 过期时间
     */
    @JsonProperty("ExpiredTime")
    @Schema(description = "过期时间")
    private String expiredTime;
}