package com.jd.mallcoo.mp.mp.contract.dto.page;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 小程序配置列表项DTO
 */
@Data
@Schema(description = "小程序配置列表项")
public class AppletConfigListItemDto {
    
    @Schema(description = "商场ID")
    private Long mallId;
    
    @Schema(description = "商场名称")
    private String mallName;
    
    @Schema(description = "状态")
    private Integer status;
    
    @Schema(description = "小程序AppID")
    private String appId;
    
    @Schema(description = "小程序名称")
    private String appName;
}
