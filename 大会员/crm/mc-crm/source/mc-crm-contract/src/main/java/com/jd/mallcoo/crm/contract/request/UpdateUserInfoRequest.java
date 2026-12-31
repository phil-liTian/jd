package com.jd.mallcoo.crm.contract.request;

import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;

/**
 * @author yuanchengman
 * @date 2020-12-29
 */
public class UpdateUserInfoRequest {
    /**
     * 集团id
     */
    @NotNull
    @ApiModelProperty(value = "集团id")
    private Long groupId;
    /**
     * 项目id
     */
    @ApiModelProperty(value = "项目id")
    private Long projectId;
    /**
     * 会员Id
     */
    @NotNull
    @ApiModelProperty(value = "会员Id")
    private Long userId;
    /**
     * 用户信息
     */
    @ApiModelProperty(value = "用户信息")
    private String userInfo;

    /**
     * 操作人id
     */
    @ApiModelProperty(value = "操作人id")
    private long operateId;

    /**
     * 操作人姓名
     */
    @ApiModelProperty(value = "操作人姓名")
    private String operator;

    /**
     * 变更来源
     */
    @ApiModelProperty(value = "变更来源")
    private Integer modifySource;


    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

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

    public String getUserInfo() {
        return userInfo;
    }

    public void setUserInfo(String userInfo) {
        this.userInfo = userInfo;
    }

    public long getOperateId() {
        return operateId;
    }

    public void setOperateId(long operateId) {
        this.operateId = operateId;
    }

    public String getOperator() {
        return operator;
    }

    public void setOperator(String operator) {
        this.operator = operator;
    }

    public Integer getModifySource() {
        return modifySource;
    }

    public void setModifySource(Integer modifySource) {
        this.modifySource = modifySource;
    }
}
