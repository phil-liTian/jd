package com.jd.mallcoo.mp.mp.contract.response.page;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 页面草稿数据响应DTO
 * 对应 getPageDraftData 返回
 */
@Data
@Schema(description = "页面草稿数据响应")
public class PageDraftDataResponse {
    
    @Schema(description = "草稿数据JSON字符串")
    private String draftData;
    
    @Schema(description = "草稿ID")
    private Long draftId;
    
    @Schema(description = "平台类型")
    private Integer platForm;
    
    @Schema(description = "页面类型")
    private Integer pageType;
    
    @Schema(description = "商场ID")
    private Long mallID;
    
    @Schema(description = "草稿状态")
    private Integer status;
    
    @Schema(description = "更新时间")
    private LocalDateTime updateTime;
    
    @Schema(description = "更新人")
    private String updator;
    
    @Schema(description = "配置名称")
    private String settingName;
}
