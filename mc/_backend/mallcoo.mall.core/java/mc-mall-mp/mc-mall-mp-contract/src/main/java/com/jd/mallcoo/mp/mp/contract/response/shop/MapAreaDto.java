package com.jd.mallcoo.mp.mp.contract.response.shop;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 地图区域信息DTO
 *
 * @author mallcoo
 */
@Data
@Schema(description = "地图区域信息")
public class MapAreaDto {

    @Schema(description = "区域ID")
    private String id;

    @Schema(description = "区域名称")
    private String name;

    @Schema(description = "路径数据")
    private String path;

    @Schema(description = "颜色")
    private String color;

    @Schema(description = "类型")
    private String type;
}
