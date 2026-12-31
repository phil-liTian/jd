package com.jd.mallcoo.crm.mp.domain;

import com.jd.mallcoo.crm.pojo.User;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-16
 */
public class UserWrapper2 extends User {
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
