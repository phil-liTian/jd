package com.jd.mallcoo.sms.center.mp.core.client.mall.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2024-09-10
 */
public class MallGroupBriefModel {
    /**
     * 集团ID
     */
    @JsonProperty("ID")
    private long id;

    /**
     * 集团名称
     */
    @JsonProperty("Name")
    private String name;

    /**
     *  项目类型 1|单项目 2|集团项目
     */
    @JsonProperty("ProjectType")
    private int projectType;

    /**
     * 状态
     */
    @JsonProperty("Status")
    private Integer status ;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public int getProjectType() {
        return projectType;
    }

    public void setProjectType(int projectType) {
        this.projectType = projectType;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}

