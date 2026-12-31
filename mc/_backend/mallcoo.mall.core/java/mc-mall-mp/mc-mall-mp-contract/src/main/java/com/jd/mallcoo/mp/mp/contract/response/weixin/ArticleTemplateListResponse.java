package com.jd.mallcoo.mp.mp.contract.response.weixin;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 图文素材列表响应DTO
 */
@Data
@Schema(description = "图文素材列表响应")
public class ArticleTemplateListResponse {

    @Schema(description = "图文素材列表")
    private List<WeixinArticleTemplateDto> list;

    @Schema(description = "总数")
    private Long count;

    @Schema(description = "分页信息")
    private String pager;
}
