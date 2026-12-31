package com.jd.mallcoo.mp.mp.contract.request.page;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 页面V2草稿数据请求DTO
 */
@Data
@Schema(description = "页面V2草稿数据请求")
public class PageV2DraftDataRequest {
    
    @Schema(description = "商场ID", required = true)
    private Long mallID;
    
    @Schema(description = "草稿ID", required = true)
    private Long ID;
}
