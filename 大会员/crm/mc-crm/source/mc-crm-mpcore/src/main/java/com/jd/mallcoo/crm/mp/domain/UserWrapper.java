package com.jd.mallcoo.crm.mp.domain;

import com.jd.mallcoo.crm.pojo.User;

import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-08-28
 */
public class UserWrapper extends User {
    /**
     * 用户激活的项目列表
     */
    private List<ProjectBase> activedProjects;

    public List<ProjectBase> getActivedProjects() {
        return activedProjects;
    }

    public void setActivedProjects(List<ProjectBase> activedProjects) {
        this.activedProjects = activedProjects;
    }
}
