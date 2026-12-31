package com.jd.mallcoo.crm.mp.domain;

import com.jd.mallcoo.crm.pojo.User;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-15
 */
public class UserDataWrapper extends User {
    /**
     * 项目id集合
     */
    private String projectIds;
    /**
     * 项目名称集合
     */
    private String projectNames;

    public String getProjectIds() {
        return projectIds;
    }

    public void setProjectIds(String projectIds) {
        this.projectIds = projectIds;
    }

    public String getProjectNames() {
        return projectNames;
    }

    public void setProjectNames(String projectNames) {
        this.projectNames = projectNames;
    }
}
