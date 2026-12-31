package com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.coupon.entity;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 位置信息
 */
@Data
public class Location {

    /**
     * 经度
     */
    @JsonProperty("Longitude")
    @Schema(description = "经度")
    private Double longitude;

    /**
     * 纬度
     */
    @JsonProperty("Latitude")
    @Schema(description = "纬度")
    private Double latitude;
}
