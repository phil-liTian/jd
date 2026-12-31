package com.jdd.mallcoo.crm.risk.control.mp.domain;

/**
 * @author yuanchengman
 * @date 2020-12-10
 */
public class ProjectSimple {
    /**
     * 项目id
     */
    private Long id;
    /**
     * 项目名称
     */
    private String projectName;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getProjectName() {
        return projectName;
    }

    public void setProjectName(String projectName) {
        this.projectName = projectName;
    }
}
