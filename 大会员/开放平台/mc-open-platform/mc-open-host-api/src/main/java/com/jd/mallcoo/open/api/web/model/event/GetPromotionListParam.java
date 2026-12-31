package com.jd.mallcoo.open.api.web.model.event;

import lombok.AllArgsConstructor;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 获取优惠列表参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class GetPromotionListParam {
    /**
     * 优惠分类ID
     */
    @JsonProperty("PromotionCategoryID")
    private Long promotionCategoryID;

    /**
     * 优惠子分类ID
     */
    @JsonProperty("PromotionSubCategoryID")
    private Long promotionSubCategoryID;

    /**
     * 排序字段
     */
    @JsonProperty("SortField")
    private Integer sortField;

    /**
     * 页码
     */
    @JsonProperty("PageIndex")
    private Integer pageIndex;

    /**
     * 每页大小
     */
    @JsonProperty("PageSize")
    private Integer pageSize;

    /**
     * 状态
     */
    @JsonProperty("State")
    private Integer state;
}
