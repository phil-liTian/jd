package com.jd.mallcoo.mp.mp.contract.response.shop;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 全球经纬度位置DTO
 *
 * @author mallcoo
 */
@Data
@Schema(description = "全球经纬度位置")
public class ShopLocationDto {

    @Schema(description = "经度")
    private Double longitude;

    @Schema(description = "纬度")
    private Double latitude;

    public ShopLocationDto() {
    }

    public ShopLocationDto(Double longitude, Double latitude) {
        this.longitude = longitude;
        this.latitude = latitude;
    }
}