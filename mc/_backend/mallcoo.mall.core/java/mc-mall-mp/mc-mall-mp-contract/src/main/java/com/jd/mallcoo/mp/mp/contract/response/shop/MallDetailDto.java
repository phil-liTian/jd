package com.jd.mallcoo.mp.mp.contract.response.shop;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.mp.contract.response.mall.LocationDto;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 商场详情DTO
 *
 * @author mallcoo
 */
@Data
@Schema(description = "商场详情")
public class MallDetailDto {

    @JsonProperty("ID")
    @Schema(description = "商场ID")
    private Long id;

    @JsonProperty("Name")
    @Schema(description = "商场名称")
    private String name;

    @JsonProperty("Location")
    @Schema(description = "地图坐标")
    private LocationDto location;

    @JsonProperty("FloorList")
    @Schema(description = "楼层列表")
    private List<FloorDto> floorList;

    @JsonProperty("BlockList")
    @Schema(description = "区块列表")
    private List<BlockDto> blockList;

    @JsonProperty("MapVersion")
    @Schema(description = "地图版本")
    private String mapVersion;

    @JsonProperty("Status")
    @Schema(description = "状态")
    private Integer status;

    @JsonProperty("StatusDesc")
    @Schema(description = "状态描述")
    private String statusDesc;
}
