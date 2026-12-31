package com.jd.mallcoo.mp.mp.contract.request.weixin;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 图文素材编辑请求DTO
 */
@Data
@Schema(description = "图文素材编辑请求")
public class ArticleTemplateEditRequest {

    @Schema(description = "商场ID", example = "1001")
    private Long mallID;

    @Schema(description = "素材ID")
    private Long id;

    @Schema(description = "是否来自菜单编辑")
    private Boolean isFromMenuEdit;

    @Schema(description = "是否返回")
    private Boolean isBack = false;
}
