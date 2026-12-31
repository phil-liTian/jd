package com.jd.mallcoo.mp.mp.contract.response.mall;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 商场位置坐标DTO
 *
 * @author mallcoo
 */
@Data
@Schema(description = "商场位置坐标")
public class LocationDto {

    @JsonProperty("Longitude")
    @Schema(description = "经度")
    private Double longitude;

    @JsonProperty("Latitude")
    @Schema(description = "纬度")
    private Double latitude;
}