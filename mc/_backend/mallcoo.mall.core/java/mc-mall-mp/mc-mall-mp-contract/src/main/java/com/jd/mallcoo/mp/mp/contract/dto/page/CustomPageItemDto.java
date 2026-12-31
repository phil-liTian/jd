package com.jd.mallcoo.mp.mp.contract.dto.page;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 自定义页面项DTO
 */
@Data
@Schema(description = "自定义页面项")
public class CustomPageItemDto {
    
    @Schema(description = "组件ID")
    private Long id;
    
    @Schema(description = "组件名称")
    private String name;
    
    @Schema(description = "用途类型：0-所有，1-首页，2-个人中心")
    private Integer usedForType;
    
    @Schema(description = "状态")
    private Integer status;
    
    @Schema(description = "HTML内容")
    private String html;
    
    @Schema(description = "JS内容")
    private String js;
    
    @Schema(description = "CSS内容")
    private String css;
}
