package com.jd.mallcoo.crm.contract.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;

@ApiModel(value = "插入升级计算任务表Request")
public class InsertMemberUpdeTaskRequest {
    /**
     * 项目ID
     */
    @ApiModelProperty(value = "项目Id")
    @Min(1)
    private Long projectId;

    /**
     * 用户ID
     */
    @ApiModelProperty(value = "用户ID")
    @Min(1)
    private Long userId;

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }


}
