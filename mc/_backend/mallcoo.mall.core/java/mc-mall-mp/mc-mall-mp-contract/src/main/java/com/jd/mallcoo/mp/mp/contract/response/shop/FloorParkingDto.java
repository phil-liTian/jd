package com.jd.mallcoo.mp.mp.contract.response.shop;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 楼层车位信息DTO
 *
 * @author mallcoo
 */
@Data
@Schema(description = "楼层车位信息")
public class FloorParkingDto {

    @Schema(description = "车位ID")
    private String id;

    @Schema(description = "车位名称")
    private String name;

    @Schema(description = "地图区域ID")
    private String mapAreaID;
}
