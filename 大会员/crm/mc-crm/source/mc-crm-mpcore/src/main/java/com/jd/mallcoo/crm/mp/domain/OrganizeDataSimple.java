package com.jd.mallcoo.crm.mp.domain;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-22
 */
public class OrganizeDataSimple {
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
     * 项目id集合
     */
    private String projectIds;
    /**
     * 项目名称集合
     */
    private String projectNames;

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
