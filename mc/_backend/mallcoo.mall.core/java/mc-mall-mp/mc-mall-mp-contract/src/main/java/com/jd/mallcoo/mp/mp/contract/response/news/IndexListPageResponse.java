package com.jd.mallcoo.mp.mp.contract.response.news;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 公告列表页面响应DTO
 * 对应 .NET NewsController.IndexList 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "公告列表页面响应")
public class IndexListPageResponse {

    @Schema(description = "视图名称")
    private String viewName;
}
