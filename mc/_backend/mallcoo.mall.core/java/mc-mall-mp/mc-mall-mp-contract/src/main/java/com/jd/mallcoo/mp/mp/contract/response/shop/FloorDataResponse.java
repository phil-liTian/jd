package com.jd.mallcoo.mp.mp.contract.response.shop;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 楼层数据响应DTO
 * 对应 .NET ShopController.GetFloorData
 *
 * @author mallcoo
 */
@Data
@Schema(description = "楼层数据响应")
public class FloorDataResponse {

    @Schema(description = "是否成功")
    private Boolean success;

    @Schema(description = "商家列表")
    private List<FloorShopDto> shopList;

    @Schema(description = "地图区域列表")
    private List<MapAreaDto> mapAreaList;

    @Schema(description = "车位列表")
    private List<FloorParkingDto> parkingList;

    @Schema(description = "业态颜色")
    private String color;
}
