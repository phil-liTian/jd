package com.jd.mallcoo.mp.mp.contract.request.weixin;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 保存图文素材请求DTO
 */
@Data
@Schema(description = "保存图文素材请求")
public class DoArticleTemplateSaveRequest {

    @Schema(description = "素材ID")
    private Long id;

    @Schema(description = "商场ID", example = "1001")
    private Long mallID;

    @Schema(description = "图文列表JSON字符串")
    private String articleList;
}
