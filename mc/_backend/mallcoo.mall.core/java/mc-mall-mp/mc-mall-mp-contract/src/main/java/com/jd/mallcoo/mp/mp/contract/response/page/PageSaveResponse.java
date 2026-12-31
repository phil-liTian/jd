package com.jd.mallcoo.mp.mp.contract.response.page;

import com.jd.mallcoo.mp.mp.contract.dto.page.PublishResultDto;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 页面保存/发布响应DTO
 * 对应 pageDoEdit, pageDoPublish 返回
 */
@Data
@Schema(description = "页面保存/发布响应")
public class PageSaveResponse {
    
    @Schema(description = "是否成功", example = "true")
    private Boolean success;
    
    @Schema(description = "错误信息")
    private String err;
    
    @Schema(description = "草稿ID")
    private Long draftID;
    
    @Schema(description = "页面ID")
    private Long pageID;
    
    @Schema(description = "发布结果详情")
    private PublishResultDto publishResult;
}
