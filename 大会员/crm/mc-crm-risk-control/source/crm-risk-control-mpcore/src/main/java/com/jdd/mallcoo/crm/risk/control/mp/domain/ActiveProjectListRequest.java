package com.jdd.mallcoo.crm.risk.control.mp.domain;

import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;
import java.util.List;

public class ActiveProjectListRequest {
    /**
     * 用户ids
     */
    private List<Long> userIds;
    /**
     * 项目id
     */
    private Long projectId;

    public List<Long> getUserIds() {
        return userIds;
    }

    public void setUserIds(List<Long> userIds) {
        this.userIds = userIds;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }
}
