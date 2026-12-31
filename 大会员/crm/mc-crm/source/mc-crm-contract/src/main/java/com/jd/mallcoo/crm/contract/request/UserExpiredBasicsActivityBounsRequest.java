package com.jd.mallcoo.crm.contract.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

@ApiModel(value = "crm增加积分清零计划查询接口")
public class UserExpiredBasicsActivityBounsRequest {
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
     * 截止清零时间
     */
    @ApiModelProperty(value = "截止清零时间【非必填】")
    private LocalDateTime clearTime ;

    /**
     * 积分清零计划类型，0或者空代表全部，1代表基础积分，2代表活动清零【非必填】
     */
    @ApiModelProperty(value = "积分清零计划类型，0或者空代表全部，1代表基础积分，2代表活动清零【非必填】")
    private Integer clearPlanType;



    public LocalDateTime getClearTime() {
        return clearTime;
    }

    public void setClearTime(LocalDateTime clearTime) {
        this.clearTime = clearTime;
    }

    public Integer getClearPlanType() {
        return clearPlanType;
    }

    public void setClearPlanType(Integer clearPlanType) {
        this.clearPlanType = clearPlanType;
    }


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
