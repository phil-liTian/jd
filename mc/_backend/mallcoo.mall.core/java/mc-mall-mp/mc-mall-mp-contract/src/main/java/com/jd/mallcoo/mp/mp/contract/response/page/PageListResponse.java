package com.jd.mallcoo.mp.mp.contract.response.page;

import com.jd.mallcoo.mp.mp.contract.dto.page.PageListItemDto;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 页面列表查询响应DTO
 * 对应 pageListView, pageLogListView 返回
 */
@Data
@Schema(description = "页面列表查询响应")
public class PageListResponse {
    
    @Schema(description = "列表数据")
    private List<PageListItemDto> list;
    
    @Schema(description = "总记录数")
    private Long totalCount;
    
    @Schema(description = "当前页码")
    private Integer pageIndex;
    
    @Schema(description = "每页大小")
    private Integer pageSize;
    
    @Schema(description = "总页数")
    private Integer totalPages;
    
    @Schema(description = "排序字段")
    private String sortField;
    
    @Schema(description = "排序方向")
    private String sortDirection;
    
    @Schema(description = "是否有下一页")
    private Boolean hasNextPage;
    
    @Schema(description = "是否有上一页")
    private Boolean hasPreviousPage;
}
