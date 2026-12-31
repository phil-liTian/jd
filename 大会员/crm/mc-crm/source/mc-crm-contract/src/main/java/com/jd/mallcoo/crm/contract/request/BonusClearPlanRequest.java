package com.jd.mallcoo.crm.contract.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Max;
import javax.validation.constraints.NotNull;

/**
 * @author yuanchengman
 * @date 2021-03-08
 */
@ApiModel
public class BonusClearPlanRequest {
    /**
     * 用户Id
     */
    @ApiModelProperty(value = "用户Id", required = true)
    @NotNull
    private Long userId;

    /**
     * 用户外部编号
     */
    @ApiModelProperty("用户外部编号")
    private String userRefId;

    /**
     * 项目Id（项目Id与积分池Id两者必传其一）若积分池id有值，则按积分池id查询。
     */
    @ApiModelProperty("项目Id")
    private Long projectId;

    /**
     * 积分池Id（项目Id与积分池Id两者必传其一）
     */
    @ApiModelProperty("积分池Id")
    private Long bonusPoolId;

    /**
     * 查询明细条数，最大100，默认为20.
     */
    @ApiModelProperty("查询明细条数")
    @Max(100)
    private Integer count;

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

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }

    public Long getBonusPoolId() {
        return bonusPoolId;
    }

    public void setBonusPoolId(Long bonusPoolId) {
        this.bonusPoolId = bonusPoolId;
    }

    public Integer getCount() {
        return count;
    }

    public void setCount(Integer count) {
        this.count = count;
    }
}
