package com.jd.mallcoo.crm.domain;

import com.jd.mallcoo.crm.pojo.Category;

public class CategoryWrapper extends Category {
    /**
     * 父级业态名称
     */
    private String parentName;

    public String getParentName() {
        return parentName;
    }

    public void setParentName(String parentName) {
        this.parentName = parentName;
    }
}
