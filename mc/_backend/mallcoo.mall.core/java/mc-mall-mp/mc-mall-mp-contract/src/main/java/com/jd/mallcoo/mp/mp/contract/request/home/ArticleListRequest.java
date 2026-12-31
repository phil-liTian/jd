package com.jd.mallcoo.mp.mp.contract.request.home;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 文章列表请求
 *
 * @author mallcoo
 */
@Data
@Schema(description = "文章列表请求")
public class ArticleListRequest {

    /**
     * 页码
     */
    @Schema(description = "页码")
    private Integer pageIndex;

    /**
     * 页大小
     */
    @Schema(description = "页大小")
    private Integer pageSize;
}
