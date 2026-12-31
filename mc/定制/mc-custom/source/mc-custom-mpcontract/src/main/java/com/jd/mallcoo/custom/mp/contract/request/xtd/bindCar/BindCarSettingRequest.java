package com.jd.mallcoo.custom.mp.contract.request.xtd.bindCar;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2026-03-31
 */
public class BindCarSettingRequest {
    /**
     * 项目id
     */
    @JsonProperty(value = "ProjectId")
    private long projectId;
    /**
     * 项目类型
     * 1:集团
     * 2：商场
     */
    @JsonProperty(value = "ProjectType")
    private int projectType;

    public long getProjectId() {
        return projectId;
    }

    public void setProjectId(long projectId) {
        this.projectId = projectId;
    }

    public int getProjectType() {
        return projectType;
    }

    public void setProjectType(int projectType) {
        this.projectType = projectType;
    }
}
