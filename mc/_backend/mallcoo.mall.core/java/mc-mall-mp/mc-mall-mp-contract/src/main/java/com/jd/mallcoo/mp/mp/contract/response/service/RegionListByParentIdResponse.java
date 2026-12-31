package com.jd.mallcoo.mp.mp.contract.response.service;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.mp.contract.response.mall.RegionDto;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 根据父级ID获取区域列表响应
 */
@Data
@Schema(description = "根据父级ID获取区域列表响应")
public class RegionListByParentIdResponse {

    @JsonProperty("Total")
    @Schema(description = "总数")
    private Integer total;

    @JsonProperty("List")
    @Schema(description = "区域列表")
    private List<RegionDto> list;
}
