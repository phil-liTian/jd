package com.jd.mallcoo.open.api.web.client.groupon.response;

import lombok.Data;

/**
 * 团购分类模型
 */
@Data
public class GrouponCategoryDto {
    private Long id;
    private String name;
    private Integer weight;
}