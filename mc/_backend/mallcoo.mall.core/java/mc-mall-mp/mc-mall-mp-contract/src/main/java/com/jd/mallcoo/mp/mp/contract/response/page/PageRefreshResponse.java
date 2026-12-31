package com.jd.mallcoo.mp.mp.contract.response.page;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 页面刷新响应DTO
 */
@Data
@Schema(description = "页面刷新响应")
public class PageRefreshResponse {
    
    @Schema(description = "是否成功")
    private Boolean success;
    
    @Schema(description = "消息")
    private String message;
    
    @Schema(description = "刷新时间")
    private String refreshTime;
}
