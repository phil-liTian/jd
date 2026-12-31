package com.jd.mallcoo.mp.mp.contract.response.shop;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 楼层商家信息DTO
 *
 * @author mallcoo
 */
@Data
@Schema(description = "楼层商家信息")
public class FloorShopDto {

    @Schema(description = "商户ID")
    private Long shopID;

    @Schema(description = "商户名称")
    private String shopName;

    @Schema(description = "铺位号")
    private String doorNo;

    @Schema(description = "地图区域ID")
    private String mapAreaID;

    @Schema(description = "业态ID")
    private Integer commercialTypeID;

    @Schema(description = "业态名称")
    private String commercialTypeName;
}
