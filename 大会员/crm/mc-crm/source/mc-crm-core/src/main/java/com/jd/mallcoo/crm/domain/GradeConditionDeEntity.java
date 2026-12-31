package com.jd.mallcoo.crm.domain;

import com.jd.mallcoo.crm.pojo.GradeCondition;

import java.util.List;

public class GradeConditionDeEntity extends GradeCondition {
    /**
     * 商户IDs
     */
    private List<Long> shopIds;
    /**
     * 反选商户IDs
     */
    private List<Long> notShopIds;

    /**
     * 项目IDs
     */
    private List<Long> projectIds;

    /**
     * 反选项目IDs
     */
    private List<Long> notProjectIds;

    public List<Long> getNotShopIds() {
        return notShopIds;
    }

    public void setNotShopIds(List<Long> notShopIds) {
        this.notShopIds = notShopIds;
    }

    public List<Long> getProjectIds() {
        return projectIds;
    }

    public void setProjectIds(List<Long> projectIds) {
        this.projectIds = projectIds;
    }

    public List<Long> getNotProjectIds() {
        return notProjectIds;
    }

    public void setNotProjectIds(List<Long> notProjectIds) {
        this.notProjectIds = notProjectIds;
    }

    public List<Long> getShopIds() {
        return shopIds;
    }

    public void setShopIds(List<Long> shopIds) {
        this.shopIds = shopIds;
    }
}
