package com.jd.mallcoo.crm.pojo.json;

import java.util.List;

/**
 * @author yuanchengman
 * @date 2021-09-24
 */
public class CategoryDouble {
    /**
     * 父业态Id
     */
    private Long categoryId;

    /**
     * 子业态Id集合，为空代码包含全部子业态。
     */
    private List<Long> subCategoryId;

    public Long getCategoryId() {
        return categoryId;
    }

    public void setCategoryId(Long categoryId) {
        this.categoryId = categoryId;
    }

    public List<Long> getSubCategoryId() {
        return subCategoryId;
    }

    public void setSubCategoryId(List<Long> subCategoryId) {
        this.subCategoryId = subCategoryId;
    }
}
