package com.jd.mallcoo.mp.host.mp.contract.response.map;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.contract.response.map.MapFacilityDto;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 设施配置编辑响应DTO
 * 对应 .NET MapController.FacilityConfigEdit 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "设施配置编辑响应")
public class FacilityConfigEditResponse {

    @JsonProperty("ViewName")
    @Schema(description = "视图名称")
    private String viewName;

    @JsonProperty("ID")
    @Schema(description = "设施ID")
    private Long id;

    @JsonProperty("Facility")
    @Schema(description = "设施信息")
    private MapFacilityDto facility;
}
