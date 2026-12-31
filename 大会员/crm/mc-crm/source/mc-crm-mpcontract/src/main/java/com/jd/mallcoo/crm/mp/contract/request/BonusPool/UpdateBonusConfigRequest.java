package com.jd.mallcoo.crm.mp.contract.request.BonusPool;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;

/**
 * 编辑指定消费积分规则接口入参
 *
 * @author gelian
 * @date 2020/9/4 10:45
 */
@ApiModel(value = "编辑指定消费积分规则接口入参")
public class UpdateBonusConfigRequest {
    /**
     * 主键ID（新增传0，修改传对应数据ID）
     */
    @Min(1)
    @ApiModelProperty(value = "主键ID（新增传0，修改传对应数据ID）", required = false)
    private Long id;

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
    @ApiModelProperty(value = "项目Id（查询此项目对应的积分池）", required = false)
    private Long projectId;

    /**
     * 积分池id（优先根据此值查询）
     */
    @ApiModelProperty(value = "积分池id（优先根据此值查询）", required = false)
    private Long bonusPoolId;

    /**
     * 消费兑换积分有效期
     */
    @ApiModelProperty(value = "消费兑换积分有效期")
    private Integer bonusExDeadline;

    /**
     * 超上限积分处理方式 0:未配置|1:消费积0分，其他驳回|2:进超上限审核列表|
     */
    @ApiModelProperty(value = "超上限积分处理方式 0:未配置|1:消费积0分，其他驳回|2:进超上限审核列表|")
    private Integer bonusLimitSetting;

    /**
     * 积分下限开关，false:关，true:开。
     */
    private boolean bonusLowerLimitSwitch;

    /**
     * 积分下限值（小于等于0）
     */
    private Long bonusLowerLimit;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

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

    public Long getBonusPoolId() {
        return bonusPoolId;
    }

    public void setBonusPoolId(Long bonusPoolId) {
        this.bonusPoolId = bonusPoolId;
    }

    public Integer getBonusExDeadline() {
        return bonusExDeadline;
    }

    public void setBonusExDeadline(Integer bonusExDeadline) {
        this.bonusExDeadline = bonusExDeadline;
    }

    public Integer getBonusLimitSetting() {
        return bonusLimitSetting;
    }

    public void setBonusLimitSetting(Integer bonusLimitSetting) {
        this.bonusLimitSetting = bonusLimitSetting;
    }

    public boolean isBonusLowerLimitSwitch() {
        return bonusLowerLimitSwitch;
    }

    public void setBonusLowerLimitSwitch(boolean bonusLowerLimitSwitch) {
        this.bonusLowerLimitSwitch = bonusLowerLimitSwitch;
    }

    public Long getBonusLowerLimit() {
        return bonusLowerLimit;
    }

    public void setBonusLowerLimit(Long bonusLowerLimit) {
        this.bonusLowerLimit = bonusLowerLimit;
    }
}
