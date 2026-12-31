package com.jd.mallcoo.crm.mp.domain;

import com.jd.mallcoo.crm.pojo.Shop;

/**
 * @author yuanchengman
 * @date 2022-05-18
 */
public class ShopWrapper extends Shop {
    /**
     * 项目名称
     */
    private String projectName;

    public String getProjectName() {
        return projectName;
    }

    public void setProjectName(String projectName) {
        this.projectName = projectName;
    }
}
