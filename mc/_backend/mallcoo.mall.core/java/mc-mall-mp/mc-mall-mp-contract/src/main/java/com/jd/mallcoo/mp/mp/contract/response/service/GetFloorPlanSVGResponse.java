package com.jd.mallcoo.mp.mp.contract.response.service;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 获取楼层平面图SVG响应DTO
 * 对应 .NET ServiceController.GetFloorPlanSVG
 *
 * @author mallcoo
 */
@Data
@Schema(description = "获取楼层平面图SVG响应")
public class GetFloorPlanSVGResponse {

    @JsonProperty("SVGContent")
    @Schema(description = "SVG内容")
    private String svgContent;

    public GetFloorPlanSVGResponse() {
    }

    public GetFloorPlanSVGResponse(String svgContent) {
        this.svgContent = svgContent;
    }

    public static GetFloorPlanSVGResponse of(String svgContent) {
        return new GetFloorPlanSVGResponse(svgContent);
    }
}
