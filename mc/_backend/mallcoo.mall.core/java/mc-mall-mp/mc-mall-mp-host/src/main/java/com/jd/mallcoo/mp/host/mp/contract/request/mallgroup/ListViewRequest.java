package com.jd.mallcoo.mp.host.mp.contract.request.mallgroup;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 集团列表数据请求
 * 对应 .NET MallGroupController.ListView 请求参数
 *
 * @author mallcoo
 */
@Data
@Schema(description = "集团列表数据请求")
public class ListViewRequest {

    @Schema(description = "集团ID")
    private Long groupId;

    @Schema(description = "JS回调函数")
    private String jsFunc;

    @Schema(description = "页码", defaultValue = "1")
    private Integer pageIndex = 1;

    @Schema(description = "页大小", defaultValue = "20")
    private Integer pageSize = 20;
}
