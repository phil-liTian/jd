package com.jd.mallcoo.mp.mp.contract.response.home;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 文章列表响应
 *
 * @author mallcoo
 */
@Data
@Schema(description = "文章列表响应")
public class ArticleListResponse {

    /**
     * 是否成功 1-成功 0-失败
     */
    @Schema(description = "是否成功 1-成功 0-失败")
    private Integer success;

    /**
     * 错误信息
     */
    @Schema(description = "错误信息")
    private String err;

    /**
     * 数据内容
     */
    @Schema(description = "数据内容")
    private String data;
}
