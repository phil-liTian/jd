package com.jd.mallcoo.crm.mp.domain;

import com.jd.mallcoo.crm.pojo.Category;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-29
 */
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
