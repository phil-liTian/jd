package com.jd.mallcoo.mp.mp.contract.dto.page;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.Date;

/**
 * 页面列表项DTO
 */
@Data
@Schema(description = "页面列表项")
public class PageListItemDto {
    
    @Schema(description = "页面ID")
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
    private Date createTime;
    
    @Schema(description = "更新时间")
    private Date updateTime;
    
    @Schema(description = "创建人")
    private String creator;
    
    @Schema(description = "更新人")
    private String updator;
    
    @Schema(description = "备注")
    private String remark;
}
