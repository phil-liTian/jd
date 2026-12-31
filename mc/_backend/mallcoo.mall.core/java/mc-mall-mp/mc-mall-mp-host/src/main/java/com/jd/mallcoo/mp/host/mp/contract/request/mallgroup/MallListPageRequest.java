package com.jd.mallcoo.mp.host.mp.contract.request.mallgroup;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 集团商场列表页面请求
 * 对应 .NET MallGroupController.MallList 请求参数
 *
 * @author mallcoo
 */
@Data
@Schema(description = "集团商场列表页面请求")
public class MallListPageRequest {

    @Schema(description = "集团ID")
    private Long mgroupID;

    @Schema(description = "子集团ID")
    private Long subgroupID;
}
