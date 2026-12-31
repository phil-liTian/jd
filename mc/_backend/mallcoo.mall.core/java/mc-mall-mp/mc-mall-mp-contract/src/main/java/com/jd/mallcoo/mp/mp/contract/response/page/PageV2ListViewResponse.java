package com.jd.mallcoo.mp.mp.contract.response.page;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.mp.contract.dto.page.PageV2DraftListItemDto;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 页面列表视图响应DTO (PageV2版本)
 */
@Data
@Schema(description = "页面列表视图响应")
public class PageV2ListViewResponse {

    @JsonProperty("PageList")
    @Schema(description = "草稿列表")
    private List<PageV2DraftListItemDto> pageList;

    @JsonProperty("Pager")
    @Schema(description = "分页信息")
    private String pager;

    @JsonProperty("TotalCount")
    @Schema(description = "总记录数")
    private Long totalCount;

    @JsonProperty("PageIndex")
    @Schema(description = "当前页码")
    private Integer pageIndex;

    @JsonProperty("PageSize")
    @Schema(description = "每页大小")
    private Integer pageSize;
}
