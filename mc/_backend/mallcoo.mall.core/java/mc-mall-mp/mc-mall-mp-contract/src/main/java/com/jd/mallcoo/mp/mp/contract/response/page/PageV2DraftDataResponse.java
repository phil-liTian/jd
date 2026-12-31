package com.jd.mallcoo.mp.mp.contract.response.page;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 页面V2草稿数据响应DTO
 */
@Data
@Schema(description = "页面V2草稿数据响应")
public class PageV2DraftDataResponse {

    private String data;
    
    @Schema(description = "草稿数据JSON")
    private String draftData;
    
    @Schema(description = "草稿ID")
    private Long draftId;
    
    @Schema(description = "配置名称")
    private String settingName;
    
    @Schema(description = "页面类型")
    private Integer pageType;
    
    @Schema(description = "创建时间")
    private String createTime;
    
    @Schema(description = "更新时间")
    private String updateTime;
}
