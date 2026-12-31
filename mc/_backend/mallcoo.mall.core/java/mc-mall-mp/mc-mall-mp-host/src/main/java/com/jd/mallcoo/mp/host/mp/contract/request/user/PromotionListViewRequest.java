package com.jd.mallcoo.mp.host.mp.contract.request.user;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 优惠活动列表视图请求
 */
@Data
@Schema(description = "优惠活动列表视图请求")
public class PromotionListViewRequest {

    @JsonProperty("MallID")
    @Schema(description = "商城ID")
    private Long mallID;

    @JsonProperty("Keyword")
    @Schema(description = "关键字")
    private String keyword;

    @JsonProperty("PageIndex")
    @Schema(description = "页码", example = "1")
    private Integer pageIndex = 1;

    @JsonProperty("PageSize")
    @Schema(description = "页大小", example = "10")
    private Integer pageSize = 10;
}