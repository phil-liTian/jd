package com.jd.mallcoo.mp.host.mp.contract.response.map;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.contract.response.map.MapFacilityDto;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 设施配置页面响应DTO
 * 对应 .NET MapController.FacilityConfig 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "设施配置页面响应")
public class FacilityConfigResponse {

    @JsonProperty("ViewName")
    @Schema(description = "视图名称")
    private String viewName;

    @JsonProperty("FacilityList")
    @Schema(description = "设施列表")
    private List<MapFacilityDto> facilityList;
}
