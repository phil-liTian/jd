package com.jd.mallcoo.tuan.service.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
public class GetGoodsLimitActivityListRequest {

    /**
     * 商场ID
     */
    @Schema(description = "商场ID")
    @JsonProperty("MallID")
    private long mallID;

    /**
     * 营销活动名称
     */
    @Schema(description = "营销活动名称")
    @JsonProperty("Name")
    private String name;

    /**
     * 是否分页
     */
    @Schema(description = "是否分页")
    @JsonProperty("paging")
    private boolean paging;

    /**
     * pageIndex
     */
    @Schema(description = "pageIndex")
    @JsonProperty("pageIndex")
    private Integer pageIndex;

    /**
     * pageSize
     */
    @Schema(description = "pageSize")
    @JsonProperty("pageSize")
    private Integer pageSize;

    /**
     * 构造参数
     */
    public GetGoodsLimitActivityListRequest() {
        pageIndex = 1;
        pageSize = 10;
        paging = true; // 默认分页
    }
}
