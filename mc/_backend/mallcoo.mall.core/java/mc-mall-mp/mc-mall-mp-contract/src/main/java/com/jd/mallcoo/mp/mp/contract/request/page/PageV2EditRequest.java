package com.jd.mallcoo.mp.mp.contract.request.page;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 页面编辑请求DTO (PageV2版本)
 */
@Data
@Schema(description = "页面编辑请求")
public class PageV2EditRequest {
    
    @Schema(description = "页面配置ID", example = "12345")
    private Long id;
    
    @Schema(description = "商场ID", example = "10001")
    private Long mallID;
}
