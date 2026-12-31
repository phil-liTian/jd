package com.jd.mallcoo.mp.host.mp.contract.response.region;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.mp.contract.response.mall.PagerDto;
import com.jd.mallcoo.mp.mp.contract.response.mall.RegionDto;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 省市区列表视图响应
 * 对应 .NET RegionController.RegionListView 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "省市区列表视图响应")
public class RegionListViewResponse {

    @JsonProperty("List")
    @Schema(description = "省市区列表")
    private List<RegionDto> list;

    @JsonProperty("Pager")
    @Schema(description = "分页信息")
    private PagerDto pager;
}
