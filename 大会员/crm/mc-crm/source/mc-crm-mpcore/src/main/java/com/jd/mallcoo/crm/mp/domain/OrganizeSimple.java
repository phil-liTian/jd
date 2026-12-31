package com.jd.mallcoo.crm.mp.domain;

import java.util.List;

/**
 * @author YUANCHENGMAN
 * @date 2020-08-27
 */
public class OrganizeSimple {
    /**
     * 集团id
     */
    private Long id;
    /**
     * 集团名称
     */
    private String name;
    /**
     * 集团类型
     */
    private Integer businessPoolType;
    /**
     * 描述
     */
    private String ogDesc;
    /**
     * 集团包含的项目集合
     */
    private List<ProjectBase> projects;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Integer getBusinessPoolType() {
        return businessPoolType;
    }

    public void setBusinessPoolType(Integer businessPoolType) {
        this.businessPoolType = businessPoolType;
    }

    public String getOgDesc() {
        return ogDesc;
    }

    public void setOgDesc(String ogDesc) {
        this.ogDesc = ogDesc;
    }

    public List<ProjectBase> getProjects() {
        return projects;
    }

    public void setProjects(List<ProjectBase> projects) {
        this.projects = projects;
    }
}
