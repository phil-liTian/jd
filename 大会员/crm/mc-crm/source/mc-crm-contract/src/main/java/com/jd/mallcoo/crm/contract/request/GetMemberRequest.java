package com.jd.mallcoo.crm.contract.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;

/**
 * @author zzc
 */
@ApiModel(value = "会员查询")
public class GetMemberRequest {
    @ApiModelProperty(value = "项目ID")
    @Min(1)
    private long projectId;
    @ApiModelProperty(value = "会员ID")
    private long userId;
    @ApiModelProperty(value = "用户外部编号")
    private String userRefId;
    @ApiModelProperty(value = "手机号")
    private String mobile;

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

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }
}
