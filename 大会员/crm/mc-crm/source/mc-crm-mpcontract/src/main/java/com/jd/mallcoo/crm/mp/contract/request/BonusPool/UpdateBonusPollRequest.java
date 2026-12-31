package com.jd.mallcoo.crm.mp.contract.request.BonusPool;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;

/**
 * 积分池编辑接口入参
 *
 * @author gelian
 * @date 2020/9/2 19:20
 */
@ApiModel(value = "积分池编辑接口入参")
public class UpdateBonusPollRequest {
    /**
     * 集团id
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "集团id", required = true)
    private Long groupId;

    /**
     * 项目Id（查询此项目对应的积分池）
     */
    @ApiModelProperty(value = "项目Id（查询此项目对应的积分池）", required = true)
    private Long projectId;

    /**
     * 积分池id（优先根据此值查询）
     */
    @ApiModelProperty(value = "积分池id（优先根据此值查询）", required = true)
    private Long bonusPoolId;

    /**
     * 积分池名称
     */
    @NotNull
    @ApiModelProperty(value = "积分池名称", required = true)
    private String name;

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Long getBonusPoolId() {
        return this.bonusPoolId;
    }

    public void setBonusPoolId(Long bonusPoolId) {
        this.bonusPoolId = bonusPoolId;
    }

    public Long getProjectId() {
        return this.projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }
}
