package com.jd.mallcoo.mp.mp.contract.dto.page;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 商场列表项DTO
 */
@Data
@Schema(description = "商场列表项")
public class MallListItemDto {
    
    @Schema(description = "商场ID")
    private Long id;
    
    @Schema(description = "商场名称")
    private String name;
    
    @Schema(description = "商场Logo")
    private String logo;
    
    @Schema(description = "商场地址")
    private String address;
}
