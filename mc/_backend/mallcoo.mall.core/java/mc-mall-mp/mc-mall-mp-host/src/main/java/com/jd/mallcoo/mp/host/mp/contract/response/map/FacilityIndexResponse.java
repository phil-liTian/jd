package com.jd.mallcoo.mp.host.mp.contract.response.map;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 设施首页响应DTO
 * 对应 .NET MapController.FacilityIndex 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "设施首页响应")
public class FacilityIndexResponse {

    @JsonProperty("ViewName")
    @Schema(description = "视图名称")
    private String viewName;

    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallId;
}
