package com.jd.mallcoo.mp.mp.contract.response.shop;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 品牌列表响应DTO
 * 对应 .NET ShopController.GetBrandList
 */
@Data
@Schema(description = "品牌列表响应")
public class BrandListResponse {

    @Schema(description = "总数")
    @JsonProperty("total")
    private Integer total;

    @Schema(description = "品牌列表")
    @JsonProperty("brandList")
    private java.util.List<BrandListItemDto> brandList;
}