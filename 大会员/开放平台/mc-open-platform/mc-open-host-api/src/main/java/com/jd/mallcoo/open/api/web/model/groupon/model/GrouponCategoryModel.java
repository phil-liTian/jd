package com.jd.mallcoo.open.api.web.model.groupon.model;

import lombok.Data;

/**
 * 团购分类模型
 */
@Data
public class GrouponCategoryModel {
    /**
     * 分类ID
     */
    private Long categoryID;

    /**
     * 分类名称
     */
    private String name;

    /**
     * 权重
     */
    private Integer weight;
}
