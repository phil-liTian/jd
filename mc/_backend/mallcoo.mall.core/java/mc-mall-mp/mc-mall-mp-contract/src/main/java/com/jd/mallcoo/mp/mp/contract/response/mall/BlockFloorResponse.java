package com.jd.mallcoo.mp.mp.contract.response.mall;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 街区楼层响应DTO
 * 对应 .NET MallController.GetBlockFloor 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "街区楼层响应")
public class BlockFloorResponse {

    @JsonProperty("FloorList")
    @Schema(description = "楼层列表")
    private List<FloorDto> floorList;
}
