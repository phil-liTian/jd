package com.jd.mallcoo.mp.mp.contract.response.page;

import com.jd.mallcoo.mp.mp.contract.dto.page.PageV2LogListItemDto;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 页面V2历史记录列表响应DTO
 */
@Data
@Schema(description = "页面V2历史记录列表响应")
public class PageV2LogListResponse {
    
    @Schema(description = "历史记录列表")
    private List<PageV2LogListItemDto> logList;
    
    @Schema(description = "总记录数")
    private Long totalCount;
    
    @Schema(description = "当前页码")
    private Integer pageIndex;
    
    @Schema(description = "每页大小")
    private Integer pageSize;
    
    @Schema(description = "分页信息")
    private String pager;
}
