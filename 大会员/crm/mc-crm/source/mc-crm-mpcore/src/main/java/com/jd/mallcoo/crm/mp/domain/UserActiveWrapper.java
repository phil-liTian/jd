package com.jd.mallcoo.crm.mp.domain;

import com.jd.mallcoo.crm.pojo.User;
import com.jd.mallcoo.crm.pojo.UserActive;

/**
 * 用户激活项目包装类，额外包含集团名称、项目名称
 *
 * @author YUANCHENGMAN
 * @date 2020-09-02
 */
public class UserActiveWrapper extends UserActive {

    /**
     * 集团名称
     */
    private String groupName;
    /**
     * 项目名称
     */
    private String projectName;

    public String getGroupName() {
        return groupName;
    }

    public void setGroupName(String groupName) {
        this.groupName = groupName;
    }

    public String getProjectName() {
        return projectName;
    }

    public void setProjectName(String projectName) {
        this.projectName = projectName;
    }
}
