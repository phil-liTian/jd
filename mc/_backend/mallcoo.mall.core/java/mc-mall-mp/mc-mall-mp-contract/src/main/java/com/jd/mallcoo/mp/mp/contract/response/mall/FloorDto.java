package com.jd.mallcoo.mp.mp.contract.response.mall;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 楼层DTO
 *
 * @author mallcoo
 */
@Data
@Schema(description = "楼层")
public class FloorDto {

    @JsonProperty("ID")
    @Schema(description = "楼层ID")
    private Integer id;

    @JsonProperty("Name")
    @Schema(description = "楼层名称")
    private String name;

    @JsonProperty("Rank")
    @Schema(description = "排序")
    private Integer rank;
}
