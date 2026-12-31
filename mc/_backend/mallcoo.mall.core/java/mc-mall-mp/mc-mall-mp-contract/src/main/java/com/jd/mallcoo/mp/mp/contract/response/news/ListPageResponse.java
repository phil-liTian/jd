package com.jd.mallcoo.mp.mp.contract.response.news;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 公告管理列表页面响应DTO
 * 对应 .NET NewsController.List 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "公告管理列表页面响应")
public class ListPageResponse {

    @Schema(description = "视图名称")
    private String viewName;
}
