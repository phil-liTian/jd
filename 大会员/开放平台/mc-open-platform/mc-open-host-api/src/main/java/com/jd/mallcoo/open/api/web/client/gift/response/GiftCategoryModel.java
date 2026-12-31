package com.jd.mallcoo.open.api.web.client.gift.response;

import lombok.Data;

/**
 * 礼品分类模型
 */
@Data
public class GiftCategoryModel {
    private Long id;
    private String name;
    private Integer sort;
}