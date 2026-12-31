package com.jd.mallcoo.mp.mp.contract.response.shop;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 区块信息DTO
 *
 * @author mallcoo
 */
@Data
@Schema(description = "区块信息")
public class BlockDto {

    @JsonProperty("ID")
    @Schema(description = "区块ID")
    private Integer id;

    @JsonProperty("Name")
    @Schema(description = "区块名称")
    private String name;

    @JsonProperty("FloorList")
    @Schema(description = "楼层列表")
    private List<FloorDto> floorList;
}
