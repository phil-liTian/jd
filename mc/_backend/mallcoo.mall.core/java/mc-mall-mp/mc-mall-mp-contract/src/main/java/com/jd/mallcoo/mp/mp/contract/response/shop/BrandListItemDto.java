package com.jd.mallcoo.mp.mp.contract.response.shop;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 品牌列表项DTO
 *
 * @author mallcoo
 */
@Data
@Schema(description = "品牌列表项")
public class BrandListItemDto {

    @Schema(description = "品牌ID")
    @JsonProperty("ID")
    private Long id;

    @Schema(description = "品牌中文名")
    @JsonProperty("CName")
    private String cName;

    @Schema(description = "品牌英文名")
    @JsonProperty("EName")
    private String eName;

    @Schema(description = "Logo")
    @JsonProperty("Logo")
    private String logo;

    @Schema(description = "业态ID")
    @JsonProperty("CommercialTypeID")
    private Integer commercialTypeID;

    @Schema(description = "业态名称")
    @JsonProperty("CommercialTypeName")
    private String commercialTypeName;
}
