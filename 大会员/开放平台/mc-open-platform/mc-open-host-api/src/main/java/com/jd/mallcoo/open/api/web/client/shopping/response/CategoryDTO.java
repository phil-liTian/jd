package com.jd.mallcoo.open.api.web.client.shopping.response;

import lombok.Data;

/**
 * 分类DTO (API返回)
 */
@Data
public class CategoryDTO {
    /**
     * 分类ID
     */
    private Long id;

    /**
     * 分类名称
     */
    private String name;

    /**
     * 分类图片
     */
    private String picture;

    /**
     * 父级分类ID (子分类时有值)
     */
    private Long parentID;

    /**
     * 是否精选分类
     */
    private Boolean isChosen;

    /**
     * 是否支持跳转其他URL
     */
    private Boolean isSupportJumpOtherUrl;

    /**
     * 系统功能资源URL
     */
    private String sysfunctionResUrl;
}