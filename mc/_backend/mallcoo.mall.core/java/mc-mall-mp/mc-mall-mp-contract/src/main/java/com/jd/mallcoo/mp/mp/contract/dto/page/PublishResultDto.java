package com.jd.mallcoo.mp.mp.contract.dto.page;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 发布结果DTO
 */
@Data
@Schema(description = "发布结果")
public class PublishResultDto {
    
    @Schema(description = "是否发布成功")
    private Boolean published;
    
    @Schema(description = "发布消息")
    private String message;
    
    @Schema(description = "发布时间")
    private String publishTime;
    
    @Schema(description = "发布版本")
    private String version;
}
