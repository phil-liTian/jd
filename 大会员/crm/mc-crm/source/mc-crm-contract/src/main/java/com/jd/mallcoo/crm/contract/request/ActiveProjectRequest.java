package com.jd.mallcoo.crm.contract.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;

/**
 * @author yuanchengman
 * @date 2021-02-05
 */
@ApiModel
public class ActiveProjectRequest {
    /**
     * 用户id
     */
    @NotNull(message = "userId不能为空")
    @ApiModelProperty(value = "用户id", required = true)
    private Long userId;
    /**
     * 项目id
     */
    @NotNull(message = "projectId不能为空")
    @ApiModelProperty(value = "项目id", required = true)
    private Long projectId;

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }
}
