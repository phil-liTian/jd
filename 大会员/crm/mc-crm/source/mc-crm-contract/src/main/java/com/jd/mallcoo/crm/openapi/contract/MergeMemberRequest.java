package com.jd.mallcoo.crm.openapi.contract;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;

/**
 * @author yuanchengman
 * @date 2022-05-10
 */
@ApiModel
public class MergeMemberRequest {
    /**
     * 项目Id
     */
    @NotNull
    @ApiModelProperty(value = "项目Id", required = true)
    private Long projectId;

    /**
     * 用户Id
     */
    @ApiModelProperty(value = "用户Id", required = true)
    private Long userId;

    /**
     * 用户外部编号
     */
    @ApiModelProperty("用户外部编号")
    private String userRefId;

    /**
     * 手机号
     */
    @ApiModelProperty(value = "手机号")
    private String mobile;

    /**
     * 状态，1：正常，2：冻结，3：删除
     */
    @ApiModelProperty(value = "状态，1：正常，2：冻结，3：删除")
    private Integer bizStatus;

    /**
     * 会员卡号
     */
    @ApiModelProperty(value = "会员卡号")
    private String cardNo;

    /**
     * 来源项目Id
     */
    @ApiModelProperty(value = "来源项目Id")
    private Long sourceProjectId;

    /**
     * 用户信息
     */
    @ApiModelProperty(value = "用户信息")
    private String userInfo;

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

    public Integer getBizStatus() {
        return bizStatus;
    }

    public void setBizStatus(Integer bizStatus) {
        this.bizStatus = bizStatus;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public Long getSourceProjectId() {
        return sourceProjectId;
    }

    public void setSourceProjectId(Long sourceProjectId) {
        this.sourceProjectId = sourceProjectId;
    }

    public String getUserInfo() {
        return userInfo;
    }

    public void setUserInfo(String userInfo) {
        this.userInfo = userInfo;
    }
}
