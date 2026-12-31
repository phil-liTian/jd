package com.jd.mallcoo.mp.mp.contract.dto.page;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 自定义页面项列表DTO
 */
@Data
@Schema(description = "自定义页面项列表")
public class CustomPageItemListDto {
    
    @Schema(description = "组件列表")
    private List<CustomPageItemDto> items;
}
