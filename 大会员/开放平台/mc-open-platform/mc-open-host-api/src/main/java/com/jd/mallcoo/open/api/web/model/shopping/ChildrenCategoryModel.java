package com.jd.mallcoo.open.api.web.model.shopping;

import lombok.Data;

/**
 * 子级分类模型
 */
@Data
public class ChildrenCategoryModel {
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
     * 父级分类ID
     */
    private Long parentID;

    /**
     * 是否选中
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
