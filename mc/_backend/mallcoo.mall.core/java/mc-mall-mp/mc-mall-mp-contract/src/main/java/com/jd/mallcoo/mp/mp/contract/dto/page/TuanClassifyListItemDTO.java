package com.jd.mallcoo.mp.mp.contract.dto.page;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 团购分类列表项DTO
 */
@Data
@Schema(description = "团购分类列表项")
public class TuanClassifyListItemDTO {

    @Schema(description = "分类ID")
    @JsonProperty("ID")
    private Long id;

    @Schema(description = "分类名称")
    @JsonProperty("Name")
    private String name;

    @Schema(description = "分类图标")
    @JsonProperty("Icon")
    private String icon;
}
