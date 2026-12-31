package com.jd.mallcoo.crm.mp.contract.request.BonusPool;

import com.jd.mallcoo.crm.mp.contract.request.BonusPool.UpdateBonusClearRuleDTO;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;
import java.util.List;

/**
 * 更新积分清零规则接口入参
 *
 * @author gelian
 * @date 2020/9/2 11:41
 */
@ApiModel(value = "更新积分清零规则接口入参")
public class UpdateBonusClearRuleRequest {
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
     * 要更新的规则列表
     */
    @NotNull
    @ApiModelProperty(value = "要更新的规则列表", required = true)
    private List<UpdateBonusClearRuleDTO> bonusClearRules;

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long groupId) {
        this.groupId = groupId;
    }

    public Long getBonusPoolId() {
        return this.bonusPoolId;
    }

    public void setBonusPoolId(Long bonusPoolId) {
        this.bonusPoolId = bonusPoolId;
    }

    public List<UpdateBonusClearRuleDTO> getBonusClearRules() {
        return this.bonusClearRules;
    }

    public void setBonusClearRules(List<UpdateBonusClearRuleDTO> bonusClearRules) {
        this.bonusClearRules = bonusClearRules;
    }

    public Long getProjectId() {
        return this.projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
    }
}
