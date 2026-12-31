package com.jd.mallcoo.mp.mp.contract.request.page;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 页面列表请求DTO (PageV2版本)
 */
@Data
@Schema(description = "页面列表请求")
public class PageV2ListRequest {
    
    @Schema(description = "商场ID", example = "10001", required = true)
    private Long mallID;
}
