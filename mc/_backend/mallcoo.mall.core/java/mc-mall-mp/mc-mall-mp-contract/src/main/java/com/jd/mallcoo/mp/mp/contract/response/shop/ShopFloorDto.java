package com.jd.mallcoo.mp.mp.contract.response.shop;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 商户楼层信息DTO
 *
 * @author mallcoo
 */
@Data
@Schema(description = "商户楼层信息")
public class ShopFloorDto {

    @JsonProperty("FloorID")
    @Schema(description = "楼层ID")
    private Integer floorID;

    @JsonProperty("FloorName")
    @Schema(description = "楼层名称")
    private String floorName;

    @JsonProperty("DoorNo")
    @Schema(description = "铺位号")
    private String doorNo;

    @JsonProperty("InnerLocationX")
    @Schema(description = "室内位置X坐标")
    private Double innerLocationX;

    @JsonProperty("InnerLocationY")
    @Schema(description = "室内位置Y坐标")
    private Double innerLocationY;

    @JsonProperty("MapAreaID")
    @Schema(description = "地图区域ID")
    private String mapAreaID;

    @JsonProperty("DelLoc")
    @Schema(description = "是否删除定位")
    private Boolean delLoc;
}
