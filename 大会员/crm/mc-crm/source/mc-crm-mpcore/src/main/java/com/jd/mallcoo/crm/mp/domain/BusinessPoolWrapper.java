package com.jd.mallcoo.crm.mp.domain;

import com.jd.mallcoo.crm.pojo.BusinessPool;

import java.util.List;

/**
 * 业务池包装类，包含项目信息
 *
 * @author YUANCHENGMAN
 * @date 2020-08-25
 */
public class BusinessPoolWrapper extends BusinessPool {

    /**
     * 集团名称
     */
    private String groupName;

    /**
     * 业务池包含的项目信息
     */
    private List<ProjectBase> projects;

    public String getGroupName() {
        return groupName;
    }

    public void setGroupName(String groupName) {
        this.groupName = groupName;
    }

    public List<ProjectBase> getProjects() {
        return projects;
    }

    public void setProjects(List<ProjectBase> projects) {
        this.projects = projects;
    }
}
