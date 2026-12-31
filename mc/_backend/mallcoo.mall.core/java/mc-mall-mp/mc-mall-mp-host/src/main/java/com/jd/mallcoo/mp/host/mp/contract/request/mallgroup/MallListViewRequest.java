package com.jd.mallcoo.mp.host.mp.contract.request.mallgroup;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 集团商场列表数据请求
 * 对应 .NET MallGroupController.MallListView 请求参数
 *
 * @author mallcoo
 */
@Data
@Schema(description = "集团商场列表数据请求")
public class MallListViewRequest {

    @Schema(description = "集团ID")
    private Long mgroupID;

    @Schema(description = "子集团ID")
    private Long subgroupId;

    @Schema(description = "商场ID")
    private Long mid;

    @Schema(description = "城市")
    private String city;

    @Schema(description = "上线状态")
    private Integer online;

    @Schema(description = "状态")
    private Integer status;

    @Schema(description = "商场类型")
    private Integer malltype;

    @Schema(description = "JS回调函数")
    private String jsFunc;

    @Schema(description = "页码", defaultValue = "1")
    private Integer pageIndex = 1;

    @Schema(description = "页大小", defaultValue = "20")
    private Integer pageSize = 20;
}
