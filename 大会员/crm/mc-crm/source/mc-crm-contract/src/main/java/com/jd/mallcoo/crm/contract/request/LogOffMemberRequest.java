package com.jd.mallcoo.crm.contract.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;

/**
 * @author Administrator
 * 会员注销接口请求参数
 */
@ApiModel(value = "会员注销接口请求参数")
public class LogOffMemberRequest {
    /**
     * 门店ID
     */
    @ApiModelProperty(value = "门店ID")
    @Min(1)
    private long projectId;
    /**
     * 会员ID
     */
    @ApiModelProperty(value = "会员ID")
    @Min(1)
    private long userId;
    /**
     * 用户外部编号
     */
    @ApiModelProperty("用户外部编号")
    private String userRefId;
    /**
     * 0:注销,1:删除
     */
    @ApiModelProperty(value = "0:未知,1:注销,2:注销并清除用户数据")
    private int logOffType;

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

    public int getLogOffType() {
        return logOffType;
    }

    public void setLogOffType(int logOffType) {
        this.logOffType = logOffType;
    }
}
