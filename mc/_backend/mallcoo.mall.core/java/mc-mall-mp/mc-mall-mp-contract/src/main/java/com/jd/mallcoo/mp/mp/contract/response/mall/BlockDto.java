package com.jd.mallcoo.mp.mp.contract.response.mall;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 街区DTO
 *
 * @author mallcoo
 */
@Data
@Schema(description = "街区")
public class BlockDto {

    @JsonProperty("ID")
    @Schema(description = "街区ID")
    private Integer id;

    @JsonProperty("Name")
    @Schema(description = "街区名称")
    private String name;

    @JsonProperty("Description")
    @Schema(description = "街区名称")
    private String description;

    @JsonProperty("FloorList")
    @Schema(description = "楼层列表")
    private List<FloorDto> floorList;
}
