package com.jd.mallcoo.mp.host.mp.contract.request.mallgroup;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 集团列表请求（不分页，支持名称关键字查询）
 *
 * @author mallcoo
 */
@Data
@Schema(description = "集团列表请求")
public class GroupListRequest {

    @Schema(description = "关键字（集团名称，模糊匹配）")
    private String keyword;
}
