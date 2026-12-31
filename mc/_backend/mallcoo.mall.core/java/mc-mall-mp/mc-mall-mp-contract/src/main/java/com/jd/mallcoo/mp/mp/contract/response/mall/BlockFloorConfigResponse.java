package com.jd.mallcoo.mp.mp.contract.response.mall;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.mp.contract.response.mallgroup.MallDTO;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 街区楼层配置响应DTO
 * 对应 .NET MallController.BlockFloorConfig 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "街区楼层配置响应")
public class BlockFloorConfigResponse {

    @JsonProperty("Mall")
    @Schema(description = "商场信息")
    private MallDTO mall;
}
