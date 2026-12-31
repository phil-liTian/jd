package com.jd.mallcoo.mp.pojo.entity.pagebuild;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 商品分类展示
 */
@Data
public class GoodsCategory {
    /**
     * 展示名称
     */
    @Field("ShowCategoryName")
    @JsonProperty("ShowCategoryName")
    private String showCategoryName;

    /**
     * 分类类型【1、精选分类；2、精选商品；5、团购列表；6、团购分类】
     */
    @Field("CategoryType")
    @JsonProperty("CategoryType")
    private Integer categoryType;

    /**
     * 展示内容的分类ID
     */
    @Field("CategoryID")
    @JsonProperty("CategoryID")
    private Long categoryId;

    /**
     * 分类名称
     */
    @Field("CategoryName")
    @JsonProperty("CategoryName")
    private String categoryName;

    /**
     * 权重
     */
    @Field("Rank")
    @JsonProperty("Rank")
    private Integer rank;
}
