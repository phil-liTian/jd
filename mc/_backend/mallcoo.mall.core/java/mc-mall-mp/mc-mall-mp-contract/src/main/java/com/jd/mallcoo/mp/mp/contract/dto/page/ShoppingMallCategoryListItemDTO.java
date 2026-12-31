package com.jd.mallcoo.mp.mp.contract.dto.page;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 商场品类列表项DTO
 */
@Data
@Schema(description = "商场品类列表项")
public class ShoppingMallCategoryListItemDTO {

    @Schema(description = "品类ID")
    @JsonProperty("ID")
    private Long id;

    @Schema(description = "品类名称")
    @JsonProperty("Name")
    private String name;

    @Schema(description = "品类编码")
    @JsonProperty("Code")
    private String code;
}
