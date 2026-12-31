package com.jd.mallcoo.mp.host.mp.contract.request.mallsite;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 商场站点列表数据请求
 * 对应 .NET MallSiteController.ListView 请求参数
 *
 * @author mallcoo
 */
@Data
@Schema(description = "商场站点列表数据请求")
public class ListViewRequest {

    @Schema(description = "商场ID")
    private Long mallID;

    @Schema(description = "名称")
    private String name;

    @Schema(description = "状态")
    private Integer status;

    @Schema(description = "JS回调函数")
    private String jsFunc;

    @Schema(description = "页码", defaultValue = "1")
    private Integer pageIndex = 1;

    @Schema(description = "页大小", defaultValue = "10")
    private Integer pageSize = 10;
}
