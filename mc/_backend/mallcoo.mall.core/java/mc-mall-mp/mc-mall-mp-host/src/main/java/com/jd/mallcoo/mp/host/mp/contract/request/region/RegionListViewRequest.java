package com.jd.mallcoo.mp.host.mp.contract.request.region;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 省市区列表视图请求
 * 对应 .NET RegionController.RegionListView 请求参数
 *
 * @author mallcoo
 */
@Data
@Schema(description = "省市区列表视图请求")
public class RegionListViewRequest {

    @Schema(description = "省份")
    private Long province;

    @Schema(description = "城市")
    private Long city;

    @Schema(description = "状态", defaultValue = "1")
    private Integer status = 1;

    @Schema(description = "关键词")
    private String keyword;

    @Schema(description = "深度")
    private Integer depth;

    @Schema(description = "JS回调函数")
    private String jsFunc;

    @Schema(description = "页码", defaultValue = "1")
    private Integer pageIndex = 1;

    @Schema(description = "页大小", defaultValue = "10")
    private Integer pageSize = 10;
}
