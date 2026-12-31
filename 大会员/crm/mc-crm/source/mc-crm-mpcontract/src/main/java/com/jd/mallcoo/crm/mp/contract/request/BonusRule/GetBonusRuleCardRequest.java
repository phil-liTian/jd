package com.jd.mallcoo.crm.mp.contract.request.BonusRule;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;

/**
 * 获取消费积分规则得会员卡列表
 * @author gelian
 * @date 2020/9/9 11:35
 */
@ApiModel(value = "获取消费积分规则得会员卡列表")
public class GetBonusRuleCardRequest {

    /**
     * 消费积分规则主键Id
     */
    @Min(1)
    @ApiModelProperty(value = "消费积分规则主键Id", required = false)
    private Long id;

    /**
     * 集团id
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "集团id", required = true)
    private Long groupId;

    /**
     * 项目id
     */
    @NotNull
    @Min(1)
    @ApiModelProperty(value = "项目id", required = true)
    private Long projectId;

    /**
     * 消费积分规则层级
     */
    @ApiModelProperty(value = "消费积分规则层级", required = false)
    private Integer ruleLevel;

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

    public Integer getRuleLevel() {
        return ruleLevel;
    }

    public void setRuleLevel(Integer ruleLevel) {
        this.ruleLevel = ruleLevel;
    }
}
