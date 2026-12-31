package com.jd.mallcoo.custom.contract.dto.taikoo;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

/**
 * @Author penghaiqing3
 * @Date 2025/1/13 14:12
 * @Desc TODO
 */
public class CategoryListRequest extends BaseMallIDRequest {
    /**
     * 一级分类ID
     */
    private Long categoryId;

    public Long getCategoryId() {
        return categoryId;
    }

    public void setCategoryId(Long categoryId) {
        this.categoryId = categoryId;
    }
}
