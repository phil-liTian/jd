package com.jd.mallcoo.mp.host.mp.contract.response.region;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.mp.contract.response.mall.RegionDto;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 省市区列表页面响应
 * 对应 .NET RegionController.RegionList 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "省市区列表页面响应")
public class RegionListPageResponse {

    @JsonProperty("Regions")
    @Schema(description = "省市区列表")
    private List<RegionDto> regions;
}
