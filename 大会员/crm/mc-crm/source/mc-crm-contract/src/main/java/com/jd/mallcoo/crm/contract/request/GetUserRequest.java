package com.jd.mallcoo.crm.contract.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;

@ApiModel(value = "用户查询")
public class GetUserRequest {
    @ApiModelProperty(value = "项目ID")
    @Min(1)
    private long projectId;
    @ApiModelProperty(value = "会员ID")
    private long userId;
    @ApiModelProperty(value = "用户外部编号")
    private String userRefId;

    public long getProjectId() {
        return projectId;
    }

    public void setProjectId(long projectId) {
        this.projectId = projectId;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getUserRefId() {
        return userRefId;
    }

    public void setUserRefId(String userRefId) {
        this.userRefId = userRefId;
    }
}
