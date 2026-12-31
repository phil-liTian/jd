package com.jd.mallcoo.mp.pojo.entity.restaurant;

import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 菜系
 */
@Data
public class Cuisine {

    /**
     * 菜系名
     */
    @Field("Name")
    private String name;

    /**
     * 业态ID 一级
     */
    @Field("CommercialTypeID")
    private Integer commercialTypeID;

    /**
     * 业态名称 一级
     */
    @Field("CommercialTypeName")
    private String commercialTypeName;

    /**
     * 业态ID 二级
     */
    @Field("SubCommercialTypeID")
    private Integer subCommercialTypeID;

    /**
     * 业态名称 二级
     */
    @Field("SubCommercialTypeName")
    private String subCommercialTypeName;

    /**
     * 排序字段、权重
     */
    @Field("Rank")
    private Integer rank;
}
