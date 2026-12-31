package com.jd.mallcoo.mp.mp.contract.response.weixinmini;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.common.client.opservice.dto.response.MiniAppAuthModel;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 微信小程序列表数据响应DTO
 */
@Data
@Schema(description = "微信小程序列表数据响应")
public class ListViewResponse {

    @JsonProperty("ViewName")
    @Schema(description = "视图名称")
    private String viewName;

    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    @JsonProperty("List")
    @Schema(description = "列表数据")
    private List<MiniAppAuthModel> list;

    @JsonProperty("TotalCount")
    @Schema(description = "总记录数")
    private Long totalCount;

    @JsonProperty("PageIndex")
    @Schema(description = "当前页码")
    private Integer pageIndex;

    @JsonProperty("PageSize")
    @Schema(description = "每页大小")
    private Integer pageSize;

    @JsonProperty("TotalPages")
    @Schema(description = "总页数")
    private Integer totalPages;

    @JsonProperty("HasNextPage")
    @Schema(description = "是否有下一页")
    private Boolean hasNextPage;

    @JsonProperty("HasPreviousPage")
    @Schema(description = "是否有上一页")
    private Boolean hasPreviousPage;

    @JsonProperty("SortField")
    @Schema(description = "排序字段")
    private String sortField;

    @JsonProperty("SortDirection")
    @Schema(description = "排序方向")
    private String sortDirection;
}
