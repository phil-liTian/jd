package com.jd.mallcoo.custom.mp.contract.dto.jm;

import com.jd.mallcoo.custom.mp.contract.base.IdRequest;

public class ChangeCtegoryMappingRequest extends IdRequest {
    private String categoryParentId;

    private String categoryId;

    private String categoryName;

    public String getCategoryParentId() {
        return categoryParentId;
    }

    public void setCategoryParentId(String categoryParentId) {
        this.categoryParentId = categoryParentId;
    }

    public String getCategoryId() {
        return categoryId;
    }

    public void setCategoryId(String categoryId) {
        this.categoryId = categoryId;
    }

    public String getCategoryName() {
        return categoryName;
    }

    public void setCategoryName(String categoryName) {
        this.categoryName = categoryName;
    }
}
