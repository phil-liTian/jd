package com.jd.mallcoo.mp.host.mp.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 新闻请求
 */
@Data
@Schema(description = "新闻请求")
public class NewsRequest {

    /**
     * 类型ID 1|上线公告 2|产品更新
     */
    @JsonProperty("CategoryID")
    @Schema(description = "类型ID")
    private Integer categoryID;

    /**
     * 页数
     */
    @JsonProperty("PageIndex")
    @Schema(description = "页数")
    private Integer pageIndex;

    /**
     * 每页条数
     */
    @JsonProperty("PageSize")
    @Schema(description = "每页条数")
    private Integer pageSize;
}
