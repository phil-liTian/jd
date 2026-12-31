package com.jd.mallcoo.mp.mp.contract.response.catering;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.mp.contract.dto.catering.CategoryOptionDto;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 商家餐饮配置编辑响应
 * 对应 .NET: ShopCateringConfigEditResponse
 *
 * @author mallcoo
 */
@Data
@Schema(description = "商家餐饮配置编辑响应")
public class ShopCateringConfigEditResponse {

    @JsonProperty("ID")
    @Schema(description = "主键ID")
    private Long id;

    @JsonProperty("ShopID")
    @Schema(description = "商户ID")
    private Long shopID;

    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    @JsonProperty("Entity")
    @Schema(description = "商户餐饮配置实体")
    private ShopCateringConfigDto entity;

    @JsonProperty("Type")
    @Schema(description = "类型")
    private Integer type;

    @JsonProperty("CategoryOptions")
    @Schema(description = "分类选项列表")
    private List<CategoryOptionDto> categoryOptions;

    @JsonProperty("ViewName")
    @Schema(description = "视图名称")
    private String viewName;

    @Data
    @Schema(description = "商户餐饮配置DTO")
    public static class ShopCateringConfigDto {
        @JsonProperty("ID")
        @Schema(description = "主键ID")
        private Long id;

        @JsonProperty("MallID")
        @Schema(description = "商场ID")
        private Long mallID;

        @JsonProperty("ShopID")
        @Schema(description = "商户ID")
        private Long shopID;

        @JsonProperty("ShopName")
        @Schema(description = "商户名称")
        private String shopName;

        @JsonProperty("ThirdPartyShopID")
        @Schema(description = "第三方商户ID")
        private String thirdPartyShopID;

        @JsonProperty("CategoryID")
        @Schema(description = "业态ID")
        private Long categoryID;

        @JsonProperty("CategoryName")
        @Schema(description = "业态名称")
        private String categoryName;

        @JsonProperty("IsQueueUp")
        @Schema(description = "是否开启排号")
        private Boolean isQueueUp;

        @JsonProperty("IsVIPQueueUp")
        @Schema(description = "是否开启VIP排号")
        private Boolean isVIPQueueUp;

        @JsonProperty("IsBook")
        @Schema(description = "是否开启订座")
        private Boolean isBook;

        @JsonProperty("IsOrderDishes")
        @Schema(description = "是否开启点菜")
        private Boolean isOrderDishes;
    }
}
