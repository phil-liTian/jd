package com.jd.mallcoo.mp.mp.contract.request.weixin;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 获取图文素材请求DTO
 */
@Data
@Schema(description = "获取图文素材请求")
public class DoArticleTemplateGetRequest {

    @Schema(description = "素材ID", example = "1")
    private Long id;
}
