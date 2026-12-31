package com.jd.mallcoo.open.api.web.model.event;

import lombok.AllArgsConstructor;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 获取优惠分类列表参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class GetPromotionCategoryListParam {
    /**
     * 父级分类ID
     */
    @JsonProperty("ParentID")
    private Long parentID;
}
