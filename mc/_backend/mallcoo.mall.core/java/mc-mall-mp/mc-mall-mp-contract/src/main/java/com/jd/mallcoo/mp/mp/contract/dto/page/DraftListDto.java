package com.jd.mallcoo.mp.mp.contract.dto.page;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 草稿列表DTO
 */
@Data
@Schema(description = "草稿列表")
public class DraftListDto {
    
    @Schema(description = "草稿列表")
    private List<DraftItemDto> drafts;
}
