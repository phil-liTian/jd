package com.jd.mallcoo.mp.mp.contract.response.news;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 公告编辑响应DTO
 * 对应 .NET NewsController.Edit 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "公告编辑响应")
public class NewsEditResponse {

    @Schema(description = "公告信息")
    private NewsDto news;

    @Schema(description = "新闻类型选项(JSON字符串)")
    private String newType;

    @Schema(description = "发布平台选项(JSON字符串)")
    private String publishPlatform;
}
