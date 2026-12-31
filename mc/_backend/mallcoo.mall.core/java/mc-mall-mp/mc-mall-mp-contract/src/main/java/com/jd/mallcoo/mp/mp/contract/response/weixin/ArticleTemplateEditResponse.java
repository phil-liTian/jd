package com.jd.mallcoo.mp.mp.contract.response.weixin;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 图文素材编辑响应DTO
 */
@Data
@Schema(description = "图文素材编辑响应")
public class ArticleTemplateEditResponse {

    @Schema(description = "图文素材模型")
    private WeixinArticleTemplateDto model;

    @Schema(description = "是否来自菜单编辑")
    private Boolean isFromMenuEdit;

    @Schema(description = "是否返回")
    private Boolean isBack;
}
