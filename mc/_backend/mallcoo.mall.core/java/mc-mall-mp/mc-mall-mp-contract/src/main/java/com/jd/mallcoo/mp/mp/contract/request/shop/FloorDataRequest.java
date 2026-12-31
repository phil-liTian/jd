package com.jd.mallcoo.mp.mp.contract.request.shop;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 获取楼层数据请求DTO
 * 对应 .NET ShopController.GetFloorData
 *
 * @author mallcoo
 */
@Data
@Schema(description = "获取楼层数据请求")
public class FloorDataRequest {

    @Schema(description = "商场ID", required = true)
    private Long mallID;

    @Schema(description = "楼层ID", required = true)
    private Integer floorID;

    @Schema(description = "动态业态类型ID")
    private Integer dychCommercialTypeID;
}
