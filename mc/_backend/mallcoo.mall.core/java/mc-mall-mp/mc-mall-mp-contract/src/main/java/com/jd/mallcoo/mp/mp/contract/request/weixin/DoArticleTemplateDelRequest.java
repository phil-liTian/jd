package com.jd.mallcoo.mp.mp.contract.request.weixin;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 删除图文素材请求DTO
 */
@Data
@Schema(description = "删除图文素材请求")
public class DoArticleTemplateDelRequest {

    @Schema(description = "商场ID", example = "1001")
    private Long mallID;

    @Schema(description = "素材ID", example = "1")
    private Long id;
}
