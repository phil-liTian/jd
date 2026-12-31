package com.jd.mallcoo.mp.mp.contract.dto.page;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.Date;

/**
 * 草稿项DTO
 */
@Data
@Schema(description = "草稿项")
public class DraftItemDto {
    
    @Schema(description = "草稿ID")
    private Long id;
    
    @Schema(description = "商场ID")
    private Long mallID;
    
    @Schema(description = "平台类型")
    private Integer platForm;
    
    @Schema(description = "页面类型")
    private Integer pageType;
    
    @Schema(description = "配置名称")
    private String settingName;
    
    @Schema(description = "是否活跃")
    private Boolean isActive;
    
    @Schema(description = "状态")
    private Integer status;
    
    @Schema(description = "创建时间")
    private LocalDateTime createTime;
    
    @Schema(description = "更新时间")
    private LocalDateTime updateTime;
    
    @Schema(description = "创建人")
    private String creator;
    
    @Schema(description = "更新人")
    private String updator;
}
