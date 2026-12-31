package com.jd.mallcoo.mp.mp.contract.request.weixin;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 图文素材列表请求DTO
 */
@Data
@Schema(description = "图文素材列表请求")
public class ArticleTemplateListRequest {

    @Schema(description = "商场ID", example = "1001")
    private Long mallID;

    @Schema(description = "JS回调函数")
    private String jsFunc;

    @Schema(description = "页码", example = "1")
    private Integer pn = 1;

    @Schema(description = "页大小", example = "10")
    private Integer pageSize = 10;
}
