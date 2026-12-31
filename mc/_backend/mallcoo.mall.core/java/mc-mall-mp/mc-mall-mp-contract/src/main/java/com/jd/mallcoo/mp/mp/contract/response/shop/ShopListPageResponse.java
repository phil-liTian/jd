package com.jd.mallcoo.mp.mp.contract.response.shop;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 商家列表页面响应DTO
 * 对应 .NET ShopController.List 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "商家列表页面响应")
public class ShopListPageResponse {

    // 地图楼层功能暂停：列表页面不返回楼层数据
    // @JsonProperty("FloorList")
    // @Schema(description = "楼层列表")
    // private List<FloorDto> floorList;

    @JsonProperty("BlockList")
    @Schema(description = "区块列表")
    private List<BlockDto> blockList;

    @JsonProperty("MallCategoryList")
    @Schema(description = "业态分类列表")
    private List<MallCategoryDto> mallCategoryList;

    @JsonProperty("ShopID")
    @Schema(description = "商户ID（从URL参数传入）")
    private Long shopId;
}
