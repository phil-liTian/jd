package com.jd.mallcoo.open.api.web.model.gift.model;

import lombok.Data;

/**
 * 礼品分类模型
 */
@Data
public class GiftCategoryModel {
    /**
     * 礼品分类ID
     */
    private Long giftCategoryID;

    /**
     * 分类名称
     */
    private String name;

    /**
     * 排序
     */
    private Integer rank;
}
