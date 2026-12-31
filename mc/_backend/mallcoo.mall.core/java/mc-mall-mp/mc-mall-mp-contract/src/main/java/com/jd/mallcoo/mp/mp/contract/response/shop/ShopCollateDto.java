package com.jd.mallcoo.mp.mp.contract.response.shop;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 商户整理DTO
 *
 * @author mallcoo
 */
@Data
@Schema(description = "商户整理")
public class ShopCollateDto {

    @Schema(description = "排序类型")
    private Integer shopSort;

    @Schema(description = "名称")
    private String name;

    @Schema(description = "排序")
    private Integer rank;

    @Schema(description = "业态ID列表")
    private java.util.List<Integer> commercialTypeIDs;
}
