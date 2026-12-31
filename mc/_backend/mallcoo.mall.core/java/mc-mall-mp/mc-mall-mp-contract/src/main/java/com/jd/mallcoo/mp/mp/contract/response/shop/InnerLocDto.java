package com.jd.mallcoo.mp.mp.contract.response.shop;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 室内位置DTO
 *
 * @author mallcoo
 */
@Data
@Schema(description = "室内位置")
public class InnerLocDto {

    @Schema(description = "X坐标")
    private Double x;

    @Schema(description = "Y坐标")
    private Double y;

    public InnerLocDto() {
    }

    public InnerLocDto(Double x, Double y) {
        this.x = x;
        this.y = y;
    }
}
