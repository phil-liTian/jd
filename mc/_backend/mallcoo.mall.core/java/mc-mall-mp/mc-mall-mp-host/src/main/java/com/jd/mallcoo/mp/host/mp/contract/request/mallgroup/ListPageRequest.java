package com.jd.mallcoo.mp.host.mp.contract.request.mallgroup;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 集团列表页面请求
 * 对应 .NET MallGroupController.List 请求参数
 *
 * @author mallcoo
 */
@Data
@Schema(description = "集团列表页面请求")
public class ListPageRequest {

    @Schema(description = "集团ID")
    private Long groupId;
}
