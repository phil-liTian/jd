package com.jd.mallcoo.mp.mp.contract.response.page;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 页面升级响应DTO
 */
@Data
@Schema(description = "页面升级响应")
public class PageUpgradeResponse {
    
    @Schema(description = "是否成功")
    private Boolean success;
    
    @Schema(description = "消息")
    private String message;
    
    @Schema(description = "升级后的版本")
    private String newVersion;
}
