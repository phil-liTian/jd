package com.jd.mallcoo.mp.mp.contract.dto.page;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 当前草稿DTO
 */
@Data
@Schema(description = "当前草稿")
public class CurrentDraftDto {
    
    @Schema(description = "线上模型JSON")
    private String onlineModel;
    
    @Schema(description = "草稿模型JSON")
    private String draftModel;
}
