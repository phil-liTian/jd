package com.jd.mallcoo.crm.openapi.contract;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;

/**
 * @author yuanchengman
 * @date 2022-05-10
 */
@ApiModel
public class UpdateMemberCardLevelRequest {
    /**
     * 项目Id
     */
    @NotNull
    @ApiModelProperty(value = "项目Id", required = true)
    private Long projectId;

    /**
     * 用户Id
     */
    @NotNull
    @ApiModelProperty(value = "用户Id", required = true)
    private Long userId;

    /**
     * 用户外部编号
     */
    @ApiModelProperty("用户外部编号")
    private String userRefId;

    /**
     * 要调整到的目标等级Id
     */
    @NotNull
    @ApiModelProperty(value = "要调整到的目标等级Id", required = true)
    private Long positionMemberCardConfigId;

    /**
     * 调整方式，0：不限制，1：只升级，2：只降级
     */
    @ApiModelProperty(value = "调整方式，0：不限制，1：只升级，2：只降级")
    private int type;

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

    public Long getPositionMemberCardConfigId() {
        return positionMemberCardConfigId;
    }

    public void setPositionMemberCardConfigId(Long positionMemberCardConfigId) {
        this.positionMemberCardConfigId = positionMemberCardConfigId;
    }

    public int getType() {
        return type;
    }

    public void setType(int type) {
        this.type = type;
    }
}
