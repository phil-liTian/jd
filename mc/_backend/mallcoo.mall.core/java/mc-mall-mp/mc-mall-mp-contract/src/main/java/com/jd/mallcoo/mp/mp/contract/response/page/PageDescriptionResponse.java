package com.jd.mallcoo.mp.mp.contract.response.page;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 页面描述响应DTO
 * 对应 goPageDescription 返回
 */
@Data
@Schema(description = "页面描述响应")
public class PageDescriptionResponse {
    
    @Schema(description = "商场ID")
    private Long mallID;
}
