package com.jd.mallcoo.mp.mp.contract.response.gift;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 礼品分类DTO
 */
@Data
@Schema(description = "礼品分类信息")
public class GiftCategoryDto {

    /**
     * 分类ID
     */
    @JsonProperty("CategoryID")
    @Schema(description = "分类ID")
    private Long categoryID;

    /**
     * 分类名称
     */
    @JsonProperty("CategoryName")
    @Schema(description = "分类名称")
    private String categoryName;

    /**
     * 排序
     */
    @JsonProperty("Sort")
    @Schema(description = "排序")
    private Integer sort;

    /**
     * 状态
     */
    @JsonProperty("Status")
    @Schema(description = "状态")
    private Integer status;

    /**
     * 状态名称
     */
    @JsonProperty("StatusName")
    @Schema(description = "状态名称")
    private String statusName;
}
