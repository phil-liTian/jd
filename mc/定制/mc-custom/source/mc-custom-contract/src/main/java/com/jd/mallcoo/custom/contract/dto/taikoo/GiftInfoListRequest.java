package com.jd.mallcoo.custom.contract.dto.taikoo;

import com.jd.mallcoo.custom.contract.base.BasePageRequest;

/**
 * @Author penghaiqing3
 * @Date 2025/1/13 14:07
 * @Desc 分页查询礼品信息
 */
public class GiftInfoListRequest extends BasePageRequest {
    /**
     * 一级分类
     */
    private Long categoryId;
    /**
     * 二级分类
     */
    private Long subCategoryId;

    /**
     * 样式标签
     */
    private String styleTag;

    public Long getCategoryId() {
        return categoryId;
    }

    public void setCategoryId(Long categoryId) {
        this.categoryId = categoryId;
    }

    public Long getSubCategoryId() {
        return subCategoryId;
    }

    public void setSubCategoryId(Long subCategoryId) {
        this.subCategoryId = subCategoryId;
    }

    public String getStyleTag() {
        return styleTag;
    }

    public void setStyleTag(String styleTag) {
        this.styleTag = styleTag;
    }
}
