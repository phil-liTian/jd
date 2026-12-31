package com.jd.mallcoo.crm.mp.domain;

import com.jd.mallcoo.crm.pojo.SmsSenderConfig;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-30
 */
public class SmsSenderConfigWrapper extends SmsSenderConfig {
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
