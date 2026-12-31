package com.jd.mallcoo.crm.contract.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;


/**
 * 用户过期积分Request
 */
@ApiModel(value = "用户过期积分Request")
public class UserExpiredBounsRequest {
    /**
     * 项目ID
     */
    @ApiModelProperty(value = "项目id")
    private Long projectId;
    /**
     * 用户id;from user id
     */
    @ApiModelProperty(value = "用户id")
    private Long userId;

    /**
     * 用户外部编号
     */
    @ApiModelProperty("用户外部编号")
    private String userRefId;

    /**
     * 项目ID
     */
    public Long getProjectId() {
        return this.projectId;
    }

    /**
     * 项目ID
     */
    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    /**
     * 用户id;from user id
     */
    public Long getUserId() {
        return this.userId;
    }

    /**
     * 用户id;from user id
     */
    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getUserRefId() {
        return userRefId;
    }

    public void setUserRefId(String userRefId) {
        this.userRefId = userRefId;
    }
}