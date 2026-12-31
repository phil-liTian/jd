package com.jd.mallcoo.crm.contract.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;
import java.util.List;

@ApiModel
public class ActiveProjectListRequest {
    /**
     * 用户ids
     */
    @ApiModelProperty(value = "用户id", required = true)
    private List<Long> userIds;
    /**
     * 项目id
     */
    @NotNull(message = "projectId不能为空")
    @ApiModelProperty(value = "项目id", required = true)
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
