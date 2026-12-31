package com.jd.mallcoo.mp.mp.contract.response.mall;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 区域DTO
 *
 * @author mallcoo
 */
@Data
@Schema(description = "区域信息")
public class RegionDto {

    @JsonProperty("ID")
    @Schema(description = "ID")
    private Long id;

    @JsonProperty("Name")
    @Schema(description = "名称")
    private String name;

    @JsonProperty("ParentID")
    @Schema(description = "父级ID")
    private Long parentID;

    @JsonProperty("Depth")
    @Schema(description = "层级")
    private Integer depth;

    @JsonProperty("Status")
    @Schema(description = "状态")
    private Integer status;

    @JsonProperty("CityLevel")
    @Schema(description = "城市等级")
    private Integer cityLevel;
}
