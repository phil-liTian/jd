package com.jd.mallcoo.mp.mp.contract.request.news;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 公告列表请求DTO
 * 对应 .NET NewsController.ListView 请求参数
 *
 * @author mallcoo
 */
@Data
@Schema(description = "公告列表请求")
public class NewsListRequest {

    @Schema(description = "标题")
    private String title;

    @Schema(description = "分类ID")
    private Integer categoryID;

    @Schema(description = "JS回调函数")
    private String jsFunc;

    @Schema(description = "页码", defaultValue = "1")
    private Integer pageIndex = 1;

    @Schema(description = "页大小", defaultValue = "10")
    private Integer pageSize = 10;
}
