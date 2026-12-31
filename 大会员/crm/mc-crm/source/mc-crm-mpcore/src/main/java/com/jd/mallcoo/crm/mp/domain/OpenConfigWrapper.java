package com.jd.mallcoo.crm.mp.domain;

import com.jd.mallcoo.crm.pojo.OpenConfig;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-29
 */
public class OpenConfigWrapper extends OpenConfig {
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
